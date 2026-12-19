# OwnedClubSchedule.cs

[返回文件依赖索引](../SOURCE_MAP.md)

源码 SHA-256：`5724AC76EA3DE1A547B6729A17FC5E76E8FFF3557D4945613A7577CC95E81CC9`。来源：[源码](../../OwnedClubSchedule.cs)。匿名函数计入所属成员，局部函数单列；静态调用没有表达执行条件和先后次序。属性可能有副作用。

## 类型与字段

类型：`NationalSpire.OwnedClubSchedule`。

字段、事件及初始值（源码原样）：

```csharp
```

<a id="symbol-19434ea66feb"></a>

## `NationalSpire.OwnedClubSchedule.Join(NationalSpire.CareerData, string?, string[]?) — public static void Join(CareerData d, string? previousRegion = null, string[]? transferredRegions = null)`

来源：源码第 6 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.OwnedClubs.CreateCore(NationalSpire.CareerData, NationalSpire.ClubDraft, string[]?)`](OwnedClubs.cs.md#symbol-31a26b2c6e90)

**调用：** [`NationalSpire.EsportsWorld.PlayerLeague(NationalSpire.CareerData)`](EsportsWorld.cs.md#symbol-fcdf6a1b178e)；[`NationalSpire.OwnedClubs.CanJoinThisSeason(NationalSpire.CareerData)`](OwnedClubs.cs.md#symbol-9b2deafefa7e)；[`NationalSpire.OwnedClubSchedule.Rebuild(NationalSpire.CareerData, System.Collections.Generic.IEnumerable<string>)`](OwnedClubSchedule.cs.md#symbol-def76591afef)；`System.Collections.Generic.IEnumerable<TSource>.Concat<TSource>(System.Collections.Generic.IEnumerable<TSource>)`；`System.Collections.Generic.IEnumerable<TSource>.ToList<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；`System.InvalidOperationException.InvalidOperationException(string?)`；`System.Text.Json.JsonSerializer.Deserialize<TValue>(string, System.Text.Json.JsonSerializerOptions?)`；`System.Text.Json.JsonSerializer.Serialize<TValue>(TValue, System.Text.Json.JsonSerializerOptions?)`

**字段、属性、事件及方法组引用：** `NationalSpire.CareerData.Esports`；`NationalSpire.CareerData.Matches`；`NationalSpire.CareerMatch.CompetitionId`；`NationalSpire.EsportsCareer.OwnedClub`；`NationalSpire.EsportsWorld.PlayerLeague(NationalSpire.CareerData)`；`NationalSpire.OwnedClubs.CanJoinThisSeason(NationalSpire.CareerData)`；`NationalSpire.OwnedClubSchedule.Rebuild(NationalSpire.CareerData, System.Collections.Generic.IEnumerable<string>)`；`NationalSpire.OwnedClubState.PreviousLeague`；`NationalSpire.OwnedClubState.PreviousMatches`；`NationalSpire.WorldCompetition.Country`；`NationalSpire.WorldCompetition.Id`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.EsportsWorld.PlayerLeague(NationalSpire.CareerData)`；输入表达式：`EsportsWorld.PlayerLeague(d)`；返回值紧邻使用处：`BinaryExpressionSyntax: EsportsWorld.PlayerLeague(d) ?? throw new InvalidOperationException("本季联赛不存在。")`
- `NationalSpire.OwnedClubs.CanJoinThisSeason(NationalSpire.CareerData)`；输入表达式：`OwnedClubs.CanJoinThisSeason(d)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !OwnedClubs.CanJoinThisSeason(d)`
- `NationalSpire.OwnedClubSchedule.Rebuild(NationalSpire.CareerData, System.Collections.Generic.IEnumerable<string>)`；输入表达式：`Rebuild(d, new[] { old.Country, previousRegion ?? old.Country }.Concat(transferredRegions ?? []))`；返回值紧邻使用处：`ExpressionStatementSyntax: Rebuild(d, new[] { old.Country, previousRegion ?? old.Country }.Concat(transferredRegions ?? []));`
- `System.Collections.Generic.IEnumerable<TSource>.Concat<TSource>(System.Collections.Generic.IEnumerable<TSource>)`；输入表达式：`new[] { old.Country, previousRegion ?? old.Country }.Concat(transferredRegions ?? [])`；返回值紧邻使用处：`ArgumentSyntax: new[] { old.Country, previousRegion ?? old.Country }.Concat(transferredRegions ?? [])`
- `System.Collections.Generic.IEnumerable<TSource>.ToList<TSource>()`；输入表达式：`d.Matches.Where(m => m.CompetitionId == old.Id).ToList()`；返回值紧邻使用处：`ArgumentSyntax: d.Matches.Where(m => m.CompetitionId == old.Id).ToList()`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`d.Matches.Where(m => m.CompetitionId == old.Id)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: d.Matches.Where(m => m.CompetitionId == old.Id).ToList`
- `System.InvalidOperationException.InvalidOperationException(string?)`；输入表达式：`new InvalidOperationException("本季联赛不存在。")`；返回值紧邻使用处：`ThrowExpressionSyntax: throw new InvalidOperationException("本季联赛不存在。")`
- `System.InvalidOperationException.InvalidOperationException(string?)`；输入表达式：`new InvalidOperationException("联赛已经开始，不能创建俱乐部。")`；返回值紧邻使用处：`ThrowStatementSyntax: throw new InvalidOperationException("联赛已经开始，不能创建俱乐部。");`
- `System.Text.Json.JsonSerializer.Deserialize<TValue>(string, System.Text.Json.JsonSerializerOptions?)`；输入表达式：`System.Text.Json.JsonSerializer.Deserialize<List<CareerMatch>>(System.Text.Json.JsonSerializer.Serialize(d.Matches.Where(m => m.CompetitionId == old.Id).ToList()))`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: System.Text.Json.JsonSerializer.Deserialize<List<CareerMatch>>(System.Text.Json.JsonSerializer.Serialize(d.Matches.Where(m => m.CompetitionId == old.Id).ToList()))!`
- `System.Text.Json.JsonSerializer.Serialize<TValue>(TValue, System.Text.Json.JsonSerializerOptions?)`；输入表达式：`System.Text.Json.JsonSerializer.Serialize(d.Matches.Where(m => m.CompetitionId == old.Id).ToList())`；返回值紧邻使用处：`ArgumentSyntax: System.Text.Json.JsonSerializer.Serialize(d.Matches.Where(m => m.CompetitionId == old.Id).ToList())`

**赋值（含属性/字段和局部值）：**

- `own.PreviousLeague` = `old`
- `own.PreviousMatches` = `System.Text.Json.JsonSerializer.Deserialize<List<CareerMatch>>(System.Text.Json.JsonSerializer.Serialize(d.Matches.Where(m => m.CompetitionId == old.Id).ToList()))!`

<a id="symbol-def76591afef"></a>

## `NationalSpire.OwnedClubSchedule.Rebuild(NationalSpire.CareerData, System.Collections.Generic.IEnumerable<string>) — private static void Rebuild(CareerData d, IEnumerable<string> regions)`

来源：源码第 15 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.OwnedClubSchedule.ChangeRegion(NationalSpire.CareerData, string)`](OwnedClubSchedule.cs.md#symbol-b24bb65463ab)；[`NationalSpire.OwnedClubSchedule.Join(NationalSpire.CareerData, string?, string[]?)`](OwnedClubSchedule.cs.md#symbol-19434ea66feb)

**调用：** [`NationalSpire.CircuitWorld.BuildLeague(NationalSpire.CareerData, string, string)`](CircuitWorld.cs.md#symbol-a4180110ef1d)；[`NationalSpire.CircuitWorld.EnrollLeague(NationalSpire.CareerData, NationalSpire.WorldCompetition)`](CircuitWorld.cs.md#symbol-8744d18514f7)；[`NationalSpire.EsportsWorld.PlayerLeague(NationalSpire.CareerData)`](EsportsWorld.cs.md#symbol-fcdf6a1b178e)；`System.Collections.Generic.IEnumerable<TSource>.Distinct<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.Single<TSource>(System.Func<TSource, bool>)`；`System.Collections.Generic.List<T>.IndexOf(T)`；`System.Collections.Generic.List<T>.RemoveAll(System.Predicate<T>)`

**字段、属性、事件及方法组引用：** `NationalSpire.CareerData.Esports`；`NationalSpire.CareerData.Matches`；`NationalSpire.CareerData.Season`；`NationalSpire.CareerMatch.CompetitionId`；`NationalSpire.CircuitWorld.BuildLeague(NationalSpire.CareerData, string, string)`；`NationalSpire.CircuitWorld.EnrollLeague(NationalSpire.CareerData, NationalSpire.WorldCompetition)`；`NationalSpire.EsportsCareer.Competitions`；`NationalSpire.EsportsWorld.PlayerLeague(NationalSpire.CareerData)`；`NationalSpire.WorldCompetition.Country`；`NationalSpire.WorldCompetition.Id`；`NationalSpire.WorldCompetition.Kind`；`NationalSpire.WorldCompetition.Season`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.CircuitWorld.BuildLeague(NationalSpire.CareerData, string, string)`；输入表达式：`CircuitWorld.BuildLeague(d, region, $"league-{d.Season}-{region}-expanded")`；返回值紧邻使用处：`EqualsValueClauseSyntax: = CircuitWorld.BuildLeague(d, region, $"league-{d.Season}-{region}-expanded")`
- `NationalSpire.CircuitWorld.EnrollLeague(NationalSpire.CareerData, NationalSpire.WorldCompetition)`；输入表达式：`CircuitWorld.EnrollLeague(d, EsportsWorld.PlayerLeague(d)!)`；返回值紧邻使用处：`ExpressionStatementSyntax: CircuitWorld.EnrollLeague(d, EsportsWorld.PlayerLeague(d)!);`
- `NationalSpire.EsportsWorld.PlayerLeague(NationalSpire.CareerData)`；输入表达式：`EsportsWorld.PlayerLeague(d)`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: EsportsWorld.PlayerLeague(d)!`
- `System.Collections.Generic.IEnumerable<TSource>.Distinct<TSource>()`；输入表达式：`regions.Distinct()`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (string region in regions.Distinct())          {              var old = d.Esports.Competitions.Single(c => c.Season == d.Season && c.Kind == "league" && c.Country == region);              d.Matches.RemoveAll(m => m.CompetitionId == old.Id);              var league = CircuitWorld.BuildLeague(d, region, $"league-{d.Season}-{region}-expanded");              d.Esports.Competitions[d.Esports.Competitions.IndexOf(old)] = league;          }`
- `System.Collections.Generic.IEnumerable<TSource>.Single<TSource>(System.Func<TSource, bool>)`；输入表达式：`d.Esports.Competitions.Single(c => c.Season == d.Season && c.Kind == "league" && c.Country == region)`；返回值紧邻使用处：`EqualsValueClauseSyntax: = d.Esports.Competitions.Single(c => c.Season == d.Season && c.Kind == "league" && c.Country == region)`
- `System.Collections.Generic.List<T>.IndexOf(T)`；输入表达式：`d.Esports.Competitions.IndexOf(old)`；返回值紧邻使用处：`ArgumentSyntax: d.Esports.Competitions.IndexOf(old)`
- `System.Collections.Generic.List<T>.RemoveAll(System.Predicate<T>)`；输入表达式：`d.Matches.RemoveAll(m => m.CompetitionId == old.Id)`；返回值紧邻使用处：`ExpressionStatementSyntax: d.Matches.RemoveAll(m => m.CompetitionId == old.Id);`

