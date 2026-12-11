# LogStorage.cs

[返回文件依赖索引](../SOURCE_MAP.md)

源码 SHA-256：`20AED14F118FFAFD2E0A9E3CFE974DF11E640D613C55D81253A52D252BFE8F72`。来源：[源码](../../LogStorage.cs)。匿名函数计入所属成员，局部函数单列；静态调用没有表达执行条件和先后次序。属性可能有副作用。

## 类型与字段

类型：`NationalSpire.Diagnostics`、`NationalSpire.Diagnostics.PendingLog`、`NationalSpire.Diagnostics.LogWriter`。

字段、事件及初始值（源码原样）：

```csharp
private const int RetainedLogFiles = 5;
private static readonly Dictionary<string, Queue<PendingLog>> PendingLogs = [];
private static readonly Dictionary<string, long> PendingBytes = [];
private static readonly HashSet<string> FailedLogWrites = [];
private const long PendingLimit = (long)LogLimit * RetainedLogFiles;
private static readonly object LogDisk = new();
private static int _writingRecords;
private static long _writingBytes;
private static Task? _logWorker;
private static long _expiredPendingRecords;
internal readonly string Path = path;
internal readonly FileStream Stream = stream;
internal bool NeedsTrim = true;
private static readonly Dictionary<string, LogWriter> LogWriters = [];
```

<a id="symbol-c1c1366e47c0"></a>

## `NationalSpire.Diagnostics.CloseLogWriter(string) — private static void CloseLogWriter(string name)`

