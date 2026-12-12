using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;

namespace NationalSpire;

public sealed record ArchiveCharacter(string Name, int Wins, int Losses, int UnlockedAscension, long Streak, long Playtime, string CharacterId = "");
public sealed class ArchiveSnapshot
{
    public int Profile { get; init; }
    public int Wins { get; init; }
    public int Losses { get; init; }
    public long Playtime { get; init; }
    public long Floors { get; init; }
    public long Streak { get; init; }
    public int Cards { get; init; }
    public int Relics { get; init; }
    public List<ArchiveCharacter> Characters { get; init; } = [];
    public List<RunHistory> Recent { get; init; } = [];
    public string WinRate => Wins + Losses == 0 ? "—" : $"{100.0 * Wins / (Wins + Losses):0.#}%";
}

public static class PlayerArchive
{
    private static readonly bool SplitByMode = typeof(CharacterStats).GetProperty("StandardStats") != null;

    private static class Legacy
    {
        // 仅在实际读取旧版战绩时绑定旧属性，避免运行时在新版分支提前初始化。
        static Legacy() { }
        internal static readonly Func<CharacterStats, int> Wins = Getter<int>("TotalWins");
        internal static readonly Func<CharacterStats, int> Losses = Getter<int>("TotalLosses");
        internal static readonly Func<CharacterStats, long> Streak = Getter<long>("BestWinStreak");
        private static Func<CharacterStats, T> Getter<T>(string name) =>
            typeof(CharacterStats).GetProperty(name)!.GetMethod!.CreateDelegate<Func<CharacterStats, T>>();
    }

    private static (int Wins, int Losses) ModeTotals(ProgressState progress) =>
        (progress.GetTotalNumberOfWins(), progress.GetTotalNumberOfLosses());

    private static (int Wins, int Losses, long Streak) Standard(CharacterStats stats) =>
        (stats.StandardStats.TotalWins, stats.StandardStats.TotalLosses, stats.StandardStats.BestWinStreak);
    private static string _key = "";
    private static bool _recentLoaded;
    private static ArchiveSnapshot? _cached;
    public static void Invalidate() => _cached = null;
    public static ArchiveSnapshot Read(bool includeRecent = true)
    {
        var save = SaveManager.Instance;
        var p = save.Progress;
        var (wins, losses) = SplitByMode ? ModeTotals(p) :
            (p.CharacterStats.Values.Sum(Legacy.Wins), p.CharacterStats.Values.Sum(Legacy.Losses));
        string key = $"{save.CurrentProfileId}:{p.UniqueId}:{wins}:{losses}:{p.TotalPlaytime}";
        if (_cached != null && _key == key && (!includeRecent || _recentLoaded)) return _cached;
        var recent = new List<RunHistory>();
        // 累计数据直接读取统计，只读取最近 12 份完整战报，避免每次打开页面扫描全部历史。
        foreach (var file in (includeRecent ? save.GetAllRunHistoryNames() : Enumerable.Empty<string>()).OrderByDescending(x => x, StringComparer.Ordinal).Take(12))
        {
            try { var r = save.LoadRunHistory(file); if (r.Success && r.SaveData != null) recent.Add(r.SaveData); }
            catch { /* 单份历史损坏不影响其他统计。 */ }
        }
        _key = key; _recentLoaded = includeRecent;
        var characters = p.CharacterStats.Select(kv =>
        {
            var stats = kv.Value;
            var (w, l, streak) = SplitByMode ? Standard(stats) :
                (Legacy.Wins(stats), Legacy.Losses(stats), Legacy.Streak(stats));
            return new ArchiveCharacter(CharacterName(kv.Key), w, l, stats.MaxAscension, streak, stats.Playtime, kv.Key.ToString());
        }).OrderByDescending(c => c.Wins + c.Losses).ToList();
        return _cached = new ArchiveSnapshot
        {
            Profile = save.CurrentProfileId, Wins = wins, Losses = losses, Playtime = p.TotalPlaytime,
            Floors = p.FloorsClimbed, Streak = characters.Select(c => c.Streak).DefaultIfEmpty().Max(),
            Cards = p.DiscoveredCards.Count, Relics = p.DiscoveredRelics.Count, Characters = characters,
            Recent = recent.OrderByDescending(r => r.StartTime).ToList()
        };
    }
    public static string CharacterName(ModelId id)
    {
        try { return ModelDb.GetByIdOrNull<CharacterModel>(id)?.Title.GetFormattedText() ?? id.Entry; }
        catch { return id.Entry; }
    }
}
