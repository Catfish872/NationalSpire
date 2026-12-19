namespace NationalSpire;

/// <summary>按固定日期运行联赛、团队杯赛和个人总决赛；资格自动落实到日程。</summary>
public static class CircuitWorld
{
    public static readonly int[] LeagueDays = [10, 12, 14, 16, 18];
    public static string TeamName(CareerData d, WorldCompetition c, string team) => c.Kind == "worldcup" ? team : EsportsWorld.ClubName(d, team);
    public static int RoundCount(WorldCompetition c) => c.Kind == "league" ? Math.Max(5, c.Fixtures.Select(f => f.Round).DefaultIfEmpty(5).Max()) : c.Kind == "worldfinal" ? 5 : c.Kind == "worldcup" ? 3 : 4;
    public static string RoundName(WorldCompetition c, int round) => c.Kind == "league" ? $"第 {round} 轮" : (1 << (RoundCount(c) - round + 1)) switch
    { 2 => "决赛", 4 => "半决赛", 8 => "八强赛", 16 => "十六强赛", _ => "三十二强赛" };
    public static List<CareerStanding> TeamTable(WorldCompetition c)
    {
        var table = c.Teams.Select(id => new CareerStanding { PersonId = id }).ToList();
        foreach (var tie in c.Fixtures.GroupBy(f => (f.Round, f.HomeTeam, f.AwayTeam)).Where(g => g.Count() >= (c.Cooperative ? 1 : 3) && g.All(f => f.Finished)))
        {
            int home = tie.Count(f => f.WinnerId == f.HomeId), away = tie.Count(f => f.WinnerId == f.AwayId);
            foreach (var row in table.Where(t => t.PersonId == tie.Key.HomeTeam || t.PersonId == tie.Key.AwayTeam))
            {
                bool won = row.PersonId == tie.Key.HomeTeam ? home > away : away > home;
                row.Clears += row.PersonId == tie.Key.HomeTeam ? home : away;
                if (home == away) { row.Draws++; row.Points++; } else if (won) { row.Wins++; row.Points += 3; } else row.Losses++;
            }
        }
        return table.OrderByDescending(t => t.Points).ThenByDescending(t => t.Clears).ThenBy(t => t.PersonId, StringComparer.Ordinal).ToList();
    }
    public static void StartSeason(CareerData d, bool beforePlayerJoins = false)
    {
        if (d.Esports.Competitions.Any(c => c.Modern && c.Season == d.Season && c.Kind == "league")) { if (!beforePlayerJoins) AutoEntry(d); return; }
        int start = SeasonCalendar.Start(d);
        d.Esports.NationalTeam = false;
        d.Esports.Competitions.RemoveAll(c => c.Season < d.Season - 4);
        OwnedClubSchedule.ApplyNextRegion(d);
        OwnedClubs.ArriveTransfers(d);
        ClubCoaching.SeasonStart(d);
        CircuitPeople.Replenish(d);
        CircuitLedger.SeasonStart(d);
        CircuitPeople.SeasonChange(d);
        CircuitPeople.Replenish(d);
        CoachLineups.RefreshAiStarters(d);
        CoachLineups.SeasonStart(d);
        foreach (string nation in EsportsWorld.Countries)
        {
            var c = BuildLeague(d, nation, $"league-{d.Season}-{nation}");
            d.Esports.Competitions.Add(c);
        }
        if (!beforePlayerJoins) { EnsureOpenEvents(d); AutoEntry(d); }
    }
    public static WorldCompetition BuildLeague(CareerData d, string nation, string id)
    {
        int start = SeasonCalendar.Start(d);
        var c = new WorldCompetition { Id = id, Name = nation + "俱乐部联赛", Kind = "league", Country = nation,
            Season = d.Season, CalendarStart = start, CalendarDays = SeasonCalendar.Length(d), Modern = true, PrizeVersion = 1,
            Cooperative = d.CooperativeMembers > 1, TeamEvent = true, Teams = d.Esports.Clubs.Where(t => t.Country == nation).Select(t => t.Id).ToList() };
        foreach (string team in c.Teams)
            c.Rosters[team] = d.Esports.OwnedClub?.ClubId == team ? OwnedClubSchedule.OfficialRoster(d)
                : CoachLineups.Roster(d, team);
        Snapshot(d, c);
        var rotation = c.Teams.ToList(); if (rotation.Count % 2 != 0) rotation.Add("");
        int rounds = rotation.Count - 1;
        for (int r = 1; r <= rounds; r++)
        {
            int day = start + (c.CalendarDays == 84 ? 22 + (r - 1) * 40 / (rounds - 1) : 10 + (r - 1) * 8 / (rounds - 1));
            for (int i = 0; i < rotation.Count / 2; i++)
                if (rotation[i].Length > 0 && rotation[^(i + 1)].Length > 0) AddTie(c, rotation[i], rotation[^(i + 1)], r, day);
            rotation.Insert(1, rotation[^1]); rotation.RemoveAt(rotation.Count - 1);
        }
        return c;
    }
    public static void AutoEntry(CareerData d)
    {
        EsportsWorld.ClearInvalidRegistrations(d);
        if (d.Esports.EcosystemVersion < 1) return;
        string stage = d.Esports.License switch { 0 => "local", 1 => "city", 2 => "academy", _ => "league" };
        var league = EsportsWorld.PlayerLeague(d);
        if (stage == "league" && league?.Modern == true && !league.PlayerEntered && d.Esports.ClubId.Length > 0 && SeasonCalendar.Day(d, d.Day) <= SeasonCalendar.LeagueDeadline(d))
            EnrollLeague(d, league);
        if (stage != "league" && d.AutoQualifiers)
        {
            var next = d.Matches.OrderBy(m => m.Day).FirstOrDefault(m => m.Kind == stage && m.Day >= d.Day && m.Status == "待赛" && !m.RegistrationDeclined);
            if (next != null) next.Registered = true;
        }
        if (EsportsWorld.CanEnterMasters(d))
        {
            var record = d.Matches.FirstOrDefault(m => m.Kind == "masters" && m.Day >= d.Day && m.Status == "待赛");
            if (record != null) record.Registered = true;
        }
        d.Matches = d.Matches.OrderBy(m => m.Day).ToList();
    }
    public static bool EnsureOpenEvents(CareerData d)
    {
        int start = SeasonCalendar.Start(d), length = SeasonCalendar.Length(d);
        bool changed = false;
        void Add(int day, string kind, string name, int asc, int prize, Func<CareerPerson, bool> eligible)
        {
            int absolute = start + day;
            if (absolute < d.Day) return;
            var scheduled = d.Matches.Where(m => m.Kind == kind && m.Day == absolute).ToList();
            var repair = scheduled.Where(m => m.Status == "待赛" && m.Id != d.PendingMatchId && m.Id != d.Failure?.Result.MatchId
                && (m.OpponentId == "player" || d.HumanIds.Contains(m.OpponentId))).ToList();
            if (scheduled.Count > 0 && repair.Count == 0) return;
            var people = PrivateMessages.ChatCandidates(d).Where(p => p.Country == d.Esports.Country && eligible(p)).OrderBy(p => p.Id, StringComparer.Ordinal).ToList();
            if (people.Count == 0) return;
            var opponent = people[CareerEngine.StableHash(d.WorldId + kind + absolute) % people.Count];
            foreach (var match in repair)
            {
                match.OpponentId = opponent.Id; match.OpponentPrepared = false; match.OpponentWon = false;
                match.OpponentFloor = 0; match.OpponentSeconds = null; match.Live = null; match.CommentatorIds.Clear();
            }
            changed = true;
            if (scheduled.Count > 0) return;
            d.Matches.Add(new() { Day = absolute, Kind = kind, Event = name, RequiredAscension = asc, Prize = prize,
                OpponentId = opponent.Id, Seed = $"NS{d.Season}-{kind}-{day}-{d.WorldId}" });
        }
        // 独立固定办赛日；玩家选择参赛，比赛资格并不消耗后续机会。
        for (int offset = 0; offset < length; offset += 14)
        {
            if (offset + 3 <= length) Add(offset + 3, "local", offset == 0 ? "街区周末杯" : "社区周末公开杯", 0, 45, p => p.Role == "普通玩家" && !ClubCoaching.IsCoach(p));
            if (offset + 6 <= length) Add(offset + 6, "city", "城市新秀公开赛", 3, 100, p => p.Role == "青训选手" && !ClubCoaching.IsCoach(p));
            if (offset + 9 <= length) Add(offset + 9, "academy", "职业青训选拔赛", 6, 180, p => p.Role == "青训选手" && !ClubCoaching.IsCoach(p));
            if (offset + 11 <= length) Add(offset + 11, "open", "赛区巡回公开赛", 7, 190, EsportsWorld.IsProfessional);
        }
        Add(length, "masters", "世界纪录邀请赛", 10, 1200, p => p.MaxAscension >= 9 && !ClubCoaching.IsCoach(p));
        d.Matches = d.Matches.OrderBy(m => m.Day).ToList();
        return changed;
    }
    public static void EnrollLeague(CareerData d, WorldCompetition c)
    {
        if (ClubCoaching.PlayerReserve(d) || c.PlayerEntered || !c.Rosters.TryGetValue(d.Esports.ClubId, out var roster)) return;
        c.PlayerReplacedId = roster.Contains("player") ? "" : roster[0];
        if (c.PlayerReplacedId.Length > 0)
        {
            if (c.Fixtures.Any(f => f.Finished))
                OwnedClubSchedule.RefreshRoster(d, c, d.Esports.ClubId, roster.Select(id => id == c.PlayerReplacedId ? "player" : id).ToList());
            else Replace(d, c, c.PlayerReplacedId, "player");
        }
        c.PlayerEntered = true; d.Standings = c.Table; SchedulePlayer(d, c);
    }
    public static void LeavePreseason(CareerData d)
    {
        foreach (var c in d.Esports.Competitions.Where(c => c.Season == d.Season && c.Modern && c.Kind == "league" && c.PlayerEntered && c.Fixtures.All(f => !f.Finished)))
        {
            if (c.PlayerReplacedId.Length > 0) Replace(d, c, "player", c.PlayerReplacedId);
            c.PlayerEntered = false; c.PlayerReplacedId = "";
            d.Matches.RemoveAll(m => m.CompetitionId == c.Id); d.Standings = [];
        }
    }
    private static void Snapshot(CareerData d, WorldCompetition c)
    {
        c.Cooperative = d.CooperativeMembers > 1;
        if (c.TeamEvent) c.Entrants = c.Rosters.Values.SelectMany(x => c.Cooperative ? x.Take(1) : x).Distinct().ToList();
        var participants = c.Entrants.Concat(c.Rosters.Values.SelectMany(x => x)).Distinct();
        c.EntrantCountries = participants.ToDictionary(id => id, id => EsportsWorld.CountryOf(d, id));
        c.EntrantClubs = participants.ToDictionary(id => id, id => EsportsWorld.ClubOf(d, id));
        c.Table = c.Entrants.Select(id => new CareerStanding { PersonId = id }).ToList();
    }
    private static void Replace(CareerData d, WorldCompetition c, string oldId, string newId)
    {
        foreach (var roster in c.Rosters.Values) for (int i = 0; i < roster.Count; i++) if (roster[i] == oldId) roster[i] = newId;
        for (int i = 0; i < c.Entrants.Count; i++) if (c.Entrants[i] == oldId) c.Entrants[i] = newId;
        foreach (var row in c.Table.Where(t => t.PersonId == oldId)) row.PersonId = newId;
        foreach (var f in c.Fixtures) { if (f.HomeId == oldId) f.HomeId = newId; if (f.AwayId == oldId) f.AwayId = newId; }
        c.EntrantClubs.Remove(oldId); c.EntrantCountries.Remove(oldId);
        c.EntrantClubs[newId] = EsportsWorld.ClubOf(d, newId); c.EntrantCountries[newId] = EsportsWorld.CountryOf(d, newId);
    }
    internal static int DayOf(WorldCompetition c, int round) => c.CalendarDays == 84 ? c.CalendarStart + (c.Kind == "worldfinal" ? 63 + round * 4 : 64 + round * 4)
        : (c.Season - 1) * 28 + (c.Kind == "worldfinal" ? 17 + round * 2 : 18 + round * 2);
    private static void AddTie(WorldCompetition c, string home, string away, int round, int day)
    {
        int asc = KnockoutAscension(c, round);
        if (!c.TeamEvent) c.Fixtures.Add(new() { Id = $"{c.Id}-{round}-{c.Fixtures.Count}", Day = day, Round = round, HomeId = home, AwayId = away, Ascension = asc });
        else for (int i = 0; i < (c.Cooperative ? 1 : 3); i++) c.Fixtures.Add(new() { Id = $"{c.Id}-{round}-{c.Fixtures.Count}", Day = day, Round = round,
            HomeTeam = home, AwayTeam = away, HomeId = c.Rosters[home][i], AwayId = c.Rosters[away][i], Ascension = asc });
    }
    private static void AddRound(WorldCompetition c, List<string> entrants, int round)
    {
        if (c.Fixtures.Any(f => f.Round == round)) return;
        for (int i = 0; i < entrants.Count / 2; i++) AddTie(c, entrants[i * 2], entrants[i * 2 + 1], round, DayOf(c, round));
    }
    public static void SchedulePlayer(CareerData d, WorldCompetition c)
    {
        foreach (var f in c.Fixtures.Where(f => !f.Finished && (f.HomeId == "player" || f.AwayId == "player")))
        {
            if (d.Matches.Any(m => m.FixtureId == f.Id)) continue;
            d.Matches.Add(new() { CompetitionId = c.Id, FixtureId = f.Id, Round = f.Round, Day = f.Day, Kind = c.Kind,
                Event = c.Name + " · " + RoundName(c, f.Round), OpponentId = f.HomeId == "player" ? f.AwayId : f.HomeId,
                RequiredAscension = f.Ascension, Prize = c.Kind == "league" ? CareerIncome.LeaguePrize : c.Kind == "worldfinal" ? c.PrizeVersion >= 1 ? 0 : 600 + f.Round * 200 : 400 + f.Round * 180,
                Registered = true, Seed = $"NS-{d.WorldId}-{f.Id}" });
        }
        d.Matches = d.Matches.OrderBy(m => m.Day).ToList();
    }
    internal static bool ActiveTie(CareerData d, IEnumerable<WorldFixture> tie) => d.Matches.Any(m =>
        (m.Id == d.PendingMatchId || m.Id == d.Failure?.Result.MatchId) && tie.Any(f => f.Id == m.FixtureId));
    internal static void UpdatePlayerMatches(CareerData d, WorldCompetition c, IReadOnlySet<string> changed)
    {
        // 只处理本次改过参赛者的场次；其余比赛保留编号、种子及已准备的成绩。
        d.Matches.RemoveAll(m => m.CompetitionId == c.Id && changed.Contains(m.FixtureId) && m.Status == "待赛"
            && m.Id != d.PendingMatchId && m.Id != d.Failure?.Result.MatchId
            && c.Fixtures.First(f => f.Id == m.FixtureId) is { } f
            && (f.HomeId != "player" && f.AwayId != "player" || m.OpponentId != (f.HomeId == "player" ? f.AwayId : f.HomeId)));
        SchedulePlayer(d, c);
    }
    public static void AdvanceCompetition(CareerData d, WorldCompetition c, int day, bool publish)
    {
        if (c.Finished) return;
        var today = c.Fixtures.Where(f => f.Day == day).ToList();
        if (today.Count == 0 || today.Any(f => !f.Finished)) return;
        if (c.Kind == "league")
        {
            if (c.Fixtures.Any(f => !f.Finished)) return;
            c.ChampionTeam = TeamTable(c)[0].PersonId;
            c.ChampionId = c.Rosters[c.ChampionTeam].OrderByDescending(id => c.Table.FirstOrDefault(t => t.PersonId == id)?.Wins ?? 0).First();
        }
        else
        {
            var winners = c.TeamEvent ? today.GroupBy(f => (f.HomeTeam, f.AwayTeam))
                .Select(g => g.Count(f => f.WinnerId == f.HomeId) > g.Count(f => f.WinnerId == f.AwayId) ? g.Key.HomeTeam : g.Key.AwayTeam).ToList()
                : today.Select(f => f.WinnerId).ToList();
            if (winners.Count > 1)
            {
                AddRound(c, winners, today[0].Round + 1); SchedulePlayer(d, c); return;
            }
            c.ChampionTeam = c.TeamEvent ? winners[0] : "";
            c.ChampionId = c.TeamEvent ? c.Rosters[winners[0]].OrderByDescending(id => c.Fixtures.Count(f => f.WinnerId == id)).First() : winners[0];
        }
        c.Finished = true; CircuitLedger.Settle(d, c, publish); AutoEntry(d);
    }
    internal static bool HasWorldFinal(int season) => season % 2 == 1;
    internal static string InternationalTeamCup(int season) => HasWorldFinal(season) ? "continental" : "worldcup";
    internal static int KnockoutAscension(WorldCompetition cup, int round) => cup.Kind != "league" && round == RoundCount(cup) ? 9 : 8;