来源：源码第 27 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.AppendLog(string, string)`](LogStorage.cs.md#symbol-fff9b7250296)；[`NationalSpire.Diagnostics.CloseLogWriters()`](LogStorage.cs.md#symbol-ed3035167e62)

**调用：** [`NationalSpire.Diagnostics.Redact(string)`](Diagnostics.cs.md#symbol-f014e01c492a)；`System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey, out TValue)`；`System.Exception.ToString()`；`System.IO.Stream.Dispose()`

**字段、属性、事件及方法组引用：** `NationalSpire.Diagnostics._writeError`；`NationalSpire.Diagnostics.LogWriter.Stream`；`NationalSpire.Diagnostics.LogWriters`；`NationalSpire.Diagnostics.Redact(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.Diagnostics.Redact(string)`；输入表达式：`Redact(error.ToString())`；返回值紧邻使用处：`AssignmentExpressionSyntax: _writeError = Redact(error.ToString())`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey, out TValue)`；输入表达式：`LogWriters.Remove(name, out var writer)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !LogWriters.Remove(name, out var writer)`
- `System.Exception.ToString()`；输入表达式：`error.ToString()`；返回值紧邻使用处：`ArgumentSyntax: error.ToString()`
- `System.IO.Stream.Dispose()`；输入表达式：`writer.Stream.Dispose()`；返回值紧邻使用处：`ExpressionStatementSyntax: writer.Stream.Dispose();`

**赋值（含属性/字段和局部值）：**

- `_writeError` = `Redact(error.ToString())`

<a id="symbol-ed3035167e62"></a>

## `NationalSpire.Diagnostics.CloseLogWriters() — private static void CloseLogWriters()`

来源：源码第 34 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.Configure(string)`](Diagnostics.cs.md#symbol-4dd1cd0d7324)；[`NationalSpire.Diagnostics.FlushLogs()`](Diagnostics.cs.md#symbol-aa9161cccf6a)

**调用：** [`NationalSpire.Diagnostics.CloseLogWriter(string)`](LogStorage.cs.md#symbol-c1c1366e47c0)；`System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`

**字段、属性、事件及方法组引用：** `NationalSpire.Diagnostics.CloseLogWriter(string)`；`NationalSpire.Diagnostics.LogWriters`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.Diagnostics.CloseLogWriter(string)`；输入表达式：`CloseLogWriter(name)`；返回值紧邻使用处：`ExpressionStatementSyntax: CloseLogWriter(name);`
- `System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`；输入表达式：`LogWriters.Keys.ToArray()`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (string name in LogWriters.Keys.ToArray()) CloseLogWriter(name);`

**赋值（含属性/字段和局部值）：**


<a id="symbol-f84080f52bcb"></a>

## `NationalSpire.Diagnostics.LogFiles(string, string) — private static string[] LogFiles(string directory, string name)`

来源：源码第 39 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.AppendLog(string, string)`](LogStorage.cs.md#symbol-fff9b7250296)；[`NationalSpire.Diagnostics.ReadLogs(string)`](LogStorage.cs.md#symbol-a180c6c02b7d)

**调用：** [`NationalSpire.ScopedDataFiles.List(string, string, bool)`](ScopedDataFiles.cs.md#symbol-81da952649d0)；`string.StartsWith(string, System.StringComparison)`；`System.Collections.Generic.IEnumerable<TSource>.OrderByDescending<TSource, TKey>(System.Func<TSource, TKey>)`；`System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；`System.IO.Path.GetFileName(string?)`；`System.Linq.IOrderedEnumerable<TSource>.ThenByDescending<TSource, TKey>(System.Func<TSource, TKey>)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.List(string, string, bool)`；`NationalSpire.ScopedDataFiles.Modified(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.List(string, string, bool)`；输入表达式：`ScopedDataFiles.List(directory, name + "*")`；返回值紧邻使用处：`MemberAccessExpressionSyntax: ScopedDataFiles.List(directory, name + "*")         .Where`
- `string.StartsWith(string, System.StringComparison)`；输入表达式：`Path.GetFileName(p).StartsWith(name + ".previous", StringComparison.Ordinal)`；返回值紧邻使用处：`BinaryExpressionSyntax: Path.GetFileName(p) == name || Path.GetFileName(p).StartsWith(name + ".previous", StringComparison.Ordinal)`
- `System.Collections.Generic.IEnumerable<TSource>.OrderByDescending<TSource, TKey>(System.Func<TSource, TKey>)`；输入表达式：`ScopedDataFiles.List(directory, name + "*")         .Where(p => Path.GetFileName(p) == name || Path.GetFileName(p).StartsWith(name + ".previous", StringComparison.Ordinal))         .OrderByDescending(p => Path.GetFileName(p) == name)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: ScopedDataFiles.List(directory, name + "*")         .Where(p => Path.GetFileName(p) == name || Path.GetFileName(p).StartsWith(name + ".previous", StringComparison.Ordinal))         .OrderByDescending(p => Path.GetFileName(p) == name).ThenByDescending`
- `System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`；输入表达式：`ScopedDataFiles.List(directory, name + "*")         .Where(p => Path.GetFileName(p) == name || Path.GetFileName(p).StartsWith(name + ".previous", StringComparison.Ordinal))         .OrderByDescending(p => Path.GetFileName(p) == name).ThenByDescending(ScopedDataFiles.Modified).ThenByDescending(p => p).ToArray()`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: => ScopedDataFiles.List(directory, name + "*")         .Where(p => Path.GetFileName(p) == name || Path.GetFileName(p).StartsWith(name + ".previous", StringComparison.Ordinal))         .OrderByDescending(p => Path.GetFileName(p) == name).ThenByDescending(ScopedDataFiles.Modified).ThenByDescending(p => p).ToArray()`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`ScopedDataFiles.List(directory, name + "*")         .Where(p => Path.GetFileName(p) == name || Path.GetFileName(p).StartsWith(name + ".previous", StringComparison.Ordinal))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: ScopedDataFiles.List(directory, name + "*")         .Where(p => Path.GetFileName(p) == name || Path.GetFileName(p).StartsWith(name + ".previous", StringComparison.Ordinal))         .OrderByDescending`
- `System.IO.Path.GetFileName(string?)`；输入表达式：`Path.GetFileName(p)`；返回值紧邻使用处：`BinaryExpressionSyntax: Path.GetFileName(p) == name`
- `System.IO.Path.GetFileName(string?)`；输入表达式：`Path.GetFileName(p)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Path.GetFileName(p).StartsWith`
- `System.Linq.IOrderedEnumerable<TSource>.ThenByDescending<TSource, TKey>(System.Func<TSource, TKey>)`；输入表达式：`ScopedDataFiles.List(directory, name + "*")         .Where(p => Path.GetFileName(p) == name || Path.GetFileName(p).StartsWith(name + ".previous", StringComparison.Ordinal))         .OrderByDescending(p => Path.GetFileName(p) == name).ThenByDescending(ScopedDataFiles.Modified).ThenByDescending(p => p)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: ScopedDataFiles.List(directory, name + "*")         .Where(p => Path.GetFileName(p) == name || Path.GetFileName(p).StartsWith(name + ".previous", StringComparison.Ordinal))         .OrderByDescending(p => Path.GetFileName(p) == name).ThenByDescending(ScopedDataFiles.Modified).ThenByDescending(p => p).ToArray`
- `System.Linq.IOrderedEnumerable<TSource>.ThenByDescending<TSource, TKey>(System.Func<TSource, TKey>)`；输入表达式：`ScopedDataFiles.List(directory, name + "*")         .Where(p => Path.GetFileName(p) == name || Path.GetFileName(p).StartsWith(name + ".previous", StringComparison.Ordinal))         .OrderByDescending(p => Path.GetFileName(p) == name).ThenByDescending(ScopedDataFiles.Modified)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: ScopedDataFiles.List(directory, name + "*")         .Where(p => Path.GetFileName(p) == name || Path.GetFileName(p).StartsWith(name + ".previous", StringComparison.Ordinal))         .OrderByDescending(p => Path.GetFileName(p) == name).ThenByDescending(ScopedDataFiles.Modified).ThenByDescending`

**赋值（含属性/字段和局部值）：**


<a id="symbol-365cff1c19cd"></a>

## `NationalSpire.Diagnostics.LegacyLogs(string, string) — private static IEnumerable<KeyValuePair<string, string>> LegacyLogs(string folder, string pattern)`

来源：源码第 43 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.ReadEventRecords()`](EventDiagnostics.cs.md#symbol-40b02ea907c8)；[`NationalSpire.Diagnostics.ReadMatchTraces(string?)`](MatchDiagnostics.cs.md#symbol-98c47503da5b)

**调用：** [`NationalSpire.Diagnostics.Error(string, System.Exception)`](Diagnostics.cs.md#symbol-cb39203375a5)；[`NationalSpire.Diagnostics.OpenTraceSnapshot(string, out long)`](MatchDiagnostics.cs.md#symbol-8f11b54b7a73)；[`NationalSpire.ScopedDataFiles.List(string, string, bool)`](ScopedDataFiles.cs.md#symbol-81da952649d0)；`NationalSpire.Diagnostics.TraceSnapshot.TraceSnapshot(System.IO.Stream, long)`；`System.Collections.Generic.IEnumerable<TSource>.OrderBy<TSource, TKey>(System.Func<TSource, TKey>)`；`System.Collections.Generic.KeyValuePair<TKey, TValue>.KeyValuePair(TKey, TValue)`；`System.IO.Path.Combine(string, string)`；`System.IO.Path.GetFileName(string?)`；`System.IO.StreamReader.ReadToEnd()`；`System.IO.StreamReader.StreamReader(System.IO.Stream, System.Text.Encoding, bool)`

**字段、属性、事件及方法组引用：** `NationalSpire.Diagnostics._directory`；`NationalSpire.Diagnostics.Error(string, System.Exception)`；`NationalSpire.Diagnostics.Gate`；`NationalSpire.Diagnostics.OpenTraceSnapshot(string, out long)`；`NationalSpire.ScopedDataFiles.List(string, string, bool)`；`NationalSpire.ScopedDataFiles.Modified(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.Diagnostics.Error(string, System.Exception)`；输入表达式：`Error("log.legacy.read", error)`；返回值紧邻使用处：`ExpressionStatementSyntax: Error("log.legacy.read", error);`
- `NationalSpire.Diagnostics.OpenTraceSnapshot(string, out long)`；输入表达式：`OpenTraceSnapshot(file, out long length)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = OpenTraceSnapshot(file, out long length)`
- `NationalSpire.Diagnostics.TraceSnapshot.TraceSnapshot(System.IO.Stream, long)`；输入表达式：`new TraceSnapshot(input, length)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new TraceSnapshot(input, length)`
- `NationalSpire.ScopedDataFiles.List(string, string, bool)`；输入表达式：`ScopedDataFiles.List(path, pattern, true)`；返回值紧邻使用处：`AssignmentExpressionSyntax: files = ScopedDataFiles.List(path, pattern, true)`
- `System.Collections.Generic.IEnumerable<TSource>.OrderBy<TSource, TKey>(System.Func<TSource, TKey>)`；输入表达式：`files.OrderBy(ScopedDataFiles.Modified)`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (string file in files.OrderBy(ScopedDataFiles.Modified))         {             string? value = null;             try { using var input = OpenTraceSnapshot(file, out long length); using var snapshot = new TraceSnapshot(input, length);                 using var reader = new StreamReader(snapshot, Encoding.UTF8, true); value = reader.ReadToEnd(); }             catch (Exception error) { Error("log.legacy.read", error); }             if (value != null) yield return new(Path.GetFileName(file), value);         }`
- `System.Collections.Generic.KeyValuePair<TKey, TValue>.KeyValuePair(TKey, TValue)`；输入表达式：`new(Path.GetFileName(file), value)`；返回值紧邻使用处：`YieldStatementSyntax: yield return new(Path.GetFileName(file), value);`
- `System.IO.Path.Combine(string, string)`；输入表达式：`Path.Combine(root, folder)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = Path.Combine(root, folder)`
- `System.IO.Path.GetFileName(string?)`；输入表达式：`Path.GetFileName(file)`；返回值紧邻使用处：`ArgumentSyntax: Path.GetFileName(file)`
- `System.IO.StreamReader.ReadToEnd()`；输入表达式：`reader.ReadToEnd()`；返回值紧邻使用处：`AssignmentExpressionSyntax: value = reader.ReadToEnd()`
- `System.IO.StreamReader.StreamReader(System.IO.Stream, System.Text.Encoding, bool)`；输入表达式：`new StreamReader(snapshot, Encoding.UTF8, true)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new StreamReader(snapshot, Encoding.UTF8, true)`

**赋值（含属性/字段和局部值）：**

- `files` = `ScopedDataFiles.List(path, pattern, true)`
- `root` = `_directory`
- `value` = `reader.ReadToEnd()`

<a id="symbol-1531bef92f07"></a>

## `NationalSpire.Diagnostics.MigrateLogs() — private static void MigrateLogs()`

来源：源码第 62 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.Configure(string)`](Diagnostics.cs.md#symbol-4dd1cd0d7324)

**调用：** [`NationalSpire.Diagnostics.AppendLog(string, string)`](LogStorage.cs.md#symbol-fff9b7250296)；[`NationalSpire.Diagnostics.Redact(string)`](Diagnostics.cs.md#symbol-f014e01c492a)；[`NationalSpire.ScopedDataFiles.Delete(string)`](ScopedDataFiles.cs.md#symbol-cc70ac134c17)；[`NationalSpire.ScopedDataFiles.HasFolder(string)`](ScopedDataFiles.cs.md#symbol-5820d7dd2b88)；[`NationalSpire.ScopedDataFiles.IsScoped(string)`](ScopedDataFiles.cs.md#symbol-04f8777f4e7e)；[`NationalSpire.ScopedDataFiles.List(string, string, bool)`](ScopedDataFiles.cs.md#symbol-81da952649d0)；[`NationalSpire.ScopedDataFiles.ReadAllText(string, System.Text.Encoding)`](ScopedDataFiles.cs.md#symbol-bfc17ff3bab1)；`string.TrimEnd(params char[]?)`；`System.Collections.Generic.IEnumerable<TSource>.OrderBy<TSource, TKey>(System.Func<TSource, TKey>)`；`System.Exception.ToString()`；`System.IO.Path.Combine(string, string)`

**字段、属性、事件及方法组引用：** `(string Folder, string Pattern, string Name).Folder`；`(string Folder, string Pattern, string Name).Name`；`(string Folder, string Pattern, string Name).Pattern`；`NationalSpire.Diagnostics._directory`；`NationalSpire.Diagnostics._writeError`；`NationalSpire.Diagnostics.AppendLog(string, string)`；`NationalSpire.Diagnostics.LogDisk`；`NationalSpire.Diagnostics.Redact(string)`；`NationalSpire.ScopedDataFiles.Delete(string)`；`NationalSpire.ScopedDataFiles.Enabled`；`NationalSpire.ScopedDataFiles.HasFolder(string)`；`NationalSpire.ScopedDataFiles.IsScoped(string)`；`NationalSpire.ScopedDataFiles.List(string, string, bool)`；`NationalSpire.ScopedDataFiles.Modified(string)`；`NationalSpire.ScopedDataFiles.ReadAllText(string, System.Text.Encoding)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.Diagnostics.AppendLog(string, string)`；输入表达式：`AppendLog(Path.Combine(_directory, source.Name), value)`；返回值紧邻使用处：`IfStatementSyntax: if (AppendLog(Path.Combine(_directory, source.Name), value)) ScopedDataFiles.Delete(file);`
- `NationalSpire.Diagnostics.Redact(string)`；输入表达式：`Redact(error.ToString())`；返回值紧邻使用处：`AssignmentExpressionSyntax: _writeError = Redact(error.ToString())`
- `NationalSpire.Diagnostics.Redact(string)`；输入表达式：`Redact(ScopedDataFiles.ReadAllText(file, Encoding.UTF8))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Redact(ScopedDataFiles.ReadAllText(file, Encoding.UTF8)).TrimEnd`
- `NationalSpire.ScopedDataFiles.Delete(string)`；输入表达式：`ScopedDataFiles.Delete(file)`；返回值紧邻使用处：`ExpressionStatementSyntax: ScopedDataFiles.Delete(file);`
- `NationalSpire.ScopedDataFiles.HasFolder(string)`；输入表达式：`ScopedDataFiles.HasFolder(folder)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !ScopedDataFiles.HasFolder(folder)`
- `NationalSpire.ScopedDataFiles.IsScoped(string)`；输入表达式：`ScopedDataFiles.IsScoped(_directory)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !ScopedDataFiles.IsScoped(_directory)`
- `NationalSpire.ScopedDataFiles.List(string, string, bool)`；输入表达式：`ScopedDataFiles.List(folder, source.Pattern, true)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: ScopedDataFiles.List(folder, source.Pattern, true).OrderBy`
- `NationalSpire.ScopedDataFiles.ReadAllText(string, System.Text.Encoding)`；输入表达式：`ScopedDataFiles.ReadAllText(file, Encoding.UTF8)`；返回值紧邻使用处：`ArgumentSyntax: ScopedDataFiles.ReadAllText(file, Encoding.UTF8)`
- `string.TrimEnd(params char[]?)`；输入表达式：`Redact(ScopedDataFiles.ReadAllText(file, Encoding.UTF8)).TrimEnd('\r', '\n')`；返回值紧邻使用处：`EqualsValueClauseSyntax: = Redact(ScopedDataFiles.ReadAllText(file, Encoding.UTF8)).TrimEnd('\r', '\n')`
- `System.Collections.Generic.IEnumerable<TSource>.OrderBy<TSource, TKey>(System.Func<TSource, TKey>)`；输入表达式：`ScopedDataFiles.List(folder, source.Pattern, true).OrderBy(ScopedDataFiles.Modified)`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (string file in ScopedDataFiles.List(folder, source.Pattern, true).OrderBy(ScopedDataFiles.Modified))                     {                         // 旧文件整体成功写入后才移除，读取失败的文件仍可随报告导出。                         string value = Redact(ScopedDataFiles.ReadAllText(file, Encoding.UTF8)).TrimEnd('\r', '\n');                         if (AppendLog(Path.Combine(_directory, source.Name), value)) ScopedDataFiles.Delete(file);                     }`
- `System.Exception.ToString()`；输入表达式：`error.ToString()`；返回值紧邻使用处：`ArgumentSyntax: error.ToString()`
- `System.IO.Path.Combine(string, string)`；输入表达式：`Path.Combine(_directory, source.Folder)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = Path.Combine(_directory, source.Folder)`
- `System.IO.Path.Combine(string, string)`；输入表达式：`Path.Combine(_directory, source.Name)`；返回值紧邻使用处：`ArgumentSyntax: Path.Combine(_directory, source.Name)`

**赋值（含属性/字段和局部值）：**

- `_writeError` = `Redact(error.ToString())`

<a id="symbol-fff9b7250296"></a>

## `NationalSpire.Diagnostics.AppendLog(string, string) — private static bool AppendLog(string path, string line)`

来源：源码第 86 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.FlushPendingLog(string)`](LogStorage.cs.md#symbol-955e75e42552)；[`NationalSpire.Diagnostics.MigrateLogs()`](LogStorage.cs.md#symbol-1531bef92f07)

**调用：** [`Append(System.IO.FileStream, string)`](LogStorage.cs.md#symbol-db4761c83d3e)；[`NationalSpire.Diagnostics.CloseLogWriter(string)`](LogStorage.cs.md#symbol-c1c1366e47c0)；[`NationalSpire.Diagnostics.LogFiles(string, string)`](LogStorage.cs.md#symbol-f84080f52bcb)；[`NationalSpire.Diagnostics.Redact(string)`](Diagnostics.cs.md#symbol-f014e01c492a)；[`NationalSpire.ScopedDataFiles.AppendLogRecord(string, byte[])`](ScopedDataFiles.cs.md#symbol-87107799e24d)；[`NationalSpire.ScopedDataFiles.Delete(string)`](ScopedDataFiles.cs.md#symbol-cc70ac134c17)；[`NationalSpire.ScopedDataFiles.Exists(string)`](ScopedDataFiles.cs.md#symbol-5c206c49f7e2)；[`NationalSpire.ScopedDataFiles.IsScoped(string)`](ScopedDataFiles.cs.md#symbol-04f8777f4e7e)；[`NationalSpire.ScopedDataFiles.LogLength(string)`](ScopedDataFiles.cs.md#symbol-b7b7fb236ce4)；[`NationalSpire.ScopedDataFiles.Move(string, string, bool)`](ScopedDataFiles.cs.md#symbol-5f9d8a213e11)；[`Open()`](LogStorage.cs.md#symbol-8f823cc3123e)；`System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；`System.Collections.Generic.IEnumerable<TSource>.Skip<TSource>(int)`；`System.Exception.ToString()`；`System.Guid.NewGuid()`；`System.Guid.ToString(string?)`；`System.IO.File.Exists(string?)`；`System.IO.File.Move(string, string)`；`System.IO.Path.GetDirectoryName(string?)`；`System.IO.Path.GetFileName(string?)`；`System.Text.Encoding.GetBytes(string)`

**字段、属性、事件及方法组引用：** `Append(System.IO.FileStream, string)`；`NationalSpire.Diagnostics._writeError`；`NationalSpire.Diagnostics.CloseLogWriter(string)`；`NationalSpire.Diagnostics.LogFiles(string, string)`；`NationalSpire.Diagnostics.LogLimit`；`NationalSpire.Diagnostics.LogWriter.NeedsTrim`；`NationalSpire.Diagnostics.LogWriter.Path`；`NationalSpire.Diagnostics.LogWriter.Stream`；`NationalSpire.Diagnostics.LogWriters`；`NationalSpire.Diagnostics.Redact(string)`；`NationalSpire.Diagnostics.RetainedLogFiles`；`NationalSpire.ScopedDataFiles.AppendLogRecord(string, byte[])`；`NationalSpire.ScopedDataFiles.Delete(string)`；`NationalSpire.ScopedDataFiles.Exists(string)`；`NationalSpire.ScopedDataFiles.IsScoped(string)`；`NationalSpire.ScopedDataFiles.LogLength(string)`；`NationalSpire.ScopedDataFiles.Move(string, string, bool)`；`Open()`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `Append(System.IO.FileStream, string)`；输入表达式：`Append(writer.Stream, line)`；返回值紧邻使用处：`ExpressionStatementSyntax: Append(writer.Stream, line);`
- `NationalSpire.Diagnostics.CloseLogWriter(string)`；输入表达式：`CloseLogWriter(name)`；返回值紧邻使用处：`ExpressionStatementSyntax: CloseLogWriter(name);`
- `NationalSpire.Diagnostics.LogFiles(string, string)`；输入表达式：`LogFiles(Path.GetDirectoryName(path)!, name)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: LogFiles(Path.GetDirectoryName(path)!, name).Skip`
- `NationalSpire.Diagnostics.Redact(string)`；输入表达式：`Redact(error.ToString())`；返回值紧邻使用处：`AssignmentExpressionSyntax: _writeError = Redact(error.ToString())`
- `NationalSpire.ScopedDataFiles.AppendLogRecord(string, byte[])`；输入表达式：`ScopedDataFiles.AppendLogRecord(path, Encoding.UTF8.GetBytes(line + "\n"))`；返回值紧邻使用处：`ExpressionStatementSyntax: ScopedDataFiles.AppendLogRecord(path, Encoding.UTF8.GetBytes(line + "\n"));`
- `NationalSpire.ScopedDataFiles.Delete(string)`；输入表达式：`ScopedDataFiles.Delete(file)`；返回值紧邻使用处：`ExpressionStatementSyntax: ScopedDataFiles.Delete(file);`
- `NationalSpire.ScopedDataFiles.Delete(string)`；输入表达式：`ScopedDataFiles.Delete(old)`；返回值紧邻使用处：`ExpressionStatementSyntax: ScopedDataFiles.Delete(old);`
- `NationalSpire.ScopedDataFiles.Exists(string)`；输入表达式：`ScopedDataFiles.Exists(path)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !ScopedDataFiles.Exists(path)`
- `NationalSpire.ScopedDataFiles.IsScoped(string)`；输入表达式：`ScopedDataFiles.IsScoped(path)`；返回值紧邻使用处：`IfStatementSyntax: if (ScopedDataFiles.IsScoped(path))             {                 if (ScopedDataFiles.LogLength(path) >= LogLimit)                 {                     string archive = path + ".previous." + DateTime.UtcNow.Ticks;                     ScopedDataFiles.Move(path, archive);                 }                 bool first = !ScopedDataFiles.Exists(path);                 ScopedDataFiles.AppendLogRecord(path, Encoding.UTF8.GetBytes(line + "\n"));                 if (first)                 {                     foreach (string old in LogFiles(Path.GetDirectoryName(path)!, name).Skip(RetainedLogFiles))                         try { ScopedDataFiles.Delete(old); }                         catch (IOException error) { _writeError = Redact(error.ToString()); }                 }                 return true;             }`
- `NationalSpire.ScopedDataFiles.LogLength(string)`；输入表达式：`ScopedDataFiles.LogLength(path)`；返回值紧邻使用处：`BinaryExpressionSyntax: ScopedDataFiles.LogLength(path) >= LogLimit`
- `NationalSpire.ScopedDataFiles.Move(string, string, bool)`；输入表达式：`ScopedDataFiles.Move(path, archive)`；返回值紧邻使用处：`ExpressionStatementSyntax: ScopedDataFiles.Move(path, archive);`
- `Open()`；输入表达式：`Open()`；返回值紧邻使用处：`AssignmentExpressionSyntax: writer ??= Open()`
- `Open()`；输入表达式：`Open()`；返回值紧邻使用处：`AssignmentExpressionSyntax: writer = Open()`
- `System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；输入表达式：`LogWriters.TryGetValue(name, out var writer)`；返回值紧邻使用处：`BinaryExpressionSyntax: LogWriters.TryGetValue(name, out var writer) && writer.Path != path`
- `System.Collections.Generic.IEnumerable<TSource>.Skip<TSource>(int)`；输入表达式：`LogFiles(Path.GetDirectoryName(path)!, name).Skip(RetainedLogFiles)`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (string old in LogFiles(Path.GetDirectoryName(path)!, name).Skip(RetainedLogFiles))                         try { ScopedDataFiles.Delete(old); }                         catch (IOException error) { _writeError = Redact(error.ToString()); }`
- `System.Collections.Generic.IEnumerable<TSource>.Skip<TSource>(int)`；输入表达式：`LogFiles(Path.GetDirectoryName(path)!, name).Skip(RetainedLogFiles)`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (var file in LogFiles(Path.GetDirectoryName(path)!, name).Skip(RetainedLogFiles))                     try { ScopedDataFiles.Delete(file); }                     catch (Exception error) { writer.NeedsTrim = true; _writeError = Redact(error.ToString()); }`
- `System.Exception.ToString()`；输入表达式：`error.ToString()`；返回值紧邻使用处：`ArgumentSyntax: error.ToString()`
- `System.Guid.NewGuid()`；输入表达式：`Guid.NewGuid()`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Guid.NewGuid().ToString`
- `System.Guid.ToString(string?)`；输入表达式：`Guid.NewGuid().ToString("N")`；返回值紧邻使用处：`BinaryExpressionSyntax: "." + DateTime.UtcNow.Ticks + "-" + Guid.NewGuid().ToString("N")`
- `System.IO.File.Exists(string?)`；输入表达式：`File.Exists(archive)`；返回值紧邻使用处：`IfStatementSyntax: if (File.Exists(archive)) archive += "." + DateTime.UtcNow.Ticks + "-" + Guid.NewGuid().ToString("N");`
- `System.IO.File.Move(string, string)`；输入表达式：`File.Move(path, archive)`；返回值紧邻使用处：`ExpressionStatementSyntax: File.Move(path, archive);`
- `System.IO.Path.GetDirectoryName(string?)`；输入表达式：`Path.GetDirectoryName(path)`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: Path.GetDirectoryName(path)!`
- `System.IO.Path.GetFileName(string?)`；输入表达式：`Path.GetFileName(path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = Path.GetFileName(path)`
- `System.Text.Encoding.GetBytes(string)`；输入表达式：`Encoding.UTF8.GetBytes(line + "\n")`；返回值紧邻使用处：`ArgumentSyntax: Encoding.UTF8.GetBytes(line + "\n")`

**赋值（含属性/字段和局部值）：**

- `_writeError` = `Redact(error.ToString())`
- `archive` += `"." + DateTime.UtcNow.Ticks + "-" + Guid.NewGuid().ToString("N")`
- `writer.NeedsTrim` = `false`
- `writer.NeedsTrim` = `true`
- `writer` ??= `Open()`
- `writer` = `null`
- `writer` = `Open()`

<a id="symbol-8f823cc3123e"></a>

## `Open() — LogWriter Open()`

来源：源码第 131 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.AppendLog(string, string)`](LogStorage.cs.md#symbol-fff9b7250296)

**调用：** `NationalSpire.Diagnostics.LogWriter.LogWriter(string, System.IO.FileStream)`；`System.IO.Directory.CreateDirectory(string)`；`System.IO.FileStream.FileStream(string, System.IO.FileMode, System.IO.FileAccess, System.IO.FileShare)`；`System.IO.Path.GetDirectoryName(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.Diagnostics.LogWriters`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.Diagnostics.LogWriter.LogWriter(string, System.IO.FileStream)`；输入表达式：`new LogWriter(path, new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read | FileShare.Delete))`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new LogWriter(path, new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read | FileShare.Delete))`
- `System.IO.Directory.CreateDirectory(string)`；输入表达式：`Directory.CreateDirectory(Path.GetDirectoryName(path)!)`；返回值紧邻使用处：`ExpressionStatementSyntax: Directory.CreateDirectory(Path.GetDirectoryName(path)!);`
- `System.IO.FileStream.FileStream(string, System.IO.FileMode, System.IO.FileAccess, System.IO.FileShare)`；输入表达式：`new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read | FileShare.Delete)`；返回值紧邻使用处：`ArgumentSyntax: new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read | FileShare.Delete)`
- `System.IO.Path.GetDirectoryName(string?)`；输入表达式：`Path.GetDirectoryName(path)`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: Path.GetDirectoryName(path)!`

**赋值（含属性/字段和局部值）：**

- `LogWriters[name]` = `opened`

<a id="symbol-db4761c83d3e"></a>

## `Append(System.IO.FileStream, string) — static void Append(FileStream output, string value)`

来源：源码第 141 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.AppendLog(string, string)`](LogStorage.cs.md#symbol-fff9b7250296)

**调用：** `System.IO.FileStream.Flush()`；`System.IO.FileStream.SetLength(long)`；`System.IO.FileStream.Write(System.ReadOnlySpan<byte>)`；`System.Text.Encoding.GetBytes(string)`

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `System.IO.FileStream.Flush()`；输入表达式：`output.Flush()`；返回值紧邻使用处：`ExpressionStatementSyntax: output.Flush();`
- `System.IO.FileStream.SetLength(long)`；输入表达式：`output.SetLength(start)`；返回值紧邻使用处：`ExpressionStatementSyntax: output.SetLength(start);`
- `System.IO.FileStream.Write(System.ReadOnlySpan<byte>)`；输入表达式：`output.Write(bytes)`；返回值紧邻使用处：`ExpressionStatementSyntax: output.Write(bytes);`
- `System.Text.Encoding.GetBytes(string)`；输入表达式：`Encoding.UTF8.GetBytes(value + "\n")`；返回值紧邻使用处：`EqualsValueClauseSyntax: = Encoding.UTF8.GetBytes(value + "\n")`

**赋值（含属性/字段和局部值）：**

- `output.Position` = `start`

<a id="symbol-8e704b8bed92"></a>

## `NationalSpire.Diagnostics.WriteLog(string, string) — private static void WriteLog(string name, string line)`

来源：源码第 154 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.Record(string, object)`](Diagnostics.cs.md#symbol-1b5632793cd0)；[`NationalSpire.Diagnostics.RecordEvent(string, string, string, object)`](EventDiagnostics.cs.md#symbol-4f71ceb40a6e)；[`NationalSpire.Diagnostics.RecordMatch(NationalSpire.Coop.CoopWorld, string, object?, bool)`](MatchDiagnostics.cs.md#symbol-2f83ebe4626e)

**调用：** [`NationalSpire.Diagnostics.TrimFailedQueue(string, System.Collections.Generic.Queue<NationalSpire.Diagnostics.PendingLog>)`](LogStorage.cs.md#symbol-b2f791a0c6b0)；[`NationalSpire.ScopedDataFiles.IsScoped(string)`](ScopedDataFiles.cs.md#symbol-04f8777f4e7e)；`NationalSpire.Diagnostics.PendingLog.PendingLog(string, string, int)`；`System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；`System.Collections.Generic.HashSet<T>.Contains(T)`；`System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>.GetValueOrDefault<TKey, TValue>(TKey)`；`System.Collections.Generic.Queue<T>.Enqueue(T)`；`System.Collections.Generic.Queue<T>.Queue()`；`System.IO.Path.Combine(string, string)`；`System.Text.Encoding.GetByteCount(string)`；`System.Threading.Monitor.IsEntered(object)`；`System.Threading.Monitor.Wait(object)`；`System.Threading.Tasks.Task.Run(System.Func<System.Threading.Tasks.Task?>)`

**字段、属性、事件及方法组引用：** `NationalSpire.Diagnostics._directory`；`NationalSpire.Diagnostics._logWorker`；`NationalSpire.Diagnostics.FailedLogWrites`；`NationalSpire.Diagnostics.Gate`；`NationalSpire.Diagnostics.LogDisk`；`NationalSpire.Diagnostics.PendingBytes`；`NationalSpire.Diagnostics.PendingLimit`；`NationalSpire.Diagnostics.PendingLogs`；`NationalSpire.Diagnostics.TrimFailedQueue(string, System.Collections.Generic.Queue<NationalSpire.Diagnostics.PendingLog>)`；`NationalSpire.Diagnostics.WritePendingLogs()`；`NationalSpire.ScopedDataFiles.Enabled`；`NationalSpire.ScopedDataFiles.IsScoped(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.Diagnostics.PendingLog.PendingLog(string, string, int)`；输入表达式：`new(path, line, bytes)`；返回值紧邻使用处：`ArgumentSyntax: new(path, line, bytes)`
- `NationalSpire.Diagnostics.TrimFailedQueue(string, System.Collections.Generic.Queue<NationalSpire.Diagnostics.PendingLog>)`；输入表达式：`TrimFailedQueue(name, pending)`；返回值紧邻使用处：`ExpressionStatementSyntax: TrimFailedQueue(name, pending);`
- `NationalSpire.ScopedDataFiles.IsScoped(string)`；输入表达式：`ScopedDataFiles.IsScoped(_directory)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !ScopedDataFiles.IsScoped(_directory)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；输入表达式：`PendingLogs.TryGetValue(name, out var pending)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !PendingLogs.TryGetValue(name, out var pending)`
- `System.Collections.Generic.HashSet<T>.Contains(T)`；输入表达式：`FailedLogWrites.Contains(name)`；返回值紧邻使用处：`IfStatementSyntax: if (FailedLogWrites.Contains(name)) TrimFailedQueue(name, pending);`
- `System.Collections.Generic.HashSet<T>.Contains(T)`；输入表达式：`FailedLogWrites.Contains(name)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !FailedLogWrites.Contains(name)`
- `System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>.GetValueOrDefault<TKey, TValue>(TKey)`；输入表达式：`PendingBytes.GetValueOrDefault(name)`；返回值紧邻使用处：`BinaryExpressionSyntax: PendingBytes.GetValueOrDefault(name) + bytes`
- `System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>.GetValueOrDefault<TKey, TValue>(TKey)`；输入表达式：`PendingBytes.GetValueOrDefault(name)`；返回值紧邻使用处：`BinaryExpressionSyntax: PendingBytes.GetValueOrDefault(name) > PendingLimit`
- `System.Collections.Generic.Queue<T>.Enqueue(T)`；输入表达式：`pending.Enqueue(new(path, line, bytes))`；返回值紧邻使用处：`ExpressionStatementSyntax: pending.Enqueue(new(path, line, bytes));`
- `System.Collections.Generic.Queue<T>.Queue()`；输入表达式：`new()`；返回值紧邻使用处：`AssignmentExpressionSyntax: pending = new()`
- `System.IO.Path.Combine(string, string)`；输入表达式：`Path.Combine(_directory, name)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = Path.Combine(_directory, name)`
- `System.Text.Encoding.GetByteCount(string)`；输入表达式：`Encoding.UTF8.GetByteCount(line)`；返回值紧邻使用处：`BinaryExpressionSyntax: Encoding.UTF8.GetByteCount(line) + 1`
- `System.Threading.Monitor.IsEntered(object)`；输入表达式：`Monitor.IsEntered(LogDisk)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !Monitor.IsEntered(LogDisk)`
- `System.Threading.Monitor.Wait(object)`；输入表达式：`Monitor.Wait(Gate)`；返回值紧邻使用处：`ExpressionStatementSyntax: Monitor.Wait(Gate);`
- `System.Threading.Tasks.Task.Run(System.Func<System.Threading.Tasks.Task?>)`；输入表达式：`Task.Run(WritePendingLogs)`；返回值紧邻使用处：`AssignmentExpressionSyntax: _logWorker ??= Task.Run(WritePendingLogs)`

**赋值（含属性/字段和局部值）：**

- `_logWorker` ??= `Task.Run(WritePendingLogs)`
- `pending` = `new()`
- `PendingBytes[name]` = `PendingBytes.GetValueOrDefault(name) + bytes`
- `PendingLogs[name]` = `pending = new()`

<a id="symbol-1f8ffa8ea47e"></a>

## `NationalSpire.Diagnostics.WritePendingLogs() — private static async Task WritePendingLogs()`

来源：源码第 173 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** [`NationalSpire.Diagnostics.FlushPendingLogs()`](LogStorage.cs.md#symbol-8a2241590a0a)；`System.Threading.Tasks.Task.ConfigureAwait(bool)`；`System.Threading.Tasks.Task.Delay(int)`

**字段、属性、事件及方法组引用：** `NationalSpire.Diagnostics._logWorker`；`NationalSpire.Diagnostics.FlushPendingLogs()`；`NationalSpire.Diagnostics.Gate`；`NationalSpire.Diagnostics.LogDisk`；`NationalSpire.Diagnostics.PendingLogs`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.Diagnostics.FlushPendingLogs()`；输入表达式：`FlushPendingLogs()`；返回值紧邻使用处：`AssignmentExpressionSyntax: complete = FlushPendingLogs()`
- `System.Threading.Tasks.Task.ConfigureAwait(bool)`；输入表达式：`Task.Delay(1000).ConfigureAwait(false)`；返回值紧邻使用处：`AwaitExpressionSyntax: await Task.Delay(1000).ConfigureAwait(false)`
- `System.Threading.Tasks.Task.Delay(int)`；输入表达式：`Task.Delay(1000)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Task.Delay(1000).ConfigureAwait`

**赋值（含属性/字段和局部值）：**

- `_logWorker` = `null`
- `complete` = `FlushPendingLogs()`

<a id="symbol-8a2241590a0a"></a>

## `NationalSpire.Diagnostics.FlushPendingLogs() — private static bool FlushPendingLogs()`

来源：源码第 188 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.Configure(string)`](Diagnostics.cs.md#symbol-4dd1cd0d7324)；[`NationalSpire.Diagnostics.FlushLogs()`](Diagnostics.cs.md#symbol-aa9161cccf6a)；[`NationalSpire.Diagnostics.WritePendingLogs()`](LogStorage.cs.md#symbol-1f8ffa8ea47e)

**调用：** [`NationalSpire.Diagnostics.FlushPendingLog(string)`](LogStorage.cs.md#symbol-955e75e42552)

**字段、属性、事件及方法组引用：** `NationalSpire.Diagnostics.FlushPendingLog(string)`；`NationalSpire.Diagnostics.LogNames`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.Diagnostics.FlushPendingLog(string)`；输入表达式：`FlushPendingLog(name)`；返回值紧邻使用处：`AssignmentExpressionSyntax: complete &= FlushPendingLog(name)`

**赋值（含属性/字段和局部值）：**

- `complete` &= `FlushPendingLog(name)`

<a id="symbol-955e75e42552"></a>

## `NationalSpire.Diagnostics.FlushPendingLog(string) — private static bool FlushPendingLog(string name)`

来源：源码第 195 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.FlushPendingLogs()`](LogStorage.cs.md#symbol-8a2241590a0a)；[`NationalSpire.Diagnostics.ReadLogs(string)`](LogStorage.cs.md#symbol-a180c6c02b7d)

**调用：** [`NationalSpire.Diagnostics.AppendLog(string, string)`](LogStorage.cs.md#symbol-fff9b7250296)；[`NationalSpire.Diagnostics.Redact(string)`](Diagnostics.cs.md#symbol-f014e01c492a)；[`NationalSpire.Diagnostics.TrimFailedQueue(string, System.Collections.Generic.Queue<NationalSpire.Diagnostics.PendingLog>)`](LogStorage.cs.md#symbol-b2f791a0c6b0)；[`NationalSpire.ScopedDataFiles.BeginUpdate(string)`](ScopedDataFiles.cs.md#symbol-e1d6264ea2bd)；[`NationalSpire.ScopedDataFiles.LogLength(string)`](ScopedDataFiles.cs.md#symbol-b7b7fb236ce4)；`NationalSpire.Diagnostics.LogMeasure.LogMeasure(NationalSpire.Diagnostics.LogWork, string)`；`System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey, out TValue)`；`System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；`System.Collections.Generic.HashSet<T>.Add(T)`；`System.Collections.Generic.HashSet<T>.Remove(T)`；`System.Collections.Generic.IEnumerable<TSource>.Sum<TSource>(System.Func<TSource, long>)`；`System.Collections.Generic.Queue<T>.Dequeue()`；`System.Collections.Generic.Queue<T>.Enqueue(T)`；`System.Collections.Generic.Queue<T>.TryPeek(out T)`；`System.Exception.ToString()`；`System.Text.StringBuilder.Append(char)`；`System.Text.StringBuilder.Append(string?)`；`System.Text.StringBuilder.StringBuilder()`；`System.Text.StringBuilder.ToString()`；`System.Threading.Monitor.PulseAll(object)`

**字段、属性、事件及方法组引用：** `NationalSpire.Diagnostics._writeError`；`NationalSpire.Diagnostics._writingBytes`；`NationalSpire.Diagnostics._writingRecords`；`NationalSpire.Diagnostics.AppendLog(string, string)`；`NationalSpire.Diagnostics.FailedLogWrites`；`NationalSpire.Diagnostics.Gate`；`NationalSpire.Diagnostics.LogLimit`；`NationalSpire.Diagnostics.LogWork.Write`；`NationalSpire.Diagnostics.PendingBytes`；`NationalSpire.Diagnostics.PendingLog.Bytes`；`NationalSpire.Diagnostics.PendingLog.Line`；`NationalSpire.Diagnostics.PendingLog.Path`；`NationalSpire.Diagnostics.PendingLogs`；`NationalSpire.Diagnostics.Redact(string)`；`NationalSpire.Diagnostics.TrimFailedQueue(string, System.Collections.Generic.Queue<NationalSpire.Diagnostics.PendingLog>)`；`NationalSpire.ScopedDataFiles.BeginUpdate(string)`；`NationalSpire.ScopedDataFiles.LogLength(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.Diagnostics.AppendLog(string, string)`；输入表达式：`AppendLog(first.Path, line)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !AppendLog(first.Path, line)`
- `NationalSpire.Diagnostics.LogMeasure.LogMeasure(NationalSpire.Diagnostics.LogWork, string)`；输入表达式：`new LogMeasure(LogWork.Write, name)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new LogMeasure(LogWork.Write, name)`
- `NationalSpire.Diagnostics.Redact(string)`；输入表达式：`Redact(error.ToString())`；返回值紧邻使用处：`AssignmentExpressionSyntax: _writeError = Redact(error.ToString())`
- `NationalSpire.Diagnostics.TrimFailedQueue(string, System.Collections.Generic.Queue<NationalSpire.Diagnostics.PendingLog>)`；输入表达式：`TrimFailedQueue(name, records)`；返回值紧邻使用处：`ExpressionStatementSyntax: TrimFailedQueue(name, records);`
- `NationalSpire.ScopedDataFiles.BeginUpdate(string)`；输入表达式：`ScopedDataFiles.BeginUpdate(first.Path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = ScopedDataFiles.BeginUpdate(first.Path)`
- `NationalSpire.ScopedDataFiles.LogLength(string)`；输入表达式：`ScopedDataFiles.LogLength(first.Path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = ScopedDataFiles.LogLength(first.Path)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey, out TValue)`；输入表达式：`PendingBytes.Remove(name, out _writingBytes)`；返回值紧邻使用处：`ExpressionStatementSyntax: PendingBytes.Remove(name, out _writingBytes);`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey, out TValue)`；输入表达式：`PendingLogs.Remove(name, out var queued)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !PendingLogs.Remove(name, out var queued)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；输入表达式：`PendingLogs.TryGetValue(name, out var newer)`；返回值紧邻使用处：`IfStatementSyntax: if (PendingLogs.TryGetValue(name, out var newer))                 foreach (var item in newer) records.Enqueue(item);`
- `System.Collections.Generic.HashSet<T>.Add(T)`；输入表达式：`FailedLogWrites.Add(name)`；返回值紧邻使用处：`ExpressionStatementSyntax: FailedLogWrites.Add(name);`
- `System.Collections.Generic.HashSet<T>.Remove(T)`；输入表达式：`FailedLogWrites.Remove(name)`；返回值紧邻使用处：`ExpressionStatementSyntax: FailedLogWrites.Remove(name);`
- `System.Collections.Generic.IEnumerable<TSource>.Sum<TSource>(System.Func<TSource, long>)`；输入表达式：`records.Sum(r => (long)r.Bytes)`；返回值紧邻使用处：`AssignmentExpressionSyntax: PendingBytes[name] = records.Sum(r => (long)r.Bytes)`
- `System.Collections.Generic.Queue<T>.Dequeue()`；输入表达式：`records.Dequeue()`；返回值紧邻使用处：`ExpressionStatementSyntax: records.Dequeue();`
- `System.Collections.Generic.Queue<T>.Enqueue(T)`；输入表达式：`records.Enqueue(item)`；返回值紧邻使用处：`ExpressionStatementSyntax: records.Enqueue(item);`
- `System.Collections.Generic.Queue<T>.TryPeek(out T)`；输入表达式：`records.TryPeek(out var first)`；返回值紧邻使用处：`WhileStatementSyntax: while (records.TryPeek(out var first))             {                 using var writing = new LogMeasure(LogWork.Write, name);                 int count = 1;                 string line = first.Line;                 using var update = ScopedDataFiles.BeginUpdate(first.Path);                 if (update != null && records.Count > 1)                 {                     long length = ScopedDataFiles.LogLength(first.Path);                     long remaining = LogLimit - (length >= LogLimit ? 0 : length);                     var batch = new StringBuilder();                     count = 0;                     foreach (var record in records)                     {                         if (record.Path != first.Path) break;                         if (count > 0) batch.Append('\n');                         batch.Append(record.Line);                         count++;                         remaining -= record.Bytes;                         if (remaining <= 0) break;                     }                     line = batch.ToString();                 }                 if (!AppendLog(first.Path, line)) break;                 while (count-- > 0) records.Dequeue();             }`
- `System.Exception.ToString()`；输入表达式：`error.ToString()`；返回值紧邻使用处：`ArgumentSyntax: error.ToString()`
- `System.Text.StringBuilder.Append(char)`；输入表达式：`batch.Append('\n')`；返回值紧邻使用处：`ExpressionStatementSyntax: batch.Append('\n');`
- `System.Text.StringBuilder.Append(string?)`；输入表达式：`batch.Append(record.Line)`；返回值紧邻使用处：`ExpressionStatementSyntax: batch.Append(record.Line);`
- `System.Text.StringBuilder.StringBuilder()`；输入表达式：`new StringBuilder()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new StringBuilder()`
- `System.Text.StringBuilder.ToString()`；输入表达式：`batch.ToString()`；返回值紧邻使用处：`AssignmentExpressionSyntax: line = batch.ToString()`
- `System.Threading.Monitor.PulseAll(object)`；输入表达式：`Monitor.PulseAll(Gate)`；返回值紧邻使用处：`ExpressionStatementSyntax: Monitor.PulseAll(Gate);`

**赋值（含属性/字段和局部值）：**

- `_writeError` = `Redact(error.ToString())`
- `_writingBytes` = `0`
- `_writingRecords` = `0`
- `_writingRecords` = `queued.Count`
- `count` = `0`
- `line` = `batch.ToString()`
- `PendingBytes[name]` = `records.Sum(r => (long)r.Bytes)`
- `PendingLogs[name]` = `records`
- `records` = `queued`
- `remaining` -= `record.Bytes`

<a id="symbol-b2f791a0c6b0"></a>

## `NationalSpire.Diagnostics.TrimFailedQueue(string, System.Collections.Generic.Queue<NationalSpire.Diagnostics.PendingLog>) — private static void TrimFailedQueue(string name, Queue<PendingLog> records)`

来源：源码第 252 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.FlushPendingLog(string)`](LogStorage.cs.md#symbol-955e75e42552)；[`NationalSpire.Diagnostics.WriteLog(string, string)`](LogStorage.cs.md#symbol-8e704b8bed92)

**调用：** `System.Collections.Generic.Queue<T>.Dequeue()`

**字段、属性、事件及方法组引用：** `NationalSpire.Diagnostics._expiredPendingRecords`；`NationalSpire.Diagnostics.PendingBytes`；`NationalSpire.Diagnostics.PendingLimit`；`NationalSpire.Diagnostics.PendingLog.Bytes`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `System.Collections.Generic.Queue<T>.Dequeue()`；输入表达式：`records.Dequeue()`；返回值紧邻使用处：`MemberAccessExpressionSyntax: records.Dequeue().Bytes`

**赋值（含属性/字段和局部值）：**

- `PendingBytes[name]` -= `records.Dequeue().Bytes`

<a id="symbol-a180c6c02b7d"></a>

## `NationalSpire.Diagnostics.ReadLogs(string) — private static IEnumerable<KeyValuePair<string, string>> ReadLogs(string name)`

来源：源码第 258 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.ErrorDetail(string)`](ErrorDiagnostics.cs.md#symbol-1825d5559456)；[`NationalSpire.Diagnostics.ReadEventRecords()`](EventDiagnostics.cs.md#symbol-40b02ea907c8)；[`NationalSpire.Diagnostics.ReadMatchTraces(string?)`](MatchDiagnostics.cs.md#symbol-98c47503da5b)

**调用：** [`NationalSpire.Diagnostics.FlushPendingLog(string)`](LogStorage.cs.md#symbol-955e75e42552)；[`NationalSpire.Diagnostics.LogFiles(string, string)`](LogStorage.cs.md#symbol-f84080f52bcb)；[`NationalSpire.Diagnostics.OpenTraceSnapshot(string, out long)`](MatchDiagnostics.cs.md#symbol-8f11b54b7a73)；[`NationalSpire.Diagnostics.Redact(string)`](Diagnostics.cs.md#symbol-f014e01c492a)；`NationalSpire.Diagnostics.TraceSnapshot.TraceSnapshot(System.IO.Stream, long)`；`string.Join<T>(char, System.Collections.Generic.IEnumerable<T>)`；`System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；`System.Collections.Generic.IEnumerable<TSource>.Reverse<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；`System.Collections.Generic.KeyValuePair<TKey, TValue>.KeyValuePair(TKey, TValue)`；`System.Collections.Generic.List<T>.Add(T)`；`System.Collections.Generic.List<T>.List()`；`System.Exception.ToString()`；`System.IO.Path.GetDirectoryName(string?)`；`System.IO.Path.GetFileName(string?)`；`System.IO.Stream.Dispose()`；`System.IO.StreamReader.ReadToEnd()`；`System.IO.StreamReader.StreamReader(System.IO.Stream, System.Text.Encoding?, bool, int, bool)`

**字段、属性、事件及方法组引用：** `(string Name, NationalSpire.Diagnostics.TraceSnapshot Stream).Name`；`(string Name, NationalSpire.Diagnostics.TraceSnapshot Stream).Stream`；`NationalSpire.Diagnostics._directory`；`NationalSpire.Diagnostics._writeError`；`NationalSpire.Diagnostics.FlushPendingLog(string)`；`NationalSpire.Diagnostics.Gate`；`NationalSpire.Diagnostics.LogDisk`；`NationalSpire.Diagnostics.LogFiles(string, string)`；`NationalSpire.Diagnostics.OpenTraceSnapshot(string, out long)`；`NationalSpire.Diagnostics.PendingLog.Line`；`NationalSpire.Diagnostics.PendingLog.Path`；`NationalSpire.Diagnostics.PendingLogs`；`NationalSpire.Diagnostics.Redact(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.Diagnostics.FlushPendingLog(string)`；输入表达式：`FlushPendingLog(name)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = FlushPendingLog(name)`
- `NationalSpire.Diagnostics.LogFiles(string, string)`；输入表达式：`LogFiles(directory, name)`；返回值紧邻使用处：`ParenthesizedExpressionSyntax: (LogFiles(directory, name))`
- `NationalSpire.Diagnostics.OpenTraceSnapshot(string, out long)`；输入表达式：`OpenTraceSnapshot(file, out long length)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = OpenTraceSnapshot(file, out long length)`
- `NationalSpire.Diagnostics.Redact(string)`；输入表达式：`Redact(error.ToString())`；返回值紧邻使用处：`AssignmentExpressionSyntax: _writeError = Redact(error.ToString())`
- `NationalSpire.Diagnostics.TraceSnapshot.TraceSnapshot(System.IO.Stream, long)`；输入表达式：`new(input, length)`；返回值紧邻使用处：`ArgumentSyntax: new(input, length)`
- `string.Join<T>(char, System.Collections.Generic.IEnumerable<T>)`；输入表达式：`string.Join('\n', queue.Where(p => Path.GetDirectoryName(p.Path) == directory).Select(p => p.Line))`；返回值紧邻使用处：`ConditionalExpressionSyntax: !written && PendingLogs.TryGetValue(name, out var queue)                 ? string.Join('\n', queue.Where(p => Path.GetDirectoryName(p.Path) == directory).Select(p => p.Line)) : ""`
- `System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；输入表达式：`PendingLogs.TryGetValue(name, out var queue)`；返回值紧邻使用处：`BinaryExpressionSyntax: !written && PendingLogs.TryGetValue(name, out var queue)`
- `System.Collections.Generic.IEnumerable<TSource>.Reverse<TSource>()`；输入表达式：`(LogFiles(directory, name)).Reverse()`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (var file in (LogFiles(directory, name)).Reverse())                     try { var input = OpenTraceSnapshot(file, out long length); snapshots.Add((Path.GetFileName(file), new(input, length))); }                     catch (Exception error) { _writeError = Redact(error.ToString()); }`
- `System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；输入表达式：`queue.Where(p => Path.GetDirectoryName(p.Path) == directory).Select(p => p.Line)`；返回值紧邻使用处：`ArgumentSyntax: queue.Where(p => Path.GetDirectoryName(p.Path) == directory).Select(p => p.Line)`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`queue.Where(p => Path.GetDirectoryName(p.Path) == directory)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: queue.Where(p => Path.GetDirectoryName(p.Path) == directory).Select`
- `System.Collections.Generic.KeyValuePair<TKey, TValue>.KeyValuePair(TKey, TValue)`；输入表达式：`new(item.Name, text)`；返回值紧邻使用处：`YieldStatementSyntax: yield return new(item.Name, text);`
- `System.Collections.Generic.KeyValuePair<TKey, TValue>.KeyValuePair(TKey, TValue)`；输入表达式：`new(name + ".pending", pending)`；返回值紧邻使用处：`YieldStatementSyntax: yield return new(name + ".pending", pending);`
- `System.Collections.Generic.List<T>.Add(T)`；输入表达式：`snapshots.Add((Path.GetFileName(file), new(input, length)))`；返回值紧邻使用处：`ExpressionStatementSyntax: snapshots.Add((Path.GetFileName(file), new(input, length)));`
- `System.Collections.Generic.List<T>.List()`；输入表达式：`new List<(string Name, TraceSnapshot Stream)>()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new List<(string Name, TraceSnapshot Stream)>()`
- `System.Exception.ToString()`；输入表达式：`error.ToString()`；返回值紧邻使用处：`ArgumentSyntax: error.ToString()`
- `System.IO.Path.GetDirectoryName(string?)`；输入表达式：`Path.GetDirectoryName(p.Path)`；返回值紧邻使用处：`BinaryExpressionSyntax: Path.GetDirectoryName(p.Path) == directory`
- `System.IO.Path.GetFileName(string?)`；输入表达式：`Path.GetFileName(file)`；返回值紧邻使用处：`ArgumentSyntax: Path.GetFileName(file)`
- `System.IO.Stream.Dispose()`；输入表达式：`item.Stream.Dispose()`；返回值紧邻使用处：`ExpressionStatementSyntax: item.Stream.Dispose();`
- `System.IO.StreamReader.ReadToEnd()`；输入表达式：`reader.ReadToEnd()`；返回值紧邻使用处：`AssignmentExpressionSyntax: text = reader.ReadToEnd()`
- `System.IO.StreamReader.StreamReader(System.IO.Stream, System.Text.Encoding?, bool, int, bool)`；输入表达式：`new StreamReader(item.Stream, Encoding.UTF8, true, leaveOpen: true)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new StreamReader(item.Stream, Encoding.UTF8, true, leaveOpen: true)`

**赋值（含属性/字段和局部值）：**

- `_writeError` = `Redact(error.ToString())`
- `directory` = `_directory`
- `pending` = `!written && PendingLogs.TryGetValue(name, out var queue)                 ? string.Join('\n', queue.Where(p => Path.GetDirectoryName(p.Path) == directory).Select(p => p.Line)) : ""`
- `text` = `reader.ReadToEnd()`
