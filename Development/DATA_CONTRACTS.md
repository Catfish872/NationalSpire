# 数据归属与使用约定

## 建筑师对决结果

DuelCardFace 保存模型编号、当时的卡面说明和升级等级。带附魔或额外属性的牌另存原版 SerializableCard 的资料，供本地还原整卡。AI 只读取已选牌面的文字。GetDescriptionForPile 与收藏卡框分别由原版模型和 LeagueCardFace 负责。旧战报仍可显示原来的牌名和牌效。

DuelRecorder 订阅原版战斗历史，仅处理新增条目。以卡牌开始记录确定顺序，以完成记录确认实际打出。攻击与灾厄分别统计声明数值、实际失血、消耗格挡和实际施加的层数。召唤物通过 PetOwner 归属选手。释放对局时解除订阅。结算时从本局内存整理一次 DuelReport。AI 简报包含参赛者、各回合数值、至多两个完整回合的出牌顺序及相关牌面。优先选择击倒或同一选手连续打出不同牌的回合，第二回合优先展示不同牌。与正式战报共用 SelectDeck 节选牌组，再补入关键牌序的牌面。实战连段复用内置求解器的重复动作识别。

玩家回看读取同一份赛果中的可选 DuelReport.Replay。Register 按参赛者顺序登记起始牌组，每张牌引用本场 Faces 中的编号；相同存档牌面共用编号。Finish 将每回合所有已完成的出牌按开始顺序写入 Rounds，保留出牌者、当时牌名、牌面编号、目标与战中生成标记。空回合同样保留。牌面编号只在所属战报中使用。Replay 随已有赛果保存和传输；Describe 只读节选字段。旧档缺少 Replay 时使用历史节选。

建筑师胜负记录的 Variables 同时保存 nationalSpireDuel。GameBridge 从最终楼层历史读取 RunEvidence.Duel。回到选择前的检查点重赛时，通关记录随最终完成的那一次对决产生。镜面约战保存 CareerResult.MirrorAppointment 与 Evidence.Duel。排位战报属于个人收藏的 LastDuel.Fight.Report，下一场排位结算时替换。旧档可缺省以上字段。

ArchitectFinal.Record 把 FINAL_CHOICE_EVENT.result.win 或 FINAL_CHOICE_EVENT.result.loss 写入实际完成对决的楼层。字段复用游戏的 EventChoices，随原生存档、多人检查点和通关历史保存。游戏进入选择时保存原建筑师房间；对决不覆盖这份检查点。胜负确定到点击前进之间，结果只保存在本场 Adventure 中。退出本局时随本场资料清除；正常返回建筑师时才写入恢复后的楼层历史。读回选择前的进度即可重新选择。下一章的存档则包含已经完成的对决。

游戏写入通关历史时，单人 GameBridge.CompleteHistory 与多人 CoopRuntime.Complete 从同一份楼层记录读取结果。双方通关才把对决胜负交给 CareerEngine.FinishMatch。表演赛不改变比赛结果。没有对决记录的旧档按原规则计算。FailureDecision.FinalDuelWon 保留待确认的比赛成绩；确认时沿用该成绩，重赛时清除。正式赛不改变集卡排位积分、钱包和胜负场数。

## 联赛收藏与牌组

CareerData.LeagueRoster 属于单人生涯或共同世界。LeagueSeasonRoster 只保存一个赛季，LeagueBracket 按职业、实际构筑及段位保存原打法描述和选手编号；名字、头像仍读当前人物档案。首次匹配或赛季编号变化才建立并替换名单。晋降段、退出、重进和重新读档沿用名单，赛季中新加入的 NPC 下赛季参与定段。删除的人物和当前游戏未加载的职业不参加抽选。单人首次定段后在揭晓对手前调用 CareerStore.Save，后续同季匹配不额外保存。旧档缺少字段时按首次定段处理。

CareerLifeState.League 属于当前选手。Owned 以游戏卡牌编号记录持有量，Decks 按职业分别记录每张牌的入组数量。Captain 保存出战职业。Upgrades 按职业和牌号记录已升级张数。每副牌组有 8 点，白蓝牌每张占 1 点，金卡与先古每张占 2 点，一张副本只能升级一次。移出时优先移出普通副本，只剩升级副本时退还对应点数；手动撤销也返还点数。旧档没有分配记录时默认为空。Rating、DuelWins、DuelLosses 分别保存积分、胜场和负场，旧档从零开始。积分与奖金规则见下文的最近战报。首次选职业时，从该职业起始牌中的基础牌选取攻击与防守。优先使用打击和防御标签，否则按起始副本数量优先选择基础攻击牌、能获得格挡的基础牌。对应两张攻击和三张防御，同一张牌只担任一个位置；缺少的类别将位置留给自由组牌。本职业可单人出战的白牌优先填充到 35 张，牌种不足时保留空位供玩家组卡。首次整理旧职业时，优先保留有升级的牌种，各牌最多两张，基础防御最多三张。随后优先用已持有的白牌填满空位，缺少的份数加入收藏；被移出牌组的副本仍在收藏中。StandardDecks 记录完成整理的职业，后续换牌留下的空位不会被自动补满。不同牌组允许共用同一张无色牌，出售余量等于持有量减去各牌组中的最大用量。旧档缺少该字段时先创建空收藏；切换游戏版本时保留原编号。

Packs 记录已经购买的包数，并和世界编号、玩家编号共同决定接下来一包的随机序列。BlueWait、GoldWait 分别记录没有获得蓝卡或金卡的连续包数；第十包和第八十包分别补足对应稀有度。AncientPending 保存已抽中但尚无空位的先古牌次数。Latest 保存最近一次购买所得的五张或五十张牌。单包价格为 50,000，十包为 500,000，使用现有现金余额和账目。每名选手在 LeagueAlbum.PackRoles 保存自己选择的职业编号；旧档缺省使用当前原版职业。LeagueCards.Pool 根据已加载职业生成有效名单，至少六个，整个游戏不足六个时使用实际数量。缺少的席位按游戏提供的原版职业顺序临时补齐，原选择保留；无色牌始终单列。先为每个位置抽取稀有度，再处理保底与先古牌。稀有度确定后，在所选职业和无色中，只对提供该档卡牌的类别等概率抽取，随后在选中的类别内等概率抽一张。改选职业只影响以后买的卡包，沿用原有计数。房主处理一次集卡命令，保存后沿用原广播。每个位置的基础权重为白卡 957、蓝卡 40、金卡 3，对应默认卡池的 95.7%、4%、0.3%。无色没有白卡，不参与白卡分配。若整个自选卡池中都没有白卡，蓝、金按 40 比 3 分配。每抽到一张金卡（含保底金卡），独立以 10% 概率额外发放一张先古牌，占用白卡或多余的蓝卡位置，保留当包的蓝卡和金卡。

挂牌以世界、日期、卡牌编号决定。每种白、蓝、金、先古牌在当日出现的比例分别约为 1/4、1/16、1/100、1/2500。MarketDay 与 Purchased 记录本日买走的卡牌。四档单张挂牌中心价分别为 5 万、250 万、2,000 万和 1 亿。LeagueCards.Ask 使用共同世界编号、游戏日期和卡牌编号生成上下 15% 的报价，页面标价、余额检查和实际扣款共用这一入口；回收价分别为 600、7,000、80,000、400,000。每副牌只接受本职业与无色牌；出战恰好 35 张，蓝卡最多十张、金卡最多五张、先古最多一张、无色最多五张。无色牌同时占用对应稀有度名额。职业先古牌保留所属职业。游戏列为先古且归入无色牌池的卡牌，包括先古之民赠予的事件池卡牌，共用无色名额。开包、挂牌、玩家组牌及对手组牌均读取 LeagueCards.Catalog。满编替换通过一条集卡操作传入移出与加入的编号。房主使用该选手当前牌组、持有量与配额进行判断，通过后同时修改两张牌的入组数量，优先移出未升级的牌。收藏数量与资金不变。LeagueAlbum.LastDuel 只保留最近一场正式胜负，包含场次编号、对手显示名和段位、胜负、结算前后积分与实际奖金。旧档默认没有战报。正式对决的胜负同样在 16 至 20 分之间等概率取值，胜场增加，败场扣除，积分最低为零。战胜新秀、精英、大师、传奇分别获得 10,000、20,000、30,000、40,000；败场奖金为零。积分达到 160、480、960 分分别进入精英、大师、传奇。原有存档沿用已保存积分。中止、开局失败和回合异常退出均不写入战报。

## 随机事件诊断记录

Diagnostics.RecordEvent 的 context 关联实际请求来源，正式事件为 WorldId/event/事件编号；attempt 采用每轮传输的独立 trace。请求、回复、生成失败和效果检查分别作为完整 JSON 行追加到 random-events.jsonl，请求与回复通过 context/attempt 对应。回复包含实际 messages、原始 content、reasoning、连接方案编号及异常；重新生成使用新 trace。ProcessEventAsync 另记 generation-failed 的事件现场。记录属于设备本机诊断目录，房主代成员执行时保存在房主；生涯、实时快照和操作版本沿用原数据归属。

日志按固定功能独立保留：私聊与约会 private.jsonl、群聊 group.jsonl、社区 community.jsonl、周刊 weekly.jsonl、随机事件 random-events.jsonl、比赛 matches.jsonl、保存与多人同步 storage.jsonl、其他运行 national-spire.log。各组共用 LogStorage.WriteLog → AppendLog，每组保留当前及最近四份历史文件；当前文件达到2097152字节后，在下一条写入前轮换。每条全文写入，超大记录可以使单份超过轮换点。每组通常约10MiB，八组都写满时通常约80MiB；实际字节数由完整记录边界决定，并非硬性总量上限。文件按需创建，人物和会话数量只增加记录正文，不增加文件组。旧 national-spire.log 沿原文件保留；旧 random-events/*.json、matches/**/*.jsonl 在 Configure 时依时间完整迁入，成功后删除原文件；读取或写入失败的旧文件继续随报告导出。切换生涯沿用设备日志目录，关闭进程保留磁盘文件。

单人生涯、多人世界、本机和全队问题报告沿用既有 ZIP 格式。PlayerExports 保存到当前账号的 ModStorage，传给游戏的相对路径为 exports/文件名。成功提示显示 data/exports/文件名。PlayerExports.Reveal 接收保存操作返回的相对路径，通过 UserDataPathProvider 获取当前游戏账号的目录，再调用 Godot 的 ShellShowInFileManager 定位导出文件。115 中本模组的存储目录名为 nationalspire-c01191fc005a82fb。聊天、角色卡、角色设计、立绘提示词和约会台词也从这个目录复制。玩家自行保管或删除导出文件。问题报告读取最近五份游戏日志，队友日志按现有协议收集。导入仍读取玩家在文件选择器中选定的原文件。 115 隔离客户端从游戏界面分别导出问题报告、单人和多人存档。Windows 文件管理器返回的三个所选文件均为本次生成的 ZIP，三个窗口均位于 data/exports。

Diagnostics.BeginLog 使用 AsyncLocal 保存发起功能及操作上下文。私聊、群聊及两种总结、社区新闻与回复、周刊、随机事件在业务入口设置作用域；RequestPrivateAsync 继承实际发起功能，独立调用按 task 选择。共用 private.request、private.transport、private.response、chat.tools 等记录因此进入实际功能组。作用域在异步调用结束后恢复，并行操作各自继承；分类明确的比赛、保存和多人同步记录按其类别归属。Record 的 context 字段保存作用域上下文，detail 沿用完整原文。ReadAutomaticLogs 同时供 Export 和 CapturePeerLogs 导出八组全部保留文件；原比赛按世界筛选和随机事件汇总入口继续提供兼容条目。matches.jsonl 中的普通记录没有 world 顶层字段时，按世界筛选跳过该行，完整行仍进入 mod-logs。

八类自动日志在调用处生成完整记录，WriteLog 按文件名和提交顺序接收已经脱敏的原文，并保留提交时的目录。一个后台写入任务取出当前队列后释放 Gate，再经 ScopedDataFiles 调用 ModStorage。相邻的完整记录共用一次追加，达到原轮换点后新开一份。LogDisk 协调后台、导出、目录切换及退出时对文件的访问。正常读取报告时，ReadLogs 先提交当前文件已排队的记录，再对磁盘文件取固定长度快照。磁盘写入失败时，未写完的记录排在后续记录前，随报告列入 .pending，后台一秒后重试。每组未交接积压超过五份文件容量时，生产者等待后台接手，单条大记录始终完整保留。磁盘故障持续时沿用五份容量的整条保留规则。游戏根窗口退出和进程正常退出均调用 FlushLogs。进程崩溃时，队列和正在写入的末尾记录可能丢失。Queue 统计提交耗时，Write 统计每批磁盘操作耗时。

本体 0.115.0、1280×720、正常游戏速度下，通过正式比赛选角和开赛入口分别测量迁移前、迁移后逐条同步写入、后台写入三个版本。关门至进入房间分别为 1910、7257、2775 毫秒。三个进程实际读取地图图标 175、193、160 次，从开始读取到完成的单次中位耗时分别为 0.013、5.873、0.009 毫秒。该区间包含图标读取及开始记录的提交。另在存储入口重放八组各 576 条记录，含一条超过 3 MiB 的记录，通过游戏设置导出问题报告，八组均按输入顺序逐字节匹配。正常退出后，从磁盘读到退出前最后一条标记且仅有一条。本轮使用本机单人客户端。

GameBridge.StartMatch 为每次普通开局、同种子重赛和新种子重赛建立 StartDiagnostics。match.start.progress 记录含独立 attempt、累计毫秒、WorldId/Season/Day、比赛编号、初始种子/角色/进阶、Failure 尝试与 PendingMatchId；parameters 另记录最终随机角色、种子和章节。阶段开始即写入，切换阶段时写入上一阶段完成；原版异步方法记录开始、完成、取消及完整异常。资源会话记录完整待加载清单和串行特效清单，每个资源请求、读取及同步加载记录路径与结果，状态仅在变化时写入。首次观察方法时附带程序集、Harmony 补丁所有者、方法、优先级和先后约束，异步方法同时读取状态机 MoveNext 的补丁来源。方法补丁存在只作为排查依据，不能直接认定其引起故障。

