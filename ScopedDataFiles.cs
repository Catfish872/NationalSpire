using System.IO.Enumeration;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using Godot;
using Mutex = System.Threading.Mutex;
using MegaCrit.Sts2.Core.Modding;

namespace NationalSpire;

// 游戏接口限制相对路径长度。清单保留生涯原有的文件名、子目录和时间，每份内容使用短文件名。
// 先写内容再一次提交清单，复制备份及移动整个目录因此只需更新清单。
internal sealed class ScopedDataFiles
{
    private sealed record Item(string File, long Size, DateTime Modified);
    private static readonly object RegistryLock = new();
    private static readonly Dictionary<string, Lazy<ScopedDataFiles?>> Areas = new(StringComparer.OrdinalIgnoreCase);
    private readonly Mutex gate;
    private readonly EventWaitHandle? shared;
    private int depth;
    private readonly ModStorage store;
    private readonly string root, folder, catalog;
    private Dictionary<string, Item> files = new(StringComparer.OrdinalIgnoreCase);

    private ScopedDataFiles(string path, string area, Func<string, bool>? include)
    {
        root = path;
        folder = "data/" + area + "/";
        catalog = folder + "files.json";
        store = ModStorage.For("NationalSpire");
        string lockName = "NationalSpire." + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path)));
        gate = new Mutex(false, lockName);
        if (OperatingSystem.IsWindows())
        {
            shared = new EventWaitHandle(false, EventResetMode.ManualReset, lockName + ".Shared", out bool first);
            if (!first) shared.Set();
        }
        using var startup = Access(refresh: false);
        if (store.Exists(catalog))
        {
            var json = store.ReadBytes(catalog) ?? throw new IOException("无法读取资料清单 " + catalog);
            files = new(JsonSerializer.Deserialize<Dictionary<string, Item>>(json) ?? throw new InvalidDataException(catalog), StringComparer.OrdinalIgnoreCase);
        }
        else
        {
            var pending = NewIndex();
            foreach (var file in LegacyFiles(path, include))
            {
                var bytes = File.ReadAllBytes(file);
                var entry = Put(file, bytes, File.GetLastWriteTimeUtc(file));
                if (store.ReadBytes(entry.File) is not {} copied || !bytes.AsSpan().SequenceEqual(copied))
                    throw new IOException("旧资料复制校验失败：" + Path.GetFileName(file));
                pending[Relative(file)] = entry;
            }
            Commit(pending);
        }
        // 中途退出可能留下尚未被清单引用的内容。只处理本模块生成的文件。
        var referenced = files.Values.Select(e => e.File).ToHashSet();
        foreach (string entry in store.List(folder.TrimEnd('/')))
            if (entry != catalog && !referenced.Contains(entry) && Guid.TryParseExact(Path.GetFileNameWithoutExtension(entry), "N", out _))
                store.Delete(entry);
    }

    // 同一账号的两个游戏进程可能先后修改不同生涯。共用目录时在操作前读取最新清单。
    // Windows 单进程只需检查内核事件，频繁显示头像时无需反复读取整份清单。
    private readonly struct Lease(ScopedDataFiles area) : IDisposable
    {
        public void Dispose() { area.depth--; area.gate.ReleaseMutex(); }
    }
    private bool MultipleReaders => shared == null || shared.WaitOne(0);
    private Lease Access(bool refresh = true)
    {
        try { gate.WaitOne(); } catch (AbandonedMutexException) { }
        var lease = new Lease(this);
        try
        {
            if (++depth == 1 && refresh && MultipleReaders)
            {
                var json = store.ReadBytes(catalog) ?? throw new IOException("无法读取资料清单 " + catalog);
                files = new(JsonSerializer.Deserialize<Dictionary<string, Item>>(json) ?? throw new InvalidDataException(catalog), StringComparer.OrdinalIgnoreCase);
                logLengths.Clear();
            }
            return lease;
        }
        catch { lease.Dispose(); throw; }
    }

    internal static IDisposable? BeginUpdate(string path) => For(path)?.Access();

    private static IEnumerable<string> LegacyFiles(string path, Func<string,bool>? include)
    {
        if (!Directory.Exists(path)) yield break;
        foreach (var entry in Directory.EnumerateFileSystemEntries(path))
        {
            if (include != null && !include(entry)) continue;
            var flags = File.GetAttributes(entry);
            if ((flags & FileAttributes.ReparsePoint) != 0) throw new IOException("旧资料指向链接：" + entry);
            if ((flags & FileAttributes.Directory) == 0) yield return entry;
            else foreach (var child in LegacyFiles(entry, null)) yield return child;
        }
    }

    internal static void Register(string path, string area, Func<string,bool>? include = null)
    {
        path = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
        lock (RegistryLock)
        {
            if (Areas.ContainsKey(path)) return;
            Areas.Add(path, new Lazy<ScopedDataFiles?>(() =>
            {
                try { return new ScopedDataFiles(path, area, include); }
                catch (Exception e) when (!ModStorage.For("NationalSpire").Exists("data/" + area + "/files.json"))
                {
                    GD.PushWarning("资料迁移未完成，继续使用原目录：" + e.Message);
                    return null;
                }
            }));
        }
    }

    internal static bool Enabled { get; private set; }
    internal static void Initialize()
    {
        Enabled = true;
        Register(ProjectSettings.GlobalizePath("user://national_spire_diagnostics"), "logs");
        Register(ProjectSettings.GlobalizePath("user://national_spire_coop"), "coop");
        Register(ProjectSettings.GlobalizePath("user://national_spire_portraits"), "portraits");
        Register(ProjectSettings.GlobalizePath("user://national_spire_date_memories"), "memories");
    }
    internal static string Profile(string original)
    {
        string dir = Path.GetDirectoryName(original)!;
        if (Enabled) Register(dir, "s-" + Path.GetFileName(dir), IsCareerFile);
        return original;
    }
    private static bool IsCareerFile(string path)
    {
        string name = Path.GetFileName(path);
        if (name == ".deleted") return true;
        int end = name.IndexOf(".json", StringComparison.Ordinal);
        if (end < 0 || !CareerLibrary.ValidName(name[..(end+5)])) return false;
        string suffix = name[(end+5)..];
        return suffix is "" or ".selected" or ".run" or ".run.backup" or ".bak" || suffix.StartsWith(".pre-") || suffix.StartsWith(".reset-") || suffix.StartsWith(".broken-");
    }
    internal static bool IsScoped(string path) => For(path) != null;

    internal static void AdoptLegacyCareer(string legacy, string path)
    {
        if (!File.Exists(legacy) || File.Exists(legacy + ".migrated")) return;
        const string marker = "migration/global-career.txt";
        var storage = Enabled ? ModStorage.For("NationalSpire") : null;
        if (storage?.Exists(marker) == true) return;
        var bytes = File.ReadAllBytes(legacy);
        WriteAllBytes(path, bytes);
        if (!bytes.AsSpan().SequenceEqual(ReadAllBytes(path))) throw new IOException("旧生涯复制校验失败。");
        if (storage == null) File.WriteAllText(legacy + ".migrated", path);
        else if (!storage.WriteText(marker, "1"))
            GD.PushWarning("旧生涯已复制，迁移标记未能保存。");
    }

    private string Relative(string path) => Path.GetRelativePath(root, path).Replace('\\','/');
    private static ScopedDataFiles? For(string path)
    {
        path = Path.GetFullPath(path);
        Lazy<ScopedDataFiles?>? match = null;
        lock (RegistryLock)
        {
            for (string? dir = path; dir != null; dir = Path.GetDirectoryName(dir))
                if (Areas.TryGetValue(dir, out var area))
                {
                    if (Path.GetFileName(dir).StartsWith("profile", StringComparison.OrdinalIgnoreCase) && path != dir)
                    {
                        string first = Path.GetRelativePath(dir,path).Split(Path.DirectorySeparatorChar)[0];
                        // 包括生涯保存产生的暂存文件；游戏原版 saves 位于同级。
                        if (first != ".deleted" && !first.StartsWith("national_spire_career", StringComparison.Ordinal)) return null;
                    }
                    match = area; break;
                }
        }
        return match?.Value;
    }

    private Dictionary<string, Item> NewIndex() => new(files, StringComparer.OrdinalIgnoreCase);
    private Item Put(string name, byte[] bytes, DateTime modified)
    {
        string extension = Path.GetExtension(name);
        if (extension.Length > 10 || !extension.Skip(1).All(char.IsAsciiLetterOrDigit)) extension = ".bin";
        string file = folder + Guid.NewGuid().ToString("N") + extension;
        if (!store.WriteBytes(file, bytes)) throw new IOException("无法写入 " + name);
        return new(file, bytes.LongLength, modified);
    }
    private void Commit(Dictionary<string, Item> next)
    {
        if (!store.WriteBytes(catalog, JsonSerializer.SerializeToUtf8Bytes(next))) throw new IOException("无法保存资料清单 " + catalog);
        var before = files; files = next;
        var retained = next.Values.Select(f => f.File).ToHashSet();
        foreach (var f in before.Values)
            if (!retained.Contains(f.File)) { store.Delete(f.File); logLengths.Remove(f.File); }
    }

    internal static bool Exists(string path)
    {
        if (For(path) is not {} a) return File.Exists(path);
        using (a.Access()) return a.files.ContainsKey(a.Relative(path));
    }
    internal static byte[] ReadAllBytes(string path)
    {
        if (For(path) is not {} a) return File.ReadAllBytes(path);
        using (a.Access()) {
            if (!a.files.TryGetValue(a.Relative(path), out var entry)) throw new FileNotFoundException(path);
            return a.store.ReadBytes(entry.File) ?? throw new IOException("无法读取 " + path);
        }
    }
    internal static Stream OpenRead(string path) => For(path) == null ? File.OpenRead(path) : new MemoryStream(ReadAllBytes(path), false);
    internal static string ReadAllText(string path) { using var file = OpenRead(path); using var reader = new StreamReader(file); return reader.ReadToEnd(); }
    internal static void WriteAllText(string path, string text) => WriteAllBytes(path, Encoding.UTF8.GetBytes(text));
    internal static void WriteAllBytes(string path, byte[] bytes)
    {
        if (For(path) is not {} a) { Directory.CreateDirectory(Path.GetDirectoryName(path)!); File.WriteAllBytes(path, bytes); return; }
        using (a.Access()) {
            var next = a.NewIndex();
            var entry = a.Put(path, bytes, DateTime.UtcNow);
            next[a.Relative(path)] = entry;
            try { a.Commit(next); }
            catch { a.store.Delete(entry.File); throw; }
        }
    }
    internal static (long Length, DateTime Modified) Stamp(string path)
    {
        if (For(path) is not {} a) { var f = new FileInfo(path); return (f.Length, f.LastWriteTimeUtc); }
        using (a.Access()) { var f = a.files[a.Relative(path)]; return (f.Size, f.Modified); }
    }
    private readonly Dictionary<string,long> logLengths = new();
    internal static long LogLength(string path)
    {
        var a = For(path)!;
        using (a.Access()) {
            if (!a.files.TryGetValue(a.Relative(path), out var f)) return 0;
            if (!a.logLengths.TryGetValue(f.File, out long length))
                a.logLengths[f.File] = length = (a.store.ReadBytes(f.File) ?? throw new IOException(path)).LongLength;
            return length;
        }
    }
    internal static void AppendLogRecord(string path, byte[] record)
    {
        var a = For(path)!;
        using (a.Access()) {
            var key = a.Relative(path);
            if (!a.files.TryGetValue(key, out var f)) {
                WriteAllBytes(path, record); a.logLengths[a.files[key].File] = record.Length; return;
            }
            long start = LogLength(path);
            if (!a.store.AppendBytes(f.File, record)) {
                var bytes = a.store.ReadBytes(f.File) ?? throw new IOException(path);
                if (bytes.LongLength != start) {
                    if (bytes.LongLength == start + record.Length && bytes.AsSpan((int)start).SequenceEqual(record)) {
                        a.logLengths[f.File] = bytes.LongLength; return;
                    }
                    if (bytes.LongLength < start || !a.store.WriteBytes(f.File, bytes[..(int)start])) throw new IOException(path);
                }
                throw new IOException(path);
            }
            a.logLengths[f.File] = start + record.Length;
            a.files[key] = f with { Size = start + record.Length, Modified = DateTime.UtcNow };
        }
    }

    internal static void WriteAllText(string path, string text, Encoding encoding) => WriteAllBytes(path, encoding.GetBytes(text));
    internal static string ReadAllText(string path, Encoding encoding) { using var file = OpenRead(path); using var reader = new StreamReader(file, encoding); return reader.ReadToEnd(); }
    internal static DateTime Modified(string path) => Stamp(path).Modified;
    internal static void Copy(string from, string to, bool overwrite = false) => Transfer(from, to, overwrite, false);
    internal static void Move(string from, string to, bool overwrite = false) => Transfer(from, to, overwrite, true);
    private static void Transfer(string from, string to, bool overwrite, bool move)
    {
        var destArea = For(to);
        if (For(from) is not {} a) {
            if (destArea != null) {
                if (!overwrite && Exists(to)) throw new IOException("文件已存在：" + to);
                WriteAllBytes(to, File.ReadAllBytes(from)); if (move) File.Delete(from); return;
            }
            if (move) File.Move(from, to, overwrite); else File.Copy(from, to, overwrite); return; }
        if (destArea != a) throw new IOException("跨资料目录移动或复制：" + to);
        using (a.Access()) {
            var src = a.Relative(from); var dest = a.Relative(to); var next = a.NewIndex();
            if (!next.TryGetValue(src, out var entry)) throw new FileNotFoundException(from);
            if (!overwrite && next.ContainsKey(dest)) throw new IOException("文件已存在：" + to);
            if (move) next.Remove(src);
            next[dest] = entry; a.Commit(next);
        }
    }
    internal static void Delete(string path)
    {
        if (For(path) is not {} a) { File.Delete(path); return; }
        using (a.Access()) { var next = a.NewIndex(); if (next.Remove(a.Relative(path))) a.Commit(next); }
    }
    private string Prefix(string path) { string relative = Relative(path); return relative == "." ? "" : relative + "/"; }
    internal static string[] List(string path, string pattern = "*", bool recursive = false)
    {
        if (For(path) is not {} a) return Directory.Exists(path) ? Directory.GetFiles(path, pattern, recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly) : [];
        using (a.Access()) {
            string prefix = a.Prefix(path);
            return a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && (recursive || !k.AsSpan(prefix.Length).Contains('/'))
                && FileSystemName.MatchesSimpleExpression(pattern, Path.GetFileName(k), true)).Select(k => Path.Combine(a.root, k.Replace('/', Path.DirectorySeparatorChar))).ToArray();
        }
    }
    internal static string[] Folders(string path)
    {
        if (For(path) is not {} a) return Directory.Exists(path) ? Directory.GetDirectories(path) : [];
        using (a.Access()) {
            string prefix = a.Prefix(path);
            return a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(k => k[prefix.Length..].Split('/'))
                .Where(parts => parts.Length > 1).Select(parts => Path.Combine(path, parts[0])).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        }
    }
    internal static void MoveFolder(string path, string destination)
    {
        if (For(path) is not {} a) { Directory.CreateDirectory(Path.GetDirectoryName(destination)!); Directory.Move(path, destination); return; }
        using (a.Access()) {
            string prefix = a.Prefix(path), dest = a.Prefix(destination); var next = a.NewIndex();
            foreach (var pair in a.files.Where(p => p.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))) {
                next.Add(dest + pair.Key[prefix.Length..], pair.Value); next.Remove(pair.Key);
            }
            a.Commit(next);
        }
    }
    internal static void DeleteFolder(string path)
    {
        if (For(path) is not {} a) { Directory.Delete(path, true); return; }
        using (a.Access()) {
            string prefix = a.Prefix(path); var next = a.NewIndex();
            foreach (var key in a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))) next.Remove(key);
            a.Commit(next);
        }
    }
    internal static void EnsureFolder(string path) { if (For(path) == null) Directory.CreateDirectory(path); }
    internal static bool HasFolder(string path) => For(path) == null ? Directory.Exists(path) : List(path, "*", true).Length != 0;
}
