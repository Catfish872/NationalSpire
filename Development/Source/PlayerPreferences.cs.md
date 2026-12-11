# PlayerPreferences.cs

[返回文件依赖索引](../SOURCE_MAP.md)

源码 SHA-256：`50EA8E0DB0725086F26B823A62CC0C1D7AABA997A011526127F8B26C736F7A89`。来源：[源码](../../PlayerPreferences.cs)。匿名函数计入所属成员，局部函数单列；静态调用没有表达执行条件和先后次序。属性可能有副作用。

## 类型与字段

类型：`NationalSpire.PlayerPreferences`。

字段、事件及初始值（源码原样）：

```csharp
```

<a id="symbol-9a774a1192c5"></a>

## `NationalSpire.PlayerPreferences.Name(string) — private static string Name(string legacy)`

来源：源码第 8 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.PlayerPreferences.Load(Godot.ConfigFile, string)`](PlayerPreferences.cs.md#symbol-0c229f6478fb)；[`NationalSpire.PlayerPreferences.Save(Godot.ConfigFile, string)`](PlayerPreferences.cs.md#symbol-700b21bef555)

**调用：** `System.IO.Path.GetFileName(string?)`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `System.IO.Path.GetFileName(string?)`；输入表达式：`Path.GetFileName(legacy)`；返回值紧邻使用处：`BinaryExpressionSyntax: "preferences/" + Path.GetFileName(legacy)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-0c229f6478fb"></a>

## `NationalSpire.PlayerPreferences.Load(Godot.ConfigFile, string) — internal static Error Load(ConfigFile config, string legacy)`

来源：源码第 10 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerScreen.EnsureChatPreferencesLoaded()`](ChatHistoryScreen.cs.md#symbol-36884b55f7cb)；[`NationalSpire.CareerScreen.OpenFilePicker(string, string[], System.Action<string>, System.Action<string[]>?)`](CareerFilePicker.cs.md#symbol-ff4f80838b9c)；[`NationalSpire.CareerScreen.SavedFilePickerDirectory()`](CareerFilePicker.cs.md#symbol-908e30a73ce7)；[`NationalSpire.DateSceneAssetStore.ContinueHintDismissed()`](DateSceneAssets.cs.md#symbol-ac5aec527a9d)；[`NationalSpire.DateSceneAssetStore.DismissContinueHint()`](DateSceneAssets.cs.md#symbol-f98f286cc92d)；[`NationalSpire.DateSceneMemories.Recording`](DateSceneMemories.cs.md#symbol-2d93a9b26c1f)

**调用：** [`NationalSpire.PlayerPreferences.Name(string)`](PlayerPreferences.cs.md#symbol-9a774a1192c5)；[`NationalSpire.PlayerPreferences.Save(Godot.ConfigFile, string)`](PlayerPreferences.cs.md#symbol-700b21bef555)；`Godot.ConfigFile.Load(string)`；`Godot.ConfigFile.Parse(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.ReadText(string)`

**字段、属性、事件及方法组引用：** `NationalSpire.PlayerPreferences.Name(string)`；`NationalSpire.PlayerPreferences.Save(Godot.ConfigFile, string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `Godot.ConfigFile.Load(string)`；输入表达式：`config.Load(legacy)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = config.Load(legacy)`
- `Godot.ConfigFile.Parse(string)`；输入表达式：`config.Parse(text)`；返回值紧邻使用处：`ConditionalExpressionSyntax: storage.ReadText(name) is {} text ? config.Parse(text) : Error.FileCantRead`
- `MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；输入表达式：`storage.Exists(name)`；返回值紧邻使用处：`IfStatementSyntax: if (storage.Exists(name))             return storage.ReadText(name) is {} text ? config.Parse(text) : Error.FileCantRead;`
- `MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`；输入表达式：`ModStorage.For("NationalSpire")`；返回值紧邻使用处：`EqualsValueClauseSyntax: = ModStorage.For("NationalSpire")`
- `MegaCrit.Sts2.Core.Modding.ModStorage.ReadText(string)`；输入表达式：`storage.ReadText(name)`；返回值紧邻使用处：`IsPatternExpressionSyntax: storage.ReadText(name) is {} text`
- `NationalSpire.PlayerPreferences.Name(string)`；输入表达式：`Name(legacy)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = Name(legacy)`
- `NationalSpire.PlayerPreferences.Save(Godot.ConfigFile, string)`；输入表达式：`Save(config, legacy)`；返回值紧邻使用处：`ExpressionStatementSyntax: Save(config, legacy);`

**赋值（含属性/字段和局部值）：**


<a id="symbol-700b21bef555"></a>

## `NationalSpire.PlayerPreferences.Save(Godot.ConfigFile, string) — internal static Error Save(ConfigFile config, string legacy)`

来源：源码第 21 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerScreen.OpenFilePicker(string, string[], System.Action<string>, System.Action<string[]>?)`](CareerFilePicker.cs.md#symbol-ff4f80838b9c)；[`NationalSpire.CareerScreen.WriteChatPreferences()`](ChatHistoryScreen.cs.md#symbol-15e26075b1d4)；[`NationalSpire.DateSceneAssetStore.DismissContinueHint()`](DateSceneAssets.cs.md#symbol-f98f286cc92d)；[`NationalSpire.DateSceneMemories.Recording`](DateSceneMemories.cs.md#symbol-2d93a9b26c1f)；[`NationalSpire.MarketTerminal.ToggleWatch()`](MarketTerminal.cs.md#symbol-0579dd458274)；[`NationalSpire.PlayerPreferences.Load(Godot.ConfigFile, string)`](PlayerPreferences.cs.md#symbol-0c229f6478fb)

**调用：** [`NationalSpire.PlayerPreferences.Name(string)`](PlayerPreferences.cs.md#symbol-9a774a1192c5)；`Godot.ConfigFile.EncodeToText()`；`MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.WriteText(string, string)`

**字段、属性、事件及方法组引用：** `NationalSpire.PlayerPreferences.Name(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `Godot.ConfigFile.EncodeToText()`；输入表达式：`config.EncodeToText()`；返回值紧邻使用处：`ArgumentSyntax: config.EncodeToText()`
- `MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`；输入表达式：`ModStorage.For("NationalSpire")`；返回值紧邻使用处：`MemberAccessExpressionSyntax: ModStorage.For("NationalSpire").WriteText`
- `MegaCrit.Sts2.Core.Modding.ModStorage.WriteText(string, string)`；输入表达式：`ModStorage.For("NationalSpire").WriteText(Name(legacy), config.EncodeToText())`；返回值紧邻使用处：`ConditionalExpressionSyntax: ModStorage.For("NationalSpire").WriteText(Name(legacy), config.EncodeToText()) ? Error.Ok : Error.FileCantWrite`
- `NationalSpire.PlayerPreferences.Name(string)`；输入表达式：`Name(legacy)`；返回值紧邻使用处：`ArgumentSyntax: Name(legacy)`

**赋值（含属性/字段和局部值）：**