StartDiagnostics.Current 只指向当前单人开局观察对象；资源、已检查方法和资源会话容器随本次任务使用，Dispose 清空容器并恢复或清除当前引用，任务续接完成后释放对应引用。资源总数决定本次清单和待加载路径规模；等待状态不变时复用同一字典项，持续等待不重复追加记录。开局之外各补丁只检查当前引用，实例处理对象仅在有效观察期间创建。新增记录继续写入 matches.jsonl 的既有五份轮换，沿 Export/CapturePeerLogs 的 mod-logs 全文导出；生涯数据结构、保存次数及多人消息类型沿原流程。

Diagnostics.RetainErrors 为保存和导出的长错误处理入口。超过1000字符的 PrivateTurn.Error、私聊与群聊 SummaryError、GroupTurn.Error/Notices、群内交互会话错误、RandomEventRecord.Error、帖子及收藏帖的新闻/回复/评论 AiWorkState.Error、周刊两类 AiWorkState.Error，分别将完整原文写成对应功能的 error.full 记录。记录包含独立32位编号、世界/成员/人物或群/轮次/阶段上下文和原错误；原字段替换为总长不超过1000字符的摘要及诊断引用。引用格式为换行诊断编号后接固定功能序号/32位编号，功能序号按 LogArea 既有顺序保留。短错误原字符串直接沿用，已转换错误再次保存只扫描而不重新归档。人物输入、正文、交互和已有聊天总结内容沿原机制保存。

ErrorDetail 在复制时按诊断引用读取该组五份文件及待写记录；未配置磁盘或文件暂不可读时也查询有界会话记录。找到编号后返回脱敏全文；已超出保留范围时返回摘要、编号和明确的轮换说明。编号不建立长期缓存或独立文件。界面通过 ErrorExplanation 隐藏程序诊断引用，正常短错误中供应商自行提供的编号文字保持原样。归档失败沿现有待写队列后台重试，存档继续使用摘要；进程结束时仍未成功落盘的内容受下段所述内存保留边界约束。

临时文件写入失败时，WriteLog 将完整行加入按类别管理的内存队列，后台每秒重试；内存按每类五份轮换点保留最近完整记录，至少保留最新一条超大记录。过期整条记录计入 expiredPendingRecords，导出包含仍待写入的完整行和写入错误。进程关闭会结束内存重试，尚未落盘内容无法保证在重启后恢复。普通会话内存保留最多512条、约2Mi字符且至少保留最新完整记录；错误计数保留64种，全部错误仍逐次写入磁盘。性能统计为固定阶段累计，覆盖固定文件。玩家主动导出的 ZIP 由玩家管理。

效果检查按事件来源、原选项及错误摘要去重，内存只保留最近512个摘要。现场包含 Day/Season、玩家编号和昵称、参与人物、完整 RandomEventRecord、原选项及位置、自定义标记、人物目标匹配结果、钱包美元、关注、经营身份及库存。Export 与 CapturePeerLogs 读取同一套保留文件：持锁打开文件并固定读取长度，释放锁后读取全文；轮换期间打开的文件仍可读取。凭据统一经过 Redact。版本修改前已经删除或截断的历史内容无法恢复。

2026-10-26 分组归档使用001711诊断包副本实测，完整错误451166字符转换为134字符，采用相同序列化选项的存档由13086075降为12634371字节，减少451704字节。首次归档15.30毫秒、线程分配4962152字节；五次重复扫描0.25/0.13/0.11/0.11/0.11毫秒，分配235296/235296/235296/235448/235296字节。每次扫描只遍历已有错误字段，完整归档仅在新长错误或旧档转换时发生；主保存、广播和模型请求次数沿原流程。完整群聊和私聊处理含隔离文件保存与模拟HTTP502分别280.34和175.64毫秒，这两项含内部调用，不与内部扫描耗时相加。本机八组全部轮换后各有五份，人物和会话编号没有增加文件组。LogStressChecks 29项、LogDiagnosticChecks 413项、多人诊断压力39项及多人报告收集23项通过，覆盖完整大记录、连续写入、重复错误、占用后补写、并发导出、旧记录迁移、超大分片、缺片重传及重连。实测使用本机文件与测试传输组件，未运行Steam跨机；详细逐次数据在本地.artifacts/grouped-errors-20261026。

## 结算对阵详情

CompetitionScore.Duels 保存该张总比分卡包含的 CompetitionDuel 列表。每项 Home/Away 为 CompetitionPlayer 列表，Id 用于头像和人物档案，Name 保存结算时姓名；HomePerformance/AwayPerformance 保存格式化后的通关、楼层与用时，WinnerId 标记胜方，Status 为待赛、弃权判定、平局或已结束。合作赛名单来自比赛实际出场记录，整队共用一份成绩。CaptureCompetition 创建这些独立列表，原赛事和人物后续变更各自生效，结算中的姓名和成绩沿用快照。