**赋值（含属性/字段和局部值）：**

- `d.Esports.Competitions[d.Esports.Competitions.IndexOf(old)]` = `league`

<a id="symbol-b24bb65463ab"></a>

## `NationalSpire.OwnedClubSchedule.ChangeRegion(NationalSpire.CareerData, string) — public static string? ChangeRegion(CareerData d, string region)`

来源：源码第 26 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.OwnedClubs.Command(NationalSpire.CareerData, string, string, string)`](OwnedClubs.cs.md#symbol-12b38cf6ab67)

**调用：** [`NationalSpire.CareerStore.Save(NationalSpire.CareerData?)`](CareerStore.cs.md#symbol-ad8f6e4706a1)；[`NationalSpire.EsportsWorld.Club(NationalSpire.CareerData, string)`](EsportsWorld.cs.md#symbol-3ba0e806ba5c)；[`NationalSpire.OwnedClubs.CanJoinThisSeason(NationalSpire.CareerData)`](OwnedClubs.cs.md#symbol-9b2deafefa7e)；[`NationalSpire.OwnedClubs.IsOwner(NationalSpire.CareerData)`](OwnedClubs.cs.md#symbol-8c9ea9f33c3c)；[`NationalSpire.OwnedClubSchedule.Rebuild(NationalSpire.CareerData, System.Collections.Generic.IEnumerable<string>)`](OwnedClubSchedule.cs.md#symbol-def76591afef)；`System.Collections.Generic.IEnumerable<TSource>.Contains<TSource>(TSource)`；`System.Text.Json.JsonSerializer.Deserialize<TValue>(string, System.Text.Json.JsonSerializerOptions?)`；`System.Text.Json.JsonSerializer.Serialize<TValue>(TValue, System.Text.Json.JsonSerializerOptions?)`

**字段、属性、事件及方法组引用：** `NationalSpire.CareerClub.Country`；`NationalSpire.CareerData.Esports`；`NationalSpire.CareerData.Matches`；`NationalSpire.CareerData.Standings`；`NationalSpire.CareerStore.Save(NationalSpire.CareerData?)`；`NationalSpire.EsportsCareer.OwnedClub`；`NationalSpire.EsportsWorld.Club(NationalSpire.CareerData, string)`；`NationalSpire.EsportsWorld.Countries`；`NationalSpire.OwnedClubs.CanJoinThisSeason(NationalSpire.CareerData)`；`NationalSpire.OwnedClubs.IsOwner(NationalSpire.CareerData)`；`NationalSpire.OwnedClubSchedule.Rebuild(NationalSpire.CareerData, System.Collections.Generic.IEnumerable<string>)`；`NationalSpire.OwnedClubState.ClubId`；`NationalSpire.OwnedClubState.NextRegion`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.CareerStore.Save(NationalSpire.CareerData?)`；输入表达式：`CareerStore.Save(d)`；返回值紧邻使用处：`ExpressionStatementSyntax: CareerStore.Save(d);`
- `NationalSpire.EsportsWorld.Club(NationalSpire.CareerData, string)`；输入表达式：`EsportsWorld.Club(copy, own.ClubId)`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: EsportsWorld.Club(copy, own.ClubId)!`
- `NationalSpire.OwnedClubs.CanJoinThisSeason(NationalSpire.CareerData)`；输入表达式：`OwnedClubs.CanJoinThisSeason(copy)`；返回值紧邻使用处：`IfStatementSyntax: if (OwnedClubs.CanJoinThisSeason(copy))          {              string previous = club.Country;              club.Country = region; own.NextRegion = "";              Rebuild(copy, new[] { previous, region });          }          else own.NextRegion = region;`
- `NationalSpire.OwnedClubs.IsOwner(NationalSpire.CareerData)`；输入表达式：`OwnedClubs.IsOwner(d)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !OwnedClubs.IsOwner(d)`
- `NationalSpire.OwnedClubSchedule.Rebuild(NationalSpire.CareerData, System.Collections.Generic.IEnumerable<string>)`；输入表达式：`Rebuild(copy, new[] { previous, region })`；返回值紧邻使用处：`ExpressionStatementSyntax: Rebuild(copy, new[] { previous, region });`
- `System.Collections.Generic.IEnumerable<TSource>.Contains<TSource>(TSource)`；输入表达式：`EsportsWorld.Countries.Contains(region)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !EsportsWorld.Countries.Contains(region)`
- `System.Text.Json.JsonSerializer.Deserialize<TValue>(string, System.Text.Json.JsonSerializerOptions?)`；输入表达式：`System.Text.Json.JsonSerializer.Deserialize<CareerData>(System.Text.Json.JsonSerializer.Serialize(d))`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: System.Text.Json.JsonSerializer.Deserialize<CareerData>(System.Text.Json.JsonSerializer.Serialize(d))!`
- `System.Text.Json.JsonSerializer.Serialize<TValue>(TValue, System.Text.Json.JsonSerializerOptions?)`；输入表达式：`System.Text.Json.JsonSerializer.Serialize(d)`；返回值紧邻使用处：`ArgumentSyntax: System.Text.Json.JsonSerializer.Serialize(d)`

**赋值（含属性/字段和局部值）：**

- `(d.Esports, d.Matches, d.Standings)` = `original`
- `club.Country` = `region`
- `d.Esports` = `copy.Esports`
- `d.Matches` = `copy.Matches`
- `d.Standings` = `copy.Standings`
- `own.NextRegion` = `""`
- `own.NextRegion` = `region`

<a id="symbol-f50b11cb9486"></a>

## `NationalSpire.OwnedClubSchedule.ApplyNextRegion(NationalSpire.CareerData) — public static void ApplyNextRegion(CareerData d)`

来源：源码第 50 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CircuitWorld.StartSeason(NationalSpire.CareerData, bool)`](CircuitWorld.cs.md#symbol-845fab333acd)

**调用：** [`NationalSpire.EsportsWorld.Club(NationalSpire.CareerData, string)`](EsportsWorld.cs.md#symbol-3ba0e806ba5c)

**字段、属性、事件及方法组引用：** `NationalSpire.CareerClub.Country`；`NationalSpire.CareerData.Esports`；`NationalSpire.EsportsCareer.OwnedClub`；`NationalSpire.EsportsWorld.Club(NationalSpire.CareerData, string)`；`NationalSpire.OwnedClubState.ClubId`；`NationalSpire.OwnedClubState.NextRegion`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.EsportsWorld.Club(NationalSpire.CareerData, string)`；输入表达式：`EsportsWorld.Club(d, own.ClubId)`；返回值紧邻使用处：`IsPatternExpressionSyntax: EsportsWorld.Club(d, own.ClubId) is { } club`

**赋值（含属性/字段和局部值）：**

- `club.Country` = `own.NextRegion`
- `own.NextRegion` = `""`

<a id="symbol-d58acd091dd3"></a>

## `NationalSpire.OwnedClubSchedule.OfficialRoster(NationalSpire.CareerData) — public static List<string> OfficialRoster(CareerData d)`