    public static void CreateFinals(CareerData d, bool publish)
    {
        string finalId = $"worldfinal-{d.Season}";
        var final = d.Esports.Competitions.FirstOrDefault(c => c.Id == finalId && c.Kind == "worldfinal" && c.Season == d.Season);
        if (final != null && !final.Finished && final.Fixtures.All(f => !f.Finished))
        {
            // 失败重试可能留下相同副本；只合并完整内容一致且没有赛果的赛事。
            string saved = System.Text.Json.JsonSerializer.Serialize(final);
            d.Esports.Competitions.RemoveAll(c => c != final && c.Id == finalId && c.Kind == "worldfinal" && c.Season == d.Season
                && System.Text.Json.JsonSerializer.Serialize(c) == saved);
        }
        if (d.Esports.Competitions.Any(c => c.Season == d.Season && c.Kind is "continental" or "worldcup")) return;
        var leagues = d.Esports.Competitions.Where(c => c.Season == d.Season && c.Modern && c.Kind == "league").ToList();
        if (leagues.Count != 8 || leagues.Any(c => !c.Finished)) return;
        // 国内个人表现前二自动进入总决赛，其余席位按有效积分和本季表现补齐。
        var qualified = leagues.SelectMany(c => EsportsWorld.DirectQualifiers(d, c)).Distinct().ToList();
        string previousChampion = d.Esports.CircuitAwards.LastOrDefault(a => a.Kind == "worldfinal" && a.Place == "冠军")?.PersonId ?? "";
        if (previousChampion.Length > 0 && !d.DeletedPeople.ContainsKey(previousChampion) && (previousChampion == "player" ? leagues.Any(c => c.PlayerEntered) : CareerEngine.Person(d, previousChampion) is { } defending && EsportsWorld.IsProfessional(defending))) qualified.Add(previousChampion);
        qualified = qualified.Distinct().ToList();
        var candidates = leagues.SelectMany(c => c.Table).OrderByDescending(t => CircuitLedger.Points(d, t.PersonId))
            .ThenByDescending(t => t.Wins).ThenByDescending(t => EsportsWorld.RatingOf(d, t.PersonId)).Select(t => t.PersonId);
        qualified.AddRange(candidates.Where(id => !d.DeletedPeople.ContainsKey(id) && !qualified.Contains(id)).Take(32 - qualified.Count));
        bool newFinal = final == null;
        final ??= new WorldCompetition { FortuneVersion = 1, Id = finalId, Kind = "worldfinal", Name = "世界总决赛", Country = "国际", Season = d.Season,
            CalendarStart = SeasonCalendar.Start(d), CalendarDays = SeasonCalendar.Length(d), Modern = true, PrizeVersion = 1, Entrants = qualified.OrderBy(id => CareerEngine.StableHash(d.WorldId + d.Season + id)).ToList(), PlayerEntered = qualified.Contains("player") };
        bool finalSeason = HasWorldFinal(d.Season);
        if (finalSeason)
        {
            if (newFinal) { Snapshot(d, final); AddRound(final, final.Entrants, 1); d.Esports.Competitions.Add(final); }
            SchedulePlayer(d, final);
        }
        string kind = InternationalTeamCup(d.Season);
        var cup = new WorldCompetition { FortuneVersion = 1, Id = $"{kind}-{d.Season}", Kind = kind, Name = EsportsWorld.StageName(kind), Country = "国际", Season = d.Season, CalendarStart = SeasonCalendar.Start(d), CalendarDays = SeasonCalendar.Length(d), Modern = true, PrizeVersion = 1, TeamEvent = true };
        foreach (var league in leagues)
        {
            if (kind == "worldcup")
            {
                cup.Teams.Add(league.Country);
                // 代表资格按照国籍和本季个人赛果计算，支持海外俱乐部选手归队。
                var selection = leagues.SelectMany(c => c.Table.Select(t => (Table: t, Country: c.EntrantCountries.GetValueOrDefault(t.PersonId))))
                    .Where(x => x.Country == league.Country && !d.DeletedPeople.ContainsKey(x.Table.PersonId) && (x.Table.PersonId != "player" || d.Esports.BestClear >= 8))
                    .OrderByDescending(x => x.Table.Points).ThenByDescending(x => x.Table.Clears).Take(d.CooperativeMembers > 1 ? 1 : 3).Select(x => x.Table.PersonId).ToList();
                if (d.CooperativeMembers > 1 && selection.FirstOrDefault() == "player")
                    selection.AddRange(OwnedClubs.ActiveHumans(d).Skip(1));
                else if (d.CooperativeMembers > 1 && selection.Count > 0)
                    selection.AddRange(d.People.Where(p => p.Country == league.Country && EsportsWorld.IsProfessional(p) && p.Id != selection[0] && !d.HumanIds.Contains(p.Id)).OrderByDescending(p => p.Rating).Take(d.CooperativeMembers - 1).Select(p => p.Id));
                int needed = d.CooperativeMembers > 1 ? d.CooperativeMembers : 3;
                selection.AddRange(d.People.Where(p => p.Country == league.Country && EsportsWorld.IsProfessional(p) && !d.HumanIds.Contains(p.Id) && !selection.Contains(p.Id))
                    .OrderByDescending(p => p.Rating).Take(Math.Max(0, needed - selection.Count)).Select(p => p.Id));
                cup.Rosters[league.Country] = selection;
            }
            else foreach (var team in TeamTable(league).Take(2))
            {
                cup.Teams.Add(team.PersonId);
                var roster = league.Rosters[team.PersonId].ToList();
                // 旧档可能已结束联赛但尚未抽签。只修正新杯赛的名单副本。
                if (league.Cooperative && league.PlayerEntered && league.EntrantClubs.GetValueOrDefault("player") == team.PersonId
                    && LegacyHumanRoster(d, roster)) roster[0] = "player";
                for (int i = 0; i < roster.Count; i++)
                    if (d.DeletedPeople.ContainsKey(roster[i]) && d.People.Where(p => p.ClubId == team.PersonId && EsportsWorld.IsProfessional(p) && !roster.Contains(p.Id))
                        .OrderByDescending(p => p.Rating).FirstOrDefault() is { } replacement) roster[i] = replacement.Id;
                int needed = d.CooperativeMembers > 1 ? d.CooperativeMembers : 3;
                if (roster.Count < needed)
                {
                    // 历史名单保留原样，只为新杯赛补入当前阵容中的缺位人员。
                    var current = d.Esports.OwnedClub?.ClubId == team.PersonId ? OwnedClubSchedule.OfficialRoster(d) : CoachLineups.Roster(d, team.PersonId);
                    roster.AddRange(current.Where(id => !roster.Contains(id)).Take(needed - roster.Count));
                }
                cup.Rosters[team.PersonId] = roster;
            }
        }
        cup.Teams = cup.Teams.OrderBy(id => CareerEngine.StableHash(d.WorldId + d.Season + kind + id)).ToList();
        Snapshot(d, cup); cup.PlayerEntered = cup.Entrants.Contains("player");
        d.Esports.NationalTeam = kind == "worldcup" && cup.PlayerEntered;
        AddRound(cup, cup.Teams, 1); d.Esports.Competitions.Add(cup); SchedulePlayer(d, cup);
        if (publish) CareerEngine.Publish(d, "draw-" + d.Season, "世界大赛签表公布", (finalSeason ? "世界总决赛32位选手就位。" : "") + $"{cup.Name}公布阵容。"
            + (finalSeason && final.PlayerEntered ? $"{CareerEngine.Name(d)}取得世界总决赛席位。" : "") + (cup.PlayerEntered ? $"{CareerEngine.Name(d)}入选{(kind == "worldcup" ? d.Esports.Country : EsportsWorld.ClubName(d, d.Esports.ClubId))}首发阵容。" : ""), "国际赛事", true,
            finalSeason && final.PlayerEntered || cup.PlayerEntered ? ["player"] : []);
    }
    public static bool ReplayTie(CareerData d, CareerMatch m)
    {
        if (!m.Draw || d.Esports.Competitions.FirstOrDefault(c => c.Id == m.CompetitionId)?.Modern != true) return false;
        m.Seed = MatchRules.RandomizeSeed(m.Seed); m.SeedRandomized = true; m.OpponentPrepared = false; m.OpponentSeconds = null; m.PlayerSeconds = null; m.Draw = false;
        m.Decider = "上一局双方成绩相同，本场更换种子加赛。";
        d.PendingMatchId = null; d.PendingSince = 0; CareerStore.Save(d); return true;
    }
    public static List<CareerPerson> CooperativeRoster(CareerData d, WorldCompetition? c, string leaderId, string seed)
    {
        // 个人赛事的双方共用一次组队结果，模拟、预览及结算读取同一份出场名单。
        if (c is { TeamEvent: false } && d.CooperativeMembers > 1)
        {
            string fixtureId = d.Matches.FirstOrDefault(m => m.CompetitionId == c.Id && m.Seed == seed)?.FixtureId ?? seed;
            var fixture = c.Fixtures.FirstOrDefault(f => f.Id == fixtureId);
            if (fixture != null)
            {
                var saved = fixture.HomeId == leaderId ? fixture.HomeParticipants : fixture.AwayParticipants;
                if (saved.Count > 0) return saved.Select(id => CareerEngine.Person(d, id)).OfType<CareerPerson>().ToList();
                if (!fixture.Finished && PrivateMessages.CanChat(d, fixture.HomeId) && PrivateMessages.CanChat(d, fixture.AwayId))
                {
                    var used = new HashSet<string> { fixture.HomeId, fixture.AwayId };
                    var home = Members(fixture.HomeId, used);
                    var away = Members(fixture.AwayId, used);
                    fixture.HomeParticipants = home.Select(p => p.Id).ToList(); fixture.AwayParticipants = away.Select(p => p.Id).ToList();
                    return fixture.HomeId == leaderId ? home : away;
                }
            }
        }
        return Members(leaderId, new HashSet<string> { leaderId });

        List<CareerPerson> Members(string id, HashSet<string> used)
        {
            var leader = CareerEngine.Person(d, id) ?? throw new InvalidOperationException("对手不存在。");
            var members = new List<CareerPerson> { leader };
            var official = c?.Rosters.Values.FirstOrDefault(r => r.Contains(id));
            if (official != null)
                foreach (string member in official.Where(member => !d.DeletedPeople.ContainsKey(member) && PrivateMessages.CanChat(d, member)))
                    if (members.Count < d.CooperativeMembers && used.Add(member)) members.Add(CareerEngine.Person(d, member)!);
            if (members.Count == d.CooperativeMembers) return members;
            var pool = PrivateMessages.ChatCandidates(d).Where(p => !used.Contains(p.Id) && !ClubCoaching.IsCoach(p));
            bool professional = c?.Kind is "league" or "continental" or "worldfinal" or "worldcup";
            pool = professional ? pool.Where(EsportsWorld.IsProfessional) : pool.Where(p => p.Country == leader.Country);
            int Priority(CareerPerson p) => c?.Kind is "league" or "continental" or "worldfinal"
                && p.ClubId == leader.ClubId ? 0 : p.Country == leader.Country ? 1 : 2;
            foreach (var person in pool.OrderBy(Priority).ThenBy(p => Math.Abs(p.MaxAscension - leader.MaxAscension))
                .ThenBy(p => CareerEngine.StableHash(seed + p.Id)).Take(Math.Max(0, d.CooperativeMembers - members.Count)))
            { members.Add(person); used.Add(person.Id); }
            return members;
        }
    }
    public static void EnsureHumanRosters(CareerData d)
    {
        var active = OwnedClubs.ActiveHumans(d);
        if (d.CooperativeMembers < 2 || active.Count != d.CooperativeMembers) return;
        foreach (var c in d.Esports.Competitions.Where(c => c.Season == d.Season && c.Cooperative && c.TeamEvent && !c.Finished))
        foreach (string team in c.Rosters.Where(pair => pair.Value.Contains("player")).Select(pair => pair.Key).ToList())
        {
            // 合作赛用首位标识整支队伍，实际出场者由 MatchHumanIds 和每场的 Participants 保存。
            c.Rosters[team] = OwnedClubSchedule.OfficialRoster(d);
            foreach (string id in c.Rosters[team])
            { c.EntrantCountries[id] = EsportsWorld.CountryOf(d, id); c.EntrantClubs[id] = EsportsWorld.ClubOf(d, id); }
        }
    }
    private static bool LegacyHumanRoster(CareerData d, List<string> roster) =>
        roster.Count >= 2 && d.HumanIds.Contains(roster[0]) && d.HumanIds.Contains(roster[1]);

