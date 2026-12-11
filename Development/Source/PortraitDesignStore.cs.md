# PortraitDesignStore.cs

[返回文件依赖索引](../SOURCE_MAP.md)

源码 SHA-256：`2A19075C2802367D824643E502EACAC272EE4A51E3CD75E86393B025F03A0F67`。来源：[源码](../../PortraitDesignStore.cs)。匿名函数计入所属成员，局部函数单列；静态调用没有表达执行条件和先后次序。属性可能有副作用。

## 类型与字段

类型：`NationalSpire.PortraitDesignStore`。

字段、事件及初始值（源码原样）：

```csharp
```

<a id="symbol-2ed1ee155b2d"></a>

## `NationalSpire.PortraitDesignStore.Key(NationalSpire.CareerData, string) — public static string Key(CareerData data, string person)`

来源：源码第 11 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`CurrentWorld()`](DateScenePortraitSettings.cs.md#symbol-66c1742a7a08)；[`NationalSpire.CareerScreen.AddDatePortraitSettings(Godot.VBoxContainer, NationalSpire.CareerData)`](DateScenePortraitSettings.cs.md#symbol-354a9a454cf2)；[`NationalSpire.CareerScreen.ConfirmDateHistoryInput()`](DateHistoryReplayScreen.cs.md#symbol-e9d44f3bf0bb)；[`NationalSpire.CareerScreen.OpenDateSceneReady(string, bool, bool, System.Action?)`](DateSceneScreen.cs.md#symbol-bf30200a2448)；[`NationalSpire.CareerScreen.TickDateScene()`](DateSceneScreen.cs.md#symbol-5923316321e9)；[`NationalSpire.DateSceneAssetStore.PathFor(NationalSpire.CareerData, string)`](DateSceneAssets.cs.md#symbol-81bb8bd9a964)；[`NationalSpire.DateSceneMemories.DirectoryPath(NationalSpire.CareerData)`](DateSceneMemories.cs.md#symbol-9455c4e36faf)；[`NationalSpire.PortraitDesignStore.FilePath(NationalSpire.CareerData, string)`](PortraitDesignStore.cs.md#symbol-8db102d73ed8)

**调用：** `string.ToLowerInvariant()`；`System.Convert.ToHexString(byte[])`；`System.Security.Cryptography.SHA256.HashData(byte[])`；`System.Text.Encoding.GetBytes(string)`；`System.Text.Json.JsonSerializer.Serialize<TValue>(TValue, System.Text.Json.JsonSerializerOptions?)`

**字段、属性、事件及方法组引用：** `NationalSpire.CareerData.LocalHumanId`；`NationalSpire.CareerData.WorldId`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `string.ToLowerInvariant()`；输入表达式：`Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(          JsonSerializer.Serialize(new[] { data.WorldId, data.LocalHumanId.Length > 0 ? data.LocalHumanId : "player", person })))).ToLowerInvariant()`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(          JsonSerializer.Serialize(new[] { data.WorldId, data.LocalHumanId.Length > 0 ? data.LocalHumanId : "player", person })))).ToLowerInvariant()`
- `System.Convert.ToHexString(byte[])`；输入表达式：`Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(          JsonSerializer.Serialize(new[] { data.WorldId, data.LocalHumanId.Length > 0 ? data.LocalHumanId : "player", person }))))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(          JsonSerializer.Serialize(new[] { data.WorldId, data.LocalHumanId.Length > 0 ? data.LocalHumanId : "player", person })))).ToLowerInvariant`
- `System.Security.Cryptography.SHA256.HashData(byte[])`；输入表达式：`SHA256.HashData(Encoding.UTF8.GetBytes(          JsonSerializer.Serialize(new[] { data.WorldId, data.LocalHumanId.Length > 0 ? data.LocalHumanId : "player", person })))`；返回值紧邻使用处：`ArgumentSyntax: SHA256.HashData(Encoding.UTF8.GetBytes(          JsonSerializer.Serialize(new[] { data.WorldId, data.LocalHumanId.Length > 0 ? data.LocalHumanId : "player", person })))`
- `System.Text.Encoding.GetBytes(string)`；输入表达式：`Encoding.UTF8.GetBytes(          JsonSerializer.Serialize(new[] { data.WorldId, data.LocalHumanId.Length > 0 ? data.LocalHumanId : "player", person }))`；返回值紧邻使用处：`ArgumentSyntax: Encoding.UTF8.GetBytes(          JsonSerializer.Serialize(new[] { data.WorldId, data.LocalHumanId.Length > 0 ? data.LocalHumanId : "player", person }))`
- `System.Text.Json.JsonSerializer.Serialize<TValue>(TValue, System.Text.Json.JsonSerializerOptions?)`；输入表达式：`JsonSerializer.Serialize(new[] { data.WorldId, data.LocalHumanId.Length > 0 ? data.LocalHumanId : "player", person })`；返回值紧邻使用处：`ArgumentSyntax: JsonSerializer.Serialize(new[] { data.WorldId, data.LocalHumanId.Length > 0 ? data.LocalHumanId : "player", person })`

**赋值（含属性/字段和局部值）：**


<a id="symbol-8db102d73ed8"></a>

## `NationalSpire.PortraitDesignStore.FilePath(NationalSpire.CareerData, string) — public static string FilePath(CareerData data, string person)`

来源：源码第 13 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerScreen.ConfigureDatePresentation(NationalSpire.CareerData, System.Collections.Generic.IReadOnlyList<string>, System.Action, System.Action, bool)`](DatePresentationScreen.cs.md#symbol-ae7a16c86641)；[`NationalSpire.CareerScreen.DateSceneSettings()`](DateSceneScreen.cs.md#symbol-0845ec2acab1)；[`NationalSpire.CareerScreen.LoadDateParty(NationalSpire.CareerData, string, string)`](DateScenePartyScreen.cs.md#symbol-e7d1a77e170a)；[`NationalSpire.CareerScreen.NewDateEmotion(NationalSpire.CareerData, string, string)`](DateSceneAssetScreen.cs.md#symbol-29862ab95d64)；[`NationalSpire.CareerScreen.OpenCharacterCardCore(NationalSpire.CareerData, string?, NationalSpire.CareerPerson?, NationalSpire.CharacterDesignPackage.Imported?)`](CharacterCardScreen.cs.md#symbol-c2fe452ad056)；[`NationalSpire.CareerScreen.OpenDateAssets(NationalSpire.CareerData, string)`](DateSceneAssetScreen.cs.md#symbol-a45b4a628cd5)；[`NationalSpire.CareerScreen.OpenDateSceneReady(string, bool, bool, System.Action?)`](DateSceneScreen.cs.md#symbol-bf30200a2448)；[`NationalSpire.CareerScreen.OpenPortraitDesigner(NationalSpire.CareerData, string)`](PortraitDesignScreen.cs.md#symbol-3bb5119a73ca)；[`NationalSpire.CharacterDesignPackage.Installation.Installation(NationalSpire.CareerData, string, NationalSpire.PortraitDesign, NationalSpire.DateSceneAssets)`](CharacterDesignPackage.cs.md#symbol-27a8ea8feef4)；[`NationalSpire.CharacterDesignPackage.Write(NationalSpire.CareerData, NationalSpire.CareerPerson, NationalSpire.PlayerAvatar, string?, NationalSpire.PortraitDesign?, NationalSpire.DateSceneAssets?)`](CharacterDesignPackage.cs.md#symbol-a0889fe0f5f4)；[`NationalSpire.DatePresentation.Initial(NationalSpire.CareerData, string, bool)`](DatePresentation.cs.md#symbol-8371585517ce)；[`NationalSpire.DatePresentation.Prepare(NationalSpire.CareerData, NationalSpire.DatePresentation.Selection)`](DatePresentation.cs.md#symbol-dba968a252db)；[`NationalSpire.DateSceneAssetStore.SaveEmotionEdit(NationalSpire.CareerData, string, NationalSpire.PortraitDesign, NationalSpire.PortraitDesign, NationalSpire.DateSceneAssets, string, string)`](DateSceneAssets.cs.md#symbol-e6562f4576e9)；[`NationalSpire.OpeningLibrary.Apply(NationalSpire.CareerData, NationalSpire.CareerData, System.Collections.Generic.IEnumerable<NationalSpire.OpeningRole>, System.Collections.Generic.List<NationalSpire.CharacterDesignPackage.Installation>)`](OpeningLibrary.cs.md#symbol-08b1eb3bfbc4)

**调用：** [`NationalSpire.PortraitDesignStore.Key(NationalSpire.CareerData, string)`](PortraitDesignStore.cs.md#symbol-2ed1ee155b2d)；`Godot.ProjectSettings.GlobalizePath(string)`；`System.IO.Path.Combine(string, string)`

**字段、属性、事件及方法组引用：** `NationalSpire.PortraitDesignStore.Key(NationalSpire.CareerData, string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `Godot.ProjectSettings.GlobalizePath(string)`；输入表达式：`ProjectSettings.GlobalizePath("user://national_spire_portraits")`；返回值紧邻使用处：`ArgumentSyntax: ProjectSettings.GlobalizePath("user://national_spire_portraits")`
- `NationalSpire.PortraitDesignStore.Key(NationalSpire.CareerData, string)`；输入表达式：`Key(data, person)`；返回值紧邻使用处：`BinaryExpressionSyntax: Key(data, person) + ".json"`
- `System.IO.Path.Combine(string, string)`；输入表达式：`System.IO.Path.Combine(ProjectSettings.GlobalizePath("user://national_spire_portraits"), Key(data, person) + ".json")`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: => System.IO.Path.Combine(ProjectSettings.GlobalizePath("user://national_spire_portraits"), Key(data, person) + ".json")`

**赋值（含属性/字段和局部值）：**


<a id="symbol-2eeba99f517d"></a>

## `NationalSpire.PortraitDesignStore.Read(string, string) — public static PortraitDesign? Read(string path, string person)`

来源：源码第 14 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerScreen.ConfigureDatePresentation(NationalSpire.CareerData, System.Collections.Generic.IReadOnlyList<string>, System.Action, System.Action, bool)`](DatePresentationScreen.cs.md#symbol-ae7a16c86641)；[`NationalSpire.CareerScreen.DateSceneSettings()`](DateSceneScreen.cs.md#symbol-0845ec2acab1)；[`NationalSpire.CareerScreen.LoadDateParty(NationalSpire.CareerData, string, string)`](DateScenePartyScreen.cs.md#symbol-e7d1a77e170a)；[`NationalSpire.CareerScreen.NewDateEmotion(NationalSpire.CareerData, string, string)`](DateSceneAssetScreen.cs.md#symbol-29862ab95d64)；[`NationalSpire.CareerScreen.OpenCharacterCardCore(NationalSpire.CareerData, string?, NationalSpire.CareerPerson?, NationalSpire.CharacterDesignPackage.Imported?)`](CharacterCardScreen.cs.md#symbol-c2fe452ad056)；[`NationalSpire.CareerScreen.OpenDateAssets(NationalSpire.CareerData, string)`](DateSceneAssetScreen.cs.md#symbol-a45b4a628cd5)；[`NationalSpire.CareerScreen.OpenDateSceneReady(string, bool, bool, System.Action?)`](DateSceneScreen.cs.md#symbol-bf30200a2448)；[`NationalSpire.CareerScreen.OpenPortraitDesigner(NationalSpire.CareerData, string)`](PortraitDesignScreen.cs.md#symbol-3bb5119a73ca)；[`NationalSpire.CharacterDesignPackage.Write(NationalSpire.CareerData, NationalSpire.CareerPerson, NationalSpire.PlayerAvatar, string?, NationalSpire.PortraitDesign?, NationalSpire.DateSceneAssets?)`](CharacterDesignPackage.cs.md#symbol-a0889fe0f5f4)；[`NationalSpire.DatePresentation.Initial(NationalSpire.CareerData, string, bool)`](DatePresentation.cs.md#symbol-8371585517ce)；[`NationalSpire.DatePresentation.Prepare(NationalSpire.CareerData, NationalSpire.DatePresentation.Selection)`](DatePresentation.cs.md#symbol-dba968a252db)；[`NationalSpire.OpeningLibrary.Apply(NationalSpire.CareerData, NationalSpire.CareerData, System.Collections.Generic.IEnumerable<NationalSpire.OpeningRole>, System.Collections.Generic.List<NationalSpire.CharacterDesignPackage.Installation>)`](OpeningLibrary.cs.md#symbol-08b1eb3bfbc4)

**调用：** [`NationalSpire.PortraitDesigns.UpgradeDefaults(NationalSpire.PortraitDesign)`](PortraitDesign.cs.md#symbol-f416cbcbe973)；[`NationalSpire.ScopedDataFiles.Exists(string)`](ScopedDataFiles.cs.md#symbol-5c206c49f7e2)；[`NationalSpire.ScopedDataFiles.ReadAllText(string)`](ScopedDataFiles.cs.md#symbol-bad4b84d58bc)；`System.Collections.Generic.IEnumerable<TSource>.Any<TSource>(System.Func<TSource, bool>)`；`System.IO.InvalidDataException.InvalidDataException(string?)`；`System.Text.Json.JsonSerializer.Deserialize<TValue>(string, System.Text.Json.JsonSerializerOptions?)`

**字段、属性、事件及方法组引用：** `NationalSpire.PortraitDesign.Basics`；`NationalSpire.PortraitDesign.Emotions`；`NationalSpire.PortraitDesign.Outfits`；`NationalSpire.PortraitDesign.PersonId`；`NationalSpire.PortraitDesign.SelectedOutfit`；`NationalSpire.PortraitDesign.StyleGroups`；`NationalSpire.PortraitDesign.Version`；`NationalSpire.PortraitDesigns.Json`；`NationalSpire.PortraitDesigns.UpgradeDefaults(NationalSpire.PortraitDesign)`；`NationalSpire.PortraitOutfit.Fields`；`NationalSpire.PortraitOutfit.Id`；`NationalSpire.ScopedDataFiles.Exists(string)`；`NationalSpire.ScopedDataFiles.ReadAllText(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.PortraitDesigns.UpgradeDefaults(NationalSpire.PortraitDesign)`；输入表达式：`PortraitDesigns.UpgradeDefaults(design)`；返回值紧邻使用处：`ExpressionStatementSyntax: PortraitDesigns.UpgradeDefaults(design);`
- `NationalSpire.ScopedDataFiles.Exists(string)`；输入表达式：`ScopedDataFiles.Exists(path)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !ScopedDataFiles.Exists(path)`
- `NationalSpire.ScopedDataFiles.ReadAllText(string)`；输入表达式：`ScopedDataFiles.ReadAllText(path)`；返回值紧邻使用处：`ArgumentSyntax: ScopedDataFiles.ReadAllText(path)`
- `System.Collections.Generic.IEnumerable<TSource>.Any<TSource>(System.Func<TSource, bool>)`；输入表达式：`design.Outfits.Any(o => o.Id == design.SelectedOutfit)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !design.Outfits.Any(o => o.Id == design.SelectedOutfit)`
- `System.IO.InvalidDataException.InvalidDataException(string?)`；输入表达式：`new InvalidDataException("立绘资料的角色或版本不匹配。")`；返回值紧邻使用处：`ThrowStatementSyntax: throw new InvalidDataException("立绘资料的角色或版本不匹配。");`
- `System.IO.InvalidDataException.InvalidDataException(string?)`；输入表达式：`new InvalidDataException("立绘资料缺少当前套装。")`；返回值紧邻使用处：`ThrowStatementSyntax: throw new InvalidDataException("立绘资料缺少当前套装。");`
- `System.IO.InvalidDataException.InvalidDataException(string?)`；输入表达式：`new InvalidDataException("立绘资料为空。")`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new InvalidDataException("立绘资料为空。")`
- `System.Text.Json.JsonSerializer.Deserialize<TValue>(string, System.Text.Json.JsonSerializerOptions?)`；输入表达式：`JsonSerializer.Deserialize<PortraitDesign>(ScopedDataFiles.ReadAllText(path), PortraitDesigns.Json)`；返回值紧邻使用处：`BinaryExpressionSyntax: JsonSerializer.Deserialize<PortraitDesign>(ScopedDataFiles.ReadAllText(path), PortraitDesigns.Json) ?? throw new InvalidDataException("立绘资料为空。")`

**赋值（含属性/字段和局部值）：**

- `design.Basics` ??= `[]`
- `design.Emotions` ??= `[]`
- `design.Outfits` ??= `[]`
- `design.StyleGroups` ??= `[]`
- `outfit.Fields` ??= `[]`

<a id="symbol-2f8c936a01d4"></a>

## `NationalSpire.PortraitDesignStore.Save(string, NationalSpire.PortraitDesign) — public static void Save(string path, PortraitDesign design)`

来源：源码第 26 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`Close()`](PortraitDesignScreen.cs.md#symbol-9a2763e37828)；[`Infer()`](PortraitDesignScreen.cs.md#symbol-84dd4f56a6bf)；[`NationalSpire.CareerScreen.OpenDateAssets(NationalSpire.CareerData, string)`](DateSceneAssetScreen.cs.md#symbol-a45b4a628cd5)；[`NationalSpire.CareerScreen.OpenPortraitDesigner(NationalSpire.CareerData, string)`](PortraitDesignScreen.cs.md#symbol-3bb5119a73ca)；[`NationalSpire.CharacterDesignPackage.Installation.Installation(NationalSpire.CareerData, string, NationalSpire.PortraitDesign, NationalSpire.DateSceneAssets)`](CharacterDesignPackage.cs.md#symbol-27a8ea8feef4)；[`NationalSpire.DateSceneAssetStore.SaveEmotionEdit(NationalSpire.CareerData, string, NationalSpire.PortraitDesign, NationalSpire.PortraitDesign, NationalSpire.DateSceneAssets, string, string)`](DateSceneAssets.cs.md#symbol-e6562f4576e9)

**调用：** [`NationalSpire.ScopedDataFiles.Delete(string)`](ScopedDataFiles.cs.md#symbol-cc70ac134c17)；[`NationalSpire.ScopedDataFiles.EnsureFolder(string)`](ScopedDataFiles.cs.md#symbol-1604d5efab03)；[`NationalSpire.ScopedDataFiles.Exists(string)`](ScopedDataFiles.cs.md#symbol-5c206c49f7e2)；[`NationalSpire.ScopedDataFiles.Move(string, string, bool)`](ScopedDataFiles.cs.md#symbol-5f9d8a213e11)；[`NationalSpire.ScopedDataFiles.WriteAllText(string, string, System.Text.Encoding)`](ScopedDataFiles.cs.md#symbol-86e7f90f8b6b)；`System.Guid.NewGuid()`；`System.Guid.ToString(string?)`；`System.IO.Path.GetDirectoryName(string?)`；`System.Text.Json.JsonSerializer.Serialize<TValue>(TValue, System.Text.Json.JsonSerializerOptions?)`；`System.Text.UTF8Encoding.UTF8Encoding(bool)`

**字段、属性、事件及方法组引用：** `NationalSpire.PortraitDesigns.Json`；`NationalSpire.ScopedDataFiles.Delete(string)`；`NationalSpire.ScopedDataFiles.EnsureFolder(string)`；`NationalSpire.ScopedDataFiles.Exists(string)`；`NationalSpire.ScopedDataFiles.Move(string, string, bool)`；`NationalSpire.ScopedDataFiles.WriteAllText(string, string, System.Text.Encoding)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Delete(string)`；输入表达式：`ScopedDataFiles.Delete(temporary)`；返回值紧邻使用处：`ExpressionStatementSyntax: ScopedDataFiles.Delete(temporary);`
- `NationalSpire.ScopedDataFiles.EnsureFolder(string)`；输入表达式：`ScopedDataFiles.EnsureFolder(System.IO.Path.GetDirectoryName(path)!)`；返回值紧邻使用处：`ExpressionStatementSyntax: ScopedDataFiles.EnsureFolder(System.IO.Path.GetDirectoryName(path)!);`
- `NationalSpire.ScopedDataFiles.Exists(string)`；输入表达式：`ScopedDataFiles.Exists(temporary)`；返回值紧邻使用处：`IfStatementSyntax: if (ScopedDataFiles.Exists(temporary)) ScopedDataFiles.Delete(temporary);`
- `NationalSpire.ScopedDataFiles.Move(string, string, bool)`；输入表达式：`ScopedDataFiles.Move(temporary, path, true)`；返回值紧邻使用处：`ExpressionStatementSyntax: ScopedDataFiles.Move(temporary, path, true);`
- `NationalSpire.ScopedDataFiles.WriteAllText(string, string, System.Text.Encoding)`；输入表达式：`ScopedDataFiles.WriteAllText(temporary, JsonSerializer.Serialize(design, PortraitDesigns.Json), new UTF8Encoding(false))`；返回值紧邻使用处：`ExpressionStatementSyntax: ScopedDataFiles.WriteAllText(temporary, JsonSerializer.Serialize(design, PortraitDesigns.Json), new UTF8Encoding(false));`
- `System.Guid.NewGuid()`；输入表达式：`Guid.NewGuid()`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Guid.NewGuid().ToString`
- `System.Guid.ToString(string?)`；输入表达式：`Guid.NewGuid().ToString("N")`；返回值紧邻使用处：`BinaryExpressionSyntax: path + "." + Guid.NewGuid().ToString("N")`
- `System.IO.Path.GetDirectoryName(string?)`；输入表达式：`System.IO.Path.GetDirectoryName(path)`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: System.IO.Path.GetDirectoryName(path)!`
- `System.Text.Json.JsonSerializer.Serialize<TValue>(TValue, System.Text.Json.JsonSerializerOptions?)`；输入表达式：`JsonSerializer.Serialize(design, PortraitDesigns.Json)`；返回值紧邻使用处：`ArgumentSyntax: JsonSerializer.Serialize(design, PortraitDesigns.Json)`
- `System.Text.UTF8Encoding.UTF8Encoding(bool)`；输入表达式：`new UTF8Encoding(false)`；返回值紧邻使用处：`ArgumentSyntax: new UTF8Encoding(false)`

**赋值（含属性/字段和局部值）：**
