# AiSettingsStore.cs

[返回文件依赖索引](../SOURCE_MAP.md)

源码 SHA-256：`FF1C9C89FDCEA08B986CE06C95EAA6A8534D081C371AFE56AA3257B084C6DF4F`。来源：[源码](../../AiSettingsStore.cs)。匿名函数计入所属成员，局部函数单列；静态调用没有表达执行条件和先后次序。属性可能有副作用。

## 类型与字段

类型：`NationalSpire.AiSettingsStore`、`NationalSpire.AiSettingsStore.Blob`。

字段、事件及初始值（源码原样）：

```csharp
private static AiOptions? _options;
private static string? _saved;
private const string OptionsFile = "ai/settings.json";
private static readonly Dictionary<string, string?> Keys = new();
public int Length;
public IntPtr Data;
```

<a id="symbol-85aa6a8757af"></a>

## `NationalSpire.AiSettingsStore.Storage — private static ModStorage Storage`

来源：源码第 14 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** `MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`；输入表达式：`ModStorage.For("NationalSpire")`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: => ModStorage.For("NationalSpire")`

**赋值（含属性/字段和局部值）：**


<a id="symbol-bde0a8a1707b"></a>

## `NationalSpire.AiSettingsStore.KeyFile(string) — private static string KeyFile(string profile)`

来源：源码第 16 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AiSettingsStore.ReadKey(string)`](AiSettingsStore.cs.md#symbol-ca446a961f94)；[`NationalSpire.AiSettingsStore.SaveKey(string, string)`](AiSettingsStore.cs.md#symbol-5e3165a11a8d)

**调用：** `string.ToLowerInvariant()`；`System.Convert.ToHexString(byte[])`；`System.Security.Cryptography.SHA256.HashData(byte[])`；`System.Text.Encoding.GetBytes(string)`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `string.ToLowerInvariant()`；输入表达式：`Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(profile))).ToLowerInvariant()`；返回值紧邻使用处：`BinaryExpressionSyntax: "keys/" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(profile))).ToLowerInvariant()`
- `System.Convert.ToHexString(byte[])`；输入表达式：`Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(profile)))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(profile))).ToLowerInvariant`
- `System.Security.Cryptography.SHA256.HashData(byte[])`；输入表达式：`SHA256.HashData(Encoding.UTF8.GetBytes(profile))`；返回值紧邻使用处：`ArgumentSyntax: SHA256.HashData(Encoding.UTF8.GetBytes(profile))`
- `System.Text.Encoding.GetBytes(string)`；输入表达式：`Encoding.UTF8.GetBytes(profile)`；返回值紧邻使用处：`ArgumentSyntax: Encoding.UTF8.GetBytes(profile)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-ec0f0fe61ab2"></a>

## `NationalSpire.AiSettingsStore.SettingsPath — private static string SettingsPath`

来源：源码第 18 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** `Godot.ProjectSettings.GlobalizePath(string)`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `Godot.ProjectSettings.GlobalizePath(string)`；输入表达式：`ProjectSettings.GlobalizePath("user://national_spire_ai_settings.json")`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: => ProjectSettings.GlobalizePath("user://national_spire_ai_settings.json")`

**赋值（含属性/字段和局部值）：**


<a id="symbol-d4a5b2d4232a"></a>

## `NationalSpire.AiSettingsStore.SecretPath(string) — private static string SecretPath(string profile)`

来源：源码第 19 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AiSettingsStore.ReadKey(string)`](AiSettingsStore.cs.md#symbol-ca446a961f94)

**调用：** `Godot.ProjectSettings.GlobalizePath(string)`

**字段、属性、事件及方法组引用：** `NationalSpire.AiRouting.Default`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `Godot.ProjectSettings.GlobalizePath(string)`；输入表达式：`ProjectSettings.GlobalizePath(profile == AiRouting.Default          ? "user://national_spire_ai_key.bin" : "user://national_spire_ai_key_" + profile + ".bin")`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: => ProjectSettings.GlobalizePath(profile == AiRouting.Default          ? "user://national_spire_ai_key.bin" : "user://national_spire_ai_key_" + profile + ".bin")`

**赋值（含属性/字段和局部值）：**


<a id="symbol-b37e55b3af97"></a>

## `NationalSpire.AiSettingsStore.Load(NationalSpire.AiOptions) — public static AiOptions Load(AiOptions legacy)`

来源：源码第 22 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`Current()`](Coop/CoopGroupChats.cs.md#symbol-2c4dd6def46d)；[`Current()`](Coop/CoopPrivateMessages.cs.md#symbol-0f4fcef99ac5)；[`Current()`](Coop/CoopRandomEvents.cs.md#symbol-bcc9a6b982c3)；[`NationalSpire.CareerScreen.BuildChatToolToggle(Godot.HBoxContainer)`](ChatToolToggle.cs.md#symbol-cdbc2a8ad7ca)；[`NationalSpire.CareerScreen.GroupCommand(string, NationalSpire.GroupCommand, System.Action?, string?, System.Action<string>?)`](GroupChatScreen.cs.md#symbol-ad0b1326ae05)；[`NationalSpire.CareerScreen.PreviewGroupPrompt()`](GroupChatDialogs.cs.md#symbol-b6bc7a2d0206)；[`NationalSpire.CareerScreen.PreviewPrivatePrompt()`](PrivateMessageScreen.cs.md#symbol-aefc38a1fba3)；[`NationalSpire.CareerScreen.PrivateCommand(string, NationalSpire.PrivateMessageCommand, System.Action?, string?, System.Action<string>?)`](PrivateMessageScreen.cs.md#symbol-d622e0fb06ab)；[`NationalSpire.CareerStore.Data`](CareerStore.cs.md#symbol-9724f0dac935)；[`NationalSpire.Coop.CoopAi.ProcessDiscussion(NationalSpire.Coop.CoopWorld, (string Generation, string World, string Epoch, string Message))`](Coop/CoopAi.cs.md#symbol-b31e3ccef31a)；[`NationalSpire.Coop.CoopAi.ProcessPublications(bool)`](Coop/CoopAi.cs.md#symbol-b4b98ce85f62)；[`NationalSpire.Coop.CoopCareerSession.Refresh()`](Coop/CoopCareerSession.cs.md#symbol-d972d69103cb)；[`NationalSpire.Coop.CoopCoordinator.ReadEventPool(System.Threading.CancellationToken)`](Coop/CoopRandomEvents.cs.md#symbol-191944b9b478)；[`NationalSpire.Coop.CoopCoordinator.ReceiveEventPool(ulong, NationalSpire.Coop.CoopWire)`](Coop/CoopRandomEvents.cs.md#symbol-7d2949d41b65)；[`NationalSpire.Coop.CoopCoordinator.SendSnapshots(ulong[])`](Coop/CoopCoordinator.cs.md#symbol-c4bb170f5d80)；[`NationalSpire.Coop.CoopRules.EventCommand(NationalSpire.Coop.CoopWorld, NationalSpire.Coop.CoopMember, NationalSpire.Coop.CoopCommand)`](Coop/CoopRandomEvents.cs.md#symbol-dde49f27790c)；[`NationalSpire.Coop.CoopRuntime.Connect(bool, string, string, int, string, string, string, NationalSpire.NpcGenerationSetup?, System.Func<NationalSpire.CareerData, NationalSpire.CareerOpeningWorld, System.Threading.Tasks.Task>?)`](Coop/CoopRuntime.cs.md#symbol-c279dbe53a7e)；[`NationalSpire.Coop.CoopScreen.Connect(bool, string, int, string, string, string, NationalSpire.NpcGenerationSetup?, Godot.Control?)`](Coop/CoopScreen.cs.md#symbol-63d514dc45df)；[`NationalSpire.EventPools.Get(NationalSpire.CareerData)`](EventPools.cs.md#symbol-251ecd73d129)

**调用：** [`NationalSpire.AiRouting.Ensure(NationalSpire.AiOptions)`](AiRouting.cs.md#symbol-7a203ffde56e)；`Godot.GD.PushWarning(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.ReadText(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.WriteText(string, string)`；`System.IO.File.Exists(string?)`；`System.IO.File.ReadAllText(string)`；`System.Text.Json.JsonSerializer.Deserialize<TValue>(string, System.Text.Json.JsonSerializerOptions?)`

**字段、属性、事件及方法组引用：** `NationalSpire.AiRouting.Ensure(NationalSpire.AiOptions)`；`NationalSpire.AiSettingsStore._options`；`NationalSpire.AiSettingsStore._saved`；`NationalSpire.AiSettingsStore.OptionsFile`；`NationalSpire.AiSettingsStore.SettingsPath`；`NationalSpire.AiSettingsStore.Storage`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `Godot.GD.PushWarning(string)`；输入表达式：`GD.PushWarning("[NationalSpire] AI 配置无法读取，使用生涯中的配置副本。")`；返回值紧邻使用处：`ExpressionStatementSyntax: GD.PushWarning("[NationalSpire] AI 配置无法读取，使用生涯中的配置副本。");`
- `MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；输入表达式：`Storage.Exists(OptionsFile)`；返回值紧邻使用处：`ConditionalExpressionSyntax: Storage.Exists(OptionsFile) ? Storage.ReadText(OptionsFile) : null`
- `MegaCrit.Sts2.Core.Modding.ModStorage.ReadText(string)`；输入表达式：`Storage.ReadText(OptionsFile)`；返回值紧邻使用处：`ConditionalExpressionSyntax: Storage.Exists(OptionsFile) ? Storage.ReadText(OptionsFile) : null`
- `MegaCrit.Sts2.Core.Modding.ModStorage.WriteText(string, string)`；输入表达式：`Storage.WriteText(OptionsFile, content)`；返回值紧邻使用处：`BinaryExpressionSyntax: _options != null && Storage.WriteText(OptionsFile, content)`
- `NationalSpire.AiRouting.Ensure(NationalSpire.AiOptions)`；输入表达式：`AiRouting.Ensure(_options)`；返回值紧邻使用处：`ExpressionStatementSyntax: AiRouting.Ensure(_options);`
- `System.IO.File.Exists(string?)`；输入表达式：`File.Exists(SettingsPath)`；返回值紧邻使用处：`IfStatementSyntax: if (File.Exists(SettingsPath))              {                  content = File.ReadAllText(SettingsPath);                  _options = JsonSerializer.Deserialize<AiOptions>(content);                  if (_options != null && Storage.WriteText(OptionsFile, content)) _saved = content;              }`
- `System.IO.File.ReadAllText(string)`；输入表达式：`File.ReadAllText(SettingsPath)`；返回值紧邻使用处：`AssignmentExpressionSyntax: content = File.ReadAllText(SettingsPath)`
- `System.Text.Json.JsonSerializer.Deserialize<TValue>(string, System.Text.Json.JsonSerializerOptions?)`；输入表达式：`JsonSerializer.Deserialize<AiOptions>(content)`；返回值紧邻使用处：`AssignmentExpressionSyntax: _options = JsonSerializer.Deserialize<AiOptions>(content)`

**赋值（含属性/字段和局部值）：**

- `_options` ??= `legacy`
- `_options` = `JsonSerializer.Deserialize<AiOptions>(content)`
- `_saved` = `content`
- `content` = `File.ReadAllText(SettingsPath)`

<a id="symbol-ba3b31b1bb7c"></a>

## `NationalSpire.AiSettingsStore.Save(NationalSpire.AiOptions) — public static void Save(AiOptions options)`

来源：源码第 43 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`Connections()`](NpcGenerationScreen.cs.md#symbol-8d81b4fdb19f)；[`NationalSpire.CareerScreen.BuildChatToolToggle(Godot.HBoxContainer)`](ChatToolToggle.cs.md#symbol-cdbc2a8ad7ca)；[`NationalSpire.CareerStore.Save(NationalSpire.CareerData?)`](CareerStore.cs.md#symbol-ad8f6e4706a1)；[`NationalSpire.Coop.CoopCareerSession.SaveAi(NationalSpire.CareerData)`](Coop/CoopCareerSession.cs.md#symbol-6fb4f052a4e3)；[`NationalSpire.Coop.CoopRuntime.Connect(bool, string, string, int, string, string, string, NationalSpire.NpcGenerationSetup?, System.Func<NationalSpire.CareerData, NationalSpire.CareerOpeningWorld, System.Threading.Tasks.Task>?)`](Coop/CoopRuntime.cs.md#symbol-c279dbe53a7e)

**调用：** `MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.WriteText(string, string)`；`System.IO.IOException.IOException(string?)`；`System.Text.Json.JsonSerializer.Serialize<TValue>(TValue, System.Text.Json.JsonSerializerOptions?)`

**字段、属性、事件及方法组引用：** `NationalSpire.AiSettingsStore._options`；`NationalSpire.AiSettingsStore._saved`；`NationalSpire.AiSettingsStore.OptionsFile`；`NationalSpire.AiSettingsStore.Storage`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；输入表达式：`Storage.Exists(OptionsFile)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !Storage.Exists(OptionsFile)`
- `MegaCrit.Sts2.Core.Modding.ModStorage.WriteText(string, string)`；输入表达式：`Storage.WriteText(OptionsFile, content)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !Storage.WriteText(OptionsFile, content)`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("AI 设置写入失败。")`；返回值紧邻使用处：`ThrowStatementSyntax: throw new IOException("AI 设置写入失败。");`
- `System.Text.Json.JsonSerializer.Serialize<TValue>(TValue, System.Text.Json.JsonSerializerOptions?)`；输入表达式：`JsonSerializer.Serialize(options)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = JsonSerializer.Serialize(options)`

**赋值（含属性/字段和局部值）：**

- `_options` = `options`
- `_saved` = `content`

<a id="symbol-ca446a961f94"></a>

## `NationalSpire.AiSettingsStore.ReadKey(string) — public static string? ReadKey(string profile = AiRouting.Default)`

来源：源码第 53 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AiService.ProfileKey(string)`](AiService.cs.md#symbol-96c9adf50cfa)；[`NationalSpire.CareerStore.ExportDiagnostics()`](CareerStore.cs.md#symbol-bdb986450a1c)；[`NationalSpire.Entry.Init()`](Entry.cs.md#symbol-f4f7468c39e8)

**调用：** [`NationalSpire.AiSettingsStore.KeyFile(string)`](AiSettingsStore.cs.md#symbol-bde0a8a1707b)；[`NationalSpire.AiSettingsStore.ReadLegacyKey(string)`](AiSettingsStore.cs.md#symbol-7848de8e072c)；[`NationalSpire.AiSettingsStore.SecretPath(string)`](AiSettingsStore.cs.md#symbol-d4a5b2d4232a)；[`NationalSpire.Diagnostics.Record(string, object)`](Diagnostics.cs.md#symbol-1b5632793cd0)；[`NationalSpire.Diagnostics.RegisterSecret(string?)`](Diagnostics.cs.md#symbol-4f621c46a4ca)；`Godot.GD.PushWarning(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.ReadText(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.WriteText(string, string)`；`string.IsNullOrWhiteSpace(string?)`；`System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；`System.Exception.GetType()`；`System.IO.File.Exists(string?)`；`System.IO.IOException.IOException(string?)`；`System.OperatingSystem.IsWindows()`

**字段、属性、事件及方法组引用：** `<anonymous type: string status, string error>.error`；`<anonymous type: string status, string error>.status`；`<anonymous type: string status>.status`；`NationalSpire.AiRouting.Default`；`NationalSpire.AiSettingsStore.KeyFile(string)`；`NationalSpire.AiSettingsStore.Keys`；`NationalSpire.AiSettingsStore.ReadLegacyKey(string)`；`NationalSpire.AiSettingsStore.SecretPath(string)`；`NationalSpire.AiSettingsStore.Storage`；`NationalSpire.Diagnostics.Record(string, object)`；`NationalSpire.Diagnostics.RegisterSecret(string?)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `Godot.GD.PushWarning(string)`；输入表达式：`GD.PushWarning("[NationalSpire] 已保存密钥无法读取。")`；返回值紧邻使用处：`ExpressionStatementSyntax: GD.PushWarning("[NationalSpire] 已保存密钥无法读取。");`
- `MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；输入表达式：`Storage.Exists(file)`；返回值紧邻使用处：`IfStatementSyntax: if (Storage.Exists(file))                  value = Storage.ReadText(file) ?? throw new IOException("密钥文件无法读取。");              else if (OperatingSystem.IsWindows() && File.Exists(SecretPath(profile)))              {                  value = ReadLegacyKey(SecretPath(profile));                  // 新文件写入失败时，本次仍使用原密钥。下次启动再迁移。                  if (!Storage.WriteText(file, value))                      Diagnostics.Record("ai.credential.migrate", new { status = "retry" });              }`
- `MegaCrit.Sts2.Core.Modding.ModStorage.ReadText(string)`；输入表达式：`Storage.ReadText(file)`；返回值紧邻使用处：`BinaryExpressionSyntax: Storage.ReadText(file) ?? throw new IOException("密钥文件无法读取。")`
- `MegaCrit.Sts2.Core.Modding.ModStorage.WriteText(string, string)`；输入表达式：`Storage.WriteText(file, value)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !Storage.WriteText(file, value)`
- `NationalSpire.AiSettingsStore.KeyFile(string)`；输入表达式：`KeyFile(profile)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = KeyFile(profile)`
- `NationalSpire.AiSettingsStore.ReadLegacyKey(string)`；输入表达式：`ReadLegacyKey(SecretPath(profile))`；返回值紧邻使用处：`AssignmentExpressionSyntax: value = ReadLegacyKey(SecretPath(profile))`
- `NationalSpire.AiSettingsStore.SecretPath(string)`；输入表达式：`SecretPath(profile)`；返回值紧邻使用处：`ArgumentSyntax: SecretPath(profile)`
- `NationalSpire.Diagnostics.Record(string, object)`；输入表达式：`Diagnostics.Record("ai.credential.migrate", new { status = "retry" })`；返回值紧邻使用处：`ExpressionStatementSyntax: Diagnostics.Record("ai.credential.migrate", new { status = "retry" });`
- `NationalSpire.Diagnostics.Record(string, object)`；输入表达式：`Diagnostics.Record("ai.credential.read", new { status = "failed", error = e.GetType().Name })`；返回值紧邻使用处：`ExpressionStatementSyntax: Diagnostics.Record("ai.credential.read", new { status = "failed", error = e.GetType().Name });`
- `NationalSpire.Diagnostics.Record(string, object)`；输入表达式：`Diagnostics.Record("ai.credential.read", new { status = value == null ? "missing" : "loaded" })`；返回值紧邻使用处：`ExpressionStatementSyntax: Diagnostics.Record("ai.credential.read", new { status = value == null ? "missing" : "loaded" });`
- `NationalSpire.Diagnostics.RegisterSecret(string?)`；输入表达式：`Diagnostics.RegisterSecret(value)`；返回值紧邻使用处：`ExpressionStatementSyntax: Diagnostics.RegisterSecret(value);`
- `string.IsNullOrWhiteSpace(string?)`；输入表达式：`string.IsNullOrWhiteSpace(value)`；返回值紧邻使用处：`IfStatementSyntax: if (string.IsNullOrWhiteSpace(value)) value = null;`
- `System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；输入表达式：`Keys.TryGetValue(profile, out var cached)`；返回值紧邻使用处：`IfStatementSyntax: if (Keys.TryGetValue(profile, out var cached)) return cached;`
- `System.Exception.GetType()`；输入表达式：`e.GetType()`；返回值紧邻使用处：`MemberAccessExpressionSyntax: e.GetType().Name`
- `System.IO.File.Exists(string?)`；输入表达式：`File.Exists(SecretPath(profile))`；返回值紧邻使用处：`BinaryExpressionSyntax: OperatingSystem.IsWindows() && File.Exists(SecretPath(profile))`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("密钥文件无法读取。")`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new IOException("密钥文件无法读取。")`
- `System.OperatingSystem.IsWindows()`；输入表达式：`OperatingSystem.IsWindows()`；返回值紧邻使用处：`BinaryExpressionSyntax: OperatingSystem.IsWindows() && File.Exists(SecretPath(profile))`

**赋值（含属性/字段和局部值）：**

- `Keys[profile]` = `value`
- `value` = `null`
- `value` = `ReadLegacyKey(SecretPath(profile))`
- `value` = `Storage.ReadText(file) ?? throw new IOException("密钥文件无法读取。")`

<a id="symbol-5e3165a11a8d"></a>

## `NationalSpire.AiSettingsStore.SaveKey(string, string) — public static void SaveKey(string key, string profile = AiRouting.Default)`

来源：源码第 80 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AiService.PersistKey(string, string)`](AiService.cs.md#symbol-017daf4a239c)

**调用：** [`NationalSpire.AiSettingsStore.KeyFile(string)`](AiSettingsStore.cs.md#symbol-bde0a8a1707b)；`MegaCrit.Sts2.Core.Modding.ModStorage.WriteText(string, string)`；`string.IsNullOrWhiteSpace(string?)`；`System.IO.IOException.IOException(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.AiRouting.Default`；`NationalSpire.AiSettingsStore.KeyFile(string)`；`NationalSpire.AiSettingsStore.Keys`；`NationalSpire.AiSettingsStore.Storage`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.WriteText(string, string)`；输入表达式：`Storage.WriteText(KeyFile(profile), value)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !Storage.WriteText(KeyFile(profile), value)`
- `NationalSpire.AiSettingsStore.KeyFile(string)`；输入表达式：`KeyFile(profile)`；返回值紧邻使用处：`ArgumentSyntax: KeyFile(profile)`
- `string.IsNullOrWhiteSpace(string?)`；输入表达式：`string.IsNullOrWhiteSpace(key)`；返回值紧邻使用处：`ConditionalExpressionSyntax: string.IsNullOrWhiteSpace(key) ? "" : key`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("密钥写入失败。")`；返回值紧邻使用处：`ThrowStatementSyntax: throw new IOException("密钥写入失败。");`

**赋值（含属性/字段和局部值）：**

- `Keys[profile]` = `value.Length == 0 ? null : value`

<a id="symbol-7dfdad80d4ea"></a>

## `NationalSpire.AiSettingsStore.CryptUnprotectData(ref NationalSpire.AiSettingsStore.Blob, nint, nint, nint, nint, int, out NationalSpire.AiSettingsStore.Blob) — [DllImport("crypt32.dll", SetLastError = true)]      [return: MarshalAs(UnmanagedType.Bool)]      private static extern bool CryptUnprotectData(ref Blob input, IntPtr description, IntPtr entropy, IntPtr reserved, IntPtr prompt, int flags, out Blob output);`

来源：源码第 89 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AiSettingsStore.ReadLegacyKey(string)`](AiSettingsStore.cs.md#symbol-7848de8e072c)

**调用：** 无已绑定显式调用。

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**


**赋值（含属性/字段和局部值）：**


<a id="symbol-eac23c65d2fc"></a>

## `NationalSpire.AiSettingsStore.LocalFree(nint) — [DllImport("kernel32.dll")] private static extern IntPtr LocalFree(IntPtr memory);`

来源：源码第 92 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AiSettingsStore.ReadLegacyKey(string)`](AiSettingsStore.cs.md#symbol-7848de8e072c)

**调用：** 无已绑定显式调用。

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**


**赋值（含属性/字段和局部值）：**


<a id="symbol-7848de8e072c"></a>

## `NationalSpire.AiSettingsStore.ReadLegacyKey(string) — private static string ReadLegacyKey(string path)`

来源：源码第 93 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AiSettingsStore.ReadKey(string)`](AiSettingsStore.cs.md#symbol-ca446a961f94)

**调用：** [`NationalSpire.AiSettingsStore.CryptUnprotectData(ref NationalSpire.AiSettingsStore.Blob, nint, nint, nint, nint, int, out NationalSpire.AiSettingsStore.Blob)`](AiSettingsStore.cs.md#symbol-7dfdad80d4ea)；[`NationalSpire.AiSettingsStore.LocalFree(nint)`](AiSettingsStore.cs.md#symbol-eac23c65d2fc)；`NationalSpire.AiSettingsStore.Blob.Blob()`；`System.Array.Clear(System.Array)`；`System.ComponentModel.Win32Exception.Win32Exception(int)`；`System.IO.File.ReadAllBytes(string)`；`System.Runtime.InteropServices.Marshal.AllocHGlobal(int)`；`System.Runtime.InteropServices.Marshal.Copy(byte[], int, nint, int)`；`System.Runtime.InteropServices.Marshal.FreeHGlobal(nint)`；`System.Runtime.InteropServices.Marshal.GetLastWin32Error()`；`System.Runtime.InteropServices.Marshal.PtrToStringUTF8(nint, int)`

**字段、属性、事件及方法组引用：** `NationalSpire.AiSettingsStore.Blob.Data`；`NationalSpire.AiSettingsStore.Blob.Length`；`NationalSpire.AiSettingsStore.CryptUnprotectData(ref NationalSpire.AiSettingsStore.Blob, nint, nint, nint, nint, int, out NationalSpire.AiSettingsStore.Blob)`；`NationalSpire.AiSettingsStore.LocalFree(nint)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.AiSettingsStore.Blob.Blob()`；输入表达式：`new Blob { Length = bytes.Length, Data = Marshal.AllocHGlobal(bytes.Length) }`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new Blob { Length = bytes.Length, Data = Marshal.AllocHGlobal(bytes.Length) }`
- `NationalSpire.AiSettingsStore.CryptUnprotectData(ref NationalSpire.AiSettingsStore.Blob, nint, nint, nint, nint, int, out NationalSpire.AiSettingsStore.Blob)`；输入表达式：`CryptUnprotectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 1, out output)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = CryptUnprotectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 1, out output)`
- `NationalSpire.AiSettingsStore.LocalFree(nint)`；输入表达式：`LocalFree(output.Data)`；返回值紧邻使用处：`ExpressionStatementSyntax: LocalFree(output.Data);`
- `System.Array.Clear(System.Array)`；输入表达式：`Array.Clear(bytes)`；返回值紧邻使用处：`ExpressionStatementSyntax: Array.Clear(bytes);`
- `System.ComponentModel.Win32Exception.Win32Exception(int)`；输入表达式：`new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error())`；返回值紧邻使用处：`ThrowStatementSyntax: throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());`
- `System.IO.File.ReadAllBytes(string)`；输入表达式：`File.ReadAllBytes(path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = File.ReadAllBytes(path)`
- `System.Runtime.InteropServices.Marshal.AllocHGlobal(int)`；输入表达式：`Marshal.AllocHGlobal(bytes.Length)`；返回值紧邻使用处：`AssignmentExpressionSyntax: Data = Marshal.AllocHGlobal(bytes.Length)`
- `System.Runtime.InteropServices.Marshal.Copy(byte[], int, nint, int)`；输入表达式：`Marshal.Copy(bytes, 0, input.Data, bytes.Length)`；返回值紧邻使用处：`ExpressionStatementSyntax: Marshal.Copy(bytes, 0, input.Data, bytes.Length);`
- `System.Runtime.InteropServices.Marshal.FreeHGlobal(nint)`；输入表达式：`Marshal.FreeHGlobal(input.Data)`；返回值紧邻使用处：`ExpressionStatementSyntax: Marshal.FreeHGlobal(input.Data);`
- `System.Runtime.InteropServices.Marshal.GetLastWin32Error()`；输入表达式：`Marshal.GetLastWin32Error()`；返回值紧邻使用处：`ArgumentSyntax: Marshal.GetLastWin32Error()`
- `System.Runtime.InteropServices.Marshal.PtrToStringUTF8(nint, int)`；输入表达式：`Marshal.PtrToStringUTF8(output.Data, output.Length)`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: Marshal.PtrToStringUTF8(output.Data, output.Length)!`

**赋值（含属性/字段和局部值）：**

- `Data` = `Marshal.AllocHGlobal(bytes.Length)`
- `Length` = `bytes.Length`
