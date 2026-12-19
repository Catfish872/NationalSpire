using System.Text.Json;

namespace NationalSpire.Coop;

public sealed record CoopSnapshot(CoopWorld World, byte[]? Run);
public sealed record CoopHello(int Protocol, string Compatibility, string Token, string Name, bool AskForOpening = false, CareerOpeningPlayer? Opening = null);
public sealed record CoopReply(string Id, CoopOutcome Outcome, long Revision = -1);
public sealed record CoopHeartbeat(string Epoch, ulong[] Online);

/// <summary>经过身份校验的命令统一提交，存档成功后才向客机确认。</summary>
public sealed partial class CoopCoordinator : IDisposable
{
    private readonly ICoopTransport _transport;
    private readonly CoopStorage _storage;
    private readonly string _compatibility, _token, _name;
    private readonly IReadOnlySet<string> _characters;
    private readonly Dictionary<ulong, DateTime> _seen = [];
    private readonly Dictionary<ulong, DateTime> _lastSnapshotSent = [];
    private readonly Dictionary<ulong, (DateTime At, int Count)> _rates = [];
    private readonly CoopAssembler _assembler = new();
    private readonly CoopAssembler _liveAssembler = new();
    private DateTime _lastHello, _lastHeartbeat, _readingChangedAt;
    private bool _closed, _readingDirty;
    private string _lastJoinError = "";
    private readonly Dictionary<string, (CoopCommand Command, DateTime Sent, CoopReply? Reply)> _pendingCommands = [];
    public CoopWorld? World { get; private set; }
    public byte[]? NativeSave { get; private set; }
    public ulong Self => _transport.Self;
    internal bool OfferFirstJoinSetup { get; set; }
    internal string? OpeningCountry { get; private set; }
    internal string JoinName => _name;
    private CareerOpeningPlayer? _opening;
    internal void SubmitOpening(CareerOpeningPlayer profile)
    {
        _opening = profile; OpeningCountry = null; _lastHello = DateTime.MinValue;
    }
    public bool Host => Self == _transport.Owner;
    public HashSet<ulong> Online => _seen.Where(p => DateTime.UtcNow - p.Value < TimeSpan.FromSeconds(15) && _transport.Peers.Contains(p.Key)).Select(p => p.Key).Append(Self).ToHashSet();
    public bool Full => World is { } w && (w.Run != null ? w.Run.Characters.Keys.All(Online.Contains) : Online.Count is >= 2 and <= 4);
    public string Status { get; private set; } = "正在同步共同生涯";
    public event Action? Changed;
    public event Action<string>? TriggerAi;
    public event Action<CoopWire>? RunMessage;
    public event Action<CoopReply>? Replied;
    public CoopCoordinator(ICoopTransport transport, CoopStorage storage, string compatibility, string token, string name, IReadOnlySet<string> characters, CoopStorage.Checkpoint? hostWorld = null)
    {
        _transport = transport; _storage = storage; _compatibility = compatibility; _token = token; _name = name; _characters = characters;
        if (hostWorld != null)
        {
            if (!Host || hostWorld.World.Owner != Self) throw new InvalidOperationException("只有原主机能恢复这个世界。");
            if (hostWorld.World.Members.Any(m => m.Life.Version < CareerLife.Version))
                storage.BackupBeforeDevelopment(hostWorld.World, hostWorld.Run);
            World = hostWorld.World; GameCalendar.Initialize(World.World); NativeSave = hostWorld.Run; World.Epoch = Guid.NewGuid().ToString("N"); World.Proposal = null;
            foreach (var member in World.Members) PrivateMessageCommands.Recover(member.Life);
            GroupChats.Recover(World.World);
            OwnedClubs.RepairContractRoster(World.World, World.Members.Select(m => m.Life.Mailbox));
            OwnedClubs.EnsureMarket(World.World);
            CircuitPeople.Replenish(World.World);
            if (World.World.Esports.Competitions.Any(c => c.Season == World.World.Season && c.Modern)) CircuitWorld.EnsureOpenEvents(World.World);
            EsportsWorld.ClearInvalidRegistrations(World.World);
            CircuitWorld.RestoreTeamEntries(World.World);
            EsportsWorld.RefreshLeagueMatches(World.World);
            PlayerIdentity.Ensure(World.World);
            PersonalityLibrary.EnsureAll(World.World);
            NpcRecords.Ensure(World.World);
            CoopRules.InitializeMarket(World);
            NationalDevelopment.Ensure(World.World);
            CoopRules.AdvanceMembers(World);
            WeeklyJournal.Recover(World.World);
            WeeklyJournal.ActivateLatest(World.World);
            CommunityThreads.Normalize(World.World);
            CommunityThreads.RecoverInterrupted(World.World); Commit(World, NativeSave, false);
        }
        _transport.Received += Receive;
    }
    public void Tick()
    {
        if (_closed) return;
        _transport.Update();
        PumpReceived();
        PumpDiagnostics();
        if (!Host)
            foreach (var pending in _pendingCommands.Values.ToArray())
                if (pending.Reply == null && DateTime.UtcNow - pending.Sent >= TimeSpan.FromSeconds(3)) Retry(pending.Command);
        if (!Host && World == null && !Receiving && OpeningCountry == null && DateTime.UtcNow - _lastHello > TimeSpan.FromSeconds(5))
        { _lastHello = DateTime.UtcNow; Send(_transport.Owner, "hello", new CoopHello(CoopWorld.Protocol, _compatibility, _token, _name, OfferFirstJoinSetup, _opening)); }
        if (DateTime.UtcNow - _lastHeartbeat > TimeSpan.FromSeconds(3))
        {
            _lastHeartbeat = DateTime.UtcNow;
            StartProactiveChats();
            if (Host && World is { Run: null, Proposal: null } idle &&
                !idle.World.MatchHumanIds.ToHashSet().SetEquals(idle.Members.Where(m => Online.Contains(m.SteamId)).Select(m => m.PersonId)))
            {
                var copy = CoopJson.Copy(idle); CoopJson.Detached(copy.World);
                CoopRules.SetParticipants(copy, Online); copy.Revision++; Commit(copy, null);
            }
            if (Host && World != null) foreach (var m in World.Members.Where(m => m.SteamId != Self)) Send(m.SteamId, "ping", new CoopHeartbeat(World.Epoch, Online.ToArray()));
            else if (World != null) Send(_transport.Owner, "pong", World.Epoch);
            if (_readingDirty && DateTime.UtcNow - _readingChangedAt >= TimeSpan.FromSeconds(2)) FlushReadingSave();
            Changed?.Invoke();
        }
    }
    private void MarkReadingDirty() { _readingDirty = true; _readingChangedAt = DateTime.UtcNow; }
    private void FlushReadingSave()
    {
        if (!_readingDirty) return;
        _readingDirty = false;
        if (World != null) try { _storage.Save(World, NativeSave); } catch (Exception e) { Diagnostics.Error("coop.reading.save", e); }
    }
    private void Send<T>(ulong peer, string kind, T value)
    { if (_transport.Peers.Contains(peer)) _transport.Send(peer, new(kind, JsonSerializer.Serialize(value, CoopJson.Options))); }
    public void SendRun(string kind, object payload)
    {
        if (World == null) return;
        if (Host) foreach (var m in World.Members.Where(m => m.SteamId != Self)) Send(m.SteamId, kind, payload);
        else Send(World.Owner, kind, payload);
    }
    private static T Read<T>(CoopWire wire) => JsonSerializer.Deserialize<T>(wire.Payload, CoopJson.Options) ?? throw new InvalidDataException("房间消息为空。");
    private void Receive(ulong sender, CoopWire wire)
    {
        if (_closed || sender == Self) return;
        if (Host) { ReceiveNow(sender, wire, DateTime.UtcNow); return; }
        if (sender != _transport.Owner) return;
        var received = DateTime.UtcNow;
        try
        {
            if (wire.Kind == "snapshot")
            {
                _lastHello = received;
                if (_assembler.Collect(Read<CoopPart>(wire), received) is { } complete) QueueSnapshot(sender, complete);
                return;
            }
            if (wire.Kind == "ping")
            {
                var heartbeat = Read<CoopHeartbeat>(wire);
                _seen.Clear(); foreach (ulong id in heartbeat.Online) _seen[id] = received;
                _seen[sender] = received; Send(sender, "pong", heartbeat.Epoch);
            }
            _received.Enqueue(new(() => true, () => ReceiveNow(sender, wire, received)));
        }
        catch (Exception error) { ReceiveError(error); }
    }
    private void ReceiveNow(ulong sender, CoopWire wire, DateTime received)
    {
        if (_closed || sender == Self) return;
        try
        {
            if (wire.Kind == "hello" && Host && World != null)
            {
                var hello = Read<CoopHello>(wire);
                string? error = hello.Token != _token ? "房间邀请码已经失效或不属于这个房间，请使用房主当前显示的邀请码。"
                    : hello.Protocol != CoopWorld.Protocol ? $"国运尖塔联机协议不同：房主 {CoopWorld.Protocol}，客机 {hello.Protocol}。请双方更新模组并完全重启游戏。"
                    : CoopContentIdentity.Difference(_compatibility, hello.Compatibility);
                if (error != null)
                {
                    RecordJoinError(error);
                    Send(sender, "error", error); return;
                }
                if (hello.AskForOpening && hello.Opening == null && World.Members.All(m => m.SteamId != sender))
                { Send(sender, "opening-profile", World.World.Esports.Country); return; }
                if (memberNameError() is { } nameError) { Send(sender, "opening-revise", new[] { World.World.Esports.Country, nameError }); return; }
                string? memberNameError() => hello.AskForOpening && World.Members.All(m => m.SteamId != sender)
                    ? CareerNames.Validate(World.World, hello.Opening?.Name.Trim() is { Length: > 0 } chosen ? chosen : hello.Name) : null;
                _seen[sender] = DateTime.UtcNow;
                var online = Online;
                var member = World.Members.FirstOrDefault(m => m.SteamId == sender);
                bool needsCommit = member == null
                    || World.Proposal != null
                    || World.Run == null && !World.World.MatchHumanIds.ToHashSet().SetEquals(World.Members.Where(m => online.Contains(m.SteamId)).Select(m => m.PersonId).Append("human-" + sender));
                if (needsCommit)
                {
                    var copy = CoopJson.Copy(World); CoopJson.Detached(copy.World);
                    CoopRules.AddMember(copy, sender, hello.Name, hello.Opening); copy.Proposal = null;
                    if (copy.Run == null) CoopRules.SetParticipants(copy, online);
                    Commit(copy, NativeSave); return;
                }
                if (!_transport.HasPending(sender, "snapshot") && DateTime.UtcNow - _lastSnapshotSent.GetValueOrDefault(sender) >= TimeSpan.FromSeconds(8))
                    SendSnapshots([sender]);
                return;
            }
            if (!Host && sender != _transport.Owner) return;
            if (Host && (World == null || !World.Members.Any(m => m.SteamId == sender) || !_seen.ContainsKey(sender))) return;
            if (wire.Kind is "diagnostics-request" or "diagnostics-part" or "diagnostics-done") { ReceiveDiagnostic(sender, wire); return; }
            if (wire.Kind == "private-chunk") { ReceivePrivate(wire, received); return; }
            if (wire.Kind is "market-query" or "market-answer") { ReceiveMarket(sender, wire); return; }
            if (wire.Kind is "event-pool-query" or "event-pool-answer") { ReceiveEventPool(sender, wire); return; }
            switch (wire.Kind)
            {
                case "opening-revise" when !Host && World == null:
                    var correction = Read<string[]>(wire); _opening = null; OpeningCountry = correction[0]; Status = correction[1]; break;
                case "opening-profile" when !Host && World == null && _opening == null:
                    OpeningCountry = Read<string>(wire); break;
                case "ping" when !Host:
                    var heartbeat = Read<CoopHeartbeat>(wire);
                    if (World != null && heartbeat.Epoch != World.Epoch) { World = null; NativeSave = null; break; }
                    break;
                case "pong" when Host:
                    if (Read<string>(wire) == World!.Epoch) _seen[sender] = DateTime.UtcNow; break;
                case "reading" when Host:
                    if (CoopRules.ApplyReading(World!, sender, Read<CoopReading>(wire))) MarkReadingDirty();
                    break;
                case "command" when Host:
                    var command = Read<CoopCommand>(wire);
                    if (!Rate(sender)) { Send(sender, "reply", new CoopReply(command.Id, new(false, "操作过于频繁，请稍后再试。"))); break; }
                    Execute(sender, command); break;
                case "reply" when !Host:
                    var reply = Read<CoopReply>(wire);
                    if (!_pendingCommands.TryGetValue(reply.Id, out var pending)) break;
                    _pendingCommands[reply.Id] = (pending.Command, pending.Sent, reply);
                    if (reply.Outcome.Accepted && pending.Command.Kind == "confirm" && World?.Proposal?.Id == pending.Command.Target)
                        World.Proposal.Votes.Add(Self);
                    _preparedView = null;
                    Status = reply.Outcome.Accepted ? "主机已确认，正在同步。" : reply.Outcome.Message;
                    CompleteReplies(); Changed?.Invoke(); break;
                case "error": Status = Read<string>(wire); RecordJoinError(Status); Changed?.Invoke(); break;
                case "live" when !Host:
                    if (_liveAssembler.Add(Read<CoopPart>(wire), received) is not { } liveBytes) break;
                    var live = CoopJson.Read<CoopRun>(liveBytes);
                    if (World?.Run is { } current && current.Attempt == live.Attempt && current.ResumeCount == live.ResumeCount && current.Phase != "paused") { World.Run = live; _preparedView = null; Changed?.Invoke(); } break;
                default:
                    if (wire.Kind.StartsWith("run-", StringComparison.Ordinal)) RunMessage?.Invoke(new(wire.Kind, JsonSerializer.Serialize(new { sender, payload = wire.Payload })));
                    break;
            }
        }
        catch (Exception e) { Status = "同步操作失败：" + e.Message; Diagnostics.Error("coop.receive", e); Changed?.Invoke(); }
    }
    private void RecordJoinError(string error)
    {
        if (_lastJoinError == error) return;
        _lastJoinError = error;
        Diagnostics.Record("coop.join.rejected", error);
        Console.WriteLine("[NationalSpire] " + error);
    }
    private bool Rate(ulong sender)
    {
        var rate = _rates.GetValueOrDefault(sender);
        if (DateTime.UtcNow - rate.At > TimeSpan.FromSeconds(10)) rate = (DateTime.UtcNow, 0);
        _rates[sender] = (rate.At, rate.Count + 1); return rate.Count < 30;
    }
    public CoopCommand Submit(string kind, string target = "", string text = "", int number = 0, string parent = "")
    {
        var w = World ?? throw new InvalidOperationException("世界尚未同步。");
        var command = new CoopCommand(w.Id, w.Epoch, Guid.NewGuid().ToString("N"), w.Revision, kind, target, text, number, parent);
        SubmitReady(command, _ => { }, error => Replied?.Invoke(new(command.Id, new(false, error.Message)))); return command;
    }
    public void Retry(CoopCommand command)
    {
        if (Host) { Execute(Self, command); return; }
        if (_pendingCommands.TryGetValue(command.Id, out var previous)
            && (previous.Reply != null || DateTime.UtcNow - previous.Sent < TimeSpan.FromSeconds(3))) return;
        _pendingCommands[command.Id] = (command, DateTime.UtcNow, null);
        Send(_transport.Owner, "command", command);
    }
    private void CompleteReplies()
    {
        foreach (var pending in _pendingCommands.Values.ToArray())
        {
            if (World != null && (pending.Command.World != World.Id || pending.Command.Epoch != World.Epoch))
            {
                _pendingCommands.Remove(pending.Command.Id);
                Replied?.Invoke(new(pending.Command.Id, new(false, "房间会话已改变，请重新操作。")));
                continue;
            }
            if (pending.Reply is not { } reply) continue;
            if (reply.Outcome.Accepted && (World == null || World.Revision < reply.Revision)) continue;
            _pendingCommands.Remove(reply.Id);
            Replied?.Invoke(reply);
        }
    }
    public void SyncReading(CoopReading reading)
    {
        if (_closed || World == null) return;
        if (!CoopRules.ApplyReading(World, Self, reading)) return;
        _preparedView = null;
        MarkReadingDirty();
        if (!Host) Send(_transport.Owner, "reading", reading);
    }
    private void Execute(ulong sender, CoopCommand command)
    {
        if (World == null) return;
        if (command.Kind is "reading" or "read" or "ceremony-read")
        {
            var reading = command.Kind switch
            {
                "reading" => CoopJson.Read<CoopReading>(System.Text.Encoding.UTF8.GetBytes(command.Text)),
                "read" when CommunityThreads.All(World.World).FirstOrDefault(p => p.Id == command.Target) is { } p => new CoopReading { Posts = { [p.Id] = p.Revision } },
                "ceremony-read" when int.TryParse(command.Target, out int s) => new CoopReading { CeremonySeason = s },
                _ => new CoopReading()
            };
            if (CoopRules.ApplyReading(World, sender, reading)) MarkReadingDirty();
            if (sender == Self) _preparedView = null;
            var quickReply = new CoopReply(command.Id, new(true, "已完成"), World.Revision);
            if (sender != Self) Send(sender, "reply", quickReply); else Replied?.Invoke(quickReply);
            return;
        }
        var result = CoopRules.Apply(World, sender, command, Online, _characters);
        Diagnostics.Record("coop.command", new { world = World.Id, sender, command.Id, command.Kind, command.Revision, result.Outcome.Accepted, result.Outcome.Duplicate, result.Outcome.Message });
        bool changed = !result.Outcome.Duplicate && (result.Outcome.Accepted || result.World.Revision > World.Revision);
        if (changed) Commit(result.World, result.World.Run?.Attempt == World.Run?.Attempt && result.World.Run != null ? NativeSave : null, false);
        // 持久化后先回执，再发送完整世界；客机收到相应版本后才继续后续操作。
        var reply = new CoopReply(command.Id, result.Outcome, World.Revision); Status = reply.Outcome.Message;
        if (sender != Self) Send(sender, "reply", reply); else Replied?.Invoke(reply);
        if (changed || result.Outcome.Duplicate && sender != Self) Broadcast();
        Changed?.Invoke();
        if (result.Outcome.Accepted && !result.Outcome.Duplicate) TriggerAi?.Invoke(command.Kind);
        if (result.Outcome.Accepted && !result.Outcome.Duplicate) StartPrivate(sender, command);
        if (result.Outcome.Accepted && !result.Outcome.Duplicate) StartEvent(sender, command);
        if (result.Outcome.Accepted && !result.Outcome.Duplicate) StartGroup(sender, command);
    }
    internal async Task RenameSaveAsync(string id, string name)
    {
        if (!Host || World?.Id != id) throw new InvalidOperationException("请由当前房主修改生涯名称。");
        var command = new CoopCommand(id, World.Epoch, Guid.NewGuid().ToString("N"), World.Revision, "rename-save", Text: name);
        var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Reply(CoopReply reply)
        {
            if (reply.Id != command.Id) return;
            if (reply.Outcome.Accepted) completion.TrySetResult(true);
            else completion.TrySetException(new InvalidOperationException(reply.Outcome.Message));
        }
        Replied += Reply;
        try { SubmitReady(command, _ => { }, error => completion.TrySetException(error)); await completion.Task; }
        finally { Replied -= Reply; }
    }

