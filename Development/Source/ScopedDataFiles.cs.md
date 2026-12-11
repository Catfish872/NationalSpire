# ScopedDataFiles.cs

[返回文件依赖索引](../SOURCE_MAP.md)

源码 SHA-256：`1BC24B3E6D67516BB4E2DFFC7AD6558333F9141320369EE95DC1EF16AF066F96`。来源：[源码](../../ScopedDataFiles.cs)。匿名函数计入所属成员，局部函数单列；静态调用没有表达执行条件和先后次序。属性可能有副作用。

## 类型与字段

类型：`NationalSpire.ScopedDataFiles`、`NationalSpire.ScopedDataFiles.Item`、`NationalSpire.ScopedDataFiles.Lease`。

字段、事件及初始值（源码原样）：

```csharp
private static readonly object RegistryLock = new();
private static readonly Dictionary<string, Lazy<ScopedDataFiles?>> Areas = new(StringComparer.OrdinalIgnoreCase);
private readonly Mutex gate;
private readonly EventWaitHandle? shared;
private int depth;
private readonly ModStorage store;
private readonly string root, folder, catalog;
private Dictionary<string, Item> files = new(StringComparer.OrdinalIgnoreCase);
private readonly Dictionary<string,long> logLengths = new();
```

<a id="symbol-5b30d94fc114"></a>

## `NationalSpire.ScopedDataFiles.ScopedDataFiles(string, string, System.Func<string, bool>?) — private ScopedDataFiles(string path, string area, Func<string, bool>? include)`

来源：源码第 25 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.ScopedDataFiles.Register(string, string, System.Func<string, bool>?)`](ScopedDataFiles.cs.md#symbol-5082eafda457)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`](ScopedDataFiles.cs.md#symbol-d3fdfaeb5dc9)；[`NationalSpire.ScopedDataFiles.LegacyFiles(string, System.Func<string, bool>?)`](ScopedDataFiles.cs.md#symbol-9d60f20e0243)；[`NationalSpire.ScopedDataFiles.NewIndex()`](ScopedDataFiles.cs.md#symbol-f132e4a4d8f4)；[`NationalSpire.ScopedDataFiles.Put(string, byte[], System.DateTime)`](ScopedDataFiles.cs.md#symbol-40118e6f1915)；[`NationalSpire.ScopedDataFiles.Relative(string)`](ScopedDataFiles.cs.md#symbol-56e4822be5c1)；`MegaCrit.Sts2.Core.Modding.ModStorage.Delete(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.List(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.ReadBytes(string)`；`string.TrimEnd(char)`；`System.Collections.Generic.Dictionary<TKey, TValue>.Dictionary(System.Collections.Generic.IDictionary<TKey, TValue>, System.Collections.Generic.IEqualityComparer<TKey>?)`；`System.Collections.Generic.HashSet<T>.Contains(T)`；`System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；`System.Collections.Generic.IEnumerable<TSource>.ToHashSet<TSource>()`；`System.Convert.ToHexString(byte[])`；`System.Guid.TryParseExact(string?, string?, out System.Guid)`；`System.IO.File.GetLastWriteTimeUtc(string)`；`System.IO.File.ReadAllBytes(string)`；`System.IO.InvalidDataException.InvalidDataException(string?)`；`System.IO.IOException.IOException(string?)`；`System.IO.Path.GetFileName(string?)`；`System.IO.Path.GetFileNameWithoutExtension(string?)`；`System.OperatingSystem.IsWindows()`；`System.Security.Cryptography.SHA256.HashData(byte[])`；`System.Span<T>.SequenceEqual<T>(System.ReadOnlySpan<T>)`；`System.Text.Encoding.GetBytes(string)`；`System.Text.Json.JsonSerializer.Deserialize<TValue>(System.ReadOnlySpan<byte>, System.Text.Json.JsonSerializerOptions?)`；`System.Threading.EventWaitHandle.EventWaitHandle(bool, System.Threading.EventResetMode, string?, out bool)`；`System.Threading.EventWaitHandle.Set()`；`System.Threading.Mutex.Mutex(bool, string?)`；`T[]?.AsSpan<T>()`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.catalog`；`NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`；`NationalSpire.ScopedDataFiles.files`；`NationalSpire.ScopedDataFiles.folder`；`NationalSpire.ScopedDataFiles.gate`；`NationalSpire.ScopedDataFiles.Item.File`；`NationalSpire.ScopedDataFiles.LegacyFiles(string, System.Func<string, bool>?)`；`NationalSpire.ScopedDataFiles.NewIndex()`；`NationalSpire.ScopedDataFiles.Put(string, byte[], System.DateTime)`；`NationalSpire.ScopedDataFiles.Relative(string)`；`NationalSpire.ScopedDataFiles.root`；`NationalSpire.ScopedDataFiles.shared`；`NationalSpire.ScopedDataFiles.store`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.Delete(string)`；输入表达式：`store.Delete(entry)`；返回值紧邻使用处：`ExpressionStatementSyntax: store.Delete(entry);`
- `MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；输入表达式：`store.Exists(catalog)`；返回值紧邻使用处：`IfStatementSyntax: if (store.Exists(catalog))          {              var json = store.ReadBytes(catalog) ?? throw new IOException("无法读取资料清单 " + catalog);              files = new(JsonSerializer.Deserialize<Dictionary<string, Item>>(json) ?? throw new InvalidDataException(catalog), StringComparer.OrdinalIgnoreCase);          }          else          {              var pending = NewIndex();              foreach (var file in LegacyFiles(path, include))              {                  var bytes = File.ReadAllBytes(file);                  var entry = Put(file, bytes, File.GetLastWriteTimeUtc(file));                  if (store.ReadBytes(entry.File) is not {} copied || !bytes.AsSpan().SequenceEqual(copied))                      throw new IOException("旧资料复制校验失败：" + Path.GetFileName(file));                  pending[Relative(file)] = entry;              }              Commit(pending);          }`
- `MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`；输入表达式：`ModStorage.For("NationalSpire")`；返回值紧邻使用处：`AssignmentExpressionSyntax: store = ModStorage.For("NationalSpire")`
- `MegaCrit.Sts2.Core.Modding.ModStorage.List(string)`；输入表达式：`store.List(folder.TrimEnd('/'))`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (string entry in store.List(folder.TrimEnd('/')))              if (entry != catalog && !referenced.Contains(entry) && Guid.TryParseExact(Path.GetFileNameWithoutExtension(entry), "N", out _))                  store.Delete(entry);`
- `MegaCrit.Sts2.Core.Modding.ModStorage.ReadBytes(string)`；输入表达式：`store.ReadBytes(catalog)`；返回值紧邻使用处：`BinaryExpressionSyntax: store.ReadBytes(catalog) ?? throw new IOException("无法读取资料清单 " + catalog)`
- `MegaCrit.Sts2.Core.Modding.ModStorage.ReadBytes(string)`；输入表达式：`store.ReadBytes(entry.File)`；返回值紧邻使用处：`IsPatternExpressionSyntax: store.ReadBytes(entry.File) is not {} copied`
- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`Access(refresh: false)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = Access(refresh: false)`
- `NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`；输入表达式：`Commit(pending)`；返回值紧邻使用处：`ExpressionStatementSyntax: Commit(pending);`
- `NationalSpire.ScopedDataFiles.LegacyFiles(string, System.Func<string, bool>?)`；输入表达式：`LegacyFiles(path, include)`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (var file in LegacyFiles(path, include))              {                  var bytes = File.ReadAllBytes(file);                  var entry = Put(file, bytes, File.GetLastWriteTimeUtc(file));                  if (store.ReadBytes(entry.File) is not {} copied || !bytes.AsSpan().SequenceEqual(copied))                      throw new IOException("旧资料复制校验失败：" + Path.GetFileName(file));                  pending[Relative(file)] = entry;              }`
- `NationalSpire.ScopedDataFiles.NewIndex()`；输入表达式：`NewIndex()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = NewIndex()`
- `NationalSpire.ScopedDataFiles.Put(string, byte[], System.DateTime)`；输入表达式：`Put(file, bytes, File.GetLastWriteTimeUtc(file))`；返回值紧邻使用处：`EqualsValueClauseSyntax: = Put(file, bytes, File.GetLastWriteTimeUtc(file))`
- `NationalSpire.ScopedDataFiles.Relative(string)`；输入表达式：`Relative(file)`；返回值紧邻使用处：`ArgumentSyntax: Relative(file)`
- `string.TrimEnd(char)`；输入表达式：`folder.TrimEnd('/')`；返回值紧邻使用处：`ArgumentSyntax: folder.TrimEnd('/')`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Dictionary(System.Collections.Generic.IDictionary<TKey, TValue>, System.Collections.Generic.IEqualityComparer<TKey>?)`；输入表达式：`new(JsonSerializer.Deserialize<Dictionary<string, Item>>(json) ?? throw new InvalidDataException(catalog), StringComparer.OrdinalIgnoreCase)`；返回值紧邻使用处：`AssignmentExpressionSyntax: files = new(JsonSerializer.Deserialize<Dictionary<string, Item>>(json) ?? throw new InvalidDataException(catalog), StringComparer.OrdinalIgnoreCase)`
- `System.Collections.Generic.HashSet<T>.Contains(T)`；输入表达式：`referenced.Contains(entry)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !referenced.Contains(entry)`
- `System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；输入表达式：`files.Values.Select(e => e.File)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: files.Values.Select(e => e.File).ToHashSet`
- `System.Collections.Generic.IEnumerable<TSource>.ToHashSet<TSource>()`；输入表达式：`files.Values.Select(e => e.File).ToHashSet()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = files.Values.Select(e => e.File).ToHashSet()`
- `System.Convert.ToHexString(byte[])`；输入表达式：`Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path)))`；返回值紧邻使用处：`BinaryExpressionSyntax: "NationalSpire." + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path)))`
- `System.Guid.TryParseExact(string?, string?, out System.Guid)`；输入表达式：`Guid.TryParseExact(Path.GetFileNameWithoutExtension(entry), "N", out _)`；返回值紧邻使用处：`BinaryExpressionSyntax: entry != catalog && !referenced.Contains(entry) && Guid.TryParseExact(Path.GetFileNameWithoutExtension(entry), "N", out _)`
- `System.IO.File.GetLastWriteTimeUtc(string)`；输入表达式：`File.GetLastWriteTimeUtc(file)`；返回值紧邻使用处：`ArgumentSyntax: File.GetLastWriteTimeUtc(file)`
- `System.IO.File.ReadAllBytes(string)`；输入表达式：`File.ReadAllBytes(file)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = File.ReadAllBytes(file)`
- `System.IO.InvalidDataException.InvalidDataException(string?)`；输入表达式：`new InvalidDataException(catalog)`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new InvalidDataException(catalog)`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("旧资料复制校验失败：" + Path.GetFileName(file))`；返回值紧邻使用处：`ThrowStatementSyntax: throw new IOException("旧资料复制校验失败：" + Path.GetFileName(file));`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("无法读取资料清单 " + catalog)`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new IOException("无法读取资料清单 " + catalog)`
- `System.IO.Path.GetFileName(string?)`；输入表达式：`Path.GetFileName(file)`；返回值紧邻使用处：`BinaryExpressionSyntax: "旧资料复制校验失败：" + Path.GetFileName(file)`
- `System.IO.Path.GetFileNameWithoutExtension(string?)`；输入表达式：`Path.GetFileNameWithoutExtension(entry)`；返回值紧邻使用处：`ArgumentSyntax: Path.GetFileNameWithoutExtension(entry)`
- `System.OperatingSystem.IsWindows()`；输入表达式：`OperatingSystem.IsWindows()`；返回值紧邻使用处：`IfStatementSyntax: if (OperatingSystem.IsWindows())          {              shared = new EventWaitHandle(false, EventResetMode.ManualReset, lockName + ".Shared", out bool first);              if (!first) shared.Set();          }`
- `System.Security.Cryptography.SHA256.HashData(byte[])`；输入表达式：`SHA256.HashData(Encoding.UTF8.GetBytes(path))`；返回值紧邻使用处：`ArgumentSyntax: SHA256.HashData(Encoding.UTF8.GetBytes(path))`
- `System.Span<T>.SequenceEqual<T>(System.ReadOnlySpan<T>)`；输入表达式：`bytes.AsSpan().SequenceEqual(copied)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !bytes.AsSpan().SequenceEqual(copied)`
- `System.Text.Encoding.GetBytes(string)`；输入表达式：`Encoding.UTF8.GetBytes(path)`；返回值紧邻使用处：`ArgumentSyntax: Encoding.UTF8.GetBytes(path)`
- `System.Text.Json.JsonSerializer.Deserialize<TValue>(System.ReadOnlySpan<byte>, System.Text.Json.JsonSerializerOptions?)`；输入表达式：`JsonSerializer.Deserialize<Dictionary<string, Item>>(json)`；返回值紧邻使用处：`BinaryExpressionSyntax: JsonSerializer.Deserialize<Dictionary<string, Item>>(json) ?? throw new InvalidDataException(catalog)`
- `System.Threading.EventWaitHandle.EventWaitHandle(bool, System.Threading.EventResetMode, string?, out bool)`；输入表达式：`new EventWaitHandle(false, EventResetMode.ManualReset, lockName + ".Shared", out bool first)`；返回值紧邻使用处：`AssignmentExpressionSyntax: shared = new EventWaitHandle(false, EventResetMode.ManualReset, lockName + ".Shared", out bool first)`
- `System.Threading.EventWaitHandle.Set()`；输入表达式：`shared.Set()`；返回值紧邻使用处：`ExpressionStatementSyntax: shared.Set();`
- `System.Threading.Mutex.Mutex(bool, string?)`；输入表达式：`new Mutex(false, lockName)`；返回值紧邻使用处：`AssignmentExpressionSyntax: gate = new Mutex(false, lockName)`
- `T[]?.AsSpan<T>()`；输入表达式：`bytes.AsSpan()`；返回值紧邻使用处：`MemberAccessExpressionSyntax: bytes.AsSpan().SequenceEqual`

**赋值（含属性/字段和局部值）：**

- `catalog` = `folder + "files.json"`
- `files` = `new(JsonSerializer.Deserialize<Dictionary<string, Item>>(json) ?? throw new InvalidDataException(catalog), StringComparer.OrdinalIgnoreCase)`
- `folder` = `"data/" + area + "/"`
- `gate` = `new Mutex(false, lockName)`
- `pending[Relative(file)]` = `entry`
- `root` = `path`
- `shared` = `new EventWaitHandle(false, EventResetMode.ManualReset, lockName + ".Shared", out bool first)`
- `store` = `ModStorage.For("NationalSpire")`

<a id="symbol-6a57e23b06b3"></a>

## `NationalSpire.ScopedDataFiles.Lease.Dispose() — public void Dispose()`

来源：源码第 68 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)

**调用：** `System.Threading.Mutex.ReleaseMutex()`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.depth`；`NationalSpire.ScopedDataFiles.gate`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `System.Threading.Mutex.ReleaseMutex()`；输入表达式：`area.gate.ReleaseMutex()`；返回值紧邻使用处：`ExpressionStatementSyntax: area.gate.ReleaseMutex();`

**赋值（含属性/字段和局部值）：**


<a id="symbol-63fd9c31012a"></a>

## `NationalSpire.ScopedDataFiles.MultipleReaders — private bool MultipleReaders`