来源：源码第 56 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CircuitWorld.BuildLeague(NationalSpire.CareerData, string, string)`](CircuitWorld.cs.md#symbol-a4180110ef1d)；[`NationalSpire.CircuitWorld.CreateFinals(NationalSpire.CareerData, bool)`](CircuitWorld.cs.md#symbol-cb2c18d20a39)；[`NationalSpire.CircuitWorld.EnsureHumanRosters(NationalSpire.CareerData)`](CircuitWorld.cs.md#symbol-dd22ca4c2081)；[`NationalSpire.LeagueRosterRepair.Apply(NationalSpire.CareerData, NationalSpire.WorldCompetition)`](LeagueRosterRepair.cs.md#symbol-fdba5c7c50e5)；[`NationalSpire.OwnedClubSchedule.RefreshClub(NationalSpire.CareerData, string)`](OwnedClubSchedule.cs.md#symbol-d65310152f62)；[`NationalSpire.OwnedClubSchedule.UpdateLineup(NationalSpire.CareerData, bool)`](OwnedClubSchedule.cs.md#symbol-57e159140286)

**调用：** [`NationalSpire.OwnedClubs.ActiveHumans(NationalSpire.CareerData)`](OwnedClubs.cs.md#symbol-49a6a4a933e2)；`System.Collections.Generic.IEnumerable<TSource>.Concat<TSource>(System.Collections.Generic.IEnumerable<TSource>)`；`System.Collections.Generic.IEnumerable<TSource>.FirstOrDefault<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.ToList<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`

**字段、属性、事件及方法组引用：** `NationalSpire.CareerData.CooperativeMembers`；`NationalSpire.CareerData.Esports`；`NationalSpire.CareerData.HumanIds`；`NationalSpire.EsportsCareer.OwnedClub`；`NationalSpire.OwnedClubs.ActiveHumans(NationalSpire.CareerData)`；`NationalSpire.OwnedClubState.ManagerId`；`NationalSpire.OwnedClubState.Starters`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.OwnedClubs.ActiveHumans(NationalSpire.CareerData)`；输入表达式：`OwnedClubs.ActiveHumans(d)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: OwnedClubs.ActiveHumans(d).Where`
- `System.Collections.Generic.IEnumerable<TSource>.Concat<TSource>(System.Collections.Generic.IEnumerable<TSource>)`；输入表达式：`new[] { "player" }.Concat(OwnedClubs.ActiveHumans(d).Where(id => id != (d.Esports.OwnedClub?.ManagerId ?? d.HumanIds.FirstOrDefault())))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: new[] { "player" }.Concat(OwnedClubs.ActiveHumans(d).Where(id => id != (d.Esports.OwnedClub?.ManagerId ?? d.HumanIds.FirstOrDefault()))).ToList`
- `System.Collections.Generic.IEnumerable<TSource>.FirstOrDefault<TSource>()`；输入表达式：`d.HumanIds.FirstOrDefault()`；返回值紧邻使用处：`BinaryExpressionSyntax: d.Esports.OwnedClub?.ManagerId ?? d.HumanIds.FirstOrDefault()`
- `System.Collections.Generic.IEnumerable<TSource>.ToList<TSource>()`；输入表达式：`d.Esports.OwnedClub!.Starters.ToList()`；返回值紧邻使用处：`ConditionalExpressionSyntax: d.CooperativeMembers > 1          ? new[] { "player" }.Concat(OwnedClubs.ActiveHumans(d).Where(id => id != (d.Esports.OwnedClub?.ManagerId ?? d.HumanIds.FirstOrDefault()))).ToList()          : d.Esports.OwnedClub!.Starters.ToList()`
- `System.Collections.Generic.IEnumerable<TSource>.ToList<TSource>()`；输入表达式：`new[] { "player" }.Concat(OwnedClubs.ActiveHumans(d).Where(id => id != (d.Esports.OwnedClub?.ManagerId ?? d.HumanIds.FirstOrDefault()))).ToList()`；返回值紧邻使用处：`ConditionalExpressionSyntax: d.CooperativeMembers > 1          ? new[] { "player" }.Concat(OwnedClubs.ActiveHumans(d).Where(id => id != (d.Esports.OwnedClub?.ManagerId ?? d.HumanIds.FirstOrDefault()))).ToList()          : d.Esports.OwnedClub!.Starters.ToList()`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`OwnedClubs.ActiveHumans(d).Where(id => id != (d.Esports.OwnedClub?.ManagerId ?? d.HumanIds.FirstOrDefault()))`；返回值紧邻使用处：`ArgumentSyntax: OwnedClubs.ActiveHumans(d).Where(id => id != (d.Esports.OwnedClub?.ManagerId ?? d.HumanIds.FirstOrDefault()))`

**赋值（含属性/字段和局部值）：**


<a id="symbol-cff14090b004"></a>

## `NationalSpire.OwnedClubSchedule.TransferArrived(NationalSpire.CareerData, string) — public static void TransferArrived(CareerData d, string seller)`

来源：源码第 59 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.OwnedClubs.ArriveTransfers(NationalSpire.CareerData)`](OwnedClubs.cs.md#symbol-2429e4910b3f)

**调用：** [`NationalSpire.CareerEngine.Person(NationalSpire.CareerData, string)`](CareerEngine.cs.md#symbol-e88f87203328)；[`NationalSpire.CircuitPeople.Replenish(NationalSpire.CareerData)`](CircuitPeople.cs.md#symbol-03130719dfb2)；[`NationalSpire.CoachLineups.Roster(NationalSpire.CareerData, string)`](CoachLineups.cs.md#symbol-e679a8998422)；[`NationalSpire.OwnedClubSchedule.SetLineup(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>)`](OwnedClubSchedule.cs.md#symbol-78f0326d7e56)；[`NationalSpire.OwnedClubSchedule.UpdateLineup(NationalSpire.CareerData, bool)`](OwnedClubSchedule.cs.md#symbol-57e159140286)；`NationalSpire.CareerStanding.CareerStanding()`；`System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；`System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；`System.Collections.Generic.HashSet<T>.Contains(T)`；`System.Collections.Generic.IEnumerable<TSource>.All<TSource>(System.Func<TSource, bool>)`；`System.Collections.Generic.IEnumerable<TSource>.Any<TSource>(System.Func<TSource, bool>)`；`System.Collections.Generic.IEnumerable<TSource>.SelectMany<TSource, TResult>(System.Func<TSource, System.Collections.Generic.IEnumerable<TResult>>)`；`System.Collections.Generic.IEnumerable<TSource>.Take<TSource>(int)`；`System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.ToHashSet<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.ToList<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；`System.Collections.Generic.List<T>.Add(T)`；`System.Collections.Generic.List<T>.AddRange(System.Collections.Generic.IEnumerable<T>)`；`System.Collections.Generic.List<T>.Contains(T)`；`System.Collections.Generic.List<T>.RemoveAll(System.Predicate<T>)`