旧JSON缺少 Duels 时默认空列表。ScoreDuels 的输入为当前 CareerData 与一份 CompetitionReview，返回以 CompetitionScore 对象为键的显示详情字典；有快照时引用已存详情，旧格式时从仍保留的同赛事对阵补充。匹配使用当时的完成编号和截止日期，后续完赛席位保留当时待赛状态。原赛事已经清理时沿用原总比分。详情字典仅属于当前页面，浏览结束后释放。保存、广播与恢复沿用 SettlementRecord 原有归属，见[结算对阵详情](PERSISTENCE_AND_COOP.md#结算对阵详情)。

## 单人与多人数据

单人生涯路径绑定以对象弱引用关联文件，绑定本身保持存档内容只由实际使用者持有。重置成功后旧对象的保存回调变为已解除状态，失败则继续保留原对象。独立回忆列表 DateSceneMemories.Cache 只缓存最近读取的目录及其文件时间戳；切换目录释放前一目录的缓存引用，已打开回放仍持有自己的数据。回忆文件、历史正文与磁盘归档继续完整保留，读取和写入使用 JSON 流。
### 游戏开局参数与角色归属

单人 CareerMatch 的种子、选定角色和 ChosenAscension 由 GameBridge.StartMatch 准备，CareerRunBinding 在游戏开局前保存归属。游戏玩家编号固定为 1；卡牌和遗物读取当前游戏档案的解锁进度，选定角色及本场进阶沿生涯原有规则直接提交。旧游戏在开局内部创建玩家，v0.113.0 由兼容入口提前调用同一个玩家创建步骤；具体读取时机见 GAME_AND_UI 的游戏接口的多版本适配。

多人 CoopRun.Characters 按 SteamId 保存本场选择。随机选择在游戏大厅确定后，CoopNativeRun.PlayerChanged 将实际角色同时写入该字典及 CoopMember.Character；对局恢复继续读取实际角色。旧通知的布尔值只说明此次变化是否来自随机结果，实际角色始终来自队员资料。v0.113.0 的通知保留队员资料而移除布尔值，模组使用已保存的随机选择和资料中的明确角色进入同一写入入口，继续执行原有接收顺序及会话检查。

多人全部解锁资料沿用 UnlockState.all。旧最高进阶参数为 10；v0.113.0 分为标准模式最高进阶 10 和极速模式最高进阶 5，本场模式由 CoopRun.Mode 管理，实际原生进阶由 CoopRun.Ascension 管理。自定义模式与轮换角色的新增参数均为 false，新增断开调试说明沿游戏默认值 null。兼容适配沿用既有生涯 JSON、命令、编号及检查点格式。

### 模式、进阶与恐惧资料

CareerData.SelectedMode 保存最近模式，缺省为 Standard；SelectedAscension 保存普通进阶，SelectedBlitzAscension 保存快速进阶，缺省按赛事下限选取。CareerMatch.ChosenMode 缺省按普通模式读取，ChosenAscension 保存比赛记录进阶。CareerResult.Mode、CoopProposal.Mode 与 CoopRun.Mode 缺省为 Standard；CoopRun.Ascension 保存原生进阶。

CareerMatch.DreadDominions 按幕保存实际整幕效果提供者编号与完整强化说明。DreadFacts.Capture 读取实际所选遭遇，有第二位首领时使用第二位作为提供者。Description 先记录该首领对应的整幕支配原文，再记录首领自身强化。双首领幕分别列出两位首领的自身强化。12 条支配说明来自 114 简体中文资源，编写时填入单人数值。已保存且首领编号相同的说明沿用原记录。说明采用游戏中文名称，包括滑溜、覆甲、蒸汽喷发、激怒、凋萎和呼唤。

快照随原比赛检查点保存，同幕同首领复用。RunEncounter.DreadEffect 仅写入实际提供效果且已击败的首领，空值省略。ForPrompt 在原 Name 字段添加说明，Act、Floor、Kind 与 Name 结构保持原格式。旧记录缺少模式时为普通模式，缺少效果时保留原战报。精英、中途首领与双首领继续来自实际已完成历史。模式字段为常数大小，每幕最多一项说明，随原检查点和广播传递。

### 性格池与人物风格

NPC 职业身份与当前游戏的可用职业分开处理。NpcCharacters.Names 的六项固定顺序与 WorldPeople.Styles 六组对应，每组含十八种打法；Available 只控制新建人物。CareerPerson.Character、Style 和已保存的头像、卡牌编号保持原保存字段，当前游戏缺少某职业时保留身份并通过现有素材回退显示。具体创建入口和缓存生命周期见 [NPC 职业与跨版本素材](GAME_AND_UI.md#npc-职业与跨版本素材)。

AiOptions.PersonalityPool 是本机可编辑模板；CareerData.NpcPersonalityPool 是新世界生成时冻结的独立副本。总提示词 national-spire-prompts 的 version=4 包含可选 personalityPool，内容为完整 PersonalityPool 对象；导出始终写入，缺省配置导出内置默认池。导入支持旧 version=1/2/3；personalityPool 缺省或 null 时保留现有模板，提供时先按独立池合同校验，再深复制到 AiOptions。两级提示词原样保存，包括换行、强调标记及完整长文本。PersonalityPool 的交换格式为 `national-spire-personalities`、version=1；Categories 含 id/name/gender/weight/prompt/styles，styles 含 id/name/weight/prompt。ID 为 1—64 位小写字母、数字或下划线并以字母开始；类别 ID 全局唯一，具体性格 ID 在其类别内唯一。类别 Gender 接受男、女、中性；中性表示同时适用于两种性别，实际 NPC 身份仍为男/女。PersonalityPools.AllowsGender 共用适用范围判定；IdentityGender.Assigned 在抽中中性类别后沿原稳定性别随机种子生成身份。权重为有限的 0—1000000，启用池和每个活跃类别均需至少一项正权重。上限为 256 类、每类 512 项、单提示词 16000 字符、交换 JSON 8 MiB，校验集中于 PersonalityPools。小性格归属以其所在 styles 数组表示，移动完整对象即可改变大类；提示词字符串按原文序列化。

PersonalityProfile.Selection 可空，保存 CategoryId/CategoryName/Gender/StyleId/StyleName/CategoryPrompt/StylePrompt，其中 Gender 保存类别适用范围。Assign 只为启用池的普通生成 NPC 建立快照；人物性别须落在类别适用范围内，CreatedCard、EditedCard、真人、彩蛋和已有快照沿用原资料。Select 由人物编辑器显式替换快照；CharacterCards.Validate 检查性别与两级字段，中性快照兼容男女身份。原 Kind、态度范围和其他性格维度继续参与原玩法；PNG、ZIP、命令及世界复制沿 PersonalityProfile 原序列化路径保留 Selection。性格模板和具体人物快照后续独立修改。中性类别扩展保持 version=1 及旧男/女池导入兼容；使用中性类别的新文件需要接收端包含本扩展，旧版导入器会拒绝该性别值。

NpcSetupPending 缺省 false，仅自动建立第一份生涯时置 true；确认生成后保存新世界并清除。NpcGenerationSetup 是本次窗口的 Pool、本地待导入路径、RivalLevel（缺省 1000）、PlayerName 和可选 AiOptions 草稿；PlayerName 默认沿 CareerEngine.PlayerName 读取 Steam 名称，确认时清理首尾空格，空白沿原名称来源回退。单人 CreateNew 在生成人物、参赛 ID 与首帖快照前写入 PlayerAlias；联机房主在全新世界的 Connect 分支将姓名交给既有成员创建与协调器入口，队伍名和其他成员独立保存。密钥由窗口临时输入并交给既有本机加密凭据模块。文件路径随窗口释放，比赛水平和 AI 设置经 NpcGeneration.ApplySettings 交给对应的原模块。百分比调整写回原 Weight 字段，沿用 version=1 的 JSON 合同。比例锁定属于 NpcGenerationScreen 的窗口临时状态，大类与各小类组分别持有 bool 数组，打开和导入时默认 false；收起展开保持，关闭释放。最终提交、存档和联机继续仅使用调整后的 Weight。生成随机种子按 WorldId、人物 Id 和类别/具体性格阶段区分，联机 Create 在生成前传入稳定 WorldId。

### 公历、关系与场景资料

CareerData.CalendarStartYear 是本生涯第1天对应的公历年份，第1天固定为该年1月1日。新建生涯时记录当前年份；旧档缺省0，在 NormalizeRoster 或多人主持者加载时由 GameCalendar.Initialize 写入升级年份，之后随原保存及完整快照固定。文件复制与再次启动读取已保存年份。内部 Day、Season、LongSeasonsFrom 和所有原赛事编号继续用于排序及计算；系统展示经 GameCalendar 换算。原文里的旧日期属于历史文字。

PrivateRelation.SelectedBond 表示主动确认的关系阶段，1为恋人、2为誓约；OathConfirmed 表示当前誓约，RingReceived 和 WeddingCompleted 记录经历。普通好感数值继续使用 Favour。RelationshipGifts 在发送和接受时共用60/85门槛；普通礼物支持恋人请求；接受誓约之戒或盛大婚礼后将 SelectedBond 至少设为1，戒指另记 RingReceived，两者均解锁择期婚礼。完成婚礼才将 OathConfirmed、WeddingCompleted 设为true并将 SelectedBond 设为2；RelationshipPresentation.CompleteWedding 同时将当前玩家信箱中该NPC的 NpcAvatarFrames 设为 oath，确保本次结婚后实际佩戴誓约框。OathAttachments 接受解除时取消当前誓约，保留婚礼及收礼历史，并回到恋人关系。现有交互快照与 PreserveRelation 负责重新生成的恢复和后续独立关系操作的保留。

PrivateOffer.RelationshipIntent 属于本次礼物请求；WeddingServiceIds 保存本场婚礼每位结婚对象各一份已接受的誓约之戒或盛大婚礼服务编号，ServiceId 保留首项兼容引用，GoodId 对应首项商品。ServiceIds 在旧记录缺少列表时读取原 ServiceId。编号为 GroupId/礼物Id，私聊 GroupId 为空。Services 汇总当前玩家私聊及群聊交互会话，同一会话在临时信箱和群聊中的引用合并一次；按每份礼物 Quantity 减去已赴约或已结束原活动中的使用次数，同一活动内相同编号计一次，DateSourceGroup 场景副本由原活动计数。ForParticipants 筛选可用服务；Error 在附件准备、确认及赴约检查编号、剩余数量、人物存在、参与者名单及每人一份服务。Partners 从原已接受礼物取得结婚对象，其他参加者作为宾客；Complete 逐个调用 RelationshipPresentation.CompleteWedding。每位NPC的婚约独立保存，后续结婚保留已有其他婚约，解除誓约只处理指定对象。

PrivateMailbox.NpcAvatarFrames 保存当前玩家为各NPC选择的头像框。缺省使用原荣誉；婚礼完成时统一选择钻戒框，后续由玩家在头像框设置中调整；当前誓约有效时该框可用。CharacterDeletion 删除自建角色时一并删除该信箱的选择记录。其他玩家信箱继续由既有多人个人资料处理。

PrivateTurn.Scene 保存活动编号、套装、可用表情和背景、开场信息，以及 Participants（PersonId、显示名、套装、默认表情和该人物可用差分）、GameInvitation、GameContext、GameMatchId、GameChatRequest和GameEvent（空字符串/request/result）。名单以原活动 Participants 为权威，旧单人轮次允许缺少列表。新局内轮次按PendingMatchId绑定同主联系人、同活动的对局，已保存轮次保持GameMatchId；回应与结算事件分别检查进行中或已结算状态。GameChatRequest保存触发聊天的预制台词与缘由；GameContext在入队、取得请求名额及重试时由绑定对局的最新Snapshot重建，结算附最终成绩。旧存档缺少GameChatRequest时从原GameContext的聊天缘由恢复。修订先复制Scene并以retained参数保留对局归属，再统一校验和撤回；校验或撤回失败保持原轮次数据。SceneChoices为最多两项回应字符串，缺省空列表，独立于Reply/SceneLines；旧存档或缺项由界面补两项本地兜底。SceneLines 增加 Speaker，沿完整人物编号归属台词；旁白 Speaker 为空，拼接文字等于 Reply。完成时 Reply 使用 SceneLines.Text 的拼接结果，使兼容的行内表情标记清理后仍保持这个约束；情绪按句独立赋值。用于下一轮约会请求的历史标记由现有 SceneLines 重建，存档结构保持兼容。PrivateConversation.DateSceneStates 按活动编号记录 active、paused、ended。普通通讯过滤 Scene 轮次的显示和未读，原 Turns、ChatTimeline、自动总结及上下文继续读取这些轮次。旧档缺少 Scene 时为普通私聊，缺少正式关系状态时按原关系文字展示。约会“重新输入”的编辑标记归当前 CareerScreen；点击时保存数据保持原值。发送修订复用 dm-date-revise，保留 PrivateTurn.Id、Scene 和 Attachments，完整轮次先统一回退，再以完整编辑文本替换 User 并清理旧输出、缓存上下文及选项；Regenerating/PreviousReply/PreviousReasoning 复位，避免中断后将旧回复配给新输入。原保存与联机私信收件人路由继续负责入队及结果同步，存档结构保持兼容。独立回忆同步同一轮次，替换后的手动输入清除原回应选项标记。

DateScenes.PromptMaterials 的 emotionSets/emotions 引用仅属于当次提示词序列化：按情绪编号及完整描述比较，相同字典发送一份，各人物引用对应编号；参与者白名单、默认表情及描述仍来自原 Scene/Participants。原保存对象继续携带各自完整 Emotions。PromptHistory 仅合并发送给模型的连续同旁白类型、同说话人、同情绪且无新背景标记的界面片段；切换边界继续独立，Reply、SceneLines、播放器分页与存档字段保持原值。

DateSceneRequest.CurrentBackground 为该轮请求开始时实际显示的背景ID，Backgrounds 提供可用ID及场景/时间说明。DateSceneLine.Background 表示该片段发生的转场；解析器将 current、缺失或本轮白名单外的编号留空。显示端 BackgroundAt 可接收本机可用ID集合，旧记录中的失效编号亦继承此前有效值。请求起点与已播放前缀共同决定当前背景，流式完成保留原起点，恢复书签时使用同一规则；缺省起点的旧记录通过首段旁白保底。此修复沿用原字段与保存格式，玩家存档和共享信箱无需迁移；本机图片、书签及独立回忆档案继续各自保存。

工具模式约会沿PrivateTurn.ToolMode/ToolCalls保存请求模式与原始工具参数；SceneChoices继续保存两项玩家建议。Replies逐项使用Scene/Emotion/Background/Reply，多人在场增加完整PersonId的Speaker；个人关系、学习、状态、档案交互增加Actor。date_choice使用DateChoice，date_join使用DateJoin，date_game使用DateGame和Actor；它们转换到同名旧字段并共用既有校验。工具模式新增字段只在当前约会或邀请适用时加入工具定义，旧括号回复继续兼容。

PrivateTurn.DateInvitation 保存加入活动的 Host、OfferId 及 pending/accepted/declined/unresolved/expired 状态；接受只扩展主联系人的原活动，拒绝与过期保持原名单。接受前可重新生成决定，接受后的回复通过原日程管理后续安排。DatePartyEffects 按人物编号保存同轮其他人物的交互结果；PrivateInteractionUndo.PersonId 指定回退对象，空值兼容旧轮次的主联系人。重生成按逆序撤回；后续手动关系覆盖沿 PreserveRelation 保留。大幅好感变化沿原确认规则；DateSceneEffects.SourceTurn统一解析直接轮次和DatePartyEffects子轮次的归属。读档恢复与聊天编辑根据归属判断确认事项是否有效，私聊最新页展示约会中的待确认卡片，确认后的回退数据记回主轮次。共同经历按原轮次读取，删除及遗忘过滤生效。

CareerMatch.DateGame 可为空；非空时保存 Host/OfferId/TurnId、参与人物、额外 NPC 的同种子模拟 Companions、已触发事件 Fired、观测事实 Facts、PendingChat、PendingSpeaker、PendingLine、PendingUntil、Snapshot、Voices、ReturnPending、ResultTurnId和台词/聊天冷却计时。PendingSpeaker是实际发言者编号，PendingLine是已应用该NPC口吻的台词，PendingChat组合人物名、台词与触发事实供请求使用；PendingUntil为以原版RunTime起点校准、按有效帧推进的小数秒时钟加20的截止时间；该时钟归当前LiveRunBridge，原版对局计时与模拟仍沿原RunTime。LastChat在RequestChat实际出现时赋值；再次请求间隔至少20秒，ChatSeconds可指定更长间隔。消费或到期由ClearChatRequest一并清空这四项。旧存档缺少截止时间时首次轮询补完整20秒，并从原请求首行恢复发言者和台词；已有旧截止时间的剩余时长最多保留20秒。Voices 按 NPC 编号保存开赛时的口吻选择，局内设置可以更新；ReturnPending 在真实切磋结算后置为 true，赛事结果页恢复原约会且结算续聊入队后清除；ResultTurnId保存该续聊轮次编号，用于重入和重复回调去重。Companions 只归属该约会对局，原正式比赛集合仅有主切磋。CareerData.DateGameRules 保存各触发条件、阈值、是否请求聊天、启用状态和候选台词；旧存档通过属性初始化取得默认规则。DateGameTiming保存发言/请求冷却和快速判定起始楼层（缺省7秒、20秒、20层）；AmbientMinimumSeconds仅用于读取旧格式，新文件省略。DateGameFact包含Trigger/Act/Floor/Value/Person，单层消费、NPC受伤、进度差按幕与人物保留已观察最大值及其楼层，战斗胜利按楼层保留首次完整耗时。Fired使用trigger/act/幕号限制每幕一次，floor-gap整局一次，npc-death仍按人物一次。DateGameVoiceEdits按七种版本保存Lines/Remarks及Triggers差异，Triggers以稳定事件编号映射完整候选句列表，旧档缺省为空。新交换格式national-spire-date-game-voice/version=2保存一个personality、profile与catalog，profile.triggers中每个事件包含condition说明与可增删的lines；普通正文继续用profile.lines，补句用profile.remarks，catalog仅保留普通发言对照。national-spire-date-game-rules/version=2保存timing/rules/conditions，RuleSetting只写trigger/enabled/chat/threshold，Lines可空字段仅兼容version=1公共文件。旧独立性格文件version=1沿原句哈希读取，再导出时归入各事件；原national-spire-date-game-content版本1可读取并补齐新规则，内部完整快照版本为2。catalog以原句SHA-256前24位为稳定编号，列出场合、原文与占位符。单份性格导入只替换对应DateVoiceEdits，公共规则导入保留所有性格；旧综合导入更新全体。校验编号、重复字段、完整台词、有限阈值、文件大小与占位符，验证成功才修改草稿。仅差异入档，默认项继续跟随内置库更新。事件完整台词与当前公共候选句经原改写及补句组合后的结果比较，仅有改动时保存Triggers；LiveDateGame在确定发言者后调用DateGameVoices.Event按该NPC口吻与事件编号取词，显式候选句直接呈现，随后同一正文进入PendingChat。修改公共阈值和优先级保留这些按编号保存的台词。BroadcastLine.Rewrite携带本次选中的原句、可选补句与事实快照，仅为内存委托并标记JsonIgnore；游戏播报先确定约会NPC，再套用该版本改写并填入事实，普通赛事继续使用Text。已开始对局的既定赛果沿原学习机制保留，学习收益应用于人物长期通关率和后续预估。

PrivateOffer.DateSourceGroup/DateSourceOffer 标记群聊活动对应的唯一场景副本。群聊原活动继续承载日程；DateGroupBridge 将场景副本放入主联系人信箱，活动状态及参与者回写原记录。共享来源的已结束、已取消状态保持终态；较新的群聊版本号也不能使旧副本重新开放活动。SourceActive是场景、加入邀请及AI提交使用的统一来源存续校验，无新增存档字段。SocialAppointments.All 排除场景副本，避免日历重复显示。DateSceneAssets.GameVoice、PresentationConfirmed和UseDefaultPortrait是按世界、当前玩家及人物保存的本机展示偏好；单人与多人约会共用该键。旧文件缺省PresentationConfirmed=false，下一次进入实际约会时统一提示一次，默认优先选择角色已有且可用的立绘套装，缺图时选择对应性别剪影；播报默认按性别选择。确认后保存true。UseDefaultPortrait只决定呈现方式，已有PNG绑定继续保留，显式导入图片或应用形象包会清除此开关。角色包导出只携带原设计/图片元数据，首次设置和口吻继续归本机。缺少有效默认图时 DateDefaultPortraits 只提供内存中的 neutral 设计与内嵌透明剪影，玩家素材文件保持原内容。素材与播放书签保存于本机 PortraitDesignStore/DateSceneAssetStore 路径，归属键包含生涯及人物；场景正文和进度状态归生涯。ZIP版本3保存 PortraitDesign 元数据、人物和图片，兼容版本1/2；PNG继续使用原角色卡格式。CharacterDesignPackage.Read 在PNG验证通过后按实际文件内容计算 Binding.Hash，供形象库、安装和后续导出共用；清单中的旧值、缺省值及图片重保存后的值均由实际摘要更新。原ZIP保持原内容，源清单Hash仅为导出时的内容记录。图片尺寸采用原比例，通用图片读取的文件大小与像素保护继续适用。独立的立绘提示词ZIP由PortraitPromptExport.Files/Write负责，固定根目录三项：基准立绘提示词.md、表情差分提示词.md、使用说明.md；基准包含当前角色/套装非空字段、模型约束与画布要求，表情仅包含已启用的非默认差分，连续编号且保存名与ID一致。该提示词包使用简单PNG文件名，移除额外JSON、manifest和模型示例目录；角色设计素材包继续使用版本3及原PNG角色卡格式。PortraitPackageImport.Plan/ Sprite 只在本次导入内存中保留角色卡（可选）、源设计（可选）、File/Id/Emotion/Outfit及PNG字节；含character-design.json和character.png时识别为角色包，仅保留前者及图片时识别为纯素材包。命名PNG包与旧manifest清单同样支持。Unknown以目标设计中已启用ID为准，逐文件选择以包内完整路径为键；Merge复制目标设计与素材，接受的新ID以ID为显示名称，现有停用ID重新启用，同情绪变体保留数字后缀。角色当前套装映射到目标所选套装，其余套装沿原编号合并；与目标当前套装撞名的另一源套装使用独立导入编号，防止两套PNG互相覆盖。目标背景、书签、文字设置和人物身份保持原值。PNG每张上限64MB、包总量512MB、路径与透明像素检查沿用原边界；无角色卡文件名包额外检查全包路径去重、最多1024条目。CharacterDesignPackage.Read的portraitsOnly用于读取移除了角色卡的素材包；输出占位人物仅供现有解析器构建设计，界面不会据此创建人物。

AppearanceLibrary 共用库位于 `user://national_spire_portraits/library`。每份JSON包含Name、Design和Outfits图片摘要映射；导入包文件名取整包SHA-256，内置包使用haruka、charlotte、alili固定资源编号。这些编号只定位本机素材，不是人物、生涯或网络版本。三个默认ZIP嵌入程序集，首次选择后才写入库；图片共用scenes/images缓存。Apply深复制Design与Outfits，人物配置保留自己的播放设置和背景；库不包含聊天记录、关系或生涯数据。旧存档打开同一素材入口即可使用，原人物配置继续按原路径读取。

### 职业收入、库存和国运字段

ClubOffer.IncomeVersion 标记本人合同已完成工资×2、胜场和目标奖金×3的转换；Esports.IncomeVersion 标记待赛联赛奖金迁移。CareerIncome.Upgrade 对原数值转换一次，新报价调用同一入口。已到账金额继续由原账目保存。

ConsumerState.InventoryVersion 标记实物恢复完成；Goods.Quantity 为当前可用实物数量，GiftReceipts 保存已处理礼物的交互收据，LifetimeSpent 使用 decimal，PurchaseCount 与 PromoUsed 使用 long。ConsumerEngine.Ensure 首次读取时恢复目录中可收藏实物的状态，并为 BoughtDay 中仍缺少的实物建立一件记录。后续调用按版本直接返回。重复购买累加同种实物；即时消费品记录账目和事件。新增赠礼附件在 Prepare 中预留物品，非即时礼物从 Goods.Quantity 扣除并将实际数量写入 ConsumerAttachment.ReservedQuantity，零数量库存记录保留购买元数据。交互回退恢复对应数量差额，并保留其后购买结果。

ConsumerState.TemporaryGoods 保存商品编号、累计日期和数量；仅当天可用于即时赠礼或活动附件。Attachments 保存库存/付款编号、收件人物或群聊、日期、原 PrivateOffer、ReservedQuantity 与状态。PrivateOffer.ConsumerAttachmentId 跨草稿、发送轮次、改期及回退共用身份，附件业务编号仍用于 AI 接受/拒绝。Prepare 默认补购不足数量，buyMissing=false 时只使用现有库存，成功后预留并保存 draft；Sent 更新为 pending 并保存最终附件编号。Validate/ValidateDrafts 校验当前玩家的原记录、生命周期、接收者、群聊、商品、数量和关系请求，同一条消息内预留编号唯一。接受礼物将记录设为 used，已有预留直接核销；活动接受设为 accepted。拒绝或取消设为 returned，非即时礼物按保存的 ReservedQuantity 归还实物，即时商品累计到处理当天 TemporaryGoods；重复处理沿状态与礼物收据去重。ConsumerAttachments.Attend 沿用已确认即时活动的付款安排，存在付款记录时将其设为 used，按原规则更新邀请次数和好感；旧档付款记录缺失时照常完成已确认活动。耐用品赴约调用 ConsumerEngine.Use，appointment 参数为 true。活动从已确认改为已赴约后，同一张卡片的后续点击由 SocialAppointments.Attend 的状态判断维持一次结算。Prepare 读取同一付款编号直接复用。

ConsumerEngine.Use 的 appointment 默认为 false，商城直接使用及联机 consumer-use 命令继续检查商品持有、参与者与招待费；SocialAppointments.Attend 传入 true，沿已确认名单执行，库存变化、参与者联系资格、人数和余额变化均继续赴约。招待费按原金额扣除并记账，余额允许扣成负数。婚礼通过 WeddingAppointments.Error 校验服务额度及完整对象名单后赴约，按活动已赴约／已结束状态统计各份服务的消耗；普通活动按上游规则执行。所有使用入口取消每赛季同一活动一次的限制。OwnedGood.UsedVerbs 和 UsedSeason 继续兼容旧档，Use 停止追加记录，Season 沿原流程清空旧标记；PartyCount 记录累计活动次数，InvitedThisSeason 继续决定首次邀请好感及后续每次加1。

Advance 清除早于当前日期的临时数量，将跨日未发送的即时附件设为 expired；非即时礼物草稿保留预留，pending 可跨日等待答复，accepted 保留至活动赴约。取消已接受即时活动返还到取消当天。正常购买即时使用并记录消费事实；附件补购复用同一 Buy 记账与购物事实。耐用品活动保留物品并沿用招待费。旧档缺少列表及附件字段时使用空集合、空编号；旧非即时附件 ReservedQuantity 缺省0，接受时继续按原规则扣库存，取消时保持原可用数量。PrivateInteractionUndo 同时记录附件状态及预留量、临时数量、礼物收据与库存差额，重新生成从对应交互前状态继续。保存与失败回滚见 PERSISTENCE_AND_COOP 的消费附件流程。

ConsumerState.PromoUsed 以商品编号记录各运营商品本季累计购买数量，Season 标识所属赛季。ConsumerEngine.RemainingPurchases 将本季记录与 ConsumerCatalog.PromoPerSeason=3 比较，为 BuyError 和商城详情提供同一剩余额度。历史超过3次的记录完整保留，余额和收益沿原记录；新赛季恢复每项3次。没有新增存档字段。单人及多人各玩家沿原 Consumer 数据保存次数。

NationalLegacy.ExtraProgress 保存各满级指标的增强进度，ExtraProgressDay 标记衰减起算日期；读取按14天半衰期计算，新贡献时先将存量折算到当天再追加。CommunityPost.CountryLevels 保存事件当时各相关国家九项等级，用于历史新闻资料。即时私聊、群聊、玩家发帖及讨论请求读取当前国家状态。

### 会话可见性和主动联系字段

GroupChat.Name 是当前显示名称。group-rename 使用 GroupCommand.Text 传入名称，通过统一 GroupChats.Command 写入；GroupEntry.Notice=true 的改名通知保存操作时原名称、新名称、Author、Day 和全局 Order，Revision 驱动界面刷新。使用已有字段序列化，旧档直接使用原 Name；历史通知保持操作当时文本。

PrivateConversation.Hidden 控制会话入口，Forgotten 标记清除；清除时删除 Turns、SmallSummaries、BigSummaries，原 Offers 标记 MemoryDeleted，实际合同、日程和其他影响仍由对应模块管理。新消息重新启用会话。

ProactiveChats.Trigger 跳过 Hidden 私聊和 Dissolved 群聊；单人 StartQueued、联机房主 StartProactiveChats 在启动排队轮次前再次检查同一可见性字段。隐藏保留 ProactiveChatSettings，恢复后继续读取原概率与连续联系次数。CareerLife.Advance → ClubCoaching.Advance 从俱乐部训练计划读取训练进度，按日期、教练与队伍资格结算，与会话可见性分别处理；隐藏期间继续记录每周成长及完成通知位置。

GroupChat.Dissolved 控制解散与恢复，Forgotten 标记整体清除；Departures 按人物保存离群时 ThroughOrder 和当时总结列表，MemoryStarts 保存清除后重新加入可读记录的下界。ChatMembership.Knows、Summaries、Readers 共同约束私聊外部材料、群聊外部材料和公开请求中的群聊记忆。整体清除覆盖现任及已离群成员，并清除相关私聊的保存上下文与总结缓存。

ProactiveChatSettings 在私聊属于该人物会话，在群聊按真人编号保存。默认关闭，MatchChance/EventChance/DayChance 为25/25/0，UnansweredLimit 为3。LastTrigger 对同一日期或比赛去重；EventDay/SeenEvents 记录当天已检查事件。ProactiveReason/ProactiveLast 属于实际聊天轮次，保存和重试沿用同一轮次。文字、附件或私聊请求均作为玩家回应，CountReplies 从最近回应后统计完成的主动联系；失败生成沿原状态保存。

FinalAlwaysReply 默认 false，旧JSON缺少字段时采用同一默认值。ProactiveChatDialog 经原 dm-proactive/group-proactive 命令调用 Configure 写入此字段，同时保留 Unanswered、LastTrigger 和事件记录。世界总决赛、洲际俱乐部冠军杯、世界杯的最终轮次将 MatchChance 按100处理，获胜与失利均适用。启用、可见性、忙碌状态、连续回复上限及同场去重继续由 Trigger 原检查处理。界面名称为夺冠赛必定回复，说明列出胜负均触发及连续次数上限。设置随原信箱、群聊、多人个人视图和检查点保存。

| 数据 | 管理者与写入入口 | 输入来源 | 下游使用者 |
| --- | --- | --- | --- |
| CareerData | 单人由 CareerStore 绑定实例和文件；多人由 CoopWorld.World 管理共享部分 | 生涯规则、游戏事实、AI 成品 | 页面、模拟、上下文、迁移、序列化 |
| CoopWorld | 房主 CoopCoordinator；操作经 CoopRules，AI 经保存回调 | 命令结果、成员状态、最新共享生涯、原版比赛状态 | 检查点、Broadcast、个人视图、原版恢复 |
| CoopMember | CoopRules（ApplyReading / PreserveLocalReading 等）及个人交互保存合并 | SteamId、个人身份、资金、生活、私信、战绩、已读信息（含 CoopReading.CeremonySeason） | 个人视图、本人快照、群聊记忆来源 |
| 多人个人 CareerData 视图 | AI Current 使用 View；界面使用统一 InterfaceView | 独立副本覆盖本人字段；客机持久保存后可后台准备 | 主线程按来源 World 消费一次；实际修改仍按原用途合并回房主 |
| 客机接收队列与候选快照 | CoopReception / QueueSnapshot / PumpReceived | 压缩分片、_snapshotSequence 序号、流式、回执、运行消息和本机操作 | 淘汰过期未落盘快照；保存与可选视图准备完成并合并 PreserveLocalReading 前不交给页面或原版对局；关闭取消等待与未发送操作 |
| CoopStorage 目录协调 | Schedule 与按绝对路径共享的 Gate | 排队存储操作、当前与上一份文件字节 | 跨实例按目录串行，磁盘读写互斥；恢复格式不变 |
| ExternalCurrent / ExternalSave | 会话或公共 AI 任务建立；JsonIgnore | 当前绑定、会话编号、代次、个人视图 | CareerStore.IsCurrent / Save、AI 完成后的有效性与保存 |
| PrivateMemorySources | 多人聊天 Current 填入其他真人信箱；JsonIgnore | 当前各成员信箱副本 | ChatTimeline；群聊交互通过 CaptureGroup 合并实际变更 |
| AiOptions、密钥 | AiSettingsStore、本机设置与请求入口 | ConnectionProfiles、TaskProfiles、设置界面、按方案加密的密钥或默认方案环境变量 | AiService.Connection 取得发送快照；公开序列化仅保留 Enabled |
| AiOptions.EventPoolOverrides | EventPools.Save、PromptTransfer.Apply、模板创建与删除 | 模板编号 → 固定分类编号 → EventPoolEntry 列表，保存于原本机 AI 配置及单人生涯副本 | EventPools.Get 缓存解析后的随机事件及日常；公开同步继续过滤 AiOptions |
| PrivatePromptSnapshot | Broadcast 填入 private、date、群聊、总结及 world 模板 | 房主本机模板库的有效文本 | 活跃约会优先 date；旧快照缺 date 时读取其中的 private；房主生成重新读取本机设置 |

多人个人视图不是独立共享生涯，也不能代替房主最新数据。复制有不同用途：规则执行前的副本用于失败时保留原数据；个人视图用于兼容共用规则；网络副本用于剔除接收者不应看到的数据。三者不能仅因都调用 Copy 就视作重复。

事件池配置以分类是否存在区分跟随默认和自定义：缺少键使用内置，存在空列表表示该分类为空。记录中的 Title 用于日常标题，Detail 用于日常内容或随机事件素材；日常继续替换 {人}、{队}。随机事件新 Category 字段保存抽取时分类，旧记录缺省为空时按原 Seed 查 RandomEventSeeds 的内置映射；已生成自定义事件修改模板后仍保留原画面分类。提示词文件版本3及旧文件缺字段行为见 AI_FLOWS。

## 随机事件频率和公开帖快照

读取旧事件时，显式为 `null` 的 `Seed` 与尚未抽取素材的空字符串共用相同语义。事件页面和抽取素材时的近期去重均可使用该值。EventOpeningChoice 是界面草稿和首次展开命令的输入，不增加生涯字段。Material 为空沿用随机抽取，People 为空随机抽人、空数组表示单人、有编号表示指定 NPC。手写素材的 Category 为空，背景沿用已有的原文分类与日常背景。旧事件已经保存 Materials 时，以该份资料为准。

CareerLifeState.RandomEventMinDays/RandomEventMaxDays默认7/11，按当前生涯保存；界面整数输入最小为1，最大输入框下界随最小输入框变化，存储类型为Int32。旧JSON缺少字段时采用默认值；旧RandomEventsEnabled字段读取时忽略，下一次保存移除，原先关闭的生涯沿用已存间隔恢复排期。SetFrequency写入两个间隔，删除今天以后State=waiting且Materials、Story、Options均为空的日期记录，从当天按新区间重新安排。当天、已经生成材料或故事、完成和跳过的记录原样保留。日期计算使用Int64，超出游戏Int32日期范围时结束安排。

联机的日期和间隔以Owner成员Life为准，故事及选项仍归各成员Life.RandomEvents。CoopRules.SynchronizeEventSchedule先调用RandomEvents.Schedule补充房主日期，再对每名队员调用RandomEvents.SynchronizeSchedule：复制两个间隔，移除未来未展开且不属于房主日程的空记录，为缺少的房主日期建立新编号的独立事件。队员既有故事、完成及跳过记录保留；这些旧日期自身不再造成全队停留。SharedRandomEventSchedule是CareerData中仅运行期间存在的JsonIgnore标记，由View在深复制后设置；成员Ensure继续处理过期状态和比赛记忆，日期由共同日程入口维护。公开快照仍隐藏其他成员事件正文，日期同步使用原成员Life和既有保存、广播、检查点；重新连接沿AdvanceMembers恢复同一日程。

RandomEventRecord.PublicPosts 保存首次材料整理时的完整近期玩家公开原帖正文，Materials 保存其他社区正文与选中评论，两者按帖子编号合并后仅提供一次正文。字段随原事件生成保存、成员快照和重试恢复；旧记录缺少字段时为空。普通私聊与群聊的同类材料按每次请求生成，仍使用原Context快照和消息格式。

## AI 连接方案与本机凭据

AiOptions.ChatTools 是跨生涯共享的本机聊天工具开关，旧配置缺少该字段时为false。PrivateMessageCommand/GroupCommand.ToolMode 是发送者选择的可空模式，接受命令后写入 PrivateTurn/GroupTurn.ToolMode；null沿用执行端设置。ToolCalls保存本轮ChatToolCall{Index,Id,Name,Arguments}，Index只用于该次响应中的分片排序，Id为服务返回的调用编号，不作为生涯或交互编号。统一 send_message 参数按 Reasoning、Replies、Interactions 排列：Reasoning进入原轮次的Reasoning；Replies按顺序保存Reply正文，群聊含Speaker，当前约会含Scene/Emotion/Background；Interactions各项以Type选择原业务字段。严格格式中的可选字段通过anyOf字段组合保留原可省略含义。原始参数保存于ToolCalls，后续上下文读取原正文、交互和总结；这些参数与Reasoning不额外逐轮附加。解析继续兼容普通正文、旧独立工具及缺少Interactions的回复。实际效果字段继续使用原交互编号和业务含义。保存、回退、清除和广播关系见 AI_FLOWS 的聊天工具模式。

AiOptions.ConnectionProfiles 以稳定编号保存 AiConnectionProfile{Name, Endpoint, Model}，TaskProfiles 以八种任务编号指向连接方案编号。旧配置首次由 AiRouting.Ensure 将 Endpoint/Model 写入 default；缺少某任务选择时使用 default。创建方案使用 Guid 的 N 格式编号，重命名只改变 Name。旧 Endpoint/Model 继续作为读取早期配置的来源，保存 default 时同步两项。全局 Enabled、并发、间隔、等待时间、帖子批量与提示词仍属于 AiOptions。

AiSettingsStore.Load 每个进程首次读取 user://national_spire_ai_settings.json，转换旧配置后保留 _options；后续调用复用对象。Save 通过原临时文件替换入口写入，内容与路径均和 _saved 相同时复用已有文件。界面连接字段属于当前控件草稿，保存时才替换该方案；任务分配及一键应用直接修改 TaskProfiles 后调用原保存回调。单人回调为 CareerStore.Save，先保存生涯，再保存本机设置；多人回调为 CoopCareerSession.SaveAi，先保存本机设置，再沿原 Commit 更新 Enabled、Revision、检查点和公开快照。

约会继续读取当前 private 提示词及对应联机快照，旧配置中的 date 附加字段按原存储规则保留，生成入口保持使用 private。API任务继续为 private，沿用其连接方案。private.queue、private.prepared/group.prepared 与 private.timing 属于本机诊断，分别记录排队、准备和网络阶段的耗时/数量；这些条目沿原日志存储，生涯与联机数据结构保持原样。

115 的 AiSettingsStore 使用 ModStorage.For("NationalSpire")。普通连接配置保存为 ai/settings.json。密钥按连接方案编号分别保存于 keys 目录，文件名是编号的 SHA-256。文件为本机可读文本。首次读取时，当前账户没有对应文件才读取旧版配置，或用当前 Windows 用户身份解开旧密钥。新目录写入失败时仍沿用本次已读取的数据，下次启动再尝试。主动清除密钥时写入空文件，阻止原文件在下次启动重新导入。旧文件没有按日期删除的流程。AiService 保留会话覆盖值和环境变量入口。生涯、多人同步与诊断导出沿用各自原有的数据来源，密钥文件独立保存。

AiConnection 保存本次请求的方案编号、名称、地址、模型、密钥。密钥在独立文件和本机缓存中管理；普通配置JSON存储方案资料。CoopJson.PublicOptions 将 AiOptions 转为仅含 Enabled 的公开配置，客机收到房主公开启用状态；房主生成重新读取本机配置。启动恢复直接复用已保存的编号与映射，加载早期配置时建立一次 default；请求重试查询最新映射。UI草稿随控件释放，保存的配置跨生涯共享。

## 国运、模拟与经济数据

- 实际比赛结算进阶归开赛记录管理：单人 CareerMatch.ChosenAscension（旧记录缺省时使用 CareerData.SelectedAscension），多人从 CoopRun.Mode 与原生 Ascension 换算。CareerResult.Ascension 保留赛事要求，PlayedAscension 保存本场结算进阶，原版 RunHistory.Ascension 保留原始文件含义。接收、恢复、模拟及重赛的使用入口见 GAME_AND_UI 的原版战绩接收与结算进阶。

- FailureDecision.Result 保存平局、失利或未通关获胜的待选择原成绩，Outcome 保存实际赛果，Win 表示通关，Simulated 区分模拟；Opponent 保存原对手通关、楼层与秒数。正式 Results 由确认或实际重赛完成后写入。MatchFailure.RestoreMatch 统一恢复原种子、对手和实际进阶，供 Confirm、Retry 及多人 failure-confirm 调用；新种子准备中断仍可使用原成绩确认。旧 Opponent 缺省 null：原种子且已准备时读取原比赛，否则按原种子调用 MatchRules.Simulate 重建一次。FailureDecision 类型、Failure 字段与命令编号沿用旧档格式。原始成绩及选择另写入现有轮换诊断，清除待选择对象继续保留已写入日志。已正式结算的历史继续沿用原记录。

- WorldCompetition.FortuneVersion：0 为旧赛事，整届结束发放；1 为新建国际赛事，逐场发放。旧档已生成赛事保持 0，防止重复发放历史赛果。
- WorldFixture.FortuneSettled 防止重复确认赛果；PromotionSettled 防止重复结算团体胜负贡献；Fortune 保存各人的有符号本场贡献，DevelopmentChanges 保存实际等级及临时增强变化。团体整轮完成后统一结算，建设变化写入最后完成的对局。预生成成绩不设置收据。
- CircuitAward.Completed 默认 true，兼容旧荣誉。逐场创建记录为 false、积分为 0；最终 Settle 在原记录补充名次和积分。世界荣誉只取完成记录，国运榜读取进行中的贡献；积分完成后主动失效 AvatarHonors 排名缓存。
- NationalLegacy.Indicators 为九项0至9等级；Progress 按指标编号保存有符号的当前等级进度，达到+1升级、达到−1降级。ExtraProgress 按指标保存满级后的原始建设量，ExtraProgressDay 为衰减基准日期。DevelopmentVersion=2 表示逐指标进度结构；升级时将旧 Pending 类别余额均分给类内三项，未满级换算为升级进度，满级加入增强量，随后清空 Pending、MaintenanceFunding。迁移保留既有等级与衰减后的增强量，ReportSeason 至少为当前赛季；再次读取不重复迁移。
- NewsDay/NewsFortune/NewsChanges 保存本日有符号贡献与实际变化，NewsPending 标识尚未报道，即使正负贡献相抵为0仍可报道；旧档 null 沿用 NewsFortune 非0判定。TryPublish 成功登记帖子后清除待报道状态。LastReport 保留最近一次实际变化供界面读取。ReportSeason 去重换季GDP更新，换季维护扣款与随机等级恢复已移除。国家 Treasury 随正负贡献增减；俱乐部补贴只使用非负储备，玩家钱包仅领取正国运奖励。字段沿原赛果、日期或商品命令一起保存及广播，未增加独立保存或网络消息。
- CareerResult.Simulated 默认 false。模拟成绩仍写入原结果、荣誉、评分、奖金、关注和职业最高进阶；主要战报与结算标明模拟。Win 表示通关，Outcome 表示比赛胜负；通关记录的 Floor=0 沿用原表示方式，展示使用通关标记。RunSeconds 按同类历史平均用时上下3%抽取。PlayerSimulation.WinChance 读取当前 Wins/(Wins+Losses+Draws)，计数全零时为1；多人使用本次参赛成员的合计计数。独立随机序列决定是否保障获胜，抽中后必要时降低 CareerMatch.OpponentWon/OpponentFloor/OpponentSeconds；未抽中时按原对手比较，可获胜、失利或平局。无可用历史时沿用通关且获胜处理；双方失败且玩家楼层为0的保障胜场将玩家记为1层、对手0层。Sample 返回值随正式结算写入原字段，对手成绩沿现有比赛、失败快照及多人检查点保存；没有新增字段。已完成结果保留原记录，模拟继续沿原流程生成赛事资料。
- CareerPerson.Fans 可空，null 时从 CareerAudience 读取初值，NPC 首次增加关注时写入整数。真人以 CoopMember.Fans 为准，RefreshPeople 更新显示人物。旧玩家关注不重算。
- CareerData.Market 为公开共同行情。MarketCatalog统一整理地区品牌及CareerCommerce.LegacySponsors提供的旧版品牌，按地区、类别及名称去重，当前201项资产。旧版通用品牌沿用中国地区和原类别。CatalogVersion保存MarketCatalog.Version，由完整资产编号列表及60条起始曲线规则生成；PricingVersion=1 表示旧待处理外汇信号已计入报价。LastDay 为最后更新日，Revision 为报价版本。每项 Quote 保存现价、前价及最多180条价格；SyntheticThrough 区分补入的模拟前史。Market.Events 保存最多240条公开市场事件，NewsDay为已选入新闻的截止日期，同时用于市场新闻七天间隔；只选择最近七天且晚于此日期的最多八条事件。
- CareerLifeState.Trading为本人账户，含Cash、Debt、InterestDay、InterestRate、NextPosition、Positions及最近120条Trades。内部金额显示美元时乘10。CareerData.Credits、CoopMember.Credits、SettlementRecord.Credits改为decimal整数值，钱包小数部分继续使用CreditFraction；CareerResult.Prize、SeasonRecap.Prize及CoopSettlement.Payouts仍记录64位整数赛事收入。报价、保证金、实际到账和账户余额采用decimal。钱包与成交数量继续序列化为JSON数字，旧整数及旧decimal数量可直接读取。超出旧long范围的钱包需使用本版本读取；联机沿用CoopContentIdentity的发布版本一致检查。
- PendingSignal 保存本日外币国减中国的原始信号总和，AppliedSignal 保存已计价的±4范围合计，SignalDay 标识日期。Fixture 每次只应用新合计与旧合计之差，Advance 次日清零但不再次计价。报价表示1人民币兑换的外币数量，正信号降低报价。旧 PricingVersion=0 时 Initialize 将已有 PendingSignal 截至±4计价一次，并处理强平；多人恢复先由 CoopRules.InitializeMarket 绑定全部成员账户再升级。v0.26.20的新外汇赛果 MarketEvent.Change 与品牌一样保存实际相对报价变化，历史事件不重写。
- MarketState.CheckedQuoteCount是仅驻留当前对象的内部缓存。读取存档、JSON复制或恢复检查点时为-1，Initialize核对全部201项资产键；完整目录继续使用原MarketQuote及History对象，缺项沿用原报价及60条起始曲线生成入口。完成后缓存字典数量；相同目录版本及数量进入快速路径。目录编号列表或字典数量变化触发检查。旧CatalogVersion=0/1仍按原规则补充全部不足60条的历史，版本2及新版目录只补缺少报价的资产。缓存随对象释放，序列化与同步携带原CatalogVersion和Quotes。
- MarketQuote.ExecutionBase为外部行情基准，DepthUnits为该基准下的承接数量，BuyUnits、SellUnits为可空MarketNumber。字段缺省null时，Used从旧OrderUnits正负部分读取对应方向已消费数量；首次成交写入两侧字段并将旧OrderUnits归零。Open/Close返回计算结果，旧仓Apply→Consume写旧数量，Price按外部基准及当前新仓数量计算，并更新当日历史及Revision；每日行情和有效赛果Reprice更新基准并清零两侧数量。ExecutionCopy供Net在数值副本中模拟退出，History共享只读。
- MarketPosition.Units及Fill.Units/EndUnits采用MarketNumber；Fill.Direction表示本次实际买入或卖出的方向。Exit.Fee采用MarketNumber，Exit.Proceeds/Profit采用decimal。MarketNumber以BigInteger保存固定28位小数，Round采用偶数舍入；转换器读取旧JSON数字及科学计数法，输出精确JSON数字。字段随原保存、事务复制、快照及检查点传递，其他成员的个人持仓继续由原快照过滤处理。
- 品牌与外汇共用 MarketPosition 的 Margin、Units、Entry、Direction 和 Leverage；Direction=1为做多、-1为做空。Entry 为整笔开仓均价；Leverage保留开仓档位，初始仓位由Entry×Units计算。InitialMargin保存最初保证金，旧仓null时取当前Margin；首次追加前冻结此值和OpeningFee，随后仅增加Margin、扣除个人Cash。OpeningFee保存实际开仓费，旧仓null时用原费用公式还原。追加不改变数量、价格、原手续费或公共行情。
- StopPrice为个人仓位的可空止损触发价，旧档缺省null；品牌按内部十美元单位存储，外汇按原始汇率存储。做多报价≤StopPrice、做空报价≥StopPrice触发整笔平仓；1倍品牌做多也检查止损。旧仓强平适用于全部外汇、品牌做空及大于1倍品牌做多，使用Close计算的当前预计到账与InitialMargin的10%比较；新仓阈值见ExecutionVersion条目。强平与止损同时满足只记强平。旧仓由MarketExecution.Close计算成交均价、平仓费、到账和净盈亏；新仓由MarketClearing.PreviewClose/Close模拟途中触发的其他仓位，再通过Exit计算相同字段。止损触发后的各段成交共同形成最终均价。
- MarketOrder新增可选StopPrice，原字段和默认值兼容；margin操作使用Amount和Position，stop操作使用StopPrice和Position，null表示取消。两者都检查QuoteRevision及本人持仓编号；追加要求正数且不超过Cash。设置止损要求正数，多仓低于当前报价、空仓高于当前报价，取消不受价格条件限制。个人仓位字段随原Trading保存和过滤，不进入其他玩家的公开资料。
- MarketPosition.ExecutionVersion缺省0表示旧仓，Trade新仓明确写1。版本0继续原双侧曲线及10%阈值；版本1使用共同曲线及最坏退出资金到零的条件。旧仓保留Entry、Units、Margin、止损与既有盈亏。
- MarketQuote.ClearingDepthUnits为新仓固定数量K，LongUnits/ShortUnits保存全部账户新多仓/新空仓数量。Price由ExecutionBase和两侧数量共同计算。旧DepthUnits、BuyUnits、SellUnits继续服务旧仓。外部行情刷新旧字段，保留新仓数量。所有字段进入原JSON、事务副本和检查点。
- MarketClearing.Result为单次计算对象，含Quote数值副本、已触发仓位及账户引用、成交金额、均价、手续费和完整执行标志。Commit执行资金与数量变更。MarketState.RevisionCopy供margin/stop复制标量版本，共享只读Quotes与Events；开平仓仍复制完整Market。新仓追加保证金、设置和取消止损递增市场Revision。
- TradingAccounts和InspectMarket为JsonIgnore委托。房主BindMarket绑定当前事务全部成员账户；客机其他成员Trading经原过滤后为空，InspectMarket向房主查询。MarketInspection仅包含本人订单参数及本人持仓编号；MarketInspectionResult返回市场版本、本人净资产、双向订单摘要和本人退出结果。
- MarketOrder.QuoteRevision 约束开仓、平仓、追加保证金和止损设置，必须等于共同报价版本；按钮读取当前绑定视图中的报价版本。网络操作编号和重复收据仍由 CoopCommand 管理。
- CareerLifeState.Consumer 保存本人商品、数量、购买日期、宣发次数、邀请次数和事件编号。ConsumerPurchases 只读合并 BoughtDay/Goods，按未消费实物合计数量，用于持有徽章及实物收藏；宣发次数在 Consumer.Season 等于当前赛季时使用。Good.Durable 表示可举办活动，Good.Collectible 决定库存与实物展示。恢复与数量字段见本章职业收入、库存和国运字段。
- MarketAccounts、MarketSponsors 是 JsonIgnore 委托。BindMarket 在 Apply/Settle 的副本及 InitializeMarket 的恢复资料中绑定：处理所有成员账户（含离线成员）、读取参与者赞助；序列化、个人视图和网络不携带委托。交易输入复用该副本委托，不能指向提交前的旧 CoopWorld。

- CareerClub.Fans 保存普通俱乐部独立关注，AudienceReceipts 按赛事/轮次/对阵去重；OwnedClubState.Fans 保留自建俱乐部原独立关注。ClubAudience.Total 动态叠加现役前三人20%，不把这一部分写回独立关注。
- OwnedSponsor.AudienceVersion 仅保留旧字段兼容，新旧合同都通过 SponsorWeekly/SponsorWinBonus 使用当前俱乐部关注倍率；原 Weekly/WinBonus 基数、合同期限和已支付款项不变。OwnedClubState.HumanWeeklyWage/HumanWinBonus 缺省140/100，创建新俱乐部明确设置280/200，旧存档工资合同不重算。
- SponsorContract.BaseRetainer/BaseWinBonus 为可空基础金额；新报价直接写入，旧合同经 SponsorIncome.Initialize 一次确定，后续粉丝变化不改基础金额。Retainer/WinBonus 保留历史报价兼容，付款和界面读取 SponsorIncome 计算结果。NextOffer 保存已经选择的下期个人方案；到期由 RefreshOffers 转为当前合同并清空旧 NextOffer。PaidSeason 与 CommercialPaidMatches 继续分别防止赛季款、胜场款重复发放。Sponsors/SponsorOffers 属于当前玩家 Esports，多人由 CoopMember 的同名字段保存，View/Capture 及检查点自动包含新字段；未关联玩家的普通俱乐部赞助仍属于共同赛事资料。
- CeremonyAward.AudienceReward 可空；新颁奖写入当时实际关注奖励，旧空值读取90/240。奖项确定后不会随玩家后来的关注变化重算。
- Life.RelicVersion 缺省0，CareerRelics.Upgrade 恢复旧耗尽收藏、保留未领取储蓄，已领取储蓄清零；设为1后不重复迁移。原 Uses/Ended 字段继续反序列化兼容旧档，不作为新版购买次数门槛。
- MarketAccount.InterestRate 缺省0.0003，保留旧借款；新借款时按本金写入对应利率，还款不重定价。
- MarketTerminal 的自选名单位于本机 user://NationalSpire_market.cfg，按WorldId及Human分组。概况和动态属于本机显示状态；EventTitle读取旧事件，MarketEventRow使用记录的Day、Change与Person。旧待处理文本保留在Market.Events，由展示筛选选择当前可见事实。RefreshChart仅使用当前资产历史，切换图表范围保留已整理的概况和动态。Unbind清除当前CareerData、交易与人物回调、选中事件和搜索资料，并解除持仓卡片资料。
其他成员快照中的 Consumer、Trading 会清空，本人数据保留；公共行情一致共享。房主权威存档保留所有账户，用于离线结算和恢复。

## 编号、版本与顺序

| 字段 | 产生或修改者 | 使用者 | 表示什么 |
| --- | --- | --- | --- |
| CareerData.WorldId | 创建、导入及多人绑定 | 请求键、数据归属、头像等 | 生涯身份；不是请求次数 |
| CoopWorld.Id / Epoch | 生涯创建；房主恢复时生成新 Epoch | 命令、快照、流式接收、AI 回调 | 生涯编号与本次房间会话 |
| CoopWorld.Revision | 规则提交、AI 保存、部分房主状态提交 | 回执等待、快照新旧判断、CoopCareerSession.Refresh | 多人操作版本；不同于群聊版本 |
| CoopCommand.Id / Receipts | 本人建立命令；房主记录处理结果 | 现有重发与去重 | 同一操作的唯一编号；重发复用该命令 |
| GroupChat.Revision | GroupChats.Command、生成完成/失败等 | 群聊页面签名、总结完成校验 | 群聊内容变更；流式预留顺序保存不单独增加此值 |
| PrivateConversation.MemoryRevision | 编辑、删除、清空等 | 私信总结完成校验 | 记忆内容是否在请求期间改变 |
| PrivateTurn.Id / GroupTurn.Id | 新发言生成；重试、重新生成保留 | 引擎、Live 字典、流式、交互回退 | 原轮次身份；没有单独的群聊生成代次字段 |
| ChatWorld.Order | GroupChats.NextOrder，锁定 Chats 后递增 | 私信、群聊发言、成员通知、ChatTimeline | 同一生涯各会话记录的先后顺序 |
| UserOrder / ReplyOrder / GroupTurn.Order | 发送或回复提交入口 | 时间线拼接 | 玩家发言与私信回复的顺序 |
| GroupTurn.SpeechOrders | 流式解析器新增发言块时预留 | 最终 GroupReply.Order、页面重新打开时的通知位置 | 每个解析发言块的顺序，不是每名不同 NPC 的顺序 |
| LastReplyOrder | 私信完成时更新 | 通讯列表排序 | 会话最近回复排序；不代替 ChatWorld.Order |
| 交互编号、TurnId、Lane | PrivateInteractionIds、GroupInteractions | 附件匹配、交互卡片、重新生成回退 | 交互属于哪轮、哪个人物方向；不等同于帖子或轮次编号 |
| 作者/帖子/评论短编号 | AiWireProtocol | 输出解码和 ParseReplies | 单次请求的格式编号；真实保存编号仍用于业务引用 |
| CommunityPost.VoteRevision | CommunityVotes.Update / SetVote | 社区投票控件刷新 | 程序评分或玩家选择变化时递增；正文、回复及已读继续使用Revision / SeenRevision |

旧记录可能没有同日顺序。ChatTimeline 明确注明旧记录缺少先后信息。日期仍以天为单位，不新增实际时间字段。

## 聊天、总结与交互

PrivateConversation.ManualMemories 与 GroupChat.ManualMemories 保存玩家手动录入的 ManualChatMemory 列表。Id 标识条目，Text 原样保留换行、空格和 Unicode，Day 为录入时游戏日期，Order 通过 GroupChats.NextOrder 分配。旧档缺少列表时默认空列表。ManualChatMemories.Manage 统一处理新增、编辑、删除及空白/16000 字符校验；新增请求携带稳定 Id，保存重试复用同一条目。手动条目独立于 SmallSummaries、BigSummaries、ContextStart 和 SummarizedThrough，自动合并继续只处理原摘要列表。

GroupDeparture.ManualMemories 是离群时的正文副本；ManualChatMemories.Known 结合 ChatMembership.Knows 按成员及 Order 选择。离群后的群内编辑保留离群者原正文。清空聊天保留手动记忆，删除会话及全部记忆清除该列表和离群快照。跨会话缓存失效继续处理自动摘要，玩家录入内容由对应手动记忆操作管理。

群聊模型输出中的 Actor 在活动中保存完整参与者编号，在训练中保存本次作出相同决定的全部受训者编号，多人以竖线分隔。其他交互沿各自原人物方向处理。模型说明及示例统一使用 Actor；GroupInteractions.Expand 在执行时转换为原内部 GroupParticipants，最终仍写入 PrivateOffer.Participants。旧存档及旧返回中的 Participants 保留读取兼容，构造模型请求时只转换材料副本，存档原文保持原值。

训练附件保留 CoachId、Participants、Weeks、Detail 和原附件 Id。CoachAccepted 已从数据类移除，旧 JSON 中的同名属性由现有反序列化忽略；教练采用附件安排。ClubCoaching.AcceptTraining 在当前会话的附件历史中按编号查找，接受记录和计划仍归对应受训者。接受记录中的内部编号以冒号加原附件编号结尾，重复接受同一附件据此复用原计划；各会话和群人物记录分别查找，不形成全局附件编号。训练拒绝保存为已拒绝的 training offer，不建立新计划。重新生成仍沿现有交互历史恢复计划及卡片。

PrivateConversation.DateDiaries 保存本人物与当前玩家的约会条目：OfferId、赛季及日期、标题、活动内容、地点和第一人称日记。OfferId 标识一次约会，Begin 幂等建立条目。Complete 从同一次结束感想回复提取 DateDiary 与 Location，正文仍归 PrivateTurn.Reply，日记集合供 DateDiaryDialog 查看。未返回日记标记时保留已成功生成的感想并记录提示；原重生成可重试该轮。旧条目为空时 Records 从已有约会开场/结束记录组织可查看的历史资料，实际保存仍沿原会话。

约会各轮正文继续进入原聊天时间线、总结和跨会话检索；日记集合没有接入普通上下文注入。结束请求额外读取当前 OfferId 下全部已完成约会轮次，按原删除标记选择正文，不读取其他日期的日记。大量日记增加存档体积，普通聊天请求内容不会因此逐次追加这些日记。

PrivateConversation.DeletedDateDiaries保存已删除日记的OfferId；DateDiaries.Records过滤并阻止从旧Scene轮次回补，Complete忽略被删条目的迟到总结。删除整篇日记只改变日记集合与删除标记，原Turns、记忆、互动效果及日程保持原状。同场相关会话使用同一删除标记。ForPerson按活动和Scene参与者收集日记及所属主联系人，次联系人查看、删除与主联系人使用同一条目。

DateHistoryEntry(TurnId, Text, Reply) 是现场历史与日记回放共用的临时展示模型；Reply=true 对应一次 AI 请求的整个输出，包含多人物台词与旁白。删除入口以源 PrivateTurn.Id 与 OfferId 校验，沿原 dm-delete 的 Part=reply 设置 ReplyDeleted 并清除 Reply、Reasoning、ToolCalls、SceneLines、SceneChoices、Context。用户消息、总结、已结算关系和确认事项沿原通讯规则保留。DateSceneMemories.RemoveReply 清除同 Id 的 DateMemoryTurn.Lines/Frames 并复位 Complete；保留 User/Choice/UserFrame。ReconcileDeletedReplies 仅对当前信箱内仍可找到且已删除的来源做对齐，回放归档轮次继续独立保存。历史分组与回忆副本均保持在展示/本机持久化层。

DateSceneMemory(version=1)为玩家独立回忆：OfferId、主联系人、玩家名、标题/日期、Ended、参与者名称及冻结情绪素材映射、背景映射、轮次列表和初始画面。DateMemoryTurn按PrivateTurn.Id去重，保存展示用User、Choice、Complete、UserFrame、Lines及按片段序号索引的Frames。每次重试以queued状态或重新进入sending状态清理当前轮次的Lines/Frames，覆盖完整回复与失败的半截回复；已完成的其他轮次保持原记录。回放与实时场景共用DateSceneParty.VisibleMaximum控制同屏人数。隐藏开场指令、对局系统输入、结束感想/日记请求和Reasoning/Context均排除。DateMemoryFrame保存图片哈希、发言人、可见人物顺序、实际差分与默认定位锚点、字体/透明度/描边/模糊/缩放位移和当时关系显示值。Cast为实际已出场的有序人物编号，允许空列表；已录制帧继续直接恢复当时名单。缺少画面帧的未播放尾句由DateCastRoster按所属回复重建人数；连续同人物的显示片段共享一次发言计数，旁白跳过计数、保留最近发言人及同轮名单并淡出。分组依据既有Speaker/Narration字段，旧记录沿同一规则读取。新增Placements字典以人物编号保存DatePortraitPlacement(Scale,Y)，其中Y为向上正值；回放优先按个人布局还原。旧记录缺省空字典，继续使用原Scale/X/Y布局，version保持1。DatePortraitPlacement归一化范围为Scale 0.25—2.5、Y −200—200，非有限值恢复1/0。回看仅创建临时PrivateRelation供原徽章绘制，以AffectionBadge.Bind(relation, animate: false)直接显示冻结好感值，关系说明同时省略历史差值浮字。Bind的可选animate参数默认true，既有实时调用保持原动画。世界关系保持原值。照片与立绘使用DateSceneAssetStore的内容哈希缓存，内嵌背景在冻结时解析为同类缓存；替换或删除当前素材绑定保留已记录图片。回忆类型及文件路径只由场景/日记界面读取，CareerData、角色包、私信提示词、人物记忆、联机公开快照和总结路径均无回忆字段。

PrivateConversation.RewoundDateTurns 保存历史重新输入移除的轮次编号，旧档缺省空集合。DateHistoryRewind 逆序调用 PrivateInteractionHistory.Rewind，处理所选轮次及之后的回复效果与覆盖摘要，再以新编号保留一条待编辑输入；MemoryRevision 使后台旧总结失效。来源回忆的 Sync、Read、ForPerson 和 Save 均依据撤回编号清理旧轮次，录制关闭或其他设备留有旧文件时也保持一致。回忆缓冲撤回后重算 LastFrame。手动记忆继续由其独立编辑入口管理。

`DateSceneRequest`、`DateSceneLine`、`DateSceneAssets` 和 `DateMemoryTurn` 通过 `ExtensibleData.Extra` 保留拓展 JSON 字段。键名及扁平结构沿用旧文件，标量在反序列化后压缩为 CLR 值，复杂对象在首次拓展访问时按需转换。复制原始 JSON 与不可变标量时复用其值，已经解析的可变对象通过 JSON 副本隔离；比较先使用标量相等，再比较结构。未识别的字段可随编辑和存档往返。

同一个 Scene 标签中的立绘 Emotion 持续至下一个标签，拆句保持其值。本体 `DateScenes.RestoreSentenceEmotions` 依据 `SceneContinuation` 和相邻说话人，在显示副本上修复旧版拆句丢失的表情；明确的新句边界继续独立处理。`SceneContinuation` 的 JSON 名称保留旧 `SpeechContinuation` 以兼容历史文件，职责为画面分段。回忆展示对已确认修复的片段复制原画面帧，并从该回忆冻结的表情素材中取图；原回忆文件和原台词数据保持原记录。

Life.RandomEvents 保存随机事件。State 使用 waiting/generating/ready/failed/complete/skipped；Selected=-1 表示尚未选择。重新生成保留原 Story/Options/Reasoning，成功后整体替换；停止或失败时存在旧选项则回到 ready，首次生成则进入 failed。CustomAction 保存玩家提交的行动，CustomState 使用 idle/generating/ready，CustomOption 保存生成后的结局及效果，CustomReasoning 保存本次思维文字；旧存档分别缺省为空、idle、null和空。续写保留原 Story/Options，确认后才追加 CustomOption 并写 Selected/complete。换行动清除旧预览，同一行动重试保留上一份成功预览直至替换；停止或失败恢复 idle 或 ready。进程关闭时保留已保存的行动、预览或 generating 状态，重进可重新生成。Reasoning 缺省空字符串，Phase 仅存在于内存 EventLive。Effects 每项包含一个语义作用键及该类型所需字段；故事、行动、结局分开保存。钱包协议使用美元，执行时按原货币规则换算；百分比执行时除以100。InitialFormat/Effects/Continuation 归程序，可编辑 event 模板保存创作要求；正式生成、试写与续写共用 Compose；检查、预览与执行统一在 RandomEventEffects。

RandomEventRecord.People 初始保存抽取的0—3名人物编号；完成选择时，Choose 将所选效果实际涉及的现有NPC编号去重补入，数量随实际所选效果确定。RandomEventEffects.Person 供人物检查、效果预览及所选目标累计共用。Materials 保持生成当时的原文，新增 People 随原事件一次保存，用于人物共同经历、公开资料、界面名单和 RememberMatches 的赛果关联。普通选项与自定义行动使用同一完成路径；旧 ready 事件直接适用当前检查，旧 complete 事件继续凭 Selected/complete 保持幂等。多人 EventCommand 在 View 上结算，Capture 保存成员 Life、人物状态及关联资料，再沿原 Commit 保存与同步。

随机事件请求中的玩家资料及战绩是 PlayerRecord(CareerData) 临时生成的JSON资料，沿 Compose 拼接。玩家资料通过 PrivatePublicContext.PlayerProfile 复用聊天的角色卡、身份和生涯事实整理函数，单独提供一次；Materials 内NPC的 Profiles 设置 includePlayer:false，避免每名NPC重复玩家段落。正式比赛累计直接读取 Wins/Draws/Losses；近期最多5条直接读取 Results 的 Day/Event/Opponent/Outcome，日期转换为公历文本。简表保持原赛果字段含义，未序列化 CareerResult 的牌组、楼层、用时、奖励、Evidence、Settlement 或战报内容。单人来源为当前生涯，多人来源为当前成员个人视图，试写来源为已选材料的 Snapshot。事件、存档格式及模板导入导出结构沿用现有字段，旧 Materials 可直接与新玩家资料及简表组合。新 Materials 的社区资料为 CommunitySources 整理后的字符串，包含所选原帖、事件事实和按原规则整理的评论上下文；旧数组形式仍作为 Materials 原文直接使用。材料在首次生成时保存，重试和自由行动复用；独立玩家资料在每次 Compose 读取当前视图。

CareerData.Journey 保存 EventJourney.Destination 与 PausedDay，归共同日历；旧档缺省为零，表示普通停留。ResumePublications 使用 JsonIgnore，仅提示当前界面在恢复时启动原自动生成；重新加载由原主菜单请求入口读取 PausedDay。事件内容仍属于个人 Life.RandomEvents，共同旅途状态不包含人物和故事。

事件经历复用 PrivateTurn：RequestKind=event、Id=event:事件或比赛编号、ReplyDeleted=true。没有聊天历史的人物使用 EventOnly 会话，普通交流后自动显示联系人；事件轮次不计私信未读，SeenCount 保持包含全部完成轮次的原序号含义。ChatMembership 清除私聊时清除相同记录。NpcLearning.EventStatuses 保存来源、名称、截止日及百分比，MoodBonus 只计未到期状态。新增集合缺省为空，旧存档仍按原字段加载。

CoachTrainingPlan.CompletionDay / CompletionOrder 保存训练完成日期及 ChatWorld.Order 中的固定顺序。ClubCoaching.Advance 在进行中转为已完成时写入一次；每周成长、完成状态与顺序随原 CareerLife.Advance 保存。历史已完成训练缺省顺序为0，原历史卡片继续显示；更新时正在进行的训练正常生成完成通知。界面从当前私聊 Offers 或群聊 Interactions.Offers 的训练编号定位计划，MemoryDeleted 与 Forgotten 沿原清除规则过滤。完成通知是同一计划在时间线上的第二处显示，原接受卡片保留原 TurnId。分页、关闭窗口、重新载入及多人序列化均读取这两个字段。撤回训练接受通过 RestoreTraining 恢复计划，完成通知随计划一起恢复或移除。

| 数据 | 写入者 | 消费者与用途 |
| --- | --- | --- |
| PrivateTurn.Context | ProcessPrivateAsync 开始请求前 | Compose 与本轮上下文回查；和 sending 一起保存 |
| GroupTurn.Raw、Reasoning | 生成完成或失败 | 排查、思考过程、重新生成；流式期间主要放在实时字典 |
| PrivateLive / GroupLive、ReasoningLive | 模型流式回调与客机分片接收 | 页面增量显示；完成、失败、退出会清理；不是完整存档正文 |
| queued / sending / complete / failed | 发送、引擎、恢复入口 | 排队、按钮状态、结果提交、重试 |
| PrivateSummary.From / Through | 小总结、合并大总结 | 历史覆盖与删除最新总结恢复 |
| ContextStart / SummarizedThrough | 总结成功、清空、删除最新总结 | 本会话原文选择和自动总结判断 |
| GroupChat.Members / Aliases / Entries | 建群与成员管理 | 可发言人物、历史编号识别、按 Order 显示加入通知 |
| Offers / Attachments / Request | 玩家附件、解析标记、规则结果 | 接受/邀请判断、确认、卡片、上下文、撤回 |
| PrivateOffer.Quote / CommunityQuote / CommunityQuoteReply | CommunitySharing.Create建立预览，PrepareAttachments在dm-send按权威来源重新准备 | 保存社区主楼或评论引用；卡片读取Quote，显示与检索读取Detail，模型及总结沿AiDetail读取结构化上文 |
| PrivateTurn.Request（Kind=community-report） | dm-arbitrate调用CommunityReporting.Create，按权威帖子重建 | RequestKind仍为arbitration；Quote用于举报引用卡，Detail/AiDetail保存案件快照，SpireArbitration.Context与UserText读取 |
| Applied / Effects / 交互历史 | PrivateMessages.Apply、GroupInteractions.Apply | 重复执行判断、展示、整轮重新生成的回退 |
| PrivateMailbox.Relations[NPC] / PrivateRelation | 私信、群聊交互及 PrivateMessages.EditRelation | NPC 对该信箱所属玩家的好感、交往关系和印象；Revision 驱动私信显示更新；多人按 CoopMember.Life 分开保存 |
| Life.Relationships[NPC] | ChangeFavour、EditRelation、回退恢复和旧档迁移 | 生活活动的既有好感读取索引，与 PrivateRelation.Favour 同步 |
| CharacterCardEdit.Relation / CharacterRelationEdit | CharacterCardScreen 仅在输入发生变化时建立；Encode/Decode 传递 | 本次命令的可选修改；Favour 是 -100—100 的目标值，字符串空值表示未编辑，空字符串表示清空；不写入 CareerPerson，不进入 PNG 的 Fields/Bundle |

community-quote附件以PostId和允许为空字符串的ReplyId标识来源；ReplyId为空表示主楼。CommunityQuote保存PostRevision、主楼标题/作者编号与显示名/正文/日期，以及选中内容的ParentId、作者编号与显示名、正文和日期。Parents仅包含所选评论的直系父回复，按根到直接父排列；构造时限定同帖及当前可见日期，缺失父节点处结束，访问集合阻断循环与自身引用。来源帖子取CommunityThreads.All的首个同编号且Day不晚于当前日期的对象，来源回复同样按日期过滤及编号去重。

非玩家主楼有独立SourceBody时，Quote额外保存经GameText.Plain处理的PostSourceBody；PostAiSourceBody为对应AI版本，null表示与PostSourceBody相同。AiDetail包含type=community_quote、sourcePost、parents与quoted；主楼分享在quoted保存正文，sourcePost.body为null；评论分享同时携带主楼正文。sourcePost.recordedEvent读取PostAiSourceBody或其原文回退值。Detail仅保存所选作者、所选正文与来源标题，供界面及检索使用。

Create保存待发时的预览；dm-send的PrepareAttachments按来源编号逐项建立临时引用，全部附件校验通过后统一替换各community-quote的Quote、Detail、AiDetail、MatchId与PostRevision。发送前来源消失或正文尚在准备时返回错误，引用草稿保持原展示。发送后的Attachments持有该轮快照，重试、重新生成、历史和总结沿用已保存文本；后续来源归档或删除仍保留这份历史引用。旧档缺少Quote时为null，序列化跳过null；原Kind=post完整帖子附件和postVersions选择规则保持原义。

社区举报复用PrivateOffer和CommunityQuote；确认弹窗持有临时来源预览，取消时随界面释放，正式案件快照在确认后的权威命令处理中建立。命令以Request.Kind=community-report及Quote.PostId/ReplyId标识来源，PrivateMessageCommand.Text携带可选举报原因；非空白原因经Enqueue.Trim保存到PrivateTurn.User，空白回退到既有社区举报说明；空或null的ReplyId按主楼处理。dm-arbitrate核对真实作者与目标人物相同且为可私聊NPC，重新建立Quote、Detail和AiDetail，客户端提供的正文由权威来源覆盖。PrivateTurn.RequestKind保留arbitration，Request.Kind区分社区案件；Attachments继续保存普通私聊附件。

举报Detail保存可读中文材料：被举报作者与正文、来源帖标题与正文、已记录事件及带作者的讨论。AiDetail保存type=community_report的JSON，含sourcePost（完整主楼、作者、日期、版本、已记录事件）、reported（具体内容、作者及ParentId）、discussionComplete、totalReplies及带编号/作者/日期/ParentId的discussion；事件使用PostAiSourceBody或原文回退值。ContextReplies按当前日期及编号去重：最多40条时完整保留；更长时保留开头两条、近期十六条、被举报评论、其直接回应及这些节点的父链。主楼举报使用默认讨论选取。原帖更新、归档或移除后，已提交Request继续持有当时快照；失败重试重新读取当前人物实力与裁决，案件原文沿用快照。

旧档缺少这类Request时继续使用原私信仲裁。ArbitrationRecord.PostId仍是公开道歉帖编号，来源帖编号属于Request.Quote.PostId。删除申请原文或清空会话沿Manage清空Request和Context；已删除申请的dm-retry返回重新提交提示。UserText按forAi选择案件Detail/AiDetail，使后续聊天与总结保留举报对象，已删除申请跳过案件材料。

入群消息是独立 Entry，不增加聊天轮次。新成员能查看群里原记录，加入位置按全局 Order 表示。

聊天显示的 ChatHistoryPage<T> 只持有当前会话可见轮次的引用，页大小默认10、可选5；引用索引通过列表引用、数量及 MemoryRevision / GroupChat.Revision 更新。ChatHistoryScreen 的页码、滚动请求编号和新消息提示属于本机 CareerScreen。输入框操作行读取这些状态；原 PrivateTurn / GroupTurn、附件、交互及总结继续属于生涯记录。群通知按当前页面首轮至下一页面首轮的 Order 读取。

私信顶部关系/印象详情及好感文字的展开状态保存于本机ChatPreferences：WorldId:本机玩家编号分区中的identity:人物编号布尔值，缺省为true。点击关系或好感按钮同步显示并写入文件一次，普通刷新、切换人物、关闭再打开通讯及重启恢复同一选择。ChatComposerLayout.CenterPages在私信/群聊均为true，CommunityReplyExpressions返回的启用委托在选中任一会话时启用；分类、选项与异步定位编号归当前控件并随会话切换沿用。ChatComposerPanel.Expanded、附件目标高度和尺寸更新待执行标志归当前通讯输入区；放大切换保留草稿，发送恢复默认尺寸，关闭通讯释放。训练详情的_privateExpandedTraining为按计划Id维护的窗口内HashSet，新计划默认收起，普通卡片重建复用，关闭通讯清空。PrivateMoodButton及右侧状态说明属于当前身份控件，重建时收起；原始状态和到期日仍从CareerTraining.MoodLevel/MoodUntil读取。正文仍写入原_privateDrafts，发送使用原PrivateTurn；本次布局状态的生涯序列化字段数为0，旧存档沿原默认值读取。

本地 user://NationalSpire_chat.cfg 的分区为 WorldId:本机玩家编号，last保存人物编号或group:群编号，size保存5或10，pins保存按最近置顶在前排列的人物编号或group:群编号数组，identity:人物编号保存私聊人物详情的展开布尔值。选择会话与更改轮数写入本地配置；翻页只更新内存。旧 Mailbox.LastPerson 用于首次恢复私信入口；通讯选择改由本地配置记录，dm-select 命令继续保留在原规则入口。私聊/群成员档案的返回记录使用Location.PrivatePerson / Group / ChatPage / ChatScroll，生命周期为当前生涯界面导航历史。具体调用、失效与保存边界见[聊天分页](GAME_AND_UI.md#私信与群聊历史分页)。

最新总结删除且没有其他总结完整覆盖其范围时，原文起点回退到被删总结的 From。聊天与再总结都恢复这一段直到当前最新记录，不按配置额外裁剪恢复区间。非最新总结删除不回退；其确认框提示“删除这条总结可能导致永久丢失记忆”。

外部会话记录只按既有窗口选择，不等待来源总结成功。当前会话总结读取本会话材料，群聊总结不将外部私信原文写入群摘要。详细选择见[AI 流程](AI_FLOWS.md)。

手动编辑 NPC 对当前玩家的三项时，仅覆盖实际编辑字段。未编辑字段使用保存时最新值，取消不提交。PrivateInteractionHistory.PreserveRelation 从该玩家的私信会话以及所有群的 `human/NPC/` 交互会话中，删除 Before/After.relation 对应字段；保留整个回退对象及其他数据。NPC 对其他真人或 NPC 的交互方向保持原样。修改后的新回复继续建立正常回退记录，重新生成可以恢复至手动设置后的值。原文、总结、训练、邀约、合同等数据不会因手动编辑三项而删除。

PNG 仍使用 CharacterCardPng.Bundle Version=1 和原 Fields。导出只交换人物资料，导入只建立新人物，不携带好感、关系或印象；新人物使用0、初识、空印象。旧命令缺少 Relation 时按原人物编辑流程执行，旧存档继续由 Mailbox(CareerLifeState) 执行原迁移。字符长度限制取消，必填、非法字符、重名、数值及合同规则保持；多人整体容量限制保持原规则。

## 赛事、阵容、资料与记忆

### 多人团体赛的队伍席位与实际出场者

多人联赛、洲际俱乐部冠军杯及国家队世界杯共用一场合作对阵。WorldCompetition.Rosters 的首位是排赛用的参赛编号，玩家队伍首位为 `player`。Snapshot 以首位生成 Entrants 和 Table，AddTie 将首位写入 HomeId 或 AwayId。SchedulePlayer 只把包含 `player` 的待赛对阵加入 Matches，按 FixtureId 去重。单人团体赛按三个席位排赛，世界总决赛按个人排赛。

HumanIds 保存生涯成员。CoopRules.SetParticipants 按在线名单或本场已确认的参赛者更新 MatchHumanIds，CircuitWorld.EnsureHumanRosters 复用 OwnedClubSchedule.OfficialRoster 生成赛事名单。更新名单时要保留首位的用途，否则联赛当轮仍能开赛，CreateFinals 复制联赛名单或 AdvanceCompetition 调用 AddRound 时才会遗漏真人赛程。玩家队伍实际出场者由 SeasonCeremony.Participants 从 MatchHumanIds 读取，结算后优先读取 HomeParticipants 或 AwayParticipants。个人成绩与奖金按 CoopRun.Characters 中的出场者发放。

修改这些字段时须同时核对报名、抽签、逐轮晋级、冠军归属、战报、换人和读档。旧档处理见[恢复多人团体赛席位](PERSISTENCE_AND_COOP.md#恢复多人团体赛席位)。

CareerClub.Transfers 保存原经营者离队时尚未到队的已付款 OwnedTransfer，缺省为空列表。ClubDeparture.Leave 从 OwnedClubState.Transfers 移交这些记录，保留 ArrivalSeason、Contract、SellerId、ReplaceId 和交互来源编号；将独立关注保存到 CareerClub.Fans，非真人首发保存到 PreferredStarters，教练训练记录转入 Esports.CoachTraining。OwnedClubState 随后清空，当前 ClubId、PlayerContract 及真人岗位解除；进行中的原队教练训练和涉及真人的待生效 LineupRequest 标为已取消。个人资料及原俱乐部对象继续保存。

OwnedClubs.TransferReserved 同时检查当前经营队和各 CareerClub.Transfers，继续保留预约人物。ArriveTransfers 即使当前没有自建队也会办理这些预约；CompleteTransfer 共用归属、合同起止日期与 Arrived 写入，随后补员、刷新买卖双方未来名单并记录到队事实。原付款继续有效，到队后移除 CareerClub.Transfers 中对应记录。再次创建使用新唯一编号，旧队及历史引用继续使用旧编号。新增列表沿原 JSON 保存、深复制、多人快照和恢复流程传递；旧档读取空列表。

OwnedTransfer.ArrivalSeason 记录签字时约定的到队赛季；新记录由 TransferSeason 按开赛日期决定，已有记录继续读取所存日期。Arrived 表示已经转移归属及合同，Contract.SignedDay/EndDay 从实际到队日期起算。SourceTurnId/SourceHumanId 将跨季到队交互关联到签字时的私聊轮次；当天到队由外层 PrivateContracts.Confirm 记录同一次合同回退。

PrivateInteractionHistory.Capture 的合同快照增加 refillPeople、refillPosts、refillSavedThreads，按稳定编号保存原补员入口产生的人物及报道。Difference 仍只将实际变化写入 PrivateInteractionUndo，Rewind / RestoreRefills 复用原逐字段回退，恢复对应集合及双方赛事，其他人物、帖子、后来的独立金额变化继续使用当前值。旧回退记录缺少这些键时读取当前集合；加载和启动继续使用原字段默认值。人物模型、合同及赛事版本编号继续沿用。

| 数据 | 生产者 | 下游使用者与独立性 |
| --- | --- | --- |
| 人物 ClubId、合同、首发/轮换/青训/教练席位 | 人物与俱乐部规则 | 彼此是独立字段，修改 ClubId 不等于签约；训练与赛程分别读取相应关系 |
| WorldCompetition.Rosters、Fixtures、Table | 赛事生成与名单更新 | 历史名单、实际单场对阵、排名；已完成比赛不因当前席位改变而重新写入 |
| CareerMatch / CareerResult / RunEvidence | 排赛、比赛准备、原版证据和结算 | 开赛、转播、历史、战报、荣誉、模型事实；通关与比赛胜负分别保存 |
| CeremonyAward.Reason / Title | SeasonCeremony.PersonAward、ClubAwards生成；历史值保留 | CeremonyAwards与CreateWeeklyCover通过AwardDescription统一展示；新Reason也交给Close写入荣誉详情。评选公式独立保留在ScoringRules、ClubRules中，文案不参与得分、奖励与并列判定；具体入口见GAME_AND_UI的“颁奖文案与评选依据” |
| CareerMatch.OpponentPrepared / OpponentWon / OpponentFloor / OpponentSeconds | MatchRules.PrepareOpponent；多人开赛由 CoopRules.Start 生成 | 表示已确定的对手成绩，转播和结算直接读取。更新用时分布不重算已有准备结果，不新增个人速度字段；用时参数和调用关系见 GAME_AND_UI 的“对手成绩与通关用时” |
| WorldFixture.HomeParticipants / AwayParticipants | NPC个人赛事由 CircuitWorld.CooperativeRoster 首次同时确定两侧；正式赛果沿 SeasonCeremony.RecordParticipants 记录 | 每侧最多当前合作队伍人数个编号，双方名单互斥；预览、模拟、结算、关注及荣誉共用，随原生涯和共同世界保存。旧正式名单保留；没有新增独立缓存或文件 |
| Character / CharacterId | 人物、GameBridge.ReadEvidence、结算 | 界面可以显示皮肤名称；发给 AI 的职业转换由 CharacterIdentity 处理 |
| CommunityPost 原始主题/事实/赛果与正文/Replies | 事件发布、玩家提交、模型应用 | 原始事实与模型正文分开；parentId 指向同帖上文 |
| CommunityPost / CommunityReply.AudienceScore | Remember → CommunityVotes.Update | 可空 Int32 受众原始净赞数；沿用 JSON 键 AiNetScore。界面按主楼/NPC 评论乘6、玩家评论乘16，再加手动票 |
| CommunityPost / CommunityReply.PlayerVotes | CommunityVotes.SetVote | 以实际玩家编号为键保存 -1 / +1，取消时移除键；Choice 读取当前玩家，Score 用 Int64 汇总按作者类型放大后的程序评分与全部有效玩家票 |
| CommunityMemory | 公开事实和讨论整理 | 本地检索、上下文；来源 PostId、人物和日期参与过滤。自动发帖与社区回帖的近期玩家公开帖补充复用既有 :fact 原帖记录、Kind 与原文；先取近28天最多三篇，再按 PostId 合并，重复名额不递补，无新增持久字段 |
| CommunityPromptContext 的评论集合、PublicMemoryRequest 的共享群聊、AiWireProtocol 的 communitySources | 一次请求内建立 | 发送前序列化；来自现有帖子、评论和群聊。引用编号只用于请求，持久数据仍归原对象管理；PrivateTurn.Context 按原保存节点记录整段材料 |
| CommunityPost.AiSourceBody / CommunityMemory.AiText / PrivateOffer.AiDetail | RememberMatch、CoopRules.Settle、Remember、PrepareAttachments 在生成职业事实时填写；仅有差异时保存 | 原字段负责界面和检索；AiGeneratedText 供请求读取，缺失回退原字段。WhenWritingNull 省略空字段。旧档不迁移，既有 JSON 深复制、保存、权限过滤和广播继续管理这些字段 |
| WeeklyEdition 与生成阶段 | WeeklyJournal 捕获事实；AiWeekly 应用结果 | 双周档案、文章、界面、重试；事实快照和生成状态不是同一项数据 |
| 人物简介/记忆/关系/状态 | 档案、周刊、聊天与交互 | 供后续上下文使用；旧自由文本不属于本次职业入口转换的范围 |

社区评分随原帖子与评论保存。AudienceScore使用JsonPropertyName沿用AiNetScore键。CommunityVersion=6表示已升级；单人载入经原Normalize，房主恢复在RecoverInterrupted与Commit前调用Normalize。低于6时遍历Posts / SavedThreads并Remember，重算受众评分，玩家字典继续沿用；达到6直接返回。旧AiScoreRevision由JSON反序列化忽略。

CommunityVotes.Update每次建立人物编号字典、评论编号字典、父编号分组及局部关注缓存。作者关注F、相关人物最大关注P、回复数N形成受众规模R=(12+sqrt(F)+0.25sqrt(P))×赛事倍率×楼层倍率×(1+0.2ln(1+N))。世界杯/世界总决赛/大师赛倍率3、洲际杯2、联赛1.5、其余1；主楼倍率1、评论0.35；少于8字符乘0.6。主楼N取全帖评论数，评论N取直接子评论数。当前玩家读取Fans，其他人物沿CareerAudience.Followers。

支持比例为0.56+min(0.12,0.018log10(1+F))，增加按帖子编号和作者编号确定的固定随机项[-0.28,0.28]；熟人增加0.03，同俱乐部或支持该俱乐部增加0.04，职业选手或有冠军增加0.02；帖子作者在主楼及自己的评论中增加0.04。支持比例限定0.05—0.95。原始分数s=R×固定随机受众项[0.65,1.35]×(2×支持比例-1)。s≥0时四舍五入；s<0时改为round((2u−0.8)×(1+abs(s))^0.2)，u由帖子与作者固定生成。受众倾向及负反馈换算由同一作者在该帖共用，正文及楼层编号影响传播量；词语内容作为原文字保留。

内容通过Remember更新，重复计算相同输入数值稳定。AudienceScore以Int64按主楼/NPC评论乘6、玩家评论乘16；Score再加有效玩家票。SetVote按个人视图LocalHumanId识别玩家，单人取player；-1/0/+1分别点踩、取消、点赞，相同选择返回false，实际变化递增VoteRevision。程序评分变化也递增VoteRevision。调用者沿原保存入口提交，界面读取只计算分数之和。

具体读写引用见 Source 中的字段与属性引用。索引记录引用事实，不能仅凭“引用了字段”推断该函数会修改字段；写入条件和先后顺序以流程与函数体为准。

## 开局个人资料

CareerOpeningPlayer.Fans 留空沿用原始关注数 28，填写 0 表示零关注。单人生成时写入 CareerData.Fans。房主创建与队员首次加入均经 CoopRules.ApplyOpening 复制到对应成员，房间同步与重连读取该成员的 Fans。