来源：源码第 70 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** `System.Threading.WaitHandle.WaitOne(int)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.shared`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `System.Threading.WaitHandle.WaitOne(int)`；输入表达式：`shared.WaitOne(0)`；返回值紧邻使用处：`BinaryExpressionSyntax: shared == null || shared.WaitOne(0)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-1c766133efec"></a>

## `NationalSpire.ScopedDataFiles.Access(bool) — private Lease Access(bool refresh = true)`

来源：源码第 71 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.ScopedDataFiles.AppendLogRecord(string, byte[])`](ScopedDataFiles.cs.md#symbol-87107799e24d)；[`NationalSpire.ScopedDataFiles.BeginUpdate(string)`](ScopedDataFiles.cs.md#symbol-e1d6264ea2bd)；[`NationalSpire.ScopedDataFiles.Delete(string)`](ScopedDataFiles.cs.md#symbol-cc70ac134c17)；[`NationalSpire.ScopedDataFiles.DeleteFolder(string)`](ScopedDataFiles.cs.md#symbol-7ddcddbdb591)；[`NationalSpire.ScopedDataFiles.Exists(string)`](ScopedDataFiles.cs.md#symbol-5c206c49f7e2)；[`NationalSpire.ScopedDataFiles.Folders(string)`](ScopedDataFiles.cs.md#symbol-bbf902b859bb)；[`NationalSpire.ScopedDataFiles.List(string, string, bool)`](ScopedDataFiles.cs.md#symbol-81da952649d0)；[`NationalSpire.ScopedDataFiles.LogLength(string)`](ScopedDataFiles.cs.md#symbol-b7b7fb236ce4)；[`NationalSpire.ScopedDataFiles.MoveFolder(string, string)`](ScopedDataFiles.cs.md#symbol-8c982c0ea54b)；[`NationalSpire.ScopedDataFiles.ReadAllBytes(string)`](ScopedDataFiles.cs.md#symbol-f81b5c502487)；[`NationalSpire.ScopedDataFiles.ScopedDataFiles(string, string, System.Func<string, bool>?)`](ScopedDataFiles.cs.md#symbol-5b30d94fc114)；[`NationalSpire.ScopedDataFiles.Stamp(string)`](ScopedDataFiles.cs.md#symbol-995096e48f68)；[`NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool)`](ScopedDataFiles.cs.md#symbol-f26ffbdd1439)；[`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`](ScopedDataFiles.cs.md#symbol-93aa4c30cbc4)

**调用：** [`NationalSpire.ScopedDataFiles.Lease.Dispose()`](ScopedDataFiles.cs.md#symbol-6a57e23b06b3)；`MegaCrit.Sts2.Core.Modding.ModStorage.ReadBytes(string)`；`NationalSpire.ScopedDataFiles.Lease.Lease(NationalSpire.ScopedDataFiles)`；`System.Collections.Generic.Dictionary<TKey, TValue>.Clear()`；`System.Collections.Generic.Dictionary<TKey, TValue>.Dictionary(System.Collections.Generic.IDictionary<TKey, TValue>, System.Collections.Generic.IEqualityComparer<TKey>?)`；`System.IO.InvalidDataException.InvalidDataException(string?)`；`System.IO.IOException.IOException(string?)`；`System.Text.Json.JsonSerializer.Deserialize<TValue>(System.ReadOnlySpan<byte>, System.Text.Json.JsonSerializerOptions?)`；`System.Threading.WaitHandle.WaitOne()`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.catalog`；`NationalSpire.ScopedDataFiles.depth`；`NationalSpire.ScopedDataFiles.files`；`NationalSpire.ScopedDataFiles.gate`；`NationalSpire.ScopedDataFiles.Lease.Dispose()`；`NationalSpire.ScopedDataFiles.logLengths`；`NationalSpire.ScopedDataFiles.MultipleReaders`；`NationalSpire.ScopedDataFiles.store`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.ReadBytes(string)`；输入表达式：`store.ReadBytes(catalog)`；返回值紧邻使用处：`BinaryExpressionSyntax: store.ReadBytes(catalog) ?? throw new IOException("无法读取资料清单 " + catalog)`
- `NationalSpire.ScopedDataFiles.Lease.Dispose()`；输入表达式：`lease.Dispose()`；返回值紧邻使用处：`ExpressionStatementSyntax: lease.Dispose();`
- `NationalSpire.ScopedDataFiles.Lease.Lease(NationalSpire.ScopedDataFiles)`；输入表达式：`new Lease(this)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new Lease(this)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Clear()`；输入表达式：`logLengths.Clear()`；返回值紧邻使用处：`ExpressionStatementSyntax: logLengths.Clear();`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Dictionary(System.Collections.Generic.IDictionary<TKey, TValue>, System.Collections.Generic.IEqualityComparer<TKey>?)`；输入表达式：`new(JsonSerializer.Deserialize<Dictionary<string, Item>>(json) ?? throw new InvalidDataException(catalog), StringComparer.OrdinalIgnoreCase)`；返回值紧邻使用处：`AssignmentExpressionSyntax: files = new(JsonSerializer.Deserialize<Dictionary<string, Item>>(json) ?? throw new InvalidDataException(catalog), StringComparer.OrdinalIgnoreCase)`
- `System.IO.InvalidDataException.InvalidDataException(string?)`；输入表达式：`new InvalidDataException(catalog)`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new InvalidDataException(catalog)`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("无法读取资料清单 " + catalog)`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new IOException("无法读取资料清单 " + catalog)`
- `System.Text.Json.JsonSerializer.Deserialize<TValue>(System.ReadOnlySpan<byte>, System.Text.Json.JsonSerializerOptions?)`；输入表达式：`JsonSerializer.Deserialize<Dictionary<string, Item>>(json)`；返回值紧邻使用处：`BinaryExpressionSyntax: JsonSerializer.Deserialize<Dictionary<string, Item>>(json) ?? throw new InvalidDataException(catalog)`
- `System.Threading.WaitHandle.WaitOne()`；输入表达式：`gate.WaitOne()`；返回值紧邻使用处：`ExpressionStatementSyntax: gate.WaitOne();`

**赋值（含属性/字段和局部值）：**

- `files` = `new(JsonSerializer.Deserialize<Dictionary<string, Item>>(json) ?? throw new InvalidDataException(catalog), StringComparer.OrdinalIgnoreCase)`

<a id="symbol-e1d6264ea2bd"></a>

## `NationalSpire.ScopedDataFiles.BeginUpdate(string) — internal static IDisposable? BeginUpdate(string path)`

来源：源码第 88 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerStore.Save(NationalSpire.CareerData?)`](CareerStore.cs.md#symbol-ad8f6e4706a1)；[`NationalSpire.Coop.CoopStorage.Save(NationalSpire.Coop.CoopWorld, byte[]?)`](Coop/CoopStorage.cs.md#symbol-a4c240447248)；[`NationalSpire.Diagnostics.FlushPendingLog(string)`](LogStorage.cs.md#symbol-955e75e42552)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.For(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`.Access()`；返回值紧邻使用处：`ConditionalAccessExpressionSyntax: For(path)?.Access()`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`ConditionalAccessExpressionSyntax: For(path)?.Access()`

**赋值（含属性/字段和局部值）：**


<a id="symbol-9d60f20e0243"></a>

## `NationalSpire.ScopedDataFiles.LegacyFiles(string, System.Func<string, bool>?) — private static IEnumerable<string> LegacyFiles(string path, Func<string,bool>? include)`

来源：源码第 90 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.ScopedDataFiles.LegacyFiles(string, System.Func<string, bool>?)`](ScopedDataFiles.cs.md#symbol-9d60f20e0243)；[`NationalSpire.ScopedDataFiles.ScopedDataFiles(string, string, System.Func<string, bool>?)`](ScopedDataFiles.cs.md#symbol-5b30d94fc114)

**调用：** [`NationalSpire.ScopedDataFiles.LegacyFiles(string, System.Func<string, bool>?)`](ScopedDataFiles.cs.md#symbol-9d60f20e0243)；`System.Func<T, TResult>.Invoke(T)`（委托实际目标见流程文档）；`System.IO.Directory.EnumerateFileSystemEntries(string)`；`System.IO.Directory.Exists(string?)`；`System.IO.File.GetAttributes(string)`；`System.IO.IOException.IOException(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.LegacyFiles(string, System.Func<string, bool>?)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.LegacyFiles(string, System.Func<string, bool>?)`；输入表达式：`LegacyFiles(entry, null)`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (var child in LegacyFiles(entry, null)) yield return child;`
- `System.Func<T, TResult>.Invoke(T)`；输入表达式：`include(entry)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !include(entry)`
- `System.IO.Directory.EnumerateFileSystemEntries(string)`；输入表达式：`Directory.EnumerateFileSystemEntries(path)`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (var entry in Directory.EnumerateFileSystemEntries(path))          {              if (include != null && !include(entry)) continue;              var flags = File.GetAttributes(entry);              if ((flags & FileAttributes.ReparsePoint) != 0) throw new IOException("旧资料指向链接：" + entry);              if ((flags & FileAttributes.Directory) == 0) yield return entry;              else foreach (var child in LegacyFiles(entry, null)) yield return child;          }`
- `System.IO.Directory.Exists(string?)`；输入表达式：`Directory.Exists(path)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !Directory.Exists(path)`
- `System.IO.File.GetAttributes(string)`；输入表达式：`File.GetAttributes(entry)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = File.GetAttributes(entry)`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("旧资料指向链接：" + entry)`；返回值紧邻使用处：`ThrowStatementSyntax: throw new IOException("旧资料指向链接：" + entry);`

**赋值（含属性/字段和局部值）：**


<a id="symbol-5082eafda457"></a>

## `NationalSpire.ScopedDataFiles.Register(string, string, System.Func<string, bool>?) — internal static void Register(string path, string area, Func<string,bool>? include = null)`

来源：源码第 103 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.ScopedDataFiles.Initialize()`](ScopedDataFiles.cs.md#symbol-9d48889d93da)；[`NationalSpire.ScopedDataFiles.Profile(string)`](ScopedDataFiles.cs.md#symbol-0a75506a67d1)

**调用：** [`NationalSpire.ScopedDataFiles.ScopedDataFiles(string, string, System.Func<string, bool>?)`](ScopedDataFiles.cs.md#symbol-5b30d94fc114)；`Godot.GD.PushWarning(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`；`System.Collections.Generic.Dictionary<TKey, TValue>.Add(TKey, TValue)`；`System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；`System.IO.Path.GetFullPath(string)`；`System.IO.Path.TrimEndingDirectorySeparator(string)`；`System.Lazy<T>.Lazy(System.Func<T>)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Areas`；`NationalSpire.ScopedDataFiles.RegistryLock`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `Godot.GD.PushWarning(string)`；输入表达式：`GD.PushWarning("资料迁移未完成，继续使用原目录：" + e.Message)`；返回值紧邻使用处：`ExpressionStatementSyntax: GD.PushWarning("资料迁移未完成，继续使用原目录：" + e.Message);`
- `MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；输入表达式：`ModStorage.For("NationalSpire").Exists("data/" + area + "/files.json")`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !ModStorage.For("NationalSpire").Exists("data/" + area + "/files.json")`
- `MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`；输入表达式：`ModStorage.For("NationalSpire")`；返回值紧邻使用处：`MemberAccessExpressionSyntax: ModStorage.For("NationalSpire").Exists`
- `NationalSpire.ScopedDataFiles.ScopedDataFiles(string, string, System.Func<string, bool>?)`；输入表达式：`new ScopedDataFiles(path, area, include)`；返回值紧邻使用处：`ReturnStatementSyntax: return new ScopedDataFiles(path, area, include);`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Add(TKey, TValue)`；输入表达式：`Areas.Add(path, new Lazy<ScopedDataFiles?>(() =>              {                  try { return new ScopedDataFiles(path, area, include); }                  catch (Exception e) when (!ModStorage.For("NationalSpire").Exists("data/" + area + "/files.json"))                  {                      GD.PushWarning("资料迁移未完成，继续使用原目录：" + e.Message);                      return null;                  }              }))`；返回值紧邻使用处：`ExpressionStatementSyntax: Areas.Add(path, new Lazy<ScopedDataFiles?>(() =>              {                  try { return new ScopedDataFiles(path, area, include); }                  catch (Exception e) when (!ModStorage.For("NationalSpire").Exists("data/" + area + "/files.json"))                  {                      GD.PushWarning("资料迁移未完成，继续使用原目录：" + e.Message);                      return null;                  }              }));`
- `System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；输入表达式：`Areas.ContainsKey(path)`；返回值紧邻使用处：`IfStatementSyntax: if (Areas.ContainsKey(path)) return;`
- `System.IO.Path.GetFullPath(string)`；输入表达式：`Path.GetFullPath(path)`；返回值紧邻使用处：`ArgumentSyntax: Path.GetFullPath(path)`
- `System.IO.Path.TrimEndingDirectorySeparator(string)`；输入表达式：`Path.TrimEndingDirectorySeparator(Path.GetFullPath(path))`；返回值紧邻使用处：`AssignmentExpressionSyntax: path = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path))`
- `System.Lazy<T>.Lazy(System.Func<T>)`；输入表达式：`new Lazy<ScopedDataFiles?>(() =>              {                  try { return new ScopedDataFiles(path, area, include); }                  catch (Exception e) when (!ModStorage.For("NationalSpire").Exists("data/" + area + "/files.json"))                  {                      GD.PushWarning("资料迁移未完成，继续使用原目录：" + e.Message);                      return null;                  }              })`；返回值紧邻使用处：`ArgumentSyntax: new Lazy<ScopedDataFiles?>(() =>              {                  try { return new ScopedDataFiles(path, area, include); }                  catch (Exception e) when (!ModStorage.For("NationalSpire").Exists("data/" + area + "/files.json"))                  {                      GD.PushWarning("资料迁移未完成，继续使用原目录：" + e.Message);                      return null;                  }              })`

**赋值（含属性/字段和局部值）：**

- `path` = `Path.TrimEndingDirectorySeparator(Path.GetFullPath(path))`

<a id="symbol-79ceb77886bc"></a>

## `NationalSpire.ScopedDataFiles.Enabled — internal static bool Enabled`

来源：源码第 121 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** 无已绑定显式调用。

**字段、属性、事件及方法组引用：** 无已绑定项目引用。

**调用输入与返回值使用（源码表达式，不推测运行条件）：**


**赋值（含属性/字段和局部值）：**


<a id="symbol-9d48889d93da"></a>

## `NationalSpire.ScopedDataFiles.Initialize() — internal static void Initialize()`

来源：源码第 122 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Entry.Init()`](Entry.cs.md#symbol-f4f7468c39e8)

**调用：** [`NationalSpire.ScopedDataFiles.Register(string, string, System.Func<string, bool>?)`](ScopedDataFiles.cs.md#symbol-5082eafda457)；`Godot.ProjectSettings.GlobalizePath(string)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Enabled`；`NationalSpire.ScopedDataFiles.Register(string, string, System.Func<string, bool>?)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `Godot.ProjectSettings.GlobalizePath(string)`；输入表达式：`ProjectSettings.GlobalizePath("user://national_spire_coop")`；返回值紧邻使用处：`ArgumentSyntax: ProjectSettings.GlobalizePath("user://national_spire_coop")`
- `Godot.ProjectSettings.GlobalizePath(string)`；输入表达式：`ProjectSettings.GlobalizePath("user://national_spire_date_memories")`；返回值紧邻使用处：`ArgumentSyntax: ProjectSettings.GlobalizePath("user://national_spire_date_memories")`
- `Godot.ProjectSettings.GlobalizePath(string)`；输入表达式：`ProjectSettings.GlobalizePath("user://national_spire_diagnostics")`；返回值紧邻使用处：`ArgumentSyntax: ProjectSettings.GlobalizePath("user://national_spire_diagnostics")`
- `Godot.ProjectSettings.GlobalizePath(string)`；输入表达式：`ProjectSettings.GlobalizePath("user://national_spire_portraits")`；返回值紧邻使用处：`ArgumentSyntax: ProjectSettings.GlobalizePath("user://national_spire_portraits")`
- `NationalSpire.ScopedDataFiles.Register(string, string, System.Func<string, bool>?)`；输入表达式：`Register(ProjectSettings.GlobalizePath("user://national_spire_coop"), "coop")`；返回值紧邻使用处：`ExpressionStatementSyntax: Register(ProjectSettings.GlobalizePath("user://national_spire_coop"), "coop");`
- `NationalSpire.ScopedDataFiles.Register(string, string, System.Func<string, bool>?)`；输入表达式：`Register(ProjectSettings.GlobalizePath("user://national_spire_date_memories"), "memories")`；返回值紧邻使用处：`ExpressionStatementSyntax: Register(ProjectSettings.GlobalizePath("user://national_spire_date_memories"), "memories");`
- `NationalSpire.ScopedDataFiles.Register(string, string, System.Func<string, bool>?)`；输入表达式：`Register(ProjectSettings.GlobalizePath("user://national_spire_diagnostics"), "logs")`；返回值紧邻使用处：`ExpressionStatementSyntax: Register(ProjectSettings.GlobalizePath("user://national_spire_diagnostics"), "logs");`
- `NationalSpire.ScopedDataFiles.Register(string, string, System.Func<string, bool>?)`；输入表达式：`Register(ProjectSettings.GlobalizePath("user://national_spire_portraits"), "portraits")`；返回值紧邻使用处：`ExpressionStatementSyntax: Register(ProjectSettings.GlobalizePath("user://national_spire_portraits"), "portraits");`

**赋值（含属性/字段和局部值）：**

- `Enabled` = `true`

<a id="symbol-0a75506a67d1"></a>

## `NationalSpire.ScopedDataFiles.Profile(string) — internal static string Profile(string original)`

来源：源码第 130 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerStore.DefaultPath`](CareerStore.cs.md#symbol-13f62fe1c4b0)；[`NationalSpire.OpeningLibrary.SavedRoles(string)`](OpeningLibrary.cs.md#symbol-35e8c63641f5)

**调用：** [`NationalSpire.ScopedDataFiles.Register(string, string, System.Func<string, bool>?)`](ScopedDataFiles.cs.md#symbol-5082eafda457)；`System.IO.Path.GetDirectoryName(string?)`；`System.IO.Path.GetFileName(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Enabled`；`NationalSpire.ScopedDataFiles.IsCareerFile(string)`；`NationalSpire.ScopedDataFiles.Register(string, string, System.Func<string, bool>?)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Register(string, string, System.Func<string, bool>?)`；输入表达式：`Register(dir, "s-" + Path.GetFileName(dir), IsCareerFile)`；返回值紧邻使用处：`ExpressionStatementSyntax: Register(dir, "s-" + Path.GetFileName(dir), IsCareerFile);`
- `System.IO.Path.GetDirectoryName(string?)`；输入表达式：`Path.GetDirectoryName(original)`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: Path.GetDirectoryName(original)!`
- `System.IO.Path.GetFileName(string?)`；输入表达式：`Path.GetFileName(dir)`；返回值紧邻使用处：`BinaryExpressionSyntax: "s-" + Path.GetFileName(dir)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-6383afe9266d"></a>

## `NationalSpire.ScopedDataFiles.IsCareerFile(string) — private static bool IsCareerFile(string path)`

来源：源码第 136 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** [`NationalSpire.CareerLibrary.ValidName(string)`](CareerLibrary.cs.md#symbol-42ea11f25dc4)；`string.IndexOf(string, System.StringComparison)`；`string.StartsWith(string)`；`System.IO.Path.GetFileName(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.CareerLibrary.ValidName(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.CareerLibrary.ValidName(string)`；输入表达式：`CareerLibrary.ValidName(name[..(end+5)])`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !CareerLibrary.ValidName(name[..(end+5)])`
- `string.IndexOf(string, System.StringComparison)`；输入表达式：`name.IndexOf(".json", StringComparison.Ordinal)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = name.IndexOf(".json", StringComparison.Ordinal)`
- `string.StartsWith(string)`；输入表达式：`suffix.StartsWith(".broken-")`；返回值紧邻使用处：`BinaryExpressionSyntax: suffix is "" or ".selected" or ".run" or ".run.backup" or ".bak" || suffix.StartsWith(".pre-") || suffix.StartsWith(".reset-") || suffix.StartsWith(".broken-")`
- `string.StartsWith(string)`；输入表达式：`suffix.StartsWith(".pre-")`；返回值紧邻使用处：`BinaryExpressionSyntax: suffix is "" or ".selected" or ".run" or ".run.backup" or ".bak" || suffix.StartsWith(".pre-")`
- `string.StartsWith(string)`；输入表达式：`suffix.StartsWith(".reset-")`；返回值紧邻使用处：`BinaryExpressionSyntax: suffix is "" or ".selected" or ".run" or ".run.backup" or ".bak" || suffix.StartsWith(".pre-") || suffix.StartsWith(".reset-")`
- `System.IO.Path.GetFileName(string?)`；输入表达式：`Path.GetFileName(path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = Path.GetFileName(path)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-04f8777f4e7e"></a>

## `NationalSpire.ScopedDataFiles.IsScoped(string) — internal static bool IsScoped(string path)`

来源：源码第 145 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`LogFile(string, string)`](Diagnostics.cs.md#symbol-216ba2b581b3)；[`NationalSpire.CareerLibrary.Delete(string, string)`](CareerLibrary.cs.md#symbol-261c89b42954)；[`NationalSpire.Coop.CoopStorage.Delete(string)`](Coop/CoopStorage.cs.md#symbol-cf3c1fbdf7f4)；[`NationalSpire.Coop.CoopStorage.Durable(string, byte[])`](Coop/CoopStorage.cs.md#symbol-db05a63d4feb)；[`NationalSpire.Coop.CoopStorage.Save(NationalSpire.Coop.CoopWorld, byte[]?)`](Coop/CoopStorage.cs.md#symbol-a4c240447248)；[`NationalSpire.Diagnostics.AppendLog(string, string)`](LogStorage.cs.md#symbol-fff9b7250296)；[`NationalSpire.Diagnostics.MigrateLogs()`](LogStorage.cs.md#symbol-1531bef92f07)；[`NationalSpire.Diagnostics.OpenTraceSnapshot(string, out long)`](MatchDiagnostics.cs.md#symbol-8f11b54b7a73)；[`NationalSpire.Diagnostics.WriteLog(string, string)`](LogStorage.cs.md#symbol-8e704b8bed92)

**调用：** [`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.For(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`BinaryExpressionSyntax: For(path) != null`

**赋值（含属性/字段和局部值）：**


<a id="symbol-20befcafbf93"></a>

## `NationalSpire.ScopedDataFiles.AdoptLegacyCareer(string, string) — internal static void AdoptLegacyCareer(string legacy, string path)`

来源：源码第 147 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerStore.Data`](CareerStore.cs.md#symbol-9724f0dac935)

**调用：** [`NationalSpire.ScopedDataFiles.ReadAllBytes(string)`](ScopedDataFiles.cs.md#symbol-f81b5c502487)；[`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`](ScopedDataFiles.cs.md#symbol-93aa4c30cbc4)；`Godot.GD.PushWarning(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.WriteText(string, string)`；`System.IO.File.Exists(string?)`；`System.IO.File.ReadAllBytes(string)`；`System.IO.File.WriteAllText(string, string?)`；`System.IO.IOException.IOException(string?)`；`System.Span<T>.SequenceEqual<T>(System.ReadOnlySpan<T>)`；`T[]?.AsSpan<T>()`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Enabled`；`NationalSpire.ScopedDataFiles.ReadAllBytes(string)`；`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `Godot.GD.PushWarning(string)`；输入表达式：`GD.PushWarning("旧生涯已复制，迁移标记未能保存。")`；返回值紧邻使用处：`ExpressionStatementSyntax: GD.PushWarning("旧生涯已复制，迁移标记未能保存。");`
- `MegaCrit.Sts2.Core.Modding.ModStorage.Exists(string)`；输入表达式：`.Exists(marker)`；返回值紧邻使用处：`ConditionalAccessExpressionSyntax: storage?.Exists(marker)`
- `MegaCrit.Sts2.Core.Modding.ModStorage.For(string)`；输入表达式：`ModStorage.For("NationalSpire")`；返回值紧邻使用处：`ConditionalExpressionSyntax: Enabled ? ModStorage.For("NationalSpire") : null`
- `MegaCrit.Sts2.Core.Modding.ModStorage.WriteText(string, string)`；输入表达式：`storage.WriteText(marker, "1")`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !storage.WriteText(marker, "1")`
- `NationalSpire.ScopedDataFiles.ReadAllBytes(string)`；输入表达式：`ReadAllBytes(path)`；返回值紧邻使用处：`ArgumentSyntax: ReadAllBytes(path)`
- `NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`；输入表达式：`WriteAllBytes(path, bytes)`；返回值紧邻使用处：`ExpressionStatementSyntax: WriteAllBytes(path, bytes);`
- `System.IO.File.Exists(string?)`；输入表达式：`File.Exists(legacy + ".migrated")`；返回值紧邻使用处：`BinaryExpressionSyntax: !File.Exists(legacy) || File.Exists(legacy + ".migrated")`
- `System.IO.File.Exists(string?)`；输入表达式：`File.Exists(legacy)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !File.Exists(legacy)`
- `System.IO.File.ReadAllBytes(string)`；输入表达式：`File.ReadAllBytes(legacy)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = File.ReadAllBytes(legacy)`
- `System.IO.File.WriteAllText(string, string?)`；输入表达式：`File.WriteAllText(legacy + ".migrated", path)`；返回值紧邻使用处：`ExpressionStatementSyntax: File.WriteAllText(legacy + ".migrated", path);`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("旧生涯复制校验失败。")`；返回值紧邻使用处：`ThrowStatementSyntax: throw new IOException("旧生涯复制校验失败。");`
- `System.Span<T>.SequenceEqual<T>(System.ReadOnlySpan<T>)`；输入表达式：`bytes.AsSpan().SequenceEqual(ReadAllBytes(path))`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !bytes.AsSpan().SequenceEqual(ReadAllBytes(path))`
- `T[]?.AsSpan<T>()`；输入表达式：`bytes.AsSpan()`；返回值紧邻使用处：`MemberAccessExpressionSyntax: bytes.AsSpan().SequenceEqual`

**赋值（含属性/字段和局部值）：**


<a id="symbol-56e4822be5c1"></a>

## `NationalSpire.ScopedDataFiles.Relative(string) — private string Relative(string path)`

来源：源码第 161 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.ScopedDataFiles.AppendLogRecord(string, byte[])`](ScopedDataFiles.cs.md#symbol-87107799e24d)；[`NationalSpire.ScopedDataFiles.Delete(string)`](ScopedDataFiles.cs.md#symbol-cc70ac134c17)；[`NationalSpire.ScopedDataFiles.Exists(string)`](ScopedDataFiles.cs.md#symbol-5c206c49f7e2)；[`NationalSpire.ScopedDataFiles.LogLength(string)`](ScopedDataFiles.cs.md#symbol-b7b7fb236ce4)；[`NationalSpire.ScopedDataFiles.Prefix(string)`](ScopedDataFiles.cs.md#symbol-28d4d190c828)；[`NationalSpire.ScopedDataFiles.ReadAllBytes(string)`](ScopedDataFiles.cs.md#symbol-f81b5c502487)；[`NationalSpire.ScopedDataFiles.ScopedDataFiles(string, string, System.Func<string, bool>?)`](ScopedDataFiles.cs.md#symbol-5b30d94fc114)；[`NationalSpire.ScopedDataFiles.Stamp(string)`](ScopedDataFiles.cs.md#symbol-995096e48f68)；[`NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool)`](ScopedDataFiles.cs.md#symbol-f26ffbdd1439)；[`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`](ScopedDataFiles.cs.md#symbol-93aa4c30cbc4)

**调用：** `string.Replace(char, char)`；`System.IO.Path.GetRelativePath(string, string)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.root`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `string.Replace(char, char)`；输入表达式：`Path.GetRelativePath(root, path).Replace('\\','/')`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: => Path.GetRelativePath(root, path).Replace('\\','/')`
- `System.IO.Path.GetRelativePath(string, string)`；输入表达式：`Path.GetRelativePath(root, path)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Path.GetRelativePath(root, path).Replace`

**赋值（含属性/字段和局部值）：**


<a id="symbol-c172d4a47b32"></a>

## `NationalSpire.ScopedDataFiles.For(string) — private static ScopedDataFiles? For(string path)`

来源：源码第 162 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.ScopedDataFiles.AppendLogRecord(string, byte[])`](ScopedDataFiles.cs.md#symbol-87107799e24d)；[`NationalSpire.ScopedDataFiles.BeginUpdate(string)`](ScopedDataFiles.cs.md#symbol-e1d6264ea2bd)；[`NationalSpire.ScopedDataFiles.Delete(string)`](ScopedDataFiles.cs.md#symbol-cc70ac134c17)；[`NationalSpire.ScopedDataFiles.DeleteFolder(string)`](ScopedDataFiles.cs.md#symbol-7ddcddbdb591)；[`NationalSpire.ScopedDataFiles.EnsureFolder(string)`](ScopedDataFiles.cs.md#symbol-1604d5efab03)；[`NationalSpire.ScopedDataFiles.Exists(string)`](ScopedDataFiles.cs.md#symbol-5c206c49f7e2)；[`NationalSpire.ScopedDataFiles.Folders(string)`](ScopedDataFiles.cs.md#symbol-bbf902b859bb)；[`NationalSpire.ScopedDataFiles.HasFolder(string)`](ScopedDataFiles.cs.md#symbol-5820d7dd2b88)；[`NationalSpire.ScopedDataFiles.IsScoped(string)`](ScopedDataFiles.cs.md#symbol-04f8777f4e7e)；[`NationalSpire.ScopedDataFiles.List(string, string, bool)`](ScopedDataFiles.cs.md#symbol-81da952649d0)；[`NationalSpire.ScopedDataFiles.LogLength(string)`](ScopedDataFiles.cs.md#symbol-b7b7fb236ce4)；[`NationalSpire.ScopedDataFiles.MoveFolder(string, string)`](ScopedDataFiles.cs.md#symbol-8c982c0ea54b)；[`NationalSpire.ScopedDataFiles.OpenRead(string)`](ScopedDataFiles.cs.md#symbol-4a0dec4dc2f5)；[`NationalSpire.ScopedDataFiles.ReadAllBytes(string)`](ScopedDataFiles.cs.md#symbol-f81b5c502487)；[`NationalSpire.ScopedDataFiles.Stamp(string)`](ScopedDataFiles.cs.md#symbol-995096e48f68)；[`NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool)`](ScopedDataFiles.cs.md#symbol-f26ffbdd1439)；[`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`](ScopedDataFiles.cs.md#symbol-93aa4c30cbc4)

**调用：** `string.Split(char, System.StringSplitOptions)`；`string.StartsWith(string, System.StringComparison)`；`System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；`System.IO.Path.GetDirectoryName(string?)`；`System.IO.Path.GetFileName(string?)`；`System.IO.Path.GetFullPath(string)`；`System.IO.Path.GetRelativePath(string, string)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Areas`；`NationalSpire.ScopedDataFiles.RegistryLock`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `string.Split(char, System.StringSplitOptions)`；输入表达式：`Path.GetRelativePath(dir,path).Split(Path.DirectorySeparatorChar)`；返回值紧邻使用处：`ElementAccessExpressionSyntax: Path.GetRelativePath(dir,path).Split(Path.DirectorySeparatorChar)[0]`
- `string.StartsWith(string, System.StringComparison)`；输入表达式：`first.StartsWith("national_spire_career", StringComparison.Ordinal)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !first.StartsWith("national_spire_career", StringComparison.Ordinal)`
- `string.StartsWith(string, System.StringComparison)`；输入表达式：`Path.GetFileName(dir).StartsWith("profile", StringComparison.OrdinalIgnoreCase)`；返回值紧邻使用处：`BinaryExpressionSyntax: Path.GetFileName(dir).StartsWith("profile", StringComparison.OrdinalIgnoreCase) && path != dir`
- `System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；输入表达式：`Areas.TryGetValue(dir, out var area)`；返回值紧邻使用处：`IfStatementSyntax: if (Areas.TryGetValue(dir, out var area))                  {                      if (Path.GetFileName(dir).StartsWith("profile", StringComparison.OrdinalIgnoreCase) && path != dir)                      {                          string first = Path.GetRelativePath(dir,path).Split(Path.DirectorySeparatorChar)[0];                          // 包括生涯保存产生的暂存文件；游戏原版 saves 位于同级。                          if (first != ".deleted" && !first.StartsWith("national_spire_career", StringComparison.Ordinal)) return null;                      }                      match = area; break;                  }`
- `System.IO.Path.GetDirectoryName(string?)`；输入表达式：`Path.GetDirectoryName(dir)`；返回值紧邻使用处：`AssignmentExpressionSyntax: dir = Path.GetDirectoryName(dir)`
- `System.IO.Path.GetFileName(string?)`；输入表达式：`Path.GetFileName(dir)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Path.GetFileName(dir).StartsWith`
- `System.IO.Path.GetFullPath(string)`；输入表达式：`Path.GetFullPath(path)`；返回值紧邻使用处：`AssignmentExpressionSyntax: path = Path.GetFullPath(path)`
- `System.IO.Path.GetRelativePath(string, string)`；输入表达式：`Path.GetRelativePath(dir,path)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Path.GetRelativePath(dir,path).Split`

**赋值（含属性/字段和局部值）：**

- `dir` = `Path.GetDirectoryName(dir)`
- `match` = `area`
- `path` = `Path.GetFullPath(path)`

<a id="symbol-f132e4a4d8f4"></a>

## `NationalSpire.ScopedDataFiles.NewIndex() — private Dictionary<string, Item> NewIndex()`

来源：源码第 183 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.ScopedDataFiles.Delete(string)`](ScopedDataFiles.cs.md#symbol-cc70ac134c17)；[`NationalSpire.ScopedDataFiles.DeleteFolder(string)`](ScopedDataFiles.cs.md#symbol-7ddcddbdb591)；[`NationalSpire.ScopedDataFiles.MoveFolder(string, string)`](ScopedDataFiles.cs.md#symbol-8c982c0ea54b)；[`NationalSpire.ScopedDataFiles.ScopedDataFiles(string, string, System.Func<string, bool>?)`](ScopedDataFiles.cs.md#symbol-5b30d94fc114)；[`NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool)`](ScopedDataFiles.cs.md#symbol-f26ffbdd1439)；[`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`](ScopedDataFiles.cs.md#symbol-93aa4c30cbc4)

**调用：** `System.Collections.Generic.Dictionary<TKey, TValue>.Dictionary(System.Collections.Generic.IDictionary<TKey, TValue>, System.Collections.Generic.IEqualityComparer<TKey>?)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.files`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `System.Collections.Generic.Dictionary<TKey, TValue>.Dictionary(System.Collections.Generic.IDictionary<TKey, TValue>, System.Collections.Generic.IEqualityComparer<TKey>?)`；输入表达式：`new(files, StringComparer.OrdinalIgnoreCase)`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: => new(files, StringComparer.OrdinalIgnoreCase)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-40118e6f1915"></a>

## `NationalSpire.ScopedDataFiles.Put(string, byte[], System.DateTime) — private Item Put(string name, byte[] bytes, DateTime modified)`

来源：源码第 184 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.ScopedDataFiles.ScopedDataFiles(string, string, System.Func<string, bool>?)`](ScopedDataFiles.cs.md#symbol-5b30d94fc114)；[`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`](ScopedDataFiles.cs.md#symbol-93aa4c30cbc4)

**调用：** `MegaCrit.Sts2.Core.Modding.ModStorage.WriteBytes(string, byte[])`；`NationalSpire.ScopedDataFiles.Item.Item(string, long, System.DateTime)`；`System.Collections.Generic.IEnumerable<TSource>.All<TSource>(System.Func<TSource, bool>)`；`System.Collections.Generic.IEnumerable<TSource>.Skip<TSource>(int)`；`System.Guid.NewGuid()`；`System.Guid.ToString(string?)`；`System.IO.IOException.IOException(string?)`；`System.IO.Path.GetExtension(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.folder`；`NationalSpire.ScopedDataFiles.store`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.WriteBytes(string, byte[])`；输入表达式：`store.WriteBytes(file, bytes)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !store.WriteBytes(file, bytes)`
- `NationalSpire.ScopedDataFiles.Item.Item(string, long, System.DateTime)`；输入表达式：`new(file, bytes.LongLength, modified)`；返回值紧邻使用处：`ReturnStatementSyntax: return new(file, bytes.LongLength, modified);`
- `System.Collections.Generic.IEnumerable<TSource>.All<TSource>(System.Func<TSource, bool>)`；输入表达式：`extension.Skip(1).All(char.IsAsciiLetterOrDigit)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !extension.Skip(1).All(char.IsAsciiLetterOrDigit)`
- `System.Collections.Generic.IEnumerable<TSource>.Skip<TSource>(int)`；输入表达式：`extension.Skip(1)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: extension.Skip(1).All`
- `System.Guid.NewGuid()`；输入表达式：`Guid.NewGuid()`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Guid.NewGuid().ToString`
- `System.Guid.ToString(string?)`；输入表达式：`Guid.NewGuid().ToString("N")`；返回值紧邻使用处：`BinaryExpressionSyntax: folder + Guid.NewGuid().ToString("N")`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("无法写入 " + name)`；返回值紧邻使用处：`ThrowStatementSyntax: throw new IOException("无法写入 " + name);`
- `System.IO.Path.GetExtension(string?)`；输入表达式：`Path.GetExtension(name)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = Path.GetExtension(name)`

**赋值（含属性/字段和局部值）：**

- `extension` = `".bin"`

<a id="symbol-d3fdfaeb5dc9"></a>

## `NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>) — private void Commit(Dictionary<string, Item> next)`

来源：源码第 192 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.ScopedDataFiles.Delete(string)`](ScopedDataFiles.cs.md#symbol-cc70ac134c17)；[`NationalSpire.ScopedDataFiles.DeleteFolder(string)`](ScopedDataFiles.cs.md#symbol-7ddcddbdb591)；[`NationalSpire.ScopedDataFiles.MoveFolder(string, string)`](ScopedDataFiles.cs.md#symbol-8c982c0ea54b)；[`NationalSpire.ScopedDataFiles.ScopedDataFiles(string, string, System.Func<string, bool>?)`](ScopedDataFiles.cs.md#symbol-5b30d94fc114)；[`NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool)`](ScopedDataFiles.cs.md#symbol-f26ffbdd1439)；[`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`](ScopedDataFiles.cs.md#symbol-93aa4c30cbc4)

**调用：** `MegaCrit.Sts2.Core.Modding.ModStorage.Delete(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.WriteBytes(string, byte[])`；`System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；`System.Collections.Generic.HashSet<T>.Contains(T)`；`System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；`System.Collections.Generic.IEnumerable<TSource>.ToHashSet<TSource>()`；`System.IO.IOException.IOException(string?)`；`System.Text.Json.JsonSerializer.SerializeToUtf8Bytes<TValue>(TValue, System.Text.Json.JsonSerializerOptions?)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.catalog`；`NationalSpire.ScopedDataFiles.files`；`NationalSpire.ScopedDataFiles.Item.File`；`NationalSpire.ScopedDataFiles.logLengths`；`NationalSpire.ScopedDataFiles.store`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.Delete(string)`；输入表达式：`store.Delete(f.File)`；返回值紧邻使用处：`ExpressionStatementSyntax: store.Delete(f.File);`
- `MegaCrit.Sts2.Core.Modding.ModStorage.WriteBytes(string, byte[])`；输入表达式：`store.WriteBytes(catalog, JsonSerializer.SerializeToUtf8Bytes(next))`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !store.WriteBytes(catalog, JsonSerializer.SerializeToUtf8Bytes(next))`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；输入表达式：`logLengths.Remove(f.File)`；返回值紧邻使用处：`ExpressionStatementSyntax: logLengths.Remove(f.File);`
- `System.Collections.Generic.HashSet<T>.Contains(T)`；输入表达式：`retained.Contains(f.File)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !retained.Contains(f.File)`
- `System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；输入表达式：`next.Values.Select(f => f.File)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: next.Values.Select(f => f.File).ToHashSet`
- `System.Collections.Generic.IEnumerable<TSource>.ToHashSet<TSource>()`；输入表达式：`next.Values.Select(f => f.File).ToHashSet()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = next.Values.Select(f => f.File).ToHashSet()`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("无法保存资料清单 " + catalog)`；返回值紧邻使用处：`ThrowStatementSyntax: throw new IOException("无法保存资料清单 " + catalog);`
- `System.Text.Json.JsonSerializer.SerializeToUtf8Bytes<TValue>(TValue, System.Text.Json.JsonSerializerOptions?)`；输入表达式：`JsonSerializer.SerializeToUtf8Bytes(next)`；返回值紧邻使用处：`ArgumentSyntax: JsonSerializer.SerializeToUtf8Bytes(next)`

**赋值（含属性/字段和局部值）：**

- `files` = `next`

<a id="symbol-5c206c49f7e2"></a>

## `NationalSpire.ScopedDataFiles.Exists(string) — internal static bool Exists(string path)`

来源：源码第 201 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AppearanceLibrary.Import(NationalSpire.CareerData, string, NationalSpire.CharacterDesignPackage.Imported?)`](AppearanceLibrary.cs.md#symbol-e5bd2a2cd1b7)；[`NationalSpire.AppearanceLibrary.Load(NationalSpire.CareerData, NationalSpire.AppearanceLibrary.Entry)`](AppearanceLibrary.cs.md#symbol-310593b772c6)；[`NationalSpire.AppearanceLibrary.Save(string, NationalSpire.CharacterDesignPackage.Imported, string?)`](AppearanceLibrary.cs.md#symbol-c4c0756e8854)；[`NationalSpire.CareerLibrary.SelectedPath(string)`](CareerLibrary.cs.md#symbol-8caea35cd8af)；[`NationalSpire.CareerScreen.LoadDateParty(NationalSpire.CareerData, string, string)`](DateScenePartyScreen.cs.md#symbol-e7d1a77e170a)；[`NationalSpire.CareerScreen.OpenCareerLibrary()`](CareerLibraryScreen.cs.md#symbol-57e1d5f83960)；[`NationalSpire.CareerStore.Data`](CareerStore.cs.md#symbol-9724f0dac935)；[`NationalSpire.CareerStore.Save(NationalSpire.CareerData?)`](CareerStore.cs.md#symbol-ad8f6e4706a1)；[`NationalSpire.CareerStore.WriteMigrationBackup(string, NationalSpire.CareerData)`](CareerStore.cs.md#symbol-b3b7b0fe6cb0)；[`NationalSpire.CharacterDesignPackage.Installation.Dispose()`](CharacterDesignPackage.cs.md#symbol-9c5c348e084c)；[`NationalSpire.CharacterDesignPackage.Installation.Installation(NationalSpire.CareerData, string, NationalSpire.PortraitDesign, NationalSpire.DateSceneAssets)`](CharacterDesignPackage.cs.md#symbol-27a8ea8feef4)；[`NationalSpire.Coop.CoopStorage.BackupBeforeDevelopment(NationalSpire.Coop.CoopWorld, byte[]?)`](Coop/CoopStorage.cs.md#symbol-955953e36f17)；[`NationalSpire.Coop.CoopStorage.Save(NationalSpire.Coop.CoopWorld, byte[]?)`](Coop/CoopStorage.cs.md#symbol-a4c240447248)；[`NationalSpire.DateSceneAssetStore.HasImportedSprites(NationalSpire.CareerData, string)`](DateSceneAssets.cs.md#symbol-364c6958d307)；[`NationalSpire.DateSceneAssetStore.Read(NationalSpire.CareerData, string)`](DateSceneAssets.cs.md#symbol-57fe620f4cc9)；[`NationalSpire.DateSceneAssetStore.Save(NationalSpire.CareerData, string, NationalSpire.DateSceneAssets)`](DateSceneAssets.cs.md#symbol-2bf1f40a912e)；[`NationalSpire.DateSceneAssetStore.Store(byte[], string)`](DateSceneAssets.cs.md#symbol-a774cf2421cf)；[`NationalSpire.DateSceneBackgrounds.PackageImage(string)`](DateSceneBackgrounds.cs.md#symbol-dfc16ee7dc0b)；[`NationalSpire.DateSceneBackgrounds.Read(out string, string?)`](DateSceneBackgrounds.cs.md#symbol-b6c3bc7d87d9)；[`NationalSpire.DateSceneBackgrounds.ReadUser()`](DateSceneBackgrounds.cs.md#symbol-83be75e40148)；[`NationalSpire.DateSceneBackgrounds.ResolveImage(string)`](DateSceneBackgrounds.cs.md#symbol-05e1fa49f816)；[`NationalSpire.DateSceneBackgrounds.Save(NationalSpire.DateBackgroundLibrary)`](DateSceneBackgrounds.cs.md#symbol-449c9ebefeb1)；[`NationalSpire.DateSceneMemories.Read(NationalSpire.CareerData, string)`](DateSceneMemories.cs.md#symbol-99fb40e5b954)；[`NationalSpire.DateSceneMemories.Save(NationalSpire.CareerData, NationalSpire.DateSceneMemory)`](DateSceneMemories.cs.md#symbol-4fa62fbdceed)；[`NationalSpire.Diagnostics.AppendLog(string, string)`](LogStorage.cs.md#symbol-fff9b7250296)；[`NationalSpire.Diagnostics.WriteArchive(System.IO.Stream, NationalSpire.CareerData, string, string, object?, System.Collections.Generic.IReadOnlyDictionary<string, string>?)`](Diagnostics.cs.md#symbol-fc1cd88d68e4)；[`NationalSpire.PortraitDesignStore.Read(string, string)`](PortraitDesignStore.cs.md#symbol-2eeba99f517d)；[`NationalSpire.PortraitDesignStore.Save(string, NationalSpire.PortraitDesign)`](PortraitDesignStore.cs.md#symbol-2f8c936a01d4)；[`NationalSpire.PortraitStyleReferences.EnsureLibrary(NationalSpire.PortraitDesign, string?)`](PortraitStyleReferences.cs.md#symbol-545c98f9afe4)；[`NationalSpire.PortraitStyleReferences.LibraryDirectory`](PortraitStyleReferences.cs.md#symbol-c0a008243b14)；[`NationalSpire.PortraitStyleReferences.ReadBytes(NationalSpire.PortraitStyleImage, string)`](PortraitStyleReferences.cs.md#symbol-305cedf5de7f)；[`NationalSpire.PortraitStyleReferences.Store(NationalSpire.PortraitStyleImage, byte[])`](PortraitStyleReferences.cs.md#symbol-0a6c9f2034e7)；[`NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool)`](ScopedDataFiles.cs.md#symbol-f26ffbdd1439)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.Relative(string)`](ScopedDataFiles.cs.md#symbol-56e4822be5c1)；`System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；`System.IO.File.Exists(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.files`；`NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.Relative(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`a.Access()`；返回值紧邻使用处：`UsingStatementSyntax: using (a.Access()) return a.files.ContainsKey(a.Relative(path));`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`IsPatternExpressionSyntax: For(path) is not {} a`
- `NationalSpire.ScopedDataFiles.Relative(string)`；输入表达式：`a.Relative(path)`；返回值紧邻使用处：`ArgumentSyntax: a.Relative(path)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；输入表达式：`a.files.ContainsKey(a.Relative(path))`；返回值紧邻使用处：`ReturnStatementSyntax: return a.files.ContainsKey(a.Relative(path));`
- `System.IO.File.Exists(string?)`；输入表达式：`File.Exists(path)`；返回值紧邻使用处：`ReturnStatementSyntax: return File.Exists(path);`

**赋值（含属性/字段和局部值）：**


<a id="symbol-f81b5c502487"></a>

## `NationalSpire.ScopedDataFiles.ReadAllBytes(string) — internal static byte[] ReadAllBytes(string path)`

来源：源码第 206 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerScreen.OpenCareerLibrary()`](CareerLibraryScreen.cs.md#symbol-57e1d5f83960)；[`NationalSpire.CharacterDesignPackage.Installation.Installation(NationalSpire.CareerData, string, NationalSpire.PortraitDesign, NationalSpire.DateSceneAssets)`](CharacterDesignPackage.cs.md#symbol-27a8ea8feef4)；[`NationalSpire.CharacterDesignPackage.Write(NationalSpire.CareerData, NationalSpire.CareerPerson, NationalSpire.PlayerAvatar, string?, NationalSpire.PortraitDesign?, NationalSpire.DateSceneAssets?)`](CharacterDesignPackage.cs.md#symbol-a0889fe0f5f4)；[`NationalSpire.Coop.CoopSettings.ReadLayout()`](Coop/CoopRuntime.cs.md#symbol-7bdef2452208)；[`NationalSpire.Coop.CoopStorage.Load(string)`](Coop/CoopStorage.cs.md#symbol-efe4d419a020)；[`NationalSpire.Coop.CoopStorage.Save(NationalSpire.Coop.CoopWorld, byte[]?)`](Coop/CoopStorage.cs.md#symbol-a4c240447248)；[`NationalSpire.DateSceneAssetStore.ImportOne(NationalSpire.DateSceneAssets, NationalSpire.PortraitDesign, string, string, bool)`](DateSceneAssets.cs.md#symbol-d165300a808a)；[`NationalSpire.DateSceneAssetStore.Pixels(string, bool)`](DateSceneAssets.cs.md#symbol-b176dfac69ce)；[`NationalSpire.DateSceneAssetStore.Store(byte[], string)`](DateSceneAssets.cs.md#symbol-a774cf2421cf)；[`NationalSpire.PortraitStyleReferences.ReadBytes(NationalSpire.PortraitStyleImage, string)`](PortraitStyleReferences.cs.md#symbol-305cedf5de7f)；[`NationalSpire.PortraitStyleReferences.Store(NationalSpire.PortraitStyleImage, byte[])`](PortraitStyleReferences.cs.md#symbol-0a6c9f2034e7)；[`NationalSpire.ScopedDataFiles.AdoptLegacyCareer(string, string)`](ScopedDataFiles.cs.md#symbol-20befcafbf93)；[`NationalSpire.ScopedDataFiles.OpenRead(string)`](ScopedDataFiles.cs.md#symbol-4a0dec4dc2f5)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.Relative(string)`](ScopedDataFiles.cs.md#symbol-56e4822be5c1)；`MegaCrit.Sts2.Core.Modding.ModStorage.ReadBytes(string)`；`System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；`System.IO.File.ReadAllBytes(string)`；`System.IO.FileNotFoundException.FileNotFoundException(string?)`；`System.IO.IOException.IOException(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.files`；`NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.Item.File`；`NationalSpire.ScopedDataFiles.Relative(string)`；`NationalSpire.ScopedDataFiles.store`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.ReadBytes(string)`；输入表达式：`a.store.ReadBytes(entry.File)`；返回值紧邻使用处：`BinaryExpressionSyntax: a.store.ReadBytes(entry.File) ?? throw new IOException("无法读取 " + path)`
- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`a.Access()`；返回值紧邻使用处：`UsingStatementSyntax: using (a.Access()) {              if (!a.files.TryGetValue(a.Relative(path), out var entry)) throw new FileNotFoundException(path);              return a.store.ReadBytes(entry.File) ?? throw new IOException("无法读取 " + path);          }`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`IsPatternExpressionSyntax: For(path) is not {} a`
- `NationalSpire.ScopedDataFiles.Relative(string)`；输入表达式：`a.Relative(path)`；返回值紧邻使用处：`ArgumentSyntax: a.Relative(path)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；输入表达式：`a.files.TryGetValue(a.Relative(path), out var entry)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !a.files.TryGetValue(a.Relative(path), out var entry)`
- `System.IO.File.ReadAllBytes(string)`；输入表达式：`File.ReadAllBytes(path)`；返回值紧邻使用处：`ReturnStatementSyntax: return File.ReadAllBytes(path);`
- `System.IO.FileNotFoundException.FileNotFoundException(string?)`；输入表达式：`new FileNotFoundException(path)`；返回值紧邻使用处：`ThrowStatementSyntax: throw new FileNotFoundException(path);`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("无法读取 " + path)`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new IOException("无法读取 " + path)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-4a0dec4dc2f5"></a>

## `NationalSpire.ScopedDataFiles.OpenRead(string) — internal static Stream OpenRead(string path)`

来源：源码第 214 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`LogFile(string, string)`](Diagnostics.cs.md#symbol-216ba2b581b3)；[`NationalSpire.CareerLibrary.List(string)`](CareerLibrary.cs.md#symbol-49ca8927a7b3)；[`NationalSpire.CareerStore.Read(string)`](CareerStore.cs.md#symbol-bd7895ebe52b)；[`NationalSpire.DateSceneMemories.ForPerson(NationalSpire.CareerData, string, out string)`](DateSceneMemories.cs.md#symbol-8302de288689)；[`NationalSpire.DateSceneMemories.Read(NationalSpire.CareerData, string)`](DateSceneMemories.cs.md#symbol-99fb40e5b954)；[`NationalSpire.Diagnostics.OpenTraceSnapshot(string, out long)`](MatchDiagnostics.cs.md#symbol-8f11b54b7a73)；[`NationalSpire.OpeningLibrary.Apply(NationalSpire.CareerData, NationalSpire.CareerData, System.Collections.Generic.IEnumerable<NationalSpire.OpeningRole>, System.Collections.Generic.List<NationalSpire.CharacterDesignPackage.Installation>)`](OpeningLibrary.cs.md#symbol-08b1eb3bfbc4)；[`NationalSpire.OpeningLibrary.SavedRoles(string)`](OpeningLibrary.cs.md#symbol-35e8c63641f5)；[`NationalSpire.ScopedDataFiles.ReadAllText(string, System.Text.Encoding)`](ScopedDataFiles.cs.md#symbol-bfc17ff3bab1)；[`NationalSpire.ScopedDataFiles.ReadAllText(string)`](ScopedDataFiles.cs.md#symbol-bad4b84d58bc)

**调用：** [`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.ReadAllBytes(string)`](ScopedDataFiles.cs.md#symbol-f81b5c502487)；`System.IO.File.OpenRead(string)`；`System.IO.MemoryStream.MemoryStream(byte[], bool)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.ReadAllBytes(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`BinaryExpressionSyntax: For(path) == null`
- `NationalSpire.ScopedDataFiles.ReadAllBytes(string)`；输入表达式：`ReadAllBytes(path)`；返回值紧邻使用处：`ArgumentSyntax: ReadAllBytes(path)`
- `System.IO.File.OpenRead(string)`；输入表达式：`File.OpenRead(path)`；返回值紧邻使用处：`ConditionalExpressionSyntax: For(path) == null ? File.OpenRead(path) : new MemoryStream(ReadAllBytes(path), false)`
- `System.IO.MemoryStream.MemoryStream(byte[], bool)`；输入表达式：`new MemoryStream(ReadAllBytes(path), false)`；返回值紧邻使用处：`ConditionalExpressionSyntax: For(path) == null ? File.OpenRead(path) : new MemoryStream(ReadAllBytes(path), false)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-bad4b84d58bc"></a>

## `NationalSpire.ScopedDataFiles.ReadAllText(string) — internal static string ReadAllText(string path)`

来源：源码第 215 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AppearanceLibrary.List(NationalSpire.CareerData?)`](AppearanceLibrary.cs.md#symbol-a74de5ed53a9)；[`NationalSpire.AppearanceLibrary.Load(NationalSpire.CareerData, NationalSpire.AppearanceLibrary.Entry)`](AppearanceLibrary.cs.md#symbol-310593b772c6)；[`NationalSpire.CareerLibrary.SelectedPath(string)`](CareerLibrary.cs.md#symbol-8caea35cd8af)；[`NationalSpire.DateSceneAssetStore.Read(NationalSpire.CareerData, string)`](DateSceneAssets.cs.md#symbol-57fe620f4cc9)；[`NationalSpire.DateSceneBackgrounds.ReadUser()`](DateSceneBackgrounds.cs.md#symbol-83be75e40148)；[`NationalSpire.PortraitDesignStore.Read(string, string)`](PortraitDesignStore.cs.md#symbol-2eeba99f517d)；[`NationalSpire.PortraitStyleReferences.EnsureLibrary(NationalSpire.PortraitDesign, string?)`](PortraitStyleReferences.cs.md#symbol-545c98f9afe4)

**调用：** [`NationalSpire.ScopedDataFiles.OpenRead(string)`](ScopedDataFiles.cs.md#symbol-4a0dec4dc2f5)；`System.IO.StreamReader.ReadToEnd()`；`System.IO.StreamReader.StreamReader(System.IO.Stream)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.OpenRead(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.OpenRead(string)`；输入表达式：`OpenRead(path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = OpenRead(path)`
- `System.IO.StreamReader.ReadToEnd()`；输入表达式：`reader.ReadToEnd()`；返回值紧邻使用处：`ReturnStatementSyntax: return reader.ReadToEnd();`
- `System.IO.StreamReader.StreamReader(System.IO.Stream)`；输入表达式：`new StreamReader(file)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new StreamReader(file)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-1fb2e759b4f4"></a>

## `NationalSpire.ScopedDataFiles.WriteAllText(string, string) — internal static void WriteAllText(string path, string text)`

来源：源码第 216 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AppearanceLibrary.Save(string, NationalSpire.CharacterDesignPackage.Imported, string?)`](AppearanceLibrary.cs.md#symbol-c4c0756e8854)；[`NationalSpire.CareerLibrary.Select(string, string)`](CareerLibrary.cs.md#symbol-e83d55812872)；[`NationalSpire.DateSceneAssetStore.Save(NationalSpire.CareerData, string, NationalSpire.DateSceneAssets)`](DateSceneAssets.cs.md#symbol-2bf1f40a912e)；[`NationalSpire.DateSceneBackgrounds.Save(NationalSpire.DateBackgroundLibrary)`](DateSceneBackgrounds.cs.md#symbol-449c9ebefeb1)；[`NationalSpire.Diagnostics.SaveLoggingPerformance()`](LogPerformance.cs.md#symbol-076f9dd0d161)

**调用：** [`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`](ScopedDataFiles.cs.md#symbol-93aa4c30cbc4)；`System.Text.Encoding.GetBytes(string)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`；输入表达式：`WriteAllBytes(path, Encoding.UTF8.GetBytes(text))`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: => WriteAllBytes(path, Encoding.UTF8.GetBytes(text))`
- `System.Text.Encoding.GetBytes(string)`；输入表达式：`Encoding.UTF8.GetBytes(text)`；返回值紧邻使用处：`ArgumentSyntax: Encoding.UTF8.GetBytes(text)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-93aa4c30cbc4"></a>

## `NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[]) — internal static void WriteAllBytes(string path, byte[] bytes)`

来源：源码第 217 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerLibrary.Create(string, NationalSpire.CareerData)`](CareerLibrary.cs.md#symbol-bb2b0ce2be9d)；[`NationalSpire.CareerLibrary.Import(string, byte[])`](CareerLibrary.cs.md#symbol-b347de421d96)；[`NationalSpire.CareerStore.Save(NationalSpire.CareerData?)`](CareerStore.cs.md#symbol-ad8f6e4706a1)；[`NationalSpire.CareerStore.WriteMigrationBackup(string, NationalSpire.CareerData)`](CareerStore.cs.md#symbol-b3b7b0fe6cb0)；[`NationalSpire.CharacterDesignPackage.Installation.Dispose()`](CharacterDesignPackage.cs.md#symbol-9c5c348e084c)；[`NationalSpire.Coop.CoopSettings.SaveLayout(NationalSpire.BroadcastUiState)`](Coop/CoopRuntime.cs.md#symbol-3613d13461fc)；[`NationalSpire.Coop.CoopStorage.Durable(string, byte[])`](Coop/CoopStorage.cs.md#symbol-db05a63d4feb)；[`NationalSpire.DateSceneAssetStore.Store(byte[], string)`](DateSceneAssets.cs.md#symbol-a774cf2421cf)；[`NationalSpire.DateSceneMemories.Save(NationalSpire.CareerData, NationalSpire.DateSceneMemory)`](DateSceneMemories.cs.md#symbol-4fa62fbdceed)；[`NationalSpire.PortraitStyleReferences.Store(NationalSpire.PortraitStyleImage, byte[])`](PortraitStyleReferences.cs.md#symbol-0a6c9f2034e7)；[`NationalSpire.ScopedDataFiles.AdoptLegacyCareer(string, string)`](ScopedDataFiles.cs.md#symbol-20befcafbf93)；[`NationalSpire.ScopedDataFiles.AppendLogRecord(string, byte[])`](ScopedDataFiles.cs.md#symbol-87107799e24d)；[`NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool)`](ScopedDataFiles.cs.md#symbol-f26ffbdd1439)；[`NationalSpire.ScopedDataFiles.WriteAllText(string, string, System.Text.Encoding)`](ScopedDataFiles.cs.md#symbol-86e7f90f8b6b)；[`NationalSpire.ScopedDataFiles.WriteAllText(string, string)`](ScopedDataFiles.cs.md#symbol-1fb2e759b4f4)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`](ScopedDataFiles.cs.md#symbol-d3fdfaeb5dc9)；[`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.NewIndex()`](ScopedDataFiles.cs.md#symbol-f132e4a4d8f4)；[`NationalSpire.ScopedDataFiles.Put(string, byte[], System.DateTime)`](ScopedDataFiles.cs.md#symbol-40118e6f1915)；[`NationalSpire.ScopedDataFiles.Relative(string)`](ScopedDataFiles.cs.md#symbol-56e4822be5c1)；`MegaCrit.Sts2.Core.Modding.ModStorage.Delete(string)`；`System.IO.Directory.CreateDirectory(string)`；`System.IO.File.WriteAllBytes(string, byte[])`；`System.IO.Path.GetDirectoryName(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`；`NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.Item.File`；`NationalSpire.ScopedDataFiles.NewIndex()`；`NationalSpire.ScopedDataFiles.Put(string, byte[], System.DateTime)`；`NationalSpire.ScopedDataFiles.Relative(string)`；`NationalSpire.ScopedDataFiles.store`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.Delete(string)`；输入表达式：`a.store.Delete(entry.File)`；返回值紧邻使用处：`ExpressionStatementSyntax: a.store.Delete(entry.File);`
- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`a.Access()`；返回值紧邻使用处：`UsingStatementSyntax: using (a.Access()) {              var next = a.NewIndex();              var entry = a.Put(path, bytes, DateTime.UtcNow);              next[a.Relative(path)] = entry;              try { a.Commit(next); }              catch { a.store.Delete(entry.File); throw; }          }`
- `NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`；输入表达式：`a.Commit(next)`；返回值紧邻使用处：`ExpressionStatementSyntax: a.Commit(next);`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`IsPatternExpressionSyntax: For(path) is not {} a`
- `NationalSpire.ScopedDataFiles.NewIndex()`；输入表达式：`a.NewIndex()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.NewIndex()`
- `NationalSpire.ScopedDataFiles.Put(string, byte[], System.DateTime)`；输入表达式：`a.Put(path, bytes, DateTime.UtcNow)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.Put(path, bytes, DateTime.UtcNow)`
- `NationalSpire.ScopedDataFiles.Relative(string)`；输入表达式：`a.Relative(path)`；返回值紧邻使用处：`ArgumentSyntax: a.Relative(path)`
- `System.IO.Directory.CreateDirectory(string)`；输入表达式：`Directory.CreateDirectory(Path.GetDirectoryName(path)!)`；返回值紧邻使用处：`ExpressionStatementSyntax: Directory.CreateDirectory(Path.GetDirectoryName(path)!);`
- `System.IO.File.WriteAllBytes(string, byte[])`；输入表达式：`File.WriteAllBytes(path, bytes)`；返回值紧邻使用处：`ExpressionStatementSyntax: File.WriteAllBytes(path, bytes);`
- `System.IO.Path.GetDirectoryName(string?)`；输入表达式：`Path.GetDirectoryName(path)`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: Path.GetDirectoryName(path)!`

**赋值（含属性/字段和局部值）：**

- `next[a.Relative(path)]` = `entry`

<a id="symbol-995096e48f68"></a>

## `NationalSpire.ScopedDataFiles.Stamp(string) — internal static (long Length, DateTime Modified) Stamp(string path)`

来源：源码第 228 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerStore.Stamp(string)`](CareerStore.cs.md#symbol-19cfb24f1d65)；[`NationalSpire.DateSceneMemories.ForPerson(NationalSpire.CareerData, string, out string)`](DateSceneMemories.cs.md#symbol-8302de288689)；[`NationalSpire.ScopedDataFiles.Modified(string)`](ScopedDataFiles.cs.md#symbol-03546de356ab)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.Relative(string)`](ScopedDataFiles.cs.md#symbol-56e4822be5c1)；`System.IO.FileInfo.FileInfo(string)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.files`；`NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.Item.Modified`；`NationalSpire.ScopedDataFiles.Item.Size`；`NationalSpire.ScopedDataFiles.Relative(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`a.Access()`；返回值紧邻使用处：`UsingStatementSyntax: using (a.Access()) { var f = a.files[a.Relative(path)]; return (f.Size, f.Modified); }`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`IsPatternExpressionSyntax: For(path) is not {} a`
- `NationalSpire.ScopedDataFiles.Relative(string)`；输入表达式：`a.Relative(path)`；返回值紧邻使用处：`ArgumentSyntax: a.Relative(path)`
- `System.IO.FileInfo.FileInfo(string)`；输入表达式：`new FileInfo(path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new FileInfo(path)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-b7b7fb236ce4"></a>

## `NationalSpire.ScopedDataFiles.LogLength(string) — internal static long LogLength(string path)`

来源：源码第 234 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.AppendLog(string, string)`](LogStorage.cs.md#symbol-fff9b7250296)；[`NationalSpire.Diagnostics.FlushPendingLog(string)`](LogStorage.cs.md#symbol-955e75e42552)；[`NationalSpire.ScopedDataFiles.AppendLogRecord(string, byte[])`](ScopedDataFiles.cs.md#symbol-87107799e24d)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.Relative(string)`](ScopedDataFiles.cs.md#symbol-56e4822be5c1)；`MegaCrit.Sts2.Core.Modding.ModStorage.ReadBytes(string)`；`System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；`System.IO.IOException.IOException(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.files`；`NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.Item.File`；`NationalSpire.ScopedDataFiles.logLengths`；`NationalSpire.ScopedDataFiles.Relative(string)`；`NationalSpire.ScopedDataFiles.store`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.ReadBytes(string)`；输入表达式：`a.store.ReadBytes(f.File)`；返回值紧邻使用处：`BinaryExpressionSyntax: a.store.ReadBytes(f.File) ?? throw new IOException(path)`
- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`a.Access()`；返回值紧邻使用处：`UsingStatementSyntax: using (a.Access()) {              if (!a.files.TryGetValue(a.Relative(path), out var f)) return 0;              if (!a.logLengths.TryGetValue(f.File, out long length))                  a.logLengths[f.File] = length = (a.store.ReadBytes(f.File) ?? throw new IOException(path)).LongLength;              return length;          }`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: For(path)!`
- `NationalSpire.ScopedDataFiles.Relative(string)`；输入表达式：`a.Relative(path)`；返回值紧邻使用处：`ArgumentSyntax: a.Relative(path)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；输入表达式：`a.files.TryGetValue(a.Relative(path), out var f)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !a.files.TryGetValue(a.Relative(path), out var f)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；输入表达式：`a.logLengths.TryGetValue(f.File, out long length)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !a.logLengths.TryGetValue(f.File, out long length)`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException(path)`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new IOException(path)`

**赋值（含属性/字段和局部值）：**

- `a.logLengths[f.File]` = `length = (a.store.ReadBytes(f.File) ?? throw new IOException(path)).LongLength`
- `length` = `(a.store.ReadBytes(f.File) ?? throw new IOException(path)).LongLength`

<a id="symbol-87107799e24d"></a>

## `NationalSpire.ScopedDataFiles.AppendLogRecord(string, byte[]) — internal static void AppendLogRecord(string path, byte[] record)`

来源：源码第 244 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.AppendLog(string, string)`](LogStorage.cs.md#symbol-fff9b7250296)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.LogLength(string)`](ScopedDataFiles.cs.md#symbol-b7b7fb236ce4)；[`NationalSpire.ScopedDataFiles.Relative(string)`](ScopedDataFiles.cs.md#symbol-56e4822be5c1)；[`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`](ScopedDataFiles.cs.md#symbol-93aa4c30cbc4)；`MegaCrit.Sts2.Core.Modding.ModStorage.AppendBytes(string, byte[])`；`MegaCrit.Sts2.Core.Modding.ModStorage.ReadBytes(string)`；`MegaCrit.Sts2.Core.Modding.ModStorage.WriteBytes(string, byte[])`；`System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；`System.IO.IOException.IOException(string?)`；`System.Span<T>.SequenceEqual<T>(System.ReadOnlySpan<T>)`；`T[]?.AsSpan<T>(int)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.files`；`NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.Item.File`；`NationalSpire.ScopedDataFiles.Item.Modified`；`NationalSpire.ScopedDataFiles.Item.Size`；`NationalSpire.ScopedDataFiles.LogLength(string)`；`NationalSpire.ScopedDataFiles.logLengths`；`NationalSpire.ScopedDataFiles.Relative(string)`；`NationalSpire.ScopedDataFiles.store`；`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `MegaCrit.Sts2.Core.Modding.ModStorage.AppendBytes(string, byte[])`；输入表达式：`a.store.AppendBytes(f.File, record)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !a.store.AppendBytes(f.File, record)`
- `MegaCrit.Sts2.Core.Modding.ModStorage.ReadBytes(string)`；输入表达式：`a.store.ReadBytes(f.File)`；返回值紧邻使用处：`BinaryExpressionSyntax: a.store.ReadBytes(f.File) ?? throw new IOException(path)`
- `MegaCrit.Sts2.Core.Modding.ModStorage.WriteBytes(string, byte[])`；输入表达式：`a.store.WriteBytes(f.File, bytes[..(int)start])`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !a.store.WriteBytes(f.File, bytes[..(int)start])`
- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`a.Access()`；返回值紧邻使用处：`UsingStatementSyntax: using (a.Access()) {              var key = a.Relative(path);              if (!a.files.TryGetValue(key, out var f)) {                  WriteAllBytes(path, record); a.logLengths[a.files[key].File] = record.Length; return;              }              long start = LogLength(path);              if (!a.store.AppendBytes(f.File, record)) {                  var bytes = a.store.ReadBytes(f.File) ?? throw new IOException(path);                  if (bytes.LongLength != start) {                      if (bytes.LongLength == start + record.Length && bytes.AsSpan((int)start).SequenceEqual(record)) {                          a.logLengths[f.File] = bytes.LongLength; return;                      }                      if (bytes.LongLength < start || !a.store.WriteBytes(f.File, bytes[..(int)start])) throw new IOException(path);                  }                  throw new IOException(path);              }              a.logLengths[f.File] = start + record.Length;              a.files[key] = f with { Size = start + record.Length, Modified = DateTime.UtcNow };          }`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: For(path)!`
- `NationalSpire.ScopedDataFiles.LogLength(string)`；输入表达式：`LogLength(path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = LogLength(path)`
- `NationalSpire.ScopedDataFiles.Relative(string)`；输入表达式：`a.Relative(path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.Relative(path)`
- `NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`；输入表达式：`WriteAllBytes(path, record)`；返回值紧邻使用处：`ExpressionStatementSyntax: WriteAllBytes(path, record);`
- `System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；输入表达式：`a.files.TryGetValue(key, out var f)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !a.files.TryGetValue(key, out var f)`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException(path)`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new IOException(path)`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException(path)`；返回值紧邻使用处：`ThrowStatementSyntax: throw new IOException(path);`
- `System.Span<T>.SequenceEqual<T>(System.ReadOnlySpan<T>)`；输入表达式：`bytes.AsSpan((int)start).SequenceEqual(record)`；返回值紧邻使用处：`BinaryExpressionSyntax: bytes.LongLength == start + record.Length && bytes.AsSpan((int)start).SequenceEqual(record)`
- `T[]?.AsSpan<T>(int)`；输入表达式：`bytes.AsSpan((int)start)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: bytes.AsSpan((int)start).SequenceEqual`

**赋值（含属性/字段和局部值）：**

- `a.files[key]` = `f with { Size = start + record.Length, Modified = DateTime.UtcNow }`
- `a.logLengths[a.files[key].File]` = `record.Length`
- `a.logLengths[f.File]` = `bytes.LongLength`
- `a.logLengths[f.File]` = `start + record.Length`
- `Modified` = `DateTime.UtcNow`
- `Size` = `start + record.Length`

<a id="symbol-86e7f90f8b6b"></a>

## `NationalSpire.ScopedDataFiles.WriteAllText(string, string, System.Text.Encoding) — internal static void WriteAllText(string path, string text, Encoding encoding)`

来源：源码第 268 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.PortraitDesignStore.Save(string, NationalSpire.PortraitDesign)`](PortraitDesignStore.cs.md#symbol-2f8c936a01d4)

**调用：** [`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`](ScopedDataFiles.cs.md#symbol-93aa4c30cbc4)；`System.Text.Encoding.GetBytes(string)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`；输入表达式：`WriteAllBytes(path, encoding.GetBytes(text))`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: => WriteAllBytes(path, encoding.GetBytes(text))`
- `System.Text.Encoding.GetBytes(string)`；输入表达式：`encoding.GetBytes(text)`；返回值紧邻使用处：`ArgumentSyntax: encoding.GetBytes(text)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-bfc17ff3bab1"></a>

## `NationalSpire.ScopedDataFiles.ReadAllText(string, System.Text.Encoding) — internal static string ReadAllText(string path, Encoding encoding)`

来源：源码第 269 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Diagnostics.MigrateLogs()`](LogStorage.cs.md#symbol-1531bef92f07)

**调用：** [`NationalSpire.ScopedDataFiles.OpenRead(string)`](ScopedDataFiles.cs.md#symbol-4a0dec4dc2f5)；`System.IO.StreamReader.ReadToEnd()`；`System.IO.StreamReader.StreamReader(System.IO.Stream, System.Text.Encoding)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.OpenRead(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.OpenRead(string)`；输入表达式：`OpenRead(path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = OpenRead(path)`
- `System.IO.StreamReader.ReadToEnd()`；输入表达式：`reader.ReadToEnd()`；返回值紧邻使用处：`ReturnStatementSyntax: return reader.ReadToEnd();`
- `System.IO.StreamReader.StreamReader(System.IO.Stream, System.Text.Encoding)`；输入表达式：`new StreamReader(file, encoding)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new StreamReader(file, encoding)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-03546de356ab"></a>

## `NationalSpire.ScopedDataFiles.Modified(string) — internal static DateTime Modified(string path)`

来源：源码第 270 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** 未发现已绑定直接调用；仍需检查方法组、事件、反射和游戏入口。

**调用：** [`NationalSpire.ScopedDataFiles.Stamp(string)`](ScopedDataFiles.cs.md#symbol-995096e48f68)

**字段、属性、事件及方法组引用：** `(long Length, System.DateTime Modified).Modified`；`NationalSpire.ScopedDataFiles.Stamp(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Stamp(string)`；输入表达式：`Stamp(path)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: Stamp(path).Modified`

**赋值（含属性/字段和局部值）：**


<a id="symbol-52f9f282a487"></a>

## `NationalSpire.ScopedDataFiles.Copy(string, string, bool) — internal static void Copy(string from, string to, bool overwrite = false)`

来源：源码第 271 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerStore.Data`](CareerStore.cs.md#symbol-9724f0dac935)；[`NationalSpire.CareerStore.ReplaceFreshCareer(NationalSpire.CareerData)`](CareerStore.cs.md#symbol-b15d2f44132b)；[`NationalSpire.CareerStore.Save(NationalSpire.CareerData?)`](CareerStore.cs.md#symbol-ad8f6e4706a1)；[`NationalSpire.Coop.CoopStorage.Save(NationalSpire.Coop.CoopWorld, byte[]?)`](Coop/CoopStorage.cs.md#symbol-a4c240447248)

**调用：** [`NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool)`](ScopedDataFiles.cs.md#symbol-f26ffbdd1439)

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool)`；输入表达式：`Transfer(from, to, overwrite, false)`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: => Transfer(from, to, overwrite, false)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-5f9d8a213e11"></a>

## `NationalSpire.ScopedDataFiles.Move(string, string, bool) — internal static void Move(string from, string to, bool overwrite = false)`

来源：源码第 272 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AppearanceLibrary.Save(string, NationalSpire.CharacterDesignPackage.Imported, string?)`](AppearanceLibrary.cs.md#symbol-c4c0756e8854)；[`NationalSpire.CareerLibrary.Delete(string, string)`](CareerLibrary.cs.md#symbol-261c89b42954)；[`NationalSpire.CareerLibrary.Select(string, string)`](CareerLibrary.cs.md#symbol-e83d55812872)；[`NationalSpire.CareerStore.Save(NationalSpire.CareerData?)`](CareerStore.cs.md#symbol-ad8f6e4706a1)；[`NationalSpire.CareerStore.WriteMigrationBackup(string, NationalSpire.CareerData)`](CareerStore.cs.md#symbol-b3b7b0fe6cb0)；[`NationalSpire.CharacterDesignPackage.Installation.Dispose()`](CharacterDesignPackage.cs.md#symbol-9c5c348e084c)；[`NationalSpire.Coop.CoopSettings.SaveLayout(NationalSpire.BroadcastUiState)`](Coop/CoopRuntime.cs.md#symbol-3613d13461fc)；[`NationalSpire.Coop.CoopStorage.Save(NationalSpire.Coop.CoopWorld, byte[]?)`](Coop/CoopStorage.cs.md#symbol-a4c240447248)；[`NationalSpire.DateSceneAssetStore.Save(NationalSpire.CareerData, string, NationalSpire.DateSceneAssets)`](DateSceneAssets.cs.md#symbol-2bf1f40a912e)；[`NationalSpire.DateSceneAssetStore.Store(byte[], string)`](DateSceneAssets.cs.md#symbol-a774cf2421cf)；[`NationalSpire.DateSceneBackgrounds.Save(NationalSpire.DateBackgroundLibrary)`](DateSceneBackgrounds.cs.md#symbol-449c9ebefeb1)；[`NationalSpire.DateSceneMemories.Save(NationalSpire.CareerData, NationalSpire.DateSceneMemory)`](DateSceneMemories.cs.md#symbol-4fa62fbdceed)；[`NationalSpire.Diagnostics.AppendLog(string, string)`](LogStorage.cs.md#symbol-fff9b7250296)；[`NationalSpire.PortraitDesignStore.Save(string, NationalSpire.PortraitDesign)`](PortraitDesignStore.cs.md#symbol-2f8c936a01d4)；[`NationalSpire.PortraitStyleReferences.Store(NationalSpire.PortraitStyleImage, byte[])`](PortraitStyleReferences.cs.md#symbol-0a6c9f2034e7)

**调用：** [`NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool)`](ScopedDataFiles.cs.md#symbol-f26ffbdd1439)

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool)`；输入表达式：`Transfer(from, to, overwrite, true)`；返回值紧邻使用处：`ArrowExpressionClauseSyntax: => Transfer(from, to, overwrite, true)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-f26ffbdd1439"></a>

## `NationalSpire.ScopedDataFiles.Transfer(string, string, bool, bool) — private static void Transfer(string from, string to, bool overwrite, bool move)`

来源：源码第 273 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.ScopedDataFiles.Copy(string, string, bool)`](ScopedDataFiles.cs.md#symbol-52f9f282a487)；[`NationalSpire.ScopedDataFiles.Move(string, string, bool)`](ScopedDataFiles.cs.md#symbol-5f9d8a213e11)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`](ScopedDataFiles.cs.md#symbol-d3fdfaeb5dc9)；[`NationalSpire.ScopedDataFiles.Exists(string)`](ScopedDataFiles.cs.md#symbol-5c206c49f7e2)；[`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.NewIndex()`](ScopedDataFiles.cs.md#symbol-f132e4a4d8f4)；[`NationalSpire.ScopedDataFiles.Relative(string)`](ScopedDataFiles.cs.md#symbol-56e4822be5c1)；[`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`](ScopedDataFiles.cs.md#symbol-93aa4c30cbc4)；`System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；`System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；`System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；`System.IO.File.Copy(string, string, bool)`；`System.IO.File.Delete(string)`；`System.IO.File.Move(string, string, bool)`；`System.IO.File.ReadAllBytes(string)`；`System.IO.FileNotFoundException.FileNotFoundException(string?)`；`System.IO.IOException.IOException(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`；`NationalSpire.ScopedDataFiles.Exists(string)`；`NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.NewIndex()`；`NationalSpire.ScopedDataFiles.Relative(string)`；`NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`a.Access()`；返回值紧邻使用处：`UsingStatementSyntax: using (a.Access()) {              var src = a.Relative(from); var dest = a.Relative(to); var next = a.NewIndex();              if (!next.TryGetValue(src, out var entry)) throw new FileNotFoundException(from);              if (!overwrite && next.ContainsKey(dest)) throw new IOException("文件已存在：" + to);              if (move) next.Remove(src);              next[dest] = entry; a.Commit(next);          }`
- `NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`；输入表达式：`a.Commit(next)`；返回值紧邻使用处：`ExpressionStatementSyntax: a.Commit(next);`
- `NationalSpire.ScopedDataFiles.Exists(string)`；输入表达式：`Exists(to)`；返回值紧邻使用处：`BinaryExpressionSyntax: !overwrite && Exists(to)`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(from)`；返回值紧邻使用处：`IsPatternExpressionSyntax: For(from) is not {} a`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(to)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = For(to)`
- `NationalSpire.ScopedDataFiles.NewIndex()`；输入表达式：`a.NewIndex()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.NewIndex()`
- `NationalSpire.ScopedDataFiles.Relative(string)`；输入表达式：`a.Relative(from)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.Relative(from)`
- `NationalSpire.ScopedDataFiles.Relative(string)`；输入表达式：`a.Relative(to)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.Relative(to)`
- `NationalSpire.ScopedDataFiles.WriteAllBytes(string, byte[])`；输入表达式：`WriteAllBytes(to, File.ReadAllBytes(from))`；返回值紧邻使用处：`ExpressionStatementSyntax: WriteAllBytes(to, File.ReadAllBytes(from));`
- `System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；输入表达式：`next.ContainsKey(dest)`；返回值紧邻使用处：`BinaryExpressionSyntax: !overwrite && next.ContainsKey(dest)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；输入表达式：`next.Remove(src)`；返回值紧邻使用处：`ExpressionStatementSyntax: next.Remove(src);`
- `System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)`；输入表达式：`next.TryGetValue(src, out var entry)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !next.TryGetValue(src, out var entry)`
- `System.IO.File.Copy(string, string, bool)`；输入表达式：`File.Copy(from, to, overwrite)`；返回值紧邻使用处：`ExpressionStatementSyntax: File.Copy(from, to, overwrite);`
- `System.IO.File.Delete(string)`；输入表达式：`File.Delete(from)`；返回值紧邻使用处：`ExpressionStatementSyntax: File.Delete(from);`
- `System.IO.File.Move(string, string, bool)`；输入表达式：`File.Move(from, to, overwrite)`；返回值紧邻使用处：`ExpressionStatementSyntax: File.Move(from, to, overwrite);`
- `System.IO.File.ReadAllBytes(string)`；输入表达式：`File.ReadAllBytes(from)`；返回值紧邻使用处：`ArgumentSyntax: File.ReadAllBytes(from)`
- `System.IO.FileNotFoundException.FileNotFoundException(string?)`；输入表达式：`new FileNotFoundException(from)`；返回值紧邻使用处：`ThrowStatementSyntax: throw new FileNotFoundException(from);`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("跨资料目录移动或复制：" + to)`；返回值紧邻使用处：`ThrowStatementSyntax: throw new IOException("跨资料目录移动或复制：" + to);`
- `System.IO.IOException.IOException(string?)`；输入表达式：`new IOException("文件已存在：" + to)`；返回值紧邻使用处：`ThrowStatementSyntax: throw new IOException("文件已存在：" + to);`

**赋值（含属性/字段和局部值）：**

- `next[dest]` = `entry`

<a id="symbol-cc70ac134c17"></a>

## `NationalSpire.ScopedDataFiles.Delete(string) — internal static void Delete(string path)`

来源：源码第 291 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AppearanceLibrary.Save(string, NationalSpire.CharacterDesignPackage.Imported, string?)`](AppearanceLibrary.cs.md#symbol-c4c0756e8854)；[`NationalSpire.CareerStore.WriteMigrationBackup(string, NationalSpire.CareerData)`](CareerStore.cs.md#symbol-b3b7b0fe6cb0)；[`NationalSpire.CharacterDesignPackage.Installation.Dispose()`](CharacterDesignPackage.cs.md#symbol-9c5c348e084c)；[`NationalSpire.DateSceneAssetStore.Save(NationalSpire.CareerData, string, NationalSpire.DateSceneAssets)`](DateSceneAssets.cs.md#symbol-2bf1f40a912e)；[`NationalSpire.DateSceneAssetStore.Store(byte[], string)`](DateSceneAssets.cs.md#symbol-a774cf2421cf)；[`NationalSpire.DateSceneBackgrounds.Save(NationalSpire.DateBackgroundLibrary)`](DateSceneBackgrounds.cs.md#symbol-449c9ebefeb1)；[`NationalSpire.DateSceneMemories.Delete(NationalSpire.CareerData, string)`](DateSceneMemories.cs.md#symbol-a32b756f581f)；[`NationalSpire.DateSceneMemories.Save(NationalSpire.CareerData, NationalSpire.DateSceneMemory)`](DateSceneMemories.cs.md#symbol-4fa62fbdceed)；[`NationalSpire.Diagnostics.AppendLog(string, string)`](LogStorage.cs.md#symbol-fff9b7250296)；[`NationalSpire.Diagnostics.MigrateLogs()`](LogStorage.cs.md#symbol-1531bef92f07)；[`NationalSpire.PortraitDesignStore.Save(string, NationalSpire.PortraitDesign)`](PortraitDesignStore.cs.md#symbol-2f8c936a01d4)；[`NationalSpire.PortraitStyleReferences.Store(NationalSpire.PortraitStyleImage, byte[])`](PortraitStyleReferences.cs.md#symbol-0a6c9f2034e7)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`](ScopedDataFiles.cs.md#symbol-d3fdfaeb5dc9)；[`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.NewIndex()`](ScopedDataFiles.cs.md#symbol-f132e4a4d8f4)；[`NationalSpire.ScopedDataFiles.Relative(string)`](ScopedDataFiles.cs.md#symbol-56e4822be5c1)；`System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；`System.IO.File.Delete(string)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`；`NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.NewIndex()`；`NationalSpire.ScopedDataFiles.Relative(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`a.Access()`；返回值紧邻使用处：`UsingStatementSyntax: using (a.Access()) { var next = a.NewIndex(); if (next.Remove(a.Relative(path))) a.Commit(next); }`
- `NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`；输入表达式：`a.Commit(next)`；返回值紧邻使用处：`ExpressionStatementSyntax: a.Commit(next);`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`IsPatternExpressionSyntax: For(path) is not {} a`
- `NationalSpire.ScopedDataFiles.NewIndex()`；输入表达式：`a.NewIndex()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.NewIndex()`
- `NationalSpire.ScopedDataFiles.Relative(string)`；输入表达式：`a.Relative(path)`；返回值紧邻使用处：`ArgumentSyntax: a.Relative(path)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；输入表达式：`next.Remove(a.Relative(path))`；返回值紧邻使用处：`IfStatementSyntax: if (next.Remove(a.Relative(path))) a.Commit(next);`
- `System.IO.File.Delete(string)`；输入表达式：`File.Delete(path)`；返回值紧邻使用处：`ExpressionStatementSyntax: File.Delete(path);`

**赋值（含属性/字段和局部值）：**


<a id="symbol-28d4d190c828"></a>

## `NationalSpire.ScopedDataFiles.Prefix(string) — private string Prefix(string path)`

来源：源码第 296 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.ScopedDataFiles.DeleteFolder(string)`](ScopedDataFiles.cs.md#symbol-7ddcddbdb591)；[`NationalSpire.ScopedDataFiles.Folders(string)`](ScopedDataFiles.cs.md#symbol-bbf902b859bb)；[`NationalSpire.ScopedDataFiles.List(string, string, bool)`](ScopedDataFiles.cs.md#symbol-81da952649d0)；[`NationalSpire.ScopedDataFiles.MoveFolder(string, string)`](ScopedDataFiles.cs.md#symbol-8c982c0ea54b)

**调用：** [`NationalSpire.ScopedDataFiles.Relative(string)`](ScopedDataFiles.cs.md#symbol-56e4822be5c1)

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Relative(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Relative(string)`；输入表达式：`Relative(path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = Relative(path)`

**赋值（含属性/字段和局部值）：**


<a id="symbol-81da952649d0"></a>

## `NationalSpire.ScopedDataFiles.List(string, string, bool) — internal static string[] List(string path, string pattern = "*", bool recursive = false)`

来源：源码第 297 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AppearanceLibrary.List(NationalSpire.CareerData?)`](AppearanceLibrary.cs.md#symbol-a74de5ed53a9)；[`NationalSpire.CareerLibrary.Delete(string, string)`](CareerLibrary.cs.md#symbol-261c89b42954)；[`NationalSpire.CareerLibrary.SavedPaths(string)`](CareerLibrary.cs.md#symbol-a71cc99a02ca)；[`NationalSpire.DateSceneMemories.ForPerson(NationalSpire.CareerData, string, out string)`](DateSceneMemories.cs.md#symbol-8302de288689)；[`NationalSpire.Diagnostics.LegacyLogs(string, string)`](LogStorage.cs.md#symbol-365cff1c19cd)；[`NationalSpire.Diagnostics.LogFiles(string, string)`](LogStorage.cs.md#symbol-f84080f52bcb)；[`NationalSpire.Diagnostics.MigrateLogs()`](LogStorage.cs.md#symbol-1531bef92f07)；[`NationalSpire.ScopedDataFiles.HasFolder(string)`](ScopedDataFiles.cs.md#symbol-5820d7dd2b88)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.Prefix(string)`](ScopedDataFiles.cs.md#symbol-28d4d190c828)；`string?.AsSpan(int)`；`string.Replace(char, char)`；`string.StartsWith(string, System.StringComparison)`；`System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；`System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；`System.IO.Directory.Exists(string?)`；`System.IO.Directory.GetFiles(string, string, System.IO.SearchOption)`；`System.IO.Enumeration.FileSystemName.MatchesSimpleExpression(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, bool)`；`System.IO.Path.Combine(string, string)`；`System.IO.Path.GetFileName(string?)`；`System.ReadOnlySpan<T>.Contains<T>(T)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.files`；`NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.Prefix(string)`；`NationalSpire.ScopedDataFiles.root`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`a.Access()`；返回值紧邻使用处：`UsingStatementSyntax: using (a.Access()) {              string prefix = a.Prefix(path);              return a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && (recursive || !k.AsSpan(prefix.Length).Contains('/'))                  && FileSystemName.MatchesSimpleExpression(pattern, Path.GetFileName(k), true)).Select(k => Path.Combine(a.root, k.Replace('/', Path.DirectorySeparatorChar))).ToArray();          }`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`IsPatternExpressionSyntax: For(path) is not {} a`
- `NationalSpire.ScopedDataFiles.Prefix(string)`；输入表达式：`a.Prefix(path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.Prefix(path)`
- `string?.AsSpan(int)`；输入表达式：`k.AsSpan(prefix.Length)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: k.AsSpan(prefix.Length).Contains`
- `string.Replace(char, char)`；输入表达式：`k.Replace('/', Path.DirectorySeparatorChar)`；返回值紧邻使用处：`ArgumentSyntax: k.Replace('/', Path.DirectorySeparatorChar)`
- `string.StartsWith(string, System.StringComparison)`；输入表达式：`k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)`；返回值紧邻使用处：`BinaryExpressionSyntax: k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && (recursive || !k.AsSpan(prefix.Length).Contains('/'))`
- `System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；输入表达式：`a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && (recursive || !k.AsSpan(prefix.Length).Contains('/'))                  && FileSystemName.MatchesSimpleExpression(pattern, Path.GetFileName(k), true)).Select(k => Path.Combine(a.root, k.Replace('/', Path.DirectorySeparatorChar)))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && (recursive || !k.AsSpan(prefix.Length).Contains('/'))                  && FileSystemName.MatchesSimpleExpression(pattern, Path.GetFileName(k), true)).Select(k => Path.Combine(a.root, k.Replace('/', Path.DirectorySeparatorChar))).ToArray`
- `System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`；输入表达式：`a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && (recursive || !k.AsSpan(prefix.Length).Contains('/'))                  && FileSystemName.MatchesSimpleExpression(pattern, Path.GetFileName(k), true)).Select(k => Path.Combine(a.root, k.Replace('/', Path.DirectorySeparatorChar))).ToArray()`；返回值紧邻使用处：`ReturnStatementSyntax: return a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && (recursive || !k.AsSpan(prefix.Length).Contains('/'))                  && FileSystemName.MatchesSimpleExpression(pattern, Path.GetFileName(k), true)).Select(k => Path.Combine(a.root, k.Replace('/', Path.DirectorySeparatorChar))).ToArray();`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && (recursive || !k.AsSpan(prefix.Length).Contains('/'))                  && FileSystemName.MatchesSimpleExpression(pattern, Path.GetFileName(k), true))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && (recursive || !k.AsSpan(prefix.Length).Contains('/'))                  && FileSystemName.MatchesSimpleExpression(pattern, Path.GetFileName(k), true)).Select`
- `System.IO.Directory.Exists(string?)`；输入表达式：`Directory.Exists(path)`；返回值紧邻使用处：`ConditionalExpressionSyntax: Directory.Exists(path) ? Directory.GetFiles(path, pattern, recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly) : []`
- `System.IO.Directory.GetFiles(string, string, System.IO.SearchOption)`；输入表达式：`Directory.GetFiles(path, pattern, recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly)`；返回值紧邻使用处：`ConditionalExpressionSyntax: Directory.Exists(path) ? Directory.GetFiles(path, pattern, recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly) : []`
- `System.IO.Enumeration.FileSystemName.MatchesSimpleExpression(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, bool)`；输入表达式：`FileSystemName.MatchesSimpleExpression(pattern, Path.GetFileName(k), true)`；返回值紧邻使用处：`BinaryExpressionSyntax: k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && (recursive || !k.AsSpan(prefix.Length).Contains('/'))                  && FileSystemName.MatchesSimpleExpression(pattern, Path.GetFileName(k), true)`
- `System.IO.Path.Combine(string, string)`；输入表达式：`Path.Combine(a.root, k.Replace('/', Path.DirectorySeparatorChar))`；返回值紧邻使用处：`SimpleLambdaExpressionSyntax: k => Path.Combine(a.root, k.Replace('/', Path.DirectorySeparatorChar))`
- `System.IO.Path.GetFileName(string?)`；输入表达式：`Path.GetFileName(k)`；返回值紧邻使用处：`ArgumentSyntax: Path.GetFileName(k)`
- `System.ReadOnlySpan<T>.Contains<T>(T)`；输入表达式：`k.AsSpan(prefix.Length).Contains('/')`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !k.AsSpan(prefix.Length).Contains('/')`

**赋值（含属性/字段和局部值）：**


<a id="symbol-bbf902b859bb"></a>

## `NationalSpire.ScopedDataFiles.Folders(string) — internal static string[] Folders(string path)`

来源：源码第 306 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Coop.CoopStorage.List()`](Coop/CoopStorage.cs.md#symbol-987dca599488)；[`NationalSpire.Coop.CoopStorage.ListAsync()`](Coop/CoopStorage.cs.md#symbol-91a27633a0d4)；[`NationalSpire.Coop.CoopStorage.Save(NationalSpire.Coop.CoopWorld, byte[]?)`](Coop/CoopStorage.cs.md#symbol-a4c240447248)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.Prefix(string)`](ScopedDataFiles.cs.md#symbol-28d4d190c828)；`string.Split(char, System.StringSplitOptions)`；`string.StartsWith(string, System.StringComparison)`；`System.Collections.Generic.IEnumerable<TSource>.Distinct<TSource>(System.Collections.Generic.IEqualityComparer<TSource>?)`；`System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；`System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；`System.IO.Directory.Exists(string?)`；`System.IO.Directory.GetDirectories(string)`；`System.IO.Path.Combine(string, string)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.files`；`NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.Prefix(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`a.Access()`；返回值紧邻使用处：`UsingStatementSyntax: using (a.Access()) {              string prefix = a.Prefix(path);              return a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(k => k[prefix.Length..].Split('/'))                  .Where(parts => parts.Length > 1).Select(parts => Path.Combine(path, parts[0])).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();          }`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`IsPatternExpressionSyntax: For(path) is not {} a`
- `NationalSpire.ScopedDataFiles.Prefix(string)`；输入表达式：`a.Prefix(path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.Prefix(path)`
- `string.Split(char, System.StringSplitOptions)`；输入表达式：`k[prefix.Length..].Split('/')`；返回值紧邻使用处：`SimpleLambdaExpressionSyntax: k => k[prefix.Length..].Split('/')`
- `string.StartsWith(string, System.StringComparison)`；输入表达式：`k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)`；返回值紧邻使用处：`SimpleLambdaExpressionSyntax: k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)`
- `System.Collections.Generic.IEnumerable<TSource>.Distinct<TSource>(System.Collections.Generic.IEqualityComparer<TSource>?)`；输入表达式：`a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(k => k[prefix.Length..].Split('/'))                  .Where(parts => parts.Length > 1).Select(parts => Path.Combine(path, parts[0])).Distinct(StringComparer.OrdinalIgnoreCase)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(k => k[prefix.Length..].Split('/'))                  .Where(parts => parts.Length > 1).Select(parts => Path.Combine(path, parts[0])).Distinct(StringComparer.OrdinalIgnoreCase).ToArray`
- `System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；输入表达式：`a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(k => k[prefix.Length..].Split('/'))                  .Where(parts => parts.Length > 1).Select(parts => Path.Combine(path, parts[0]))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(k => k[prefix.Length..].Split('/'))                  .Where(parts => parts.Length > 1).Select(parts => Path.Combine(path, parts[0])).Distinct`
- `System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；输入表达式：`a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(k => k[prefix.Length..].Split('/'))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(k => k[prefix.Length..].Split('/'))                  .Where`
- `System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`；输入表达式：`a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(k => k[prefix.Length..].Split('/'))                  .Where(parts => parts.Length > 1).Select(parts => Path.Combine(path, parts[0])).Distinct(StringComparer.OrdinalIgnoreCase).ToArray()`；返回值紧邻使用处：`ReturnStatementSyntax: return a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(k => k[prefix.Length..].Split('/'))                  .Where(parts => parts.Length > 1).Select(parts => Path.Combine(path, parts[0])).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(k => k[prefix.Length..].Split('/'))                  .Where(parts => parts.Length > 1)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(k => k[prefix.Length..].Split('/'))                  .Where(parts => parts.Length > 1).Select`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select`
- `System.IO.Directory.Exists(string?)`；输入表达式：`Directory.Exists(path)`；返回值紧邻使用处：`ConditionalExpressionSyntax: Directory.Exists(path) ? Directory.GetDirectories(path) : []`
- `System.IO.Directory.GetDirectories(string)`；输入表达式：`Directory.GetDirectories(path)`；返回值紧邻使用处：`ConditionalExpressionSyntax: Directory.Exists(path) ? Directory.GetDirectories(path) : []`
- `System.IO.Path.Combine(string, string)`；输入表达式：`Path.Combine(path, parts[0])`；返回值紧邻使用处：`SimpleLambdaExpressionSyntax: parts => Path.Combine(path, parts[0])`

**赋值（含属性/字段和局部值）：**


<a id="symbol-8c982c0ea54b"></a>

## `NationalSpire.ScopedDataFiles.MoveFolder(string, string) — internal static void MoveFolder(string path, string destination)`

来源：源码第 315 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Coop.CoopStorage.Delete(string)`](Coop/CoopStorage.cs.md#symbol-cf3c1fbdf7f4)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`](ScopedDataFiles.cs.md#symbol-d3fdfaeb5dc9)；[`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.NewIndex()`](ScopedDataFiles.cs.md#symbol-f132e4a4d8f4)；[`NationalSpire.ScopedDataFiles.Prefix(string)`](ScopedDataFiles.cs.md#symbol-28d4d190c828)；`string.StartsWith(string, System.StringComparison)`；`System.Collections.Generic.Dictionary<TKey, TValue>.Add(TKey, TValue)`；`System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；`System.IO.Directory.CreateDirectory(string)`；`System.IO.Directory.Move(string, string)`；`System.IO.Path.GetDirectoryName(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`；`NationalSpire.ScopedDataFiles.files`；`NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.NewIndex()`；`NationalSpire.ScopedDataFiles.Prefix(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`a.Access()`；返回值紧邻使用处：`UsingStatementSyntax: using (a.Access()) {              string prefix = a.Prefix(path), dest = a.Prefix(destination); var next = a.NewIndex();              foreach (var pair in a.files.Where(p => p.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))) {                  next.Add(dest + pair.Key[prefix.Length..], pair.Value); next.Remove(pair.Key);              }              a.Commit(next);          }`
- `NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`；输入表达式：`a.Commit(next)`；返回值紧邻使用处：`ExpressionStatementSyntax: a.Commit(next);`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`IsPatternExpressionSyntax: For(path) is not {} a`
- `NationalSpire.ScopedDataFiles.NewIndex()`；输入表达式：`a.NewIndex()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.NewIndex()`
- `NationalSpire.ScopedDataFiles.Prefix(string)`；输入表达式：`a.Prefix(destination)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.Prefix(destination)`
- `NationalSpire.ScopedDataFiles.Prefix(string)`；输入表达式：`a.Prefix(path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.Prefix(path)`
- `string.StartsWith(string, System.StringComparison)`；输入表达式：`p.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)`；返回值紧邻使用处：`SimpleLambdaExpressionSyntax: p => p.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Add(TKey, TValue)`；输入表达式：`next.Add(dest + pair.Key[prefix.Length..], pair.Value)`；返回值紧邻使用处：`ExpressionStatementSyntax: next.Add(dest + pair.Key[prefix.Length..], pair.Value);`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；输入表达式：`next.Remove(pair.Key)`；返回值紧邻使用处：`ExpressionStatementSyntax: next.Remove(pair.Key);`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`a.files.Where(p => p.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (var pair in a.files.Where(p => p.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))) {                  next.Add(dest + pair.Key[prefix.Length..], pair.Value); next.Remove(pair.Key);              }`
- `System.IO.Directory.CreateDirectory(string)`；输入表达式：`Directory.CreateDirectory(Path.GetDirectoryName(destination)!)`；返回值紧邻使用处：`ExpressionStatementSyntax: Directory.CreateDirectory(Path.GetDirectoryName(destination)!);`
- `System.IO.Directory.Move(string, string)`；输入表达式：`Directory.Move(path, destination)`；返回值紧邻使用处：`ExpressionStatementSyntax: Directory.Move(path, destination);`
- `System.IO.Path.GetDirectoryName(string?)`；输入表达式：`Path.GetDirectoryName(destination)`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: Path.GetDirectoryName(destination)!`

**赋值（含属性/字段和局部值）：**


<a id="symbol-7ddcddbdb591"></a>

## `NationalSpire.ScopedDataFiles.DeleteFolder(string) — internal static void DeleteFolder(string path)`

来源：源码第 326 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.Coop.CoopStorage.Save(NationalSpire.Coop.CoopWorld, byte[]?)`](Coop/CoopStorage.cs.md#symbol-a4c240447248)

**调用：** [`NationalSpire.ScopedDataFiles.Access(bool)`](ScopedDataFiles.cs.md#symbol-1c766133efec)；[`NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`](ScopedDataFiles.cs.md#symbol-d3fdfaeb5dc9)；[`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.NewIndex()`](ScopedDataFiles.cs.md#symbol-f132e4a4d8f4)；[`NationalSpire.ScopedDataFiles.Prefix(string)`](ScopedDataFiles.cs.md#symbol-28d4d190c828)；`string.StartsWith(string, System.StringComparison)`；`System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；`System.IO.Directory.Delete(string, bool)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.Access(bool)`；`NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`；`NationalSpire.ScopedDataFiles.files`；`NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.NewIndex()`；`NationalSpire.ScopedDataFiles.Prefix(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.Access(bool)`；输入表达式：`a.Access()`；返回值紧邻使用处：`UsingStatementSyntax: using (a.Access()) {              string prefix = a.Prefix(path); var next = a.NewIndex();              foreach (var key in a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))) next.Remove(key);              a.Commit(next);          }`
- `NationalSpire.ScopedDataFiles.Commit(System.Collections.Generic.Dictionary<string, NationalSpire.ScopedDataFiles.Item>)`；输入表达式：`a.Commit(next)`；返回值紧邻使用处：`ExpressionStatementSyntax: a.Commit(next);`
- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`IsPatternExpressionSyntax: For(path) is not {} a`
- `NationalSpire.ScopedDataFiles.NewIndex()`；输入表达式：`a.NewIndex()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.NewIndex()`
- `NationalSpire.ScopedDataFiles.Prefix(string)`；输入表达式：`a.Prefix(path)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = a.Prefix(path)`
- `string.StartsWith(string, System.StringComparison)`；输入表达式：`k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)`；返回值紧邻使用处：`SimpleLambdaExpressionSyntax: k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；输入表达式：`next.Remove(key)`；返回值紧邻使用处：`ExpressionStatementSyntax: next.Remove(key);`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (var key in a.files.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))) next.Remove(key);`
- `System.IO.Directory.Delete(string, bool)`；输入表达式：`Directory.Delete(path, true)`；返回值紧邻使用处：`ExpressionStatementSyntax: Directory.Delete(path, true);`

**赋值（含属性/字段和局部值）：**


<a id="symbol-1604d5efab03"></a>

## `NationalSpire.ScopedDataFiles.EnsureFolder(string) — internal static void EnsureFolder(string path)`

来源：源码第 335 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AppearanceLibrary.Save(string, NationalSpire.CharacterDesignPackage.Imported, string?)`](AppearanceLibrary.cs.md#symbol-c4c0756e8854)；[`NationalSpire.CareerLibrary.Create(string, NationalSpire.CareerData)`](CareerLibrary.cs.md#symbol-bb2b0ce2be9d)；[`NationalSpire.CareerLibrary.Delete(string, string)`](CareerLibrary.cs.md#symbol-261c89b42954)；[`NationalSpire.CareerStore.Save(NationalSpire.CareerData?)`](CareerStore.cs.md#symbol-ad8f6e4706a1)；[`NationalSpire.Coop.CoopSettings.SaveLayout(NationalSpire.BroadcastUiState)`](Coop/CoopRuntime.cs.md#symbol-3613d13461fc)；[`NationalSpire.Coop.CoopStorage.BackupBeforeDevelopment(NationalSpire.Coop.CoopWorld, byte[]?)`](Coop/CoopStorage.cs.md#symbol-955953e36f17)；[`NationalSpire.Coop.CoopStorage.Delete(string)`](Coop/CoopStorage.cs.md#symbol-cf3c1fbdf7f4)；[`NationalSpire.Coop.CoopStorage.ImportArchive(byte[])`](Coop/CoopStorage.cs.md#symbol-73147f08e733)；[`NationalSpire.Coop.CoopStorage.Save(NationalSpire.Coop.CoopWorld, byte[]?)`](Coop/CoopStorage.cs.md#symbol-a4c240447248)；[`NationalSpire.DateSceneAssetStore.Save(NationalSpire.CareerData, string, NationalSpire.DateSceneAssets)`](DateSceneAssets.cs.md#symbol-2bf1f40a912e)；[`NationalSpire.DateSceneAssetStore.Store(byte[], string)`](DateSceneAssets.cs.md#symbol-a774cf2421cf)；[`NationalSpire.DateSceneBackgrounds.Save(NationalSpire.DateBackgroundLibrary)`](DateSceneBackgrounds.cs.md#symbol-449c9ebefeb1)；[`NationalSpire.DateSceneMemories.Save(NationalSpire.CareerData, NationalSpire.DateSceneMemory)`](DateSceneMemories.cs.md#symbol-4fa62fbdceed)；[`NationalSpire.PortraitDesignStore.Save(string, NationalSpire.PortraitDesign)`](PortraitDesignStore.cs.md#symbol-2f8c936a01d4)；[`NationalSpire.PortraitStyleReferences.Store(NationalSpire.PortraitStyleImage, byte[])`](PortraitStyleReferences.cs.md#symbol-0a6c9f2034e7)

**调用：** [`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；`System.IO.Directory.CreateDirectory(string)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.For(string)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`BinaryExpressionSyntax: For(path) == null`
- `System.IO.Directory.CreateDirectory(string)`；输入表达式：`Directory.CreateDirectory(path)`；返回值紧邻使用处：`ExpressionStatementSyntax: Directory.CreateDirectory(path);`

**赋值（含属性/字段和局部值）：**


<a id="symbol-5820d7dd2b88"></a>

## `NationalSpire.ScopedDataFiles.HasFolder(string) — internal static bool HasFolder(string path)`

来源：源码第 336 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.AppearanceLibrary.List(NationalSpire.CareerData?)`](AppearanceLibrary.cs.md#symbol-a74de5ed53a9)；[`NationalSpire.CareerLibrary.List(string)`](CareerLibrary.cs.md#symbol-49ca8927a7b3)；[`NationalSpire.Coop.CoopStorage.Delete(string)`](Coop/CoopStorage.cs.md#symbol-cf3c1fbdf7f4)；[`NationalSpire.Coop.CoopStorage.ImportArchive(byte[])`](Coop/CoopStorage.cs.md#symbol-73147f08e733)；[`NationalSpire.Diagnostics.MigrateLogs()`](LogStorage.cs.md#symbol-1531bef92f07)；[`NationalSpire.Diagnostics.SaveLoggingPerformance()`](LogPerformance.cs.md#symbol-076f9dd0d161)

**调用：** [`NationalSpire.ScopedDataFiles.For(string)`](ScopedDataFiles.cs.md#symbol-c172d4a47b32)；[`NationalSpire.ScopedDataFiles.List(string, string, bool)`](ScopedDataFiles.cs.md#symbol-81da952649d0)；`System.IO.Directory.Exists(string?)`

**字段、属性、事件及方法组引用：** `NationalSpire.ScopedDataFiles.For(string)`；`NationalSpire.ScopedDataFiles.List(string, string, bool)`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.ScopedDataFiles.For(string)`；输入表达式：`For(path)`；返回值紧邻使用处：`BinaryExpressionSyntax: For(path) == null`
- `NationalSpire.ScopedDataFiles.List(string, string, bool)`；输入表达式：`List(path, "*", true)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: List(path, "*", true).Length`
- `System.IO.Directory.Exists(string?)`；输入表达式：`Directory.Exists(path)`；返回值紧邻使用处：`ConditionalExpressionSyntax: For(path) == null ? Directory.Exists(path) : List(path, "*", true).Length != 0`

**赋值（含属性/字段和局部值）：**