**字段、属性、事件及方法组引用：** `NationalSpire.CareerData.Day`；`NationalSpire.CareerData.Esports`；`NationalSpire.CareerData.Season`；`NationalSpire.CareerEngine.Person(NationalSpire.CareerData, string)`；`NationalSpire.CareerPerson.ClubId`；`NationalSpire.CareerStanding.PersonId`；`NationalSpire.CircuitPeople.Replenish(NationalSpire.CareerData)`；`NationalSpire.CoachLineups.Roster(NationalSpire.CareerData, string)`；`NationalSpire.EsportsCareer.Competitions`；`NationalSpire.EsportsCareer.OwnedClub`；`NationalSpire.OwnedClubSchedule.SetLineup(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>)`；`NationalSpire.OwnedClubSchedule.UpdateLineup(NationalSpire.CareerData, bool)`；`NationalSpire.OwnedClubState.ClubId`；`NationalSpire.WorldCompetition.Cooperative`；`NationalSpire.WorldCompetition.EntrantClubs`；`NationalSpire.WorldCompetition.EntrantCountries`；`NationalSpire.WorldCompetition.Entrants`；`NationalSpire.WorldCompetition.Fixtures`；`NationalSpire.WorldCompetition.Kind`；`NationalSpire.WorldCompetition.Rosters`；`NationalSpire.WorldCompetition.Season`；`NationalSpire.WorldCompetition.Table`；`NationalSpire.WorldFixture.Day`；`NationalSpire.WorldFixture.Finished`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.CareerEngine.Person(NationalSpire.CareerData, string)`；输入表达式：`CareerEngine.Person(d, id)`；返回值紧邻使用处：`ConditionalAccessExpressionSyntax: CareerEngine.Person(d, id)?.ClubId`
- `NationalSpire.CareerStanding.CareerStanding()`；输入表达式：`new() { PersonId = id }`；返回值紧邻使用处：`ArgumentSyntax: new() { PersonId = id }`
- `NationalSpire.CircuitPeople.Replenish(NationalSpire.CareerData)`；输入表达式：`CircuitPeople.Replenish(d)`；返回值紧邻使用处：`ExpressionStatementSyntax: CircuitPeople.Replenish(d);`
- `NationalSpire.CoachLineups.Roster(NationalSpire.CareerData, string)`；输入表达式：`CoachLineups.Roster(d, seller)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: CoachLineups.Roster(d, seller).Where`
- `NationalSpire.OwnedClubSchedule.SetLineup(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>)`；输入表达式：`SetLineup(d, c, seller, roster)`；返回值紧邻使用处：`ExpressionStatementSyntax: SetLineup(d, c, seller, roster);`
- `NationalSpire.OwnedClubSchedule.UpdateLineup(NationalSpire.CareerData, bool)`；输入表达式：`UpdateLineup(d)`；返回值紧邻使用处：`ExpressionStatementSyntax: UpdateLineup(d);`
- `System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；输入表达式：`c.Rosters.ContainsKey(d.Esports.OwnedClub!.ClubId)`；返回值紧邻使用处：`BinaryExpressionSyntax: c.Rosters.ContainsKey(seller) || c.Rosters.ContainsKey(d.Esports.OwnedClub!.ClubId)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；输入表达式：`c.Rosters.ContainsKey(seller)`；返回值紧邻使用处：`BinaryExpressionSyntax: c.Rosters.ContainsKey(seller) || c.Rosters.ContainsKey(d.Esports.OwnedClub!.ClubId)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；输入表达式：`c.Rosters.ContainsKey(seller)`；返回值紧邻使用处：`BinaryExpressionSyntax: c.Season == d.Season && c.Kind == "league"              && c.Rosters.ContainsKey(seller)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；输入表达式：`c.EntrantClubs.Remove(id)`；返回值紧邻使用处：`ExpressionStatementSyntax: c.EntrantClubs.Remove(id);`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；输入表达式：`c.EntrantCountries.Remove(id)`；返回值紧邻使用处：`ExpressionStatementSyntax: c.EntrantCountries.Remove(id);`
- `System.Collections.Generic.HashSet<T>.Contains(T)`；输入表达式：`entrants.Contains(id)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !entrants.Contains(id)`
- `System.Collections.Generic.HashSet<T>.Contains(T)`；输入表达式：`entrants.Contains(row.PersonId)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !entrants.Contains(row.PersonId)`
- `System.Collections.Generic.IEnumerable<TSource>.All<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.Fixtures.All(f => !f.Finished && f.Day > d.Day)`；返回值紧邻使用处：`BinaryExpressionSyntax: c.Season == d.Season && c.Kind == "league"              && (c.Rosters.ContainsKey(seller) || c.Rosters.ContainsKey(d.Esports.OwnedClub!.ClubId))              && c.Fixtures.All(f => !f.Finished && f.Day > d.Day)`
- `System.Collections.Generic.IEnumerable<TSource>.All<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.Fixtures.All(f => !f.Finished)`；返回值紧邻使用处：`BinaryExpressionSyntax: c.Season == d.Season && c.Kind == "league"              && c.Rosters.ContainsKey(seller) && c.Fixtures.All(f => !f.Finished)`
- `System.Collections.Generic.IEnumerable<TSource>.All<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.Fixtures.All(f => f.Day > d.Day)`；返回值紧邻使用处：`BinaryExpressionSyntax: c.Season == d.Season && c.Kind == "league"              && c.Rosters.ContainsKey(seller) && c.Fixtures.All(f => !f.Finished) && c.Fixtures.All(f => f.Day > d.Day)`
- `System.Collections.Generic.IEnumerable<TSource>.Any<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.Rosters.Values.Any(r => r.Contains(id))`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !c.Rosters.Values.Any(r => r.Contains(id))`
- `System.Collections.Generic.IEnumerable<TSource>.Any<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.Table.Any(row => row.PersonId == id)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !c.Table.Any(row => row.PersonId == id)`
- `System.Collections.Generic.IEnumerable<TSource>.SelectMany<TSource, TResult>(System.Func<TSource, System.Collections.Generic.IEnumerable<TResult>>)`；输入表达式：`c.Rosters.Values.SelectMany(r => c.Cooperative ? r.Take(1) : r)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: c.Rosters.Values.SelectMany(r => c.Cooperative ? r.Take(1) : r).ToHashSet`
- `System.Collections.Generic.IEnumerable<TSource>.Take<TSource>(int)`；输入表达式：`CoachLineups.Roster(d, seller).Where(id => !roster.Contains(id)).Take(old.Count - roster.Count)`；返回值紧邻使用处：`ArgumentSyntax: CoachLineups.Roster(d, seller).Where(id => !roster.Contains(id)).Take(old.Count - roster.Count)`
- `System.Collections.Generic.IEnumerable<TSource>.Take<TSource>(int)`；输入表达式：`r.Take(1)`；返回值紧邻使用处：`ConditionalExpressionSyntax: c.Cooperative ? r.Take(1) : r`
- `System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`；输入表达式：`c.EntrantClubs.Keys.Where(id => !c.Rosters.Values.Any(r => r.Contains(id))).ToArray()`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (string id in c.EntrantClubs.Keys.Where(id => !c.Rosters.Values.Any(r => r.Contains(id))).ToArray())              { c.EntrantClubs.Remove(id); c.EntrantCountries.Remove(id); }`
- `System.Collections.Generic.IEnumerable<TSource>.ToHashSet<TSource>()`；输入表达式：`c.Rosters.Values.SelectMany(r => c.Cooperative ? r.Take(1) : r).ToHashSet()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = c.Rosters.Values.SelectMany(r => c.Cooperative ? r.Take(1) : r).ToHashSet()`
- `System.Collections.Generic.IEnumerable<TSource>.ToList<TSource>()`；输入表达式：`old.Where(id => CareerEngine.Person(d, id)?.ClubId == seller).ToList()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = old.Where(id => CareerEngine.Person(d, id)?.ClubId == seller).ToList()`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.EntrantClubs.Keys.Where(id => !c.Rosters.Values.Any(r => r.Contains(id)))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: c.EntrantClubs.Keys.Where(id => !c.Rosters.Values.Any(r => r.Contains(id))).ToArray`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`CoachLineups.Roster(d, seller).Where(id => !roster.Contains(id))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: CoachLineups.Roster(d, seller).Where(id => !roster.Contains(id)).Take`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`d.Esports.Competitions.Where(c => c.Season == d.Season && c.Kind == "league"              && (c.Rosters.ContainsKey(seller) || c.Rosters.ContainsKey(d.Esports.OwnedClub!.ClubId))              && c.Fixtures.All(f => !f.Finished && f.Day > d.Day))`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (var c in d.Esports.Competitions.Where(c => c.Season == d.Season && c.Kind == "league"              && (c.Rosters.ContainsKey(seller) || c.Rosters.ContainsKey(d.Esports.OwnedClub!.ClubId))              && c.Fixtures.All(f => !f.Finished && f.Day > d.Day)))          {              var entrants = c.Rosters.Values.SelectMany(r => c.Cooperative ? r.Take(1) : r).ToHashSet();              c.Entrants.RemoveAll(id => !entrants.Contains(id));              c.Table.RemoveAll(row => !entrants.Contains(row.PersonId));              foreach (string id in entrants)                  if (!c.Table.Any(row => row.PersonId == id)) c.Table.Add(new() { PersonId = id });              foreach (string id in c.EntrantClubs.Keys.Where(id => !c.Rosters.Values.Any(r => r.Contains(id))).ToArray())              { c.EntrantClubs.Remove(id); c.EntrantCountries.Remove(id); }          }`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`d.Esports.Competitions.Where(c => c.Season == d.Season && c.Kind == "league"              && c.Rosters.ContainsKey(seller) && c.Fixtures.All(f => !f.Finished) && c.Fixtures.All(f => f.Day > d.Day))`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (var c in d.Esports.Competitions.Where(c => c.Season == d.Season && c.Kind == "league"              && c.Rosters.ContainsKey(seller) && c.Fixtures.All(f => !f.Finished) && c.Fixtures.All(f => f.Day > d.Day)))          {              var old = c.Rosters[seller];              var roster = old.Where(id => CareerEngine.Person(d, id)?.ClubId == seller).ToList();              roster.AddRange(CoachLineups.Roster(d, seller).Where(id => !roster.Contains(id)).Take(old.Count - roster.Count));              SetLineup(d, c, seller, roster);          }`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`old.Where(id => CareerEngine.Person(d, id)?.ClubId == seller)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: old.Where(id => CareerEngine.Person(d, id)?.ClubId == seller).ToList`
- `System.Collections.Generic.List<T>.Add(T)`；输入表达式：`c.Table.Add(new() { PersonId = id })`；返回值紧邻使用处：`ExpressionStatementSyntax: c.Table.Add(new() { PersonId = id });`
- `System.Collections.Generic.List<T>.AddRange(System.Collections.Generic.IEnumerable<T>)`；输入表达式：`roster.AddRange(CoachLineups.Roster(d, seller).Where(id => !roster.Contains(id)).Take(old.Count - roster.Count))`；返回值紧邻使用处：`ExpressionStatementSyntax: roster.AddRange(CoachLineups.Roster(d, seller).Where(id => !roster.Contains(id)).Take(old.Count - roster.Count));`
- `System.Collections.Generic.List<T>.Contains(T)`；输入表达式：`r.Contains(id)`；返回值紧邻使用处：`SimpleLambdaExpressionSyntax: r => r.Contains(id)`
- `System.Collections.Generic.List<T>.Contains(T)`；输入表达式：`roster.Contains(id)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !roster.Contains(id)`
- `System.Collections.Generic.List<T>.RemoveAll(System.Predicate<T>)`；输入表达式：`c.Entrants.RemoveAll(id => !entrants.Contains(id))`；返回值紧邻使用处：`ExpressionStatementSyntax: c.Entrants.RemoveAll(id => !entrants.Contains(id));`
- `System.Collections.Generic.List<T>.RemoveAll(System.Predicate<T>)`；输入表达式：`c.Table.RemoveAll(row => !entrants.Contains(row.PersonId))`；返回值紧邻使用处：`ExpressionStatementSyntax: c.Table.RemoveAll(row => !entrants.Contains(row.PersonId));`

