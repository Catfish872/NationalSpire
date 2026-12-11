using System.Text;

namespace NationalSpire;

public static partial class Diagnostics
{
    private const int RetainedLogFiles = 5;
    private sealed record PendingLog(string Path, string Line, int Bytes);
    private static readonly Dictionary<string, Queue<PendingLog>> PendingLogs = [];
    private static readonly Dictionary<string, long> PendingBytes = [];
    private static readonly HashSet<string> FailedLogWrites = [];
    private const long PendingLimit = (long)LogLimit * RetainedLogFiles;
    // 磁盘操作串行，提交新记录只占用 Gate。持有 Gate 时不能等待磁盘锁。
    private static readonly object LogDisk = new();
    private static int _writingRecords;
    private static long _writingBytes;
    private static Task? _logWorker;
    private static long _expiredPendingRecords;
    private sealed class LogWriter(string path, FileStream stream)
    {
        internal readonly string Path = path;
        internal readonly FileStream Stream = stream;
        internal bool NeedsTrim = true;
    }
    private static readonly Dictionary<string, LogWriter> LogWriters = [];

    private static void CloseLogWriter(string name)
    {
        if (!LogWriters.Remove(name, out var writer)) return;
        try { writer.Stream.Dispose(); }
        catch (Exception error) { _writeError = Redact(error.ToString()); }
    }

    private static void CloseLogWriters()
    {
        foreach (string name in LogWriters.Keys.ToArray()) CloseLogWriter(name);
    }

    private static string[] LogFiles(string directory, string name) => ScopedDataFiles.List(directory, name + "*")
        .Where(p => Path.GetFileName(p) == name || Path.GetFileName(p).StartsWith(name + ".previous", StringComparison.Ordinal))
        .OrderByDescending(p => Path.GetFileName(p) == name).ThenByDescending(ScopedDataFiles.Modified).ThenByDescending(p => p).ToArray();

    private static IEnumerable<KeyValuePair<string, string>> LegacyLogs(string folder, string pattern)
    {
        string? root;
        lock (Gate) root = _directory;
        if (root == null) yield break;
        string path = Path.Combine(root, folder);
        string[] files;
        try { files = ScopedDataFiles.List(path, pattern, true); }
        catch (Exception error) { Error("log.legacy.read", error); yield break; }
        foreach (string file in files.OrderBy(ScopedDataFiles.Modified))
        {
            string? value = null;
            try { using var input = OpenTraceSnapshot(file, out long length); using var snapshot = new TraceSnapshot(input, length);
                using var reader = new StreamReader(snapshot, Encoding.UTF8, true); value = reader.ReadToEnd(); }
            catch (Exception error) { Error("log.legacy.read", error); }
            if (value != null) yield return new(Path.GetFileName(file), value);
        }
    }

    private static void MigrateLogs()
    {
        lock (LogDisk)
        {
            if (_directory == null || (ScopedDataFiles.Enabled && !ScopedDataFiles.IsScoped(_directory))) return;
            foreach (var source in new[] { (Folder: "random-events", Pattern: "*.json", Name: "random-events.jsonl"), (Folder: "matches", Pattern: "*.jsonl", Name: "matches.jsonl") })
            {
                string folder = Path.Combine(_directory, source.Folder);
                try
                {
                    if (!ScopedDataFiles.HasFolder(folder)) continue;
                    foreach (string file in ScopedDataFiles.List(folder, source.Pattern, true).OrderBy(ScopedDataFiles.Modified))
                    {
                        // 旧文件整体成功写入后才移除，读取失败的文件仍可随报告导出。
                        string value = Redact(ScopedDataFiles.ReadAllText(file, Encoding.UTF8)).TrimEnd('\r', '\n');
                        if (AppendLog(Path.Combine(_directory, source.Name), value)) ScopedDataFiles.Delete(file);
                    }
                }
                catch (Exception error) { _writeError = Redact(error.ToString()); }
            }
        }
    }

