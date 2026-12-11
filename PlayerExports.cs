using System.IO.Compression;
using System.Text;
using MegaCrit.Sts2.Core.Modding;

namespace NationalSpire;

internal static class PlayerExports
{
    private static ModStorage Storage => ModStorage.For("NationalSpire");

    private static string ExportName(string label, string extension)
    {
        string suffix = $"-{DateTime.Now:yyyyMMdd-HHmmssfff}-{Guid.NewGuid().ToString("N")[..12]}{extension}";
        const string prefix = "exports/国运尖塔-";
        int available = 72 - prefix.Length - suffix.Length;
        string name = string.Concat(label.Select(c => char.IsControl(c) || "<>:\"/\\|?*".Contains(c) ? '_' : c));
        if (name.Length > available)
            name = name[..(char.IsHighSurrogate(name[available - 1]) ? available - 1 : available)];
        return prefix + name + suffix;
    }

    internal static string Save(string label, byte[] content, string extension = ".zip")
    {
        string path = ExportName(label, extension);
        if (!Storage.WriteBytes(path, content)) throw new IOException("无法写入 " + path);
        return "data/" + path;
    }

    // 压缩过程分段写入，ZIP 目录写完后才把文件移到玩家可见的导出目录。
    internal static string SaveZip(string label, Action<Stream> write)
    {
        var storage = Storage;
        string path = ExportName(label, ".zip");
        string pending = "export-work/" + Guid.NewGuid().ToString("N") + ".part";
        try
        {
            using (var output = new BufferedStream(new ExportStream(storage, pending), 1024 * 1024))
                write(output);
            if (!storage.Move(pending, path)) throw new IOException("无法保存 " + path);
            return "data/" + path;
        }
        finally { if (storage.Exists(pending)) storage.Delete(pending); }
    }

    private sealed class ExportStream(ModStorage storage, string name) : Stream
    {
        public override void Write(byte[] buffer, int offset, int count)
        {
            var bytes = offset == 0 && count == buffer.Length ? buffer : buffer.AsSpan(offset, count).ToArray();
            if (!storage.AppendBytes(name, bytes)) throw new IOException("无法写入导出文件。");
        }
        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override void Flush() { }
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
    }

    internal static string SaveTexts(string label, IReadOnlyDictionary<string, string> files) =>
        SaveZip(label, output =>
        {
            using var zip = new ZipArchive(output, ZipArchiveMode.Create, true);
            foreach (var pair in files)
            {
                using var writer = new StreamWriter(zip.CreateEntry(pair.Key).Open(), new UTF8Encoding(false));
                writer.Write(pair.Value);
            }
        });
    internal static string SaveReport(CareerData data, string logDirectory, string status, object? cooperative = null, IReadOnlyDictionary<string, string>? peers = null) =>
        SaveZip("问题报告", output => Diagnostics.WriteArchive(output, data, logDirectory, status, cooperative, peers));

    internal static void Reveal(string exportedPath)
    {
        // 115 的 ShowFolder 只能打开国运尖塔的根目录。文件名和相对位置由 Save 或 SaveZip 返回。
        const string folder = "mod_data/nationalspire-c01191fc005a82fb";
        var root = MegaCrit.Sts2.Core.Saves.UserDataPathProvider.GetAccountScopedBasePath(folder);
        var absolute = Godot.ProjectSettings.GlobalizePath(root + "/" + exportedPath);
        Godot.OS.ShellShowInFileManager(absolute);
    }
}
