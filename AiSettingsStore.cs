using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Godot;
using MegaCrit.Sts2.Core.Modding;
using System.Security.Cryptography;

namespace NationalSpire;

public static class AiSettingsStore
{
    private static AiOptions? _options;
    private static string? _saved;
    private static ModStorage Storage => ModStorage.For("NationalSpire");
    private const string OptionsFile = "ai/settings.json";
    private static string KeyFile(string profile) =>
        "keys/" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(profile))).ToLowerInvariant();
    private static string SettingsPath => ProjectSettings.GlobalizePath("user://national_spire_ai_settings.json");
    private static string SecretPath(string profile) => ProjectSettings.GlobalizePath(profile == AiRouting.Default
        ? "user://national_spire_ai_key.bin" : "user://national_spire_ai_key_" + profile + ".bin");
    private static readonly Dictionary<string, string?> Keys = new();
    public static AiOptions Load(AiOptions legacy)
    {
        if (_options != null) return _options;
        try
        {
            string? content = Storage.Exists(OptionsFile) ? Storage.ReadText(OptionsFile) : null;
            if (content != null)
            {
                _options = JsonSerializer.Deserialize<AiOptions>(content);
                _saved = content;
            }
            else if (File.Exists(SettingsPath))
            {
                content = File.ReadAllText(SettingsPath);
                _options = JsonSerializer.Deserialize<AiOptions>(content);
                if (_options != null && Storage.WriteText(OptionsFile, content)) _saved = content;
            }
        }
        catch { GD.PushWarning("[NationalSpire] AI 配置无法读取，使用生涯中的配置副本。"); }
        _options ??= legacy; AiRouting.Ensure(_options); return _options;
    }
    public static void Save(AiOptions options)
    {
        string content = JsonSerializer.Serialize(options);
        if (_saved != content || !Storage.Exists(OptionsFile))
        {
            if (!Storage.WriteText(OptionsFile, content)) throw new IOException("AI 设置写入失败。");
            _saved = content;
        }
        _options = options;
    }
    public static string? ReadKey(string profile = AiRouting.Default)
    {
        if (Keys.TryGetValue(profile, out var cached)) return cached;
        string file = KeyFile(profile);
        try
        {
            string? value = null;
            if (Storage.Exists(file))
                value = Storage.ReadText(file) ?? throw new IOException("密钥文件无法读取。");
            else if (OperatingSystem.IsWindows() && File.Exists(SecretPath(profile)))
            {
                value = ReadLegacyKey(SecretPath(profile));
                // 新文件写入失败时，本次仍使用原密钥。下次启动再迁移。
                if (!Storage.WriteText(file, value))
                    Diagnostics.Record("ai.credential.migrate", new { status = "retry" });
            }
            if (string.IsNullOrWhiteSpace(value)) value = null;
            if (value != null) Diagnostics.RegisterSecret(value);
            Diagnostics.Record("ai.credential.read", new { status = value == null ? "missing" : "loaded" });
            return Keys[profile] = value;
        }
        catch (Exception e)
        {
            Diagnostics.Record("ai.credential.read", new { status = "failed", error = e.GetType().Name });
            GD.PushWarning("[NationalSpire] 已保存密钥无法读取。"); return null;
        }
    }
    public static void SaveKey(string key, string profile = AiRouting.Default)
    {
        // 空文件记录玩家主动清除密钥，避免下次启动从旧备份再次导入。
        string value = string.IsNullOrWhiteSpace(key) ? "" : key;
        if (!Storage.WriteText(KeyFile(profile), value)) throw new IOException("密钥写入失败。");
        Keys[profile] = value.Length == 0 ? null : value;
    }
    // 仅用于迁移旧版由当前 Windows 用户保存的密钥。
    [StructLayout(LayoutKind.Sequential)] private struct Blob { public int Length; public IntPtr Data; }
    [DllImport("crypt32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CryptUnprotectData(ref Blob input, IntPtr description, IntPtr entropy, IntPtr reserved, IntPtr prompt, int flags, out Blob output);
    [DllImport("kernel32.dll")] private static extern IntPtr LocalFree(IntPtr memory);
    private static string ReadLegacyKey(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        var input = new Blob { Length = bytes.Length, Data = Marshal.AllocHGlobal(bytes.Length) };
        Blob output = default;
        try
        {
            Marshal.Copy(bytes, 0, input.Data, bytes.Length);
            bool ok = CryptUnprotectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 1, out output);
            if (!ok) throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
            return Marshal.PtrToStringUTF8(output.Data, output.Length)!;
        }
        finally { Marshal.FreeHGlobal(input.Data); if (output.Data != IntPtr.Zero) LocalFree(output.Data); Array.Clear(bytes); }
    }
}