**赋值（含属性/字段和局部值）：**

- `PersonId` = `id`

<a id="symbol-57e159140286"></a>

## `NationalSpire.OwnedClubSchedule.UpdateLineup(NationalSpire.CareerData, bool) — public static void UpdateLineup(CareerData d, bool playerPositionChanged = false)`

来源：源码第 85 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CharacterDeletion.Delete(NationalSpire.CareerData, string)`](CharacterDeletion.cs.md#symbol-2eb70f838afa)；[`NationalSpire.CharacterDeletion.RepairStarters(NationalSpire.CareerData, bool)`](CharacterDeletion.cs.md#symbol-c88a1645b627)；[`NationalSpire.ClubCoaching.SetPlayerPosition(NationalSpire.CareerData, string, string)`](ClubCoaching.cs.md#symbol-68aeffe9f915)；[`NationalSpire.OwnedClubs.Recruit(NationalSpire.CareerData, NationalSpire.ClubSigning, NationalSpire.OwnedPlayerContract?)`](OwnedClubs.cs.md#symbol-bad0a27b1a6b)；[`NationalSpire.OwnedClubs.ReleaseContract(NationalSpire.CareerData, string, string)`](OwnedClubs.cs.md#symbol-1ea6ab9554d3)；[`NationalSpire.OwnedClubs.Swap(NationalSpire.CareerData, string, string)`](OwnedClubs.cs.md#symbol-581cdf4f2390)；[`NationalSpire.OwnedClubSchedule.TransferArrived(NationalSpire.CareerData, string)`](OwnedClubSchedule.cs.md#symbol-cff14090b004)

**调用：** [`NationalSpire.CharacterDeletion.DeletedStarterVacancy(NationalSpire.CareerData)`](CharacterDeletion.cs.md#symbol-a8f554428afa)；[`NationalSpire.CharacterDeletion.RepairStarters(NationalSpire.CareerData, bool)`](CharacterDeletion.cs.md#symbol-c88a1645b627)；[`NationalSpire.OwnedClubSchedule.OfficialRoster(NationalSpire.CareerData)`](OwnedClubSchedule.cs.md#symbol-d58acd091dd3)；[`NationalSpire.OwnedClubSchedule.SetLineup(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>)`](OwnedClubSchedule.cs.md#symbol-78f0326d7e56)；`System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；`System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；`System.Collections.Generic.HashSet<T>.Contains(T)`；`System.Collections.Generic.IEnumerable<TSource>.Concat<TSource>(System.Collections.Generic.IEnumerable<TSource>)`；`System.Collections.Generic.IEnumerable<TSource>.SelectMany<TSource, TResult>(System.Func<TSource, System.Collections.Generic.IEnumerable<TResult>>)`；`System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.ToHashSet<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；`System.Collections.Generic.List<T>.Remove(T)`；`System.Collections.Generic.List<T>.RemoveAll(System.Predicate<T>)`

**字段、属性、事件及方法组引用：** `NationalSpire.CareerData.Esports`；`NationalSpire.CareerData.Season`；`NationalSpire.CareerData.Standings`；`NationalSpire.CareerStanding.PersonId`；`NationalSpire.CharacterDeletion.DeletedStarterVacancy(NationalSpire.CareerData)`；`NationalSpire.CharacterDeletion.RepairStarters(NationalSpire.CareerData, bool)`；`NationalSpire.EsportsCareer.Competitions`；`NationalSpire.EsportsCareer.OwnedClub`；`NationalSpire.OwnedClubSchedule.OfficialRoster(NationalSpire.CareerData)`；`NationalSpire.OwnedClubSchedule.SetLineup(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>)`；`NationalSpire.OwnedClubState.ClubId`；`NationalSpire.WorldCompetition.EntrantClubs`；`NationalSpire.WorldCompetition.EntrantCountries`；`NationalSpire.WorldCompetition.Entrants`；`NationalSpire.WorldCompetition.Finished`；`NationalSpire.WorldCompetition.Fixtures`；`NationalSpire.WorldCompetition.Kind`；`NationalSpire.WorldCompetition.PlayerEntered`；`NationalSpire.WorldCompetition.PlayerReplacedId`；`NationalSpire.WorldCompetition.Rosters`；`NationalSpire.WorldCompetition.Season`；`NationalSpire.WorldCompetition.Table`；`NationalSpire.WorldCompetition.TeamEvent`；`NationalSpire.WorldFixture.AwayId`；`NationalSpire.WorldFixture.HomeId`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.CharacterDeletion.DeletedStarterVacancy(NationalSpire.CareerData)`；输入表达式：`CharacterDeletion.DeletedStarterVacancy(d)`；返回值紧邻使用处：`IfStatementSyntax: if (CharacterDeletion.DeletedStarterVacancy(d)) return;`
- `NationalSpire.CharacterDeletion.RepairStarters(NationalSpire.CareerData, bool)`；输入表达式：`CharacterDeletion.RepairStarters(d, updateSchedule: false)`；返回值紧邻使用处：`ExpressionStatementSyntax: CharacterDeletion.RepairStarters(d, updateSchedule: false);`
- `NationalSpire.OwnedClubSchedule.OfficialRoster(NationalSpire.CareerData)`；输入表达式：`OfficialRoster(d)`；返回值紧邻使用处：`ArgumentSyntax: OfficialRoster(d)`
- `NationalSpire.OwnedClubSchedule.SetLineup(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>)`；输入表达式：`SetLineup(d, c, own.ClubId, OfficialRoster(d))`；返回值紧邻使用处：`ExpressionStatementSyntax: SetLineup(d, c, own.ClubId, OfficialRoster(d));`
- `System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；输入表达式：`c.Rosters.ContainsKey(own.ClubId)`；返回值紧邻使用处：`BinaryExpressionSyntax: c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(own.ClubId)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；输入表达式：`c.EntrantClubs.Remove(id)`；返回值紧邻使用处：`ExpressionStatementSyntax: c.EntrantClubs.Remove(id);`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；输入表达式：`c.EntrantCountries.Remove(id)`；返回值紧邻使用处：`ExpressionStatementSyntax: c.EntrantCountries.Remove(id);`
- `System.Collections.Generic.HashSet<T>.Contains(T)`；输入表达式：`participants.Contains("player")`；返回值紧邻使用处：`AssignmentExpressionSyntax: c.PlayerEntered = participants.Contains("player")`
- `System.Collections.Generic.HashSet<T>.Contains(T)`；输入表达式：`participants.Contains(id)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !participants.Contains(id)`
- `System.Collections.Generic.IEnumerable<TSource>.Concat<TSource>(System.Collections.Generic.IEnumerable<TSource>)`；输入表达式：`c.Fixtures.SelectMany(f => new[] { f.HomeId, f.AwayId }).Concat(c.Rosters.Values.SelectMany(r => r))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: c.Fixtures.SelectMany(f => new[] { f.HomeId, f.AwayId }).Concat(c.Rosters.Values.SelectMany(r => r)).ToHashSet`
- `System.Collections.Generic.IEnumerable<TSource>.SelectMany<TSource, TResult>(System.Func<TSource, System.Collections.Generic.IEnumerable<TResult>>)`；输入表达式：`c.Fixtures.SelectMany(f => new[] { f.HomeId, f.AwayId })`；返回值紧邻使用处：`MemberAccessExpressionSyntax: c.Fixtures.SelectMany(f => new[] { f.HomeId, f.AwayId }).Concat`
- `System.Collections.Generic.IEnumerable<TSource>.SelectMany<TSource, TResult>(System.Func<TSource, System.Collections.Generic.IEnumerable<TResult>>)`；输入表达式：`c.Rosters.Values.SelectMany(r => r)`；返回值紧邻使用处：`ArgumentSyntax: c.Rosters.Values.SelectMany(r => r)`
- `System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`；输入表达式：`c.Entrants.Where(id => !participants.Contains(id)).ToArray()`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (string id in c.Entrants.Where(id => !participants.Contains(id)).ToArray())                  {                      c.Entrants.Remove(id); c.Table.RemoveAll(row => row.PersonId == id);                      c.EntrantClubs.Remove(id); c.EntrantCountries.Remove(id);                  }`
- `System.Collections.Generic.IEnumerable<TSource>.ToHashSet<TSource>()`；输入表达式：`c.Fixtures.SelectMany(f => new[] { f.HomeId, f.AwayId }).Concat(c.Rosters.Values.SelectMany(r => r)).ToHashSet()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = c.Fixtures.SelectMany(f => new[] { f.HomeId, f.AwayId }).Concat(c.Rosters.Values.SelectMany(r => r)).ToHashSet()`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.Entrants.Where(id => !participants.Contains(id))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: c.Entrants.Where(id => !participants.Contains(id)).ToArray`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`d.Esports.Competitions.Where(c => c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(own.ClubId))`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (var c in d.Esports.Competitions.Where(c => c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(own.ClubId)))          {              SetLineup(d, c, own.ClubId, OfficialRoster(d));              if (playerPositionChanged)              {                  // 当季出场由实际对阵保留，尚未出场的退报名者退出个人积分统计。                  var participants = c.Fixtures.SelectMany(f => new[] { f.HomeId, f.AwayId }).Concat(c.Rosters.Values.SelectMany(r => r)).ToHashSet();                  foreach (string id in c.Entrants.Where(id => !participants.Contains(id)).ToArray())                  {                      c.Entrants.Remove(id); c.Table.RemoveAll(row => row.PersonId == id);                      c.EntrantClubs.Remove(id); c.EntrantCountries.Remove(id);                  }                  c.PlayerEntered = participants.Contains("player"); c.PlayerReplacedId = "";                  if (c.Kind == "league") d.Standings = c.PlayerEntered ? c.Table : [];              }          }`
- `System.Collections.Generic.List<T>.Remove(T)`；输入表达式：`c.Entrants.Remove(id)`；返回值紧邻使用处：`ExpressionStatementSyntax: c.Entrants.Remove(id);`
- `System.Collections.Generic.List<T>.RemoveAll(System.Predicate<T>)`；输入表达式：`c.Table.RemoveAll(row => row.PersonId == id)`；返回值紧邻使用处：`ExpressionStatementSyntax: c.Table.RemoveAll(row => row.PersonId == id);`