    // 各功能共用完整记录写入和五份轮换；轮换点控制历史长度，单条记录始终完整。
    private static bool AppendLog(string path, string line)
    {
        string name = Path.GetFileName(path);
        try
        {
            if (ScopedDataFiles.IsScoped(path))
            {
                if (ScopedDataFiles.LogLength(path) >= LogLimit)
                {
                    string archive = path + ".previous." + DateTime.UtcNow.Ticks;
                    ScopedDataFiles.Move(path, archive);
                }
                bool first = !ScopedDataFiles.Exists(path);
                ScopedDataFiles.AppendLogRecord(path, Encoding.UTF8.GetBytes(line + "\n"));
                if (first)
                {
                    foreach (string old in LogFiles(Path.GetDirectoryName(path)!, name).Skip(RetainedLogFiles))
                        try { ScopedDataFiles.Delete(old); }
                        catch (IOException error) { _writeError = Redact(error.ToString()); }
                }
                return true;
            }
            if (LogWriters.TryGetValue(name, out var writer) && writer.Path != path)
            {
                CloseLogWriter(name); writer = null;
            }
            writer ??= Open();
            if (writer.Stream.Length >= LogLimit)
            {
                CloseLogWriter(name);
                string archive = path + ".previous";
                if (File.Exists(archive)) archive += "." + DateTime.UtcNow.Ticks + "-" + Guid.NewGuid().ToString("N");
                File.Move(path, archive);
                writer = Open();
            }
            Append(writer.Stream, line);
            if (writer.NeedsTrim)
            {
                writer.NeedsTrim = false;
                foreach (var file in LogFiles(Path.GetDirectoryName(path)!, name).Skip(RetainedLogFiles))
                    try { ScopedDataFiles.Delete(file); }
                    catch (Exception error) { writer.NeedsTrim = true; _writeError = Redact(error.ToString()); }
            }
            return true;

            LogWriter Open()
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                var opened = new LogWriter(path, new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read | FileShare.Delete));
                LogWriters[name] = opened;
                return opened;
            }
        }
        catch (Exception error) { _writeError = Redact(error.ToString()); CloseLogWriter(name); return false; }

        static void Append(FileStream output, string value)
        {
            long start = output.Length;
            try
            {
                output.Position = start;
                byte[] bytes = Encoding.UTF8.GetBytes(value + "\n");
                output.Write(bytes); output.Flush();
            }
            catch { output.SetLength(start); throw; }
        }
    }

    private static void WriteLog(string name, string line)
    {
        lock (Gate)
        {
            if (_directory == null || (ScopedDataFiles.Enabled && !ScopedDataFiles.IsScoped(_directory))) return;
            string path = Path.Combine(_directory, name);
            if (!PendingLogs.TryGetValue(name, out var pending)) PendingLogs[name] = pending = new();
            int bytes = Encoding.UTF8.GetByteCount(line) + 1;
            pending.Enqueue(new(path, line, bytes));
            PendingBytes[name] = PendingBytes.GetValueOrDefault(name) + bytes;
            _logWorker ??= Task.Run(WritePendingLogs);
            if (FailedLogWrites.Contains(name)) TrimFailedQueue(name, pending);
            // 仅当后台尚未接手的积压已经超过整组保留容量时才等待交接，保留完整的大记录。
            while (PendingBytes.GetValueOrDefault(name) > PendingLimit && PendingLogs[name].Count > 1 &&
                !FailedLogWrites.Contains(name) && !Monitor.IsEntered(LogDisk))
                Monitor.Wait(Gate);
        }
    }

    private static async Task WritePendingLogs()
    {
        while (true)
        {
            bool complete;
            lock (LogDisk) complete = FlushPendingLogs();
            lock (Gate)
            {
                if (PendingLogs.Count == 0) { _logWorker = null; return; }
            }
            if (!complete) await Task.Delay(1000).ConfigureAwait(false);
        }
    }

    // 调用者持有 LogDisk。只处理取出时已提交的记录，导出不会被持续写入拖住。
    private static bool FlushPendingLogs()
    {
        bool complete = true;
        foreach (var name in LogNames) complete &= FlushPendingLog(name);
        return complete;
    }

    private static bool FlushPendingLog(string name)
    {
        Queue<PendingLog> records;
        lock (Gate)
        {
            if (!PendingLogs.Remove(name, out var queued)) return true;
            records = queued;
            PendingBytes.Remove(name, out _writingBytes);
            _writingRecords = queued.Count;
            Monitor.PulseAll(Gate);
        }
        try
        {
            while (records.TryPeek(out var first))
            {
                using var writing = new LogMeasure(LogWork.Write, name);
                int count = 1;
                string line = first.Line;
                using var update = ScopedDataFiles.BeginUpdate(first.Path);
                if (update != null && records.Count > 1)
                {
                    long length = ScopedDataFiles.LogLength(first.Path);
                    long remaining = LogLimit - (length >= LogLimit ? 0 : length);
                    var batch = new StringBuilder();
                    count = 0;
                    foreach (var record in records)
                    {
                        if (record.Path != first.Path) break;
                        if (count > 0) batch.Append('\n');
                        batch.Append(record.Line);
                        count++;
                        remaining -= record.Bytes;
                        if (remaining <= 0) break;
                    }
                    line = batch.ToString();
                }
                if (!AppendLog(first.Path, line)) break;
                while (count-- > 0) records.Dequeue();
            }
        }
        catch (Exception error) { _writeError = Redact(error.ToString()); }
        lock (Gate)
        {
            _writingRecords = 0;
            _writingBytes = 0;
            if (records.Count == 0) { FailedLogWrites.Remove(name); return true; }
            FailedLogWrites.Add(name);
            if (PendingLogs.TryGetValue(name, out var newer))
                foreach (var item in newer) records.Enqueue(item);
            PendingLogs[name] = records;
            PendingBytes[name] = records.Sum(r => (long)r.Bytes);
            TrimFailedQueue(name, records);
            Monitor.PulseAll(Gate);
        }
        return false;
    }

    private static void TrimFailedQueue(string name, Queue<PendingLog> records)
    {
        while (records.Count > 1 && PendingBytes[name] > PendingLimit)
        { PendingBytes[name] -= records.Dequeue().Bytes; _expiredPendingRecords++; }
    }

    private static IEnumerable<KeyValuePair<string, string>> ReadLogs(string name)
    {
        string? directory;
        var snapshots = new List<(string Name, TraceSnapshot Stream)>();
        string pending;
        lock (LogDisk)
        {
            lock (Gate) directory = _directory;
            if (directory == null) yield break;
            bool written = FlushPendingLog(name);
            try
            {
                foreach (var file in (LogFiles(directory, name)).Reverse())
                    try { var input = OpenTraceSnapshot(file, out long length); snapshots.Add((Path.GetFileName(file), new(input, length))); }
                    catch (Exception error) { _writeError = Redact(error.ToString()); }
            }
            catch (Exception error) { _writeError = Redact(error.ToString()); }
            lock (Gate) pending = !written && PendingLogs.TryGetValue(name, out var queue)
                ? string.Join('\n', queue.Where(p => Path.GetDirectoryName(p.Path) == directory).Select(p => p.Line)) : "";
        }
        try
        {
            foreach (var item in snapshots)
            {
                string? text = null;
                try { using var reader = new StreamReader(item.Stream, Encoding.UTF8, true, leaveOpen: true); text = reader.ReadToEnd(); }
                catch (Exception error) { lock (Gate) _writeError = Redact(error.ToString()); }
                if (text != null) yield return new(item.Name, text);
            }
            if (pending.Length > 0) yield return new(name + ".pending", pending);
        }
        finally { foreach (var item in snapshots) item.Stream.Dispose(); }
    }
}