    public void Commit(CoopWorld world, byte[]? nativeSave, bool broadcast = true)
    {
        if (!Host || _closed || world.Owner != Self || World != null && World.Id != world.Id) throw new InvalidOperationException("无权提交这个世界。");
        CoopRules.PreserveLocalReading(World, world, Self);
        _readingDirty = false;
        _storage.Save(world, nativeSave); World = world; NativeSave = nativeSave; CoopJson.Detached(World.World);
        if (broadcast) Broadcast(); Changed?.Invoke();
    }
    public void Broadcast()
    {
        if (!Host || World == null) return;
        var peers = World.Members.Select(m => m.SteamId).Where(p => p != Self && _seen.ContainsKey(p)).ToArray();
        SendSnapshots(peers);
    }
    private void SendSnapshots(ulong[] peers)
    {
        using var timing = UiPerformance.Measure(UiPerformance.Work.CoopBroadcast);
        if (!Host || World == null || peers.Length == 0) return;
        var encoded = new SnapshotEncoder(CoopJson.PublicBytes(new CoopSnapshot(World, NativeSave)));
        var settings = AiSettingsStore.Load(new());
        var templates = PrivateMessagePrompts.SectionIds.Concat(GroupChatPrompts.SectionIds).Append("world").ToDictionary(id => id, id => PromptLibrary.Get(settings, id));
        var now = DateTime.UtcNow;
        foreach (ulong peer in peers)
        {
            _transport.CancelPending(peer, "snapshot");
            var parts = CoopAssembler.Split(encoded.Encode(peer, templates)).ToArray();
            foreach (var part in parts) Send(peer, "snapshot", part);
            _lastSnapshotSent[peer] = now;
        }
    }
    public void PublishLive()
    {
        if (!Host || World?.Run == null) return;
        var parts = CoopAssembler.Split(CoopJson.Bytes(World.Run)).ToArray();
        foreach (var member in World.Members.Where(m => m.SteamId != Self))
        {
            _transport.CancelPending(member.SteamId, "live");
            foreach (var part in parts) Send(member.SteamId, "live", part);
        }
    }
    public void Dispose() { _closed = true; FlushReadingSave(); CloseDiagnostics(); CloseReceived(); _transport.Received -= Receive; _transport.Dispose(); }
}