**赋值（含属性/字段和局部值）：**

- `c.PlayerEntered` = `participants.Contains("player")`
- `c.PlayerReplacedId` = `""`
- `d.Standings` = `c.PlayerEntered ? c.Table : []`

<a id="symbol-f0ca76b12647"></a>

## `NationalSpire.OwnedClubSchedule.PlayerPositionTiming(NationalSpire.CareerData) — public static string PlayerPositionTiming(CareerData d)`

来源：源码第 107 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CareerScreen.PlayerPositionDialog(NationalSpire.CareerData, string?)`](CoachScreen.cs.md#symbol-a537f69fc7d9)

**调用：** [`NationalSpire.CircuitWorld.ActiveTie(NationalSpire.CareerData, System.Collections.Generic.IEnumerable<NationalSpire.WorldFixture>)`](CircuitWorld.cs.md#symbol-055c6e88b6b6)；[`NationalSpire.CircuitWorld.RoundName(NationalSpire.WorldCompetition, int)`](CircuitWorld.cs.md#symbol-b35defbcdb7c)；[`NationalSpire.PrivateAppointments.DateText(NationalSpire.CareerData, int)`](PrivateAppointments.cs.md#symbol-1c549626b284)；`System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；`System.Collections.Generic.IEnumerable<TSource>.All<TSource>(System.Func<TSource, bool>)`；`System.Collections.Generic.IEnumerable<TSource>.First<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.FirstOrDefault<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.GroupBy<TSource, TKey>(System.Func<TSource, TKey>)`；`System.Collections.Generic.IEnumerable<TSource>.OrderBy<TSource, TKey>(System.Func<TSource, TKey>)`；`System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；`System.Collections.Generic.IEnumerable<TSource>.SelectMany<TSource, TResult>(System.Func<TSource, System.Collections.Generic.IEnumerable<TResult>>)`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`

**字段、属性、事件及方法组引用：** `(NationalSpire.WorldCompetition Competition, NationalSpire.WorldFixture Fixture).Competition`；`(NationalSpire.WorldCompetition Competition, NationalSpire.WorldFixture Fixture).Fixture`；`NationalSpire.CareerData.Esports`；`NationalSpire.CareerData.Season`；`NationalSpire.CircuitWorld.ActiveTie(NationalSpire.CareerData, System.Collections.Generic.IEnumerable<NationalSpire.WorldFixture>)`；`NationalSpire.CircuitWorld.RoundName(NationalSpire.WorldCompetition, int)`；`NationalSpire.EsportsCareer.Competitions`；`NationalSpire.EsportsCareer.OwnedClub`；`NationalSpire.OwnedClubState.ClubId`；`NationalSpire.PrivateAppointments.DateText(NationalSpire.CareerData, int)`；`NationalSpire.WorldCompetition.Finished`；`NationalSpire.WorldCompetition.Fixtures`；`NationalSpire.WorldCompetition.Name`；`NationalSpire.WorldCompetition.Rosters`；`NationalSpire.WorldCompetition.Season`；`NationalSpire.WorldCompetition.TeamEvent`；`NationalSpire.WorldFixture.AwayTeam`；`NationalSpire.WorldFixture.Day`；`NationalSpire.WorldFixture.Finished`；`NationalSpire.WorldFixture.HomeTeam`；`NationalSpire.WorldFixture.Round`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.CircuitWorld.ActiveTie(NationalSpire.CareerData, System.Collections.Generic.IEnumerable<NationalSpire.WorldFixture>)`；输入表达式：`CircuitWorld.ActiveTie(d, tie)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !CircuitWorld.ActiveTie(d, tie)`
- `NationalSpire.CircuitWorld.RoundName(NationalSpire.WorldCompetition, int)`；输入表达式：`CircuitWorld.RoundName(upcoming.Competition, upcoming.Fixture.Round)`；返回值紧邻使用处：`BinaryExpressionSyntax: "从" + PrivateAppointments.DateText(d, upcoming.Fixture.Day) + "的" + upcoming.Competition.Name + " · "                  + CircuitWorld.RoundName(upcoming.Competition, upcoming.Fixture.Round)`
- `NationalSpire.PrivateAppointments.DateText(NationalSpire.CareerData, int)`；输入表达式：`PrivateAppointments.DateText(d, upcoming.Fixture.Day)`；返回值紧邻使用处：`BinaryExpressionSyntax: "从" + PrivateAppointments.DateText(d, upcoming.Fixture.Day)`
- `System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；输入表达式：`c.Rosters.ContainsKey(club)`；返回值紧邻使用处：`BinaryExpressionSyntax: c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(club)`
- `System.Collections.Generic.IEnumerable<TSource>.All<TSource>(System.Func<TSource, bool>)`；输入表达式：`tie.All(f => !f.Finished)`；返回值紧邻使用处：`BinaryExpressionSyntax: tie.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, tie)`
- `System.Collections.Generic.IEnumerable<TSource>.First<TSource>()`；输入表达式：`tie.First()`；返回值紧邻使用处：`ArgumentSyntax: Fixture: tie.First()`
- `System.Collections.Generic.IEnumerable<TSource>.FirstOrDefault<TSource>()`；输入表达式：`d.Esports.Competitions.Where(c => c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(club))              .SelectMany(c => c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)                  .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam))                  .Where(tie => tie.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, tie))                  .Select(tie => (Competition: c, Fixture: tie.First())))              .OrderBy(x => x.Fixture.Day).FirstOrDefault()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = d.Esports.Competitions.Where(c => c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(club))              .SelectMany(c => c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)                  .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam))                  .Where(tie => tie.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, tie))                  .Select(tie => (Competition: c, Fixture: tie.First())))              .OrderBy(x => x.Fixture.Day).FirstOrDefault()`
- `System.Collections.Generic.IEnumerable<TSource>.GroupBy<TSource, TKey>(System.Func<TSource, TKey>)`；输入表达式：`c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)                  .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)                  .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam))                  .Where`
- `System.Collections.Generic.IEnumerable<TSource>.OrderBy<TSource, TKey>(System.Func<TSource, TKey>)`；输入表达式：`d.Esports.Competitions.Where(c => c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(club))              .SelectMany(c => c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)                  .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam))                  .Where(tie => tie.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, tie))                  .Select(tie => (Competition: c, Fixture: tie.First())))              .OrderBy(x => x.Fixture.Day)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: d.Esports.Competitions.Where(c => c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(club))              .SelectMany(c => c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)                  .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam))                  .Where(tie => tie.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, tie))                  .Select(tie => (Competition: c, Fixture: tie.First())))              .OrderBy(x => x.Fixture.Day).FirstOrDefault`
- `System.Collections.Generic.IEnumerable<TSource>.Select<TSource, TResult>(System.Func<TSource, TResult>)`；输入表达式：`c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)                  .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam))                  .Where(tie => tie.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, tie))                  .Select(tie => (Competition: c, Fixture: tie.First()))`；返回值紧邻使用处：`SimpleLambdaExpressionSyntax: c => c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)                  .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam))                  .Where(tie => tie.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, tie))                  .Select(tie => (Competition: c, Fixture: tie.First()))`
- `System.Collections.Generic.IEnumerable<TSource>.SelectMany<TSource, TResult>(System.Func<TSource, System.Collections.Generic.IEnumerable<TResult>>)`；输入表达式：`d.Esports.Competitions.Where(c => c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(club))              .SelectMany(c => c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)                  .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam))                  .Where(tie => tie.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, tie))                  .Select(tie => (Competition: c, Fixture: tie.First())))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: d.Esports.Competitions.Where(c => c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(club))              .SelectMany(c => c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)                  .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam))                  .Where(tie => tie.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, tie))                  .Select(tie => (Competition: c, Fixture: tie.First())))              .OrderBy`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)                  .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam))                  .Where(tie => tie.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, tie))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)                  .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam))                  .Where(tie => tie.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, tie))                  .Select`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)                  .GroupBy`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`d.Esports.Competitions.Where(c => c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(club))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: d.Esports.Competitions.Where(c => c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(club))              .SelectMany`

**赋值（含属性/字段和局部值）：**


<a id="symbol-d65310152f62"></a>

