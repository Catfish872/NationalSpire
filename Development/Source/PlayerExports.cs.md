# PlayerExports.cs

[返回文件依赖索引](../SOURCE_MAP.md)

源码 SHA-256：`A79A22A60091858C81BF7C84B4CC0A194703FBF9CE3045507595C437FB5E40EB`。来源：[源码](../../PlayerExports.cs)。匿名函数计入所属成员，局部函数单列；静态调用没有表达执行条件和先后次序。属性可能有副作用。

## 类型与字段

类型：`NationalSpire.PlayerExports`、`NationalSpire.PlayerExports.ExportStream`。

字段、事件及初始值（源码原样）：

```csharp
```

<a id="symbol-68adb94bd37a"></a>

## `NationalSpire.PlayerExports.Storage — private static ModStorage Storage`

来源：源码第 9 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** `MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`；输入表达式：`ModStorage.For("NationalSpire")`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: => ModStorage.For("NationalSpire")`

**赋值（含属性/字段和局部值）：**


<a id="symbol-3cb682fb2d88"></a>

## `NationalSpire.PlayerExports.ExportName(string, string) — private static string ExportName(string label, string extension)`

来源：源码第 11 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.PlayerExports.Save(string, byte[], string)`](PlayerExports.cs.md#symbol-b5ef0927cc77)；[`NationalSpire.PlayerExports.SaveZip(string, System.Action<System.IO.Stream>)`](PlayerExports.cs.md#symbol-f3fcaaf5784c)

**调用：** `char.IsControl(char)`；`char.IsHighSurrogate(char)`；`string.Concat<T>(System.Collections.Generic.IEnumerable<T>)`；`string.Contains(char)`；`System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；`System.Guid.NewGuid()`；`System.Guid.ToString(string?)`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `char.IsControl(char)`；输入表达式：`char.IsControl(c)`；返回值紧邻使用处：`BinaryExpressionSyntax: char.IsControl(c) || "<>:\"/\\|?*".Contains(c)`
- `char.IsHighSurrogate(char)`；输入表达式：`char.IsHighSurrogate(name[available - 1])`；返回值紧邻使用处：`ConditionalExpressionSyntax: char.IsHighSurrogate(name[available - 1]) ? available - 1 : available`
- `string.Concat<T>(System.Collections.Generic.IEnumerable<T>)`；输入表达式：`string.Concat(label.Select(c => char.IsControl(c) || "<>:\"/\\|?*".Contains(c) ? '_' : c))`；返回值紧邻使用处：`EqualsValueClauseSyntax: = string.Concat(label.Select(c => char.IsControl(c) || "<>:\"/\\|?*".Contains(c) ? '_' : c))`
- `string.Contains(char)`；输入表达式：`"<>:\"/\\|?*".Contains(c)`；返回值紧邻使用处：`BinaryExpressionSyntax: char.IsControl(c) || "<>:\"/\\|?*".Contains(c)`
- `System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；输入表达式：`label.Select(c => char.IsControl(c) || "<>:\"/\\|?*".Contains(c) ? '_' : c)`；返回值紧邻使用处：`ArgumentSyntax: label.Select(c => char.IsControl(c) || "<>:\"/\\|?*".Contains(c) ? '_' : c)`
- `System.Guid.NewGuid()`；输入表达式：`Guid.NewGuid()`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Guid.NewGuid().ToString`
- `System.Guid.ToString(string?)`；输入表达式：`Guid.NewGuid().ToString("N")`；返回值紧邻使用处：`ElementAccessExpressionSyntax: Guid.NewGuid().ToString("N")[..12]`

**赋值（含属性/字段和局部值）：**

- `name` = `name[..(char.IsHighSurrogate(name[available - 1]) ? available - 1 : available)]`

<a id="symbol-b5ef0927cc77"></a>

## `NationalSpire.PlayerExports.Save(string, byte[], string) — internal static string Save(string label, byte[] content, string extension = ".zip")`

来源：源码第 22 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerScreen.ExportChatTranscript()`](ChatUtilitiesScreen.cs.md#symbol-1bb784a2ab9d)；[`NationalSpire.CareerScreen.OpenCareerLibrary()`](CareerLibraryScreen.cs.md#symbol-57e1d5f83960)；[`NationalSpire.CareerScreen.OpenCharacterCardCore(NationalSpire.CareerData, string?, NationalSpire.CareerPerson?, NationalSpire.CharacterDesignPackage.Imported?)`](CharacterCardScreen.cs.md#symbol-c2fe452ad056)；[`NationalSpire.CareerScreen.OpenPromptSettings(NationalSpire.CareerData)`](PromptScreen.cs.md#symbol-fda1b116cf88)

**调用：** [`NationalSpire.PlayerExports.ExportName(string, string)`](PlayerExports.cs.md#symbol-3cb682fb2d88)；`MegaCrit.Sts2.Core.Modding.ModStorage.WriteBytes(string, byte[])`；`System.IO.IOException.IOException(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.PlayerExports.ExportName(string, string)`；`NationalSpire.PlayerExports.Storage`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.WriteBytes(string, byte[])`；输入表达式：`Storage.WriteBytes(path, content)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !Storage.WriteBytes(path, content)`
- `NationalSpire.PlayerExports.ExportName(string, string)`；输入表达式：`ExportName(label, extension)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = ExportName(label, extension)`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("无法写入 " + path)`；返回值紧邻使用处：`ThrowStatementSyntax: throw new IOException("无法写入 " + path);`

**赋值（含属性/字段和局部值）：**


<a id="symbol-f3fcaaf5784c"></a>

## `NationalSpire.PlayerExports.SaveZip(string, System.Action<System.IO.Stream>) — internal static string SaveZip(string label, Action<Stream> write)`

来源：源码第 30 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CharacterDesignPackage.Write(NationalSpire.CareerData, NationalSpire.CareerPerson, NationalSpire.PlayerAvatar, string?, NationalSpire.PortraitDesign?, NationalSpire.DateSceneAssets?)`](CharacterDesignPackage.cs.md#symbol-a0889fe0f5f4)；[`NationalSpire.PlayerExports.SaveReport(NationalSpire.CareerData, string, string, object?, System.Collections.Generic.IReadOnlyDictionary<string, string>?)`](PlayerExports.cs.md#symbol-6e1eee51b5c6)；[`NationalSpire.PlayerExports.SaveTexts(string, System.Collections.Generic.IReadOnlyDictionary<string, string>)`](PlayerExports.cs.md#symbol-46a0eb527cbc)

**调用：** [`NationalSpire.PlayerExports.ExportName(string, string)`](PlayerExports.cs.md#symbol-3cb682fb2d88)；`MegaCrit.Sts2.Core.Modding.ModStorage.Delete(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.Move(string, string)`；`NationalSpire.PlayerExports.ExportStream.ExportStream(MegaCrit.Sts2.Core.Modding.ModStorage, string)`；`System.Action<T>.Invoke(T)`（委托实际目标见流程文档）；`System.Guid.NewGuid()`；`System.Guid.ToString(string?)`；`System.IO.BufferedStream.BufferedStream(System.IO.Stream, int)`；`System.IO.IOException.IOException(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.PlayerExports.ExportName(string, string)`；`NationalSpire.PlayerExports.Storage`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.Delete(string)`；输入表达式：`storage.Delete(pending)`；返回值紧邻使用处：`ExpressionStatementSyntax: storage.Delete(pending);`
- `MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；输入表达式：`storage.Exists(pending)`；返回值紧邻使用处：`IfStatementSyntax: if (storage.Exists(pending)) storage.Delete(pending);`
- `MegaCrit.Sts2.Core.Modding.ModStorage.Move(string, string)`；输入表达式：`storage.Move(pending, path)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !storage.Move(pending, path)`
- `NationalSpire.PlayerExports.ExportName(string, string)`；输入表达式：`ExportName(label, ".zip")`；返回值紧邻使用处：`EqualsValueClauseSyntax: = ExportName(label, ".zip")`
- `NationalSpire.PlayerExports.ExportStream.ExportStream(MegaCrit.Sts2.Core.Modding.ModStorage, string)`；输入表达式：`new ExportStream(storage, pending)`；返回值紧邻使用处：`ArgumentSyntax: new ExportStream(storage, pending)`
- `System.Action<T>.Invoke(T)`；输入表达式：`write(output)`；返回值紧邻使用处：`ExpressionStatementSyntax: write(output);`
- `System.Guid.NewGuid()`；输入表达式：`Guid.NewGuid()`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Guid.NewGuid().ToString`
- `System.Guid.ToString(string?)`；输入表达式：`Guid.NewGuid().ToString("N")`；返回值紧邻使用处：`BinaryExpressionSyntax: "export-work/" + Guid.NewGuid().ToString("N")`
- `System.IO.BufferedStream.BufferedStream(System.IO.Stream, int)`；输入表达式：`new BufferedStream(new ExportStream(storage, pending), 1024 * 1024)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new BufferedStream(new ExportStream(storage, pending), 1024 * 1024)`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("无法保存 " + path)`；返回值紧邻使用处：`ThrowStatementSyntax: throw new IOException("无法保存 " + path);`

**赋值（含属性/字段和局部值）：**


<a id="symbol-c9995f91f779"></a>

## `NationalSpire.PlayerExports.ExportStream.Write(byte[], int, int) — public override void Write(byte[] buffer, int offset, int count)`

来源：源码第 47 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** `MegaCrit.Sts2.Core.Modding.ModStorage.AppendBytes(string, byte[])`；`System.IO.IOException.IOException(string?)`；`System.Span<T>.ToArray()`；`T[]?.AsSpan<T>(int, int)`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.AppendBytes(string, byte[])`；输入表达式：`storage.AppendBytes(name, bytes)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !storage.AppendBytes(name, bytes)`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("无法写入导出文件。")`；返回值紧邻使用处：`ThrowStatementSyntax: throw new IOException("无法写入导出文件。");`
- `System.Span<T>.ToArray()`；输入表达式：`buffer.AsSpan(offset, count).ToArray()`；返回值紧邻使用处：`ConditionalExpressionSyntax: offset == 0 && count == buffer.Length ? buffer : buffer.AsSpan(offset, count).ToArray()`
- `T[]?.AsSpan<T>(int, int)`；输入表达式：`buffer.AsSpan(offset, count)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: buffer.AsSpan(offset, count).ToArray`

**赋值（含属性/字段和局部值）：**


<a id="symbol-91df3d79995c"></a>

## `NationalSpire.PlayerExports.ExportStream.CanRead — public override bool CanRead`

来源：源码第 52 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** 无已绑定显式调用。

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**


**赋值（含属性/字段和局部值）：**


<a id="symbol-628af9bc74db"></a>

## `NationalSpire.PlayerExports.ExportStream.CanSeek — public override bool CanSeek`

来源：源码第 53 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** 无已绑定显式调用。

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**


**赋值（含属性/字段和局部值）：**


<a id="symbol-18712b58e981"></a>

## `NationalSpire.PlayerExports.ExportStream.CanWrite — public override bool CanWrite`

来源：源码第 54 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** 无已绑定显式调用。

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**


**赋值（含属性/字段和局部值）：**


<a id="symbol-c2475444bcb4"></a>

## `NationalSpire.PlayerExports.ExportStream.Flush() — public override void Flush()`

来源：源码第 55 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** 无已绑定显式调用。

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**


**赋值（含属性/字段和局部值）：**


<a id="symbol-ca257b905d7d"></a>

## `NationalSpire.PlayerExports.ExportStream.Length — public override long Length`

来源：源码第 56 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** `System.NotSupportedException.NotSupportedException()`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `System.NotSupportedException.NotSupportedException()`；输入表达式：`new NotSupportedException()`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new NotSupportedException()`

**赋值（含属性/字段和局部值）：**


<a id="symbol-cfe7ccbf80f5"></a>

## `NationalSpire.PlayerExports.ExportStream.Position — public override long Position`

来源：源码第 57 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** `System.NotSupportedException.NotSupportedException()`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `System.NotSupportedException.NotSupportedException()`；输入表达式：`new NotSupportedException()`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new NotSupportedException()`

**赋值（含属性/字段和局部值）：**


<a id="symbol-1e388f9095a7"></a>

## `NationalSpire.PlayerExports.ExportStream.Read(byte[], int, int) — public override int Read(byte[] buffer, int offset, int count)`

来源：源码第 58 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** `System.NotSupportedException.NotSupportedException()`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `System.NotSupportedException.NotSupportedException()`；输入表达式：`new NotSupportedException()`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new NotSupportedException()`

**赋值（含属性/字段和局部值）：**


<a id="symbol-a9c4bfce00d4"></a>

## `NationalSpire.PlayerExports.ExportStream.Seek(long, System.IO.SeekOrigin) — public override long Seek(long offset, SeekOrigin origin)`

来源：源码第 59 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** `System.NotSupportedException.NotSupportedException()`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `System.NotSupportedException.NotSupportedException()`；输入表达式：`new NotSupportedException()`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new NotSupportedException()`

**赋值（含属性/字段和局部值）：**


<a id="symbol-af7f61a4d12c"></a>

## `NationalSpire.PlayerExports.ExportStream.SetLength(long) — public override void SetLength(long value)`

来源：源码第 60 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** `System.NotSupportedException.NotSupportedException()`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `System.NotSupportedException.NotSupportedException()`；输入表达式：`new NotSupportedException()`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new NotSupportedException()`

**赋值（含属性/字段和局部值）：**


<a id="symbol-46a0eb527cbc"></a>

## `NationalSpire.PlayerExports.SaveTexts(string, System.Collections.Generic.IReadOnlyDictionary<string, string>) — internal static string SaveTexts(string label, IReadOnlyDictionary<string, string> files)`

来源：源码第 63 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerScreen.EditDateGameRules()`](DateGameScreen.cs.md#symbol-0a1b70a243b1)；[`NationalSpire.CareerScreen.OpenPortraitDesigner(NationalSpire.CareerData, string)`](PortraitDesignScreen.cs.md#symbol-3bb5119a73ca)

**调用：** [`NationalSpire.PlayerExports.SaveZip(string, System.Action<System.IO.Stream>)`](PlayerExports.cs.md#symbol-f3fcaaf5784c)；`System.IO.Compression.ZipArchive.CreateEntry(string)`；`System.IO.Compression.ZipArchive.ZipArchive(System.IO.Stream, System.IO.Compression.ZipArchiveMode, bool)`；`System.IO.Compression.ZipArchiveEntry.Open()`；`System.IO.StreamWriter.StreamWriter(System.IO.Stream, System.Text.Encoding)`；`System.IO.StreamWriter.Write(string?)`；`System.Text.UTF8Encoding.UTF8Encoding(bool)`

**字段、属性、事件及方法组引用：** `NationalSpire.PlayerExports.SaveZip(string, System.Action<System.IO.Stream>)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.PlayerExports.SaveZip(string, System.Action<System.IO.Stream>)`；输入表达式：`SaveZip(label, output =>         {             using var zip = new ZipArchive(output, ZipArchiveMode.Create, true);             foreach (var pair in files)             {                 using var writer = new StreamWriter(zip.CreateEntry(pair.Key).Open(), new UTF8Encoding(false));                 writer.Write(pair.Value);             }         })`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: =>         SaveZip(label, output =>         {             using var zip = new ZipArchive(output, ZipArchiveMode.Create, true);             foreach (var pair in files)             {                 using var writer = new StreamWriter(zip.CreateEntry(pair.Key).Open(), new UTF8Encoding(false));                 writer.Write(pair.Value);             }         })`
- `System.IO.Compression.ZipArchive.CreateEntry(string)`；输入表达式：`zip.CreateEntry(pair.Key)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: zip.CreateEntry(pair.Key).Open`
- `System.IO.Compression.ZipArchive.ZipArchive(System.IO.Stream, System.IO.Compression.ZipArchiveMode, bool)`；输入表达式：`new ZipArchive(output, ZipArchiveMode.Create, true)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new ZipArchive(output, ZipArchiveMode.Create, true)`
- `System.IO.Compression.ZipArchiveEntry.Open()`；输入表达式：`zip.CreateEntry(pair.Key).Open()`；返回值紧邻使用处：`ArgumentSyntax: zip.CreateEntry(pair.Key).Open()`
- `System.IO.StreamWriter.StreamWriter(System.IO.Stream, System.Text.Encoding)`；输入表达式：`new StreamWriter(zip.CreateEntry(pair.Key).Open(), new UTF8Encoding(false))`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new StreamWriter(zip.CreateEntry(pair.Key).Open(), new UTF8Encoding(false))`
- `System.IO.StreamWriter.Write(string?)`；输入表达式：`writer.Write(pair.Value)`；返回值紧邻使用处：`ExpressionStatementSyntax: writer.Write(pair.Value);`
- `System.Text.UTF8Encoding.UTF8Encoding(bool)`；输入表达式：`new UTF8Encoding(false)`；返回值紧邻使用处：`ArgumentSyntax: new UTF8Encoding(false)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-6e1eee51b5c6"></a>

## `NationalSpire.PlayerExports.SaveReport(NationalSpire.CareerData, string, string, object?, System.Collections.Generic.IReadOnlyDictionary<string, string>?) — internal static string SaveReport(CareerData data, string logDirectory, string status, object? cooperative = null, IReadOnlyDictionary<string, string>? peers = null)`

来源：源码第 73 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerStore.ExportDiagnostics()`](CareerStore.cs.md#symbol-bdb986450a1c)；[`NationalSpire.Coop.CoopCareerSession.Export()`](Coop/CoopCareerSession.cs.md#symbol-24a80da4bec4)

**调用：** [`NationalSpire.Diagnostics.WriteArchive(System.IO.Stream, NationalSpire.CareerData, string, string, object?, System.Collections.Generic.IReadOnlyDictionary<string, string>?)`](Diagnostics.cs.md#symbol-fc1cd88d68e4)；[`NationalSpire.PlayerExports.SaveZip(string, System.Action<System.IO.Stream>)`](PlayerExports.cs.md#symbol-f3fcaaf5784c)

**字段、属性、事件及方法组引用：** `NationalSpire.Diagnostics.WriteArchive(System.IO.Stream, NationalSpire.CareerData, string, string, object?, System.Collections.Generic.IReadOnlyDictionary<string, string>?)`；`NationalSpire.PlayerExports.SaveZip(string, System.Action<System.IO.Stream>)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.Diagnostics.WriteArchive(System.IO.Stream, NationalSpire.CareerData, string, string, object?, System.Collections.Generic.IReadOnlyDictionary<string, string>?)`；输入表达式：`Diagnostics.WriteArchive(output, data, logDirectory, status, cooperative, peers)`；返回值紧邻使用处：`SimpleLambdaExpressionSyntax: output => Diagnostics.WriteArchive(output, data, logDirectory, status, cooperative, peers)`
- `NationalSpire.PlayerExports.SaveZip(string, System.Action<System.IO.Stream>)`；输入表达式：`SaveZip("问题报告", output => Diagnostics.WriteArchive(output, data, logDirectory, status, cooperative, peers))`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: =>         SaveZip("问题报告", output => Diagnostics.WriteArchive(output, data, logDirectory, status, cooperative, peers))`

**赋值（含属性/字段和局部值）：**


<a id="symbol-a2d6ad31d71b"></a>

## `NationalSpire.PlayerExports.Reveal(string) — internal static void Reveal(string exportedPath)`

来源：源码第 76 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerScreen.EditDateGameRules()`](DateGameScreen.cs.md#symbol-0a1b70a243b1)；[`NationalSpire.CareerScreen.ExportChatTranscript()`](ChatUtilitiesScreen.cs.md#symbol-1bb784a2ab9d)；[`NationalSpire.CareerScreen.OpenCharacterCardCore(NationalSpire.CareerData, string?, NationalSpire.CareerPerson?, NationalSpire.CharacterDesignPackage.Imported?)`](CharacterCardScreen.cs.md#symbol-c2fe452ad056)；[`NationalSpire.CareerScreen.OpenDateAssets(NationalSpire.CareerData, string)`](DateSceneAssetScreen.cs.md#symbol-a45b4a628cd5)；[`NationalSpire.CareerScreen.OpenPortraitDesigner(NationalSpire.CareerData, string)`](PortraitDesignScreen.cs.md#symbol-3bb5119a73ca)；[`NationalSpire.CareerScreen.OpenPromptSettings(NationalSpire.CareerData)`](PromptScreen.cs.md#symbol-fda1b116cf88)；[`NationalSpire.CareerScreen.ShowExportFile(string)`](CareerSession.cs.md#symbol-20350ea23f2c)

**调用：** `Godot.OS.ShellShowInFileManager(string, bool)`；`Godot.ProjectSettings.GlobalizePath(string)`；`MegaCrit.Sts2.Core.Saves.UserDataPathProvider.GetAccountScopedBasePath(string?, MegaCrit.Sts2.Core.Platform.PlatformType?, ulong?)`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `Godot.OS.ShellShowInFileManager(string, bool)`；输入表达式：`Godot.OS.ShellShowInFileManager(absolute)`；返回值紧邻使用处：`ExpressionStatementSyntax: Godot.OS.ShellShowInFileManager(absolute);`
- `Godot.ProjectSettings.GlobalizePath(string)`；输入表达式：`Godot.ProjectSettings.GlobalizePath(root + "/" + exportedPath)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = Godot.ProjectSettings.GlobalizePath(root + "/" + exportedPath)`
- `MegaCrit.Sts2.Core.Saves.UserDataPathProvider.GetAccountScopedBasePath(string?, MegaCrit.Sts2.Core.Platform.PlatformType?, ulong?)`；输入表达式：`MegaCrit.Sts2.Core.Saves.UserDataPathProvider.GetAccountScopedBasePath(folder)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = MegaCrit.Sts2.Core.Saves.UserDataPathProvider.GetAccountScopedBasePath(folder)`

**赋值（含属性/字段和局部值）：**