    // 旧版将整队的参赛编号换成了第一名真人的编号。仅恢复仍有待赛对阵的原席位。
    internal static void RestoreTeamEntries(CareerData d)
    {
        var league = EsportsWorld.PlayerLeague(d);
        foreach (var c in d.Esports.Competitions.Where(c => c.Season == d.Season && c.Modern && c.Cooperative && c.TeamEvent && !c.Finished))
        {
            string? team = c.Kind switch
            {
                "continental" when league is { PlayerEntered: true } => league.EntrantClubs.GetValueOrDefault("player"),
                "league" when c.PlayerEntered => c.EntrantClubs.GetValueOrDefault("player"),
                "worldcup" when c.PlayerEntered => c.EntrantCountries.GetValueOrDefault("player"),
                _ => null
            };
            if (team == null || !c.Rosters.TryGetValue(team, out var roster) || !LegacyHumanRoster(d, roster)) continue;
            string former = roster[0];
            int slot = c.Entrants.IndexOf(former);
            if (!c.PlayerEntered && slot < 0) continue;
            var pending = c.Fixtures.FirstOrDefault(f => !f.Finished && f.Day >= d.Day &&
                (f.HomeTeam == team && (f.HomeId == former || f.HomeId == "player") ||
                 f.AwayTeam == team && (f.AwayId == former || f.AwayId == "player")));
            if (pending == null) continue;
            roster[0] = "player";
            // 已登记的比赛只需恢复下一轮要用的名单。每支合作队伍每轮只有一场。
            if (pending.HomeId == "player" || pending.AwayId == "player") continue;
            if (pending.HomeTeam == team) pending.HomeId = "player";
            else pending.AwayId = "player";
            if (!c.PlayerEntered)
            {
                c.Entrants[slot] = "player";
                foreach (var row in c.Table.Where(t => t.PersonId == former)) row.PersonId = "player";
                c.EntrantCountries["player"] = EsportsWorld.HistoricCountry(d, c, former);
                c.EntrantClubs["player"] = team;
                c.PlayerEntered = true;
            }
            SchedulePlayer(d, c);
        }
    }
    public static CareerPerson CooperativePerformance(CareerData d, WorldCompetition? c, string id, string seed, int? day = null)
    {
        if (d.CooperativeMembers < 2) return CareerEngine.Person(d, id)!;
        var roster = CooperativeRoster(d, c, id, seed);
        if (roster.Count != d.CooperativeMembers) throw new InvalidOperationException("对手队伍人数不足。");
        return new CareerPerson { Id = id, Arbitrations = roster.SelectMany(p => p.Arbitrations).Where(r => r.Sanction is "禁赛" or "封号").ToList(), Rating = (int)roster.Average(p => p.Rating), MaxAscension = (int)Math.Round(roster.Average(p => p.MaxAscension)),
            Learning = new() { MoodAggregated = true, ChanceShift = roster.Average(p => p.Learning.ChanceShift), MoodStrength = roster.Average(p => CareerTraining.MoodLevel(p, day ?? d.Day)), MoodDay = day ?? d.Day, MoodUntil = (day ?? d.Day) + 1 },
            Form = roster[0].Form, Role = roster.All(EsportsWorld.IsProfessional) ? "职业选手" : "普通玩家" };
    }
}