## `NationalSpire.OwnedClubSchedule.RefreshClub(NationalSpire.CareerData, string) — public static void RefreshClub(CareerData d, string club)`

来源：源码第 120 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.ClubDeparture.Leave(NationalSpire.CareerData)`](ClubDeparture.cs.md#symbol-1579a5b3a3c8)；[`NationalSpire.OwnedClubs.ArriveTransfers(NationalSpire.CareerData)`](OwnedClubs.cs.md#symbol-2429e4910b3f)

**调用：** [`NationalSpire.CoachLineups.Roster(NationalSpire.CareerData, string)`](CoachLineups.cs.md#symbol-e679a8998422)；[`NationalSpire.OwnedClubSchedule.OfficialRoster(NationalSpire.CareerData)`](OwnedClubSchedule.cs.md#symbol-d58acd091dd3)；[`NationalSpire.OwnedClubSchedule.RefreshRoster(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>)`](OwnedClubSchedule.cs.md#symbol-6dd76ce51c51)；`System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`

**字段、属性、事件及方法组引用：** `NationalSpire.CareerData.Esports`；`NationalSpire.CareerData.Season`；`NationalSpire.CoachLineups.Roster(NationalSpire.CareerData, string)`；`NationalSpire.EsportsCareer.Competitions`；`NationalSpire.EsportsCareer.OwnedClub`；`NationalSpire.OwnedClubSchedule.OfficialRoster(NationalSpire.CareerData)`；`NationalSpire.OwnedClubSchedule.RefreshRoster(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>)`；`NationalSpire.OwnedClubState.ClubId`；`NationalSpire.WorldCompetition.Finished`；`NationalSpire.WorldCompetition.Rosters`；`NationalSpire.WorldCompetition.Season`；`NationalSpire.WorldCompetition.TeamEvent`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.CoachLineups.Roster(NationalSpire.CareerData, string)`；输入表达式：`CoachLineups.Roster(d, club)`；返回值紧邻使用处：`ConditionalExpressionSyntax: d.Esports.OwnedClub?.ClubId == club ? OfficialRoster(d) : CoachLineups.Roster(d, club)`
- `NationalSpire.OwnedClubSchedule.OfficialRoster(NationalSpire.CareerData)`；输入表达式：`OfficialRoster(d)`；返回值紧邻使用处：`ConditionalExpressionSyntax: d.Esports.OwnedClub?.ClubId == club ? OfficialRoster(d) : CoachLineups.Roster(d, club)`
- `NationalSpire.OwnedClubSchedule.RefreshRoster(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>)`；输入表达式：`RefreshRoster(d, c, club, roster)`；返回值紧邻使用处：`ExpressionStatementSyntax: RefreshRoster(d, c, club, roster);`
- `System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)`；输入表达式：`c.Rosters.ContainsKey(club)`；返回值紧邻使用处：`BinaryExpressionSyntax: c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(club)`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`d.Esports.Competitions.Where(c => c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(club))`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (var c in d.Esports.Competitions.Where(c => c.Season == d.Season && !c.Finished && c.TeamEvent && c.Rosters.ContainsKey(club)))              RefreshRoster(d, c, club, roster);`

**赋值（含属性/字段和局部值）：**


<a id="symbol-6dd76ce51c51"></a>

## `NationalSpire.OwnedClubSchedule.RefreshRoster(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>) — public static void RefreshRoster(CareerData d, WorldCompetition c, string club, List<string> roster)`

来源：源码第 126 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.CircuitWorld.EnrollLeague(NationalSpire.CareerData, NationalSpire.WorldCompetition)`](CircuitWorld.cs.md#symbol-8744d18514f7)；[`NationalSpire.OwnedClubSchedule.RefreshClub(NationalSpire.CareerData, string)`](OwnedClubSchedule.cs.md#symbol-d65310152f62)

**调用：** [`NationalSpire.OwnedClubSchedule.SetLineup(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>)`](OwnedClubSchedule.cs.md#symbol-78f0326d7e56)；`System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；`System.Collections.Generic.HashSet<T>.Contains(T)`；`System.Collections.Generic.IEnumerable<TSource>.Any<TSource>(System.Func<TSource, bool>)`；`System.Collections.Generic.IEnumerable<TSource>.Concat<TSource>(System.Collections.Generic.IEnumerable<TSource>)`；`System.Collections.Generic.IEnumerable<TSource>.SelectMany<TSource, TResult>(System.Func<TSource, System.Collections.Generic.IEnumerable<TResult>>)`；`System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.ToHashSet<TSource>()`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；`System.Collections.Generic.List<T>.Contains(T)`；`System.Collections.Generic.List<T>.Remove(T)`；`System.Collections.Generic.List<T>.RemoveAll(System.Predicate<T>)`

**字段、属性、事件及方法组引用：** `NationalSpire.CareerStanding.PersonId`；`NationalSpire.OwnedClubSchedule.SetLineup(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>)`；`NationalSpire.WorldCompetition.EntrantClubs`；`NationalSpire.WorldCompetition.EntrantCountries`；`NationalSpire.WorldCompetition.Entrants`；`NationalSpire.WorldCompetition.Fixtures`；`NationalSpire.WorldCompetition.PlayerEntered`；`NationalSpire.WorldCompetition.PlayerReplacedId`；`NationalSpire.WorldCompetition.Rosters`；`NationalSpire.WorldCompetition.Table`；`NationalSpire.WorldFixture.AwayId`；`NationalSpire.WorldFixture.Finished`；`NationalSpire.WorldFixture.HomeId`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.OwnedClubSchedule.SetLineup(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>)`；输入表达式：`SetLineup(d, c, club, roster)`；返回值紧邻使用处：`ExpressionStatementSyntax: SetLineup(d, c, club, roster);`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；输入表达式：`c.EntrantClubs.Remove(id)`；返回值紧邻使用处：`ExpressionStatementSyntax: c.EntrantClubs.Remove(id);`
- `System.Collections.Generic.Dictionary<TKey, TValue>.Remove(TKey)`；输入表达式：`c.EntrantCountries.Remove(id)`；返回值紧邻使用处：`ExpressionStatementSyntax: c.EntrantCountries.Remove(id);`
- `System.Collections.Generic.HashSet<T>.Contains(T)`；输入表达式：`participants.Contains(id)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !participants.Contains(id)`
- `System.Collections.Generic.IEnumerable<TSource>.Any<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.Fixtures.Any(f => !f.Finished && (f.HomeId == "player" || f.AwayId == "player"))`；返回值紧邻使用处：`BinaryExpressionSyntax: c.Rosters.Values.Any(r => r.Contains("player")) || c.Fixtures.Any(f => !f.Finished && (f.HomeId == "player" || f.AwayId == "player"))`
- `System.Collections.Generic.IEnumerable<TSource>.Any<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.Rosters.Values.Any(r => r.Contains("player"))`；返回值紧邻使用处：`BinaryExpressionSyntax: c.Rosters.Values.Any(r => r.Contains("player")) || c.Fixtures.Any(f => !f.Finished && (f.HomeId == "player" || f.AwayId == "player"))`
- `System.Collections.Generic.IEnumerable<TSource>.Concat<TSource>(System.Collections.Generic.IEnumerable<TSource>)`；输入表达式：`c.Fixtures.SelectMany(f => new[] { f.HomeId, f.AwayId }).Concat(c.Rosters.Values.SelectMany(r => r))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: c.Fixtures.SelectMany(f => new[] { f.HomeId, f.AwayId }).Concat(c.Rosters.Values.SelectMany(r => r)).ToHashSet`
- `System.Collections.Generic.IEnumerable<TSource>.SelectMany<TSource, TResult>(System.Func<TSource, System.Collections.Generic.IEnumerable<TResult>>)`；输入表达式：`c.Fixtures.SelectMany(f => new[] { f.HomeId, f.AwayId })`；返回值紧邻使用处：`MemberAccessExpressionSyntax: c.Fixtures.SelectMany(f => new[] { f.HomeId, f.AwayId }).Concat`
- `System.Collections.Generic.IEnumerable<TSource>.SelectMany<TSource, TResult>(System.Func<TSource, System.Collections.Generic.IEnumerable<TResult>>)`；输入表达式：`c.Rosters.Values.SelectMany(r => r)`；返回值紧邻使用处：`ArgumentSyntax: c.Rosters.Values.SelectMany(r => r)`
- `System.Collections.Generic.IEnumerable<TSource>.ToArray<TSource>()`；输入表达式：`c.Entrants.Where(id => !participants.Contains(id)).ToArray()`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (string id in c.Entrants.Where(id => !participants.Contains(id)).ToArray())          {              c.Entrants.Remove(id); c.Table.RemoveAll(row => row.PersonId == id);              c.EntrantClubs.Remove(id); c.EntrantCountries.Remove(id);          }`
- `System.Collections.Generic.IEnumerable<TSource>.ToHashSet<TSource>()`；输入表达式：`c.Fixtures.SelectMany(f => new[] { f.HomeId, f.AwayId }).Concat(c.Rosters.Values.SelectMany(r => r)).ToHashSet()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = c.Fixtures.SelectMany(f => new[] { f.HomeId, f.AwayId }).Concat(c.Rosters.Values.SelectMany(r => r)).ToHashSet()`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.Entrants.Where(id => !participants.Contains(id))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: c.Entrants.Where(id => !participants.Contains(id)).ToArray`
- `System.Collections.Generic.List<T>.Contains(T)`；输入表达式：`c.Rosters[club].Contains("player")`；返回值紧邻使用处：`BinaryExpressionSyntax: c.Rosters[club].Contains("player") && !roster.Contains("player")`
- `System.Collections.Generic.List<T>.Contains(T)`；输入表达式：`r.Contains("player")`；返回值紧邻使用处：`SimpleLambdaExpressionSyntax: r => r.Contains("player")`
- `System.Collections.Generic.List<T>.Contains(T)`；输入表达式：`roster.Contains("player")`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !roster.Contains("player")`
- `System.Collections.Generic.List<T>.Remove(T)`；输入表达式：`c.Entrants.Remove(id)`；返回值紧邻使用处：`ExpressionStatementSyntax: c.Entrants.Remove(id);`
- `System.Collections.Generic.List<T>.RemoveAll(System.Predicate<T>)`；输入表达式：`c.Table.RemoveAll(row => row.PersonId == id)`；返回值紧邻使用处：`ExpressionStatementSyntax: c.Table.RemoveAll(row => row.PersonId == id);`

**赋值（含属性/字段和局部值）：**

- `c.PlayerEntered` = `c.Rosters.Values.Any(r => r.Contains("player")) || c.Fixtures.Any(f => !f.Finished && (f.HomeId == "player" || f.AwayId == "player"))`
- `c.PlayerReplacedId` = `""`

<a id="symbol-78f0326d7e56"></a>

## `NationalSpire.OwnedClubSchedule.SetLineup(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>) — private static void SetLineup(CareerData d, WorldCompetition c, string club, List<string> roster)`

来源：源码第 140 行。签名列出参数、默认值和返回类型。输出业务用途见流程文档。

**调用者：** [`NationalSpire.OwnedClubSchedule.RefreshRoster(NationalSpire.CareerData, NationalSpire.WorldCompetition, string, System.Collections.Generic.List<string>)`](OwnedClubSchedule.cs.md#symbol-6dd76ce51c51)；[`NationalSpire.OwnedClubSchedule.TransferArrived(NationalSpire.CareerData, string)`](OwnedClubSchedule.cs.md#symbol-cff14090b004)；[`NationalSpire.OwnedClubSchedule.UpdateLineup(NationalSpire.CareerData, bool)`](OwnedClubSchedule.cs.md#symbol-57e159140286)

**调用：** [`NationalSpire.CircuitWorld.ActiveTie(NationalSpire.CareerData, System.Collections.Generic.IEnumerable<NationalSpire.WorldFixture>)`](CircuitWorld.cs.md#symbol-055c6e88b6b6)；[`NationalSpire.CircuitWorld.UpdatePlayerMatches(NationalSpire.CareerData, NationalSpire.WorldCompetition, System.Collections.Generic.IReadOnlySet<string>)`](CircuitWorld.cs.md#symbol-550cd6bd9364)；[`NationalSpire.EsportsWorld.Club(NationalSpire.CareerData, string)`](EsportsWorld.cs.md#symbol-3ba0e806ba5c)；`NationalSpire.CareerStanding.CareerStanding()`；`System.Collections.Generic.HashSet<T>.Add(T)`；`System.Collections.Generic.HashSet<T>.HashSet()`；`System.Collections.Generic.IEnumerable<TSource>.All<TSource>(System.Func<TSource, bool>)`；`System.Collections.Generic.IEnumerable<TSource>.GroupBy<TSource, TKey>(System.Func<TSource, TKey>)`；`System.Collections.Generic.IEnumerable<TSource>.Take<TSource>(int)`；`System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；`System.Collections.Generic.List<T>.Add(T)`；`System.Collections.Generic.List<T>.Contains(T)`

**字段、属性、事件及方法组引用：** `NationalSpire.CareerClub.Country`；`NationalSpire.CareerStanding.PersonId`；`NationalSpire.CircuitWorld.ActiveTie(NationalSpire.CareerData, System.Collections.Generic.IEnumerable<NationalSpire.WorldFixture>)`；`NationalSpire.CircuitWorld.UpdatePlayerMatches(NationalSpire.CareerData, NationalSpire.WorldCompetition, System.Collections.Generic.IReadOnlySet<string>)`；`NationalSpire.EsportsWorld.Club(NationalSpire.CareerData, string)`；`NationalSpire.WorldCompetition.Cooperative`；`NationalSpire.WorldCompetition.EntrantClubs`；`NationalSpire.WorldCompetition.EntrantCountries`；`NationalSpire.WorldCompetition.Entrants`；`NationalSpire.WorldCompetition.Fixtures`；`NationalSpire.WorldCompetition.Rosters`；`NationalSpire.WorldCompetition.Table`；`NationalSpire.WorldFixture.AwayId`；`NationalSpire.WorldFixture.AwayTeam`；`NationalSpire.WorldFixture.Finished`；`NationalSpire.WorldFixture.HomeId`；`NationalSpire.WorldFixture.HomeTeam`；`NationalSpire.WorldFixture.Id`；`NationalSpire.WorldFixture.Round`

**调用输入与返回值使用（源码表达式，不推测运行条件）：**

- `NationalSpire.CareerStanding.CareerStanding()`；输入表达式：`new() { PersonId = id }`；返回值紧邻使用处：`ArgumentSyntax: new() { PersonId = id }`
- `NationalSpire.CircuitWorld.ActiveTie(NationalSpire.CareerData, System.Collections.Generic.IEnumerable<NationalSpire.WorldFixture>)`；输入表达式：`CircuitWorld.ActiveTie(d, g)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !CircuitWorld.ActiveTie(d, g)`
- `NationalSpire.CircuitWorld.UpdatePlayerMatches(NationalSpire.CareerData, NationalSpire.WorldCompetition, System.Collections.Generic.IReadOnlySet<string>)`；输入表达式：`CircuitWorld.UpdatePlayerMatches(d, c, changed)`；返回值紧邻使用处：`ExpressionStatementSyntax: CircuitWorld.UpdatePlayerMatches(d, c, changed);`
- `NationalSpire.EsportsWorld.Club(NationalSpire.CareerData, string)`；输入表达式：`EsportsWorld.Club(d, club)`；返回值紧邻使用处：`PostfixUnaryExpressionSyntax: EsportsWorld.Club(d, club)!`
- `System.Collections.Generic.HashSet<T>.Add(T)`；输入表达式：`changed.Add(f.Id)`；返回值紧邻使用处：`ExpressionStatementSyntax: changed.Add(f.Id);`
- `System.Collections.Generic.HashSet<T>.HashSet()`；输入表达式：`new HashSet<string>()`；返回值紧邻使用处：`EqualsValueClauseSyntax: = new HashSet<string>()`
- `System.Collections.Generic.IEnumerable<TSource>.All<TSource>(System.Func<TSource, bool>)`；输入表达式：`g.All(f => !f.Finished)`；返回值紧邻使用处：`BinaryExpressionSyntax: g.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, g)`
- `System.Collections.Generic.IEnumerable<TSource>.GroupBy<TSource, TKey>(System.Func<TSource, TKey>)`；输入表达式：`c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)              .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam))`；返回值紧邻使用处：`MemberAccessExpressionSyntax: c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)              .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam)).Where`
- `System.Collections.Generic.IEnumerable<TSource>.Take<TSource>(int)`；输入表达式：`roster.Take(1)`；返回值紧邻使用处：`ConditionalExpressionSyntax: c.Cooperative ? roster.Take(1) : roster`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)              .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam)).Where(g => g.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, g))`；返回值紧邻使用处：`ForEachStatementSyntax: foreach (var tie in c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)              .GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam)).Where(g => g.All(f => !f.Finished) && !CircuitWorld.ActiveTie(d, g)))          {              int i = 0;              foreach (var f in tie)              {                  string id = roster[i++];                  if ((f.HomeTeam == club ? f.HomeId : f.AwayId) == id) continue;                  if (f.HomeTeam == club) f.HomeId = id; else f.AwayId = id;                  changed.Add(f.Id);              }          }`
- `System.Collections.Generic.IEnumerable<TSource>.Where<TSource>(System.Func<TSource, bool>)`；输入表达式：`c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)`；返回值紧邻使用处：`MemberAccessExpressionSyntax: c.Fixtures.Where(f => f.HomeTeam == club || f.AwayTeam == club)              .GroupBy`
- `System.Collections.Generic.List<T>.Add(T)`；输入表达式：`c.Entrants.Add(id)`；返回值紧邻使用处：`ExpressionStatementSyntax: c.Entrants.Add(id);`
- `System.Collections.Generic.List<T>.Add(T)`；输入表达式：`c.Table.Add(new() { PersonId = id })`；返回值紧邻使用处：`ExpressionStatementSyntax: c.Table.Add(new() { PersonId = id });`
- `System.Collections.Generic.List<T>.Contains(T)`；输入表达式：`c.Entrants.Contains(id)`；返回值紧邻使用处：`PrefixUnaryExpressionSyntax: !c.Entrants.Contains(id)`

**赋值（含属性/字段和局部值）：**

- `c.EntrantClubs[id]` = `club`
- `c.EntrantCountries[id]` = `EsportsWorld.Club(d, club)!.Country`
- `c.Rosters[club]` = `roster`
- `f.AwayId` = `id`
- `f.HomeId` = `id`
- `PersonId` = `id`
