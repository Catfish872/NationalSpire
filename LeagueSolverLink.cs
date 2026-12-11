using System.Reflection;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace NationalSpire;

// 游戏按模组清单加载组件，首次进入对决时准备推演。
internal sealed class LeagueSolverLink : IDisposable
{
    internal const string Unavailable="当前游戏版本不支持镜面对决";
    // 对战需要原生箭槽和本局模型。集卡页面独立于推演组件。
    internal static readonly bool Supported=typeof(Player).Assembly.GetType("MegaCrit.Sts2.Core.Entities.FoolArrows.ArrowSlot")!=null
        && typeof(MegaCrit.Sts2.Core.Runs.RunState).GetProperty("RunModels")!=null;
    private readonly Func<decimal[],int[],bool[],int[],Task<CardModel?>>? _choose;
    private readonly IDisposable? _session;
    private readonly Func<int>? _aim;
    private readonly Func<int[]>? _choices;
    internal int[] Choices=>_choices?.Invoke()??[];
    private static Func<CardModel[],int,string,int,int,int,int[]>? _actual;
    private static Func<int[],(int Start,int Period,int Count)[]>? _reportRuns;
    internal static (int Start,int Period,int Count)[] ReportRuns(int[] actions) =>
        _reportRuns?.Invoke(actions) ?? actions.Select((_,i)=>(i,1,1)).ToArray();
    private static Func<IEnumerable<CardModel>,int>? _menu;
    internal static int Menu(IEnumerable<CardModel> cards)=>_menu?.Invoke(cards)??0;
    internal static int[] SelectActual(CardModel[] cards,int pile,string purpose,int effect,int min,int max){
        if(_actual!=null){
            try{return _actual(cards,pile,purpose,effect,min,max);}
            catch(Exception e) when(e is not OperationCanceledException){Diagnostics.Error("league-solver-choice",e.GetBaseException());}
        }
        return Enumerable.Range(0,Math.Min(min,cards.Length)).ToArray();
    }
    private readonly Func<bool>? _endTurn;
    internal bool EndTurn=>!_failed&&_endTurn?.Invoke()==true;
    private readonly Func<(CardModel,int,int[])[]>? _rest;
    internal int Aim=>_aim?.Invoke()??-1;
    internal (CardModel,int,int[])[] Rest()=>_rest?.Invoke()??[];
    private bool _failed;
    private LeagueSolverLink(){}
    private LeagueSolverLink(object session){_session=(IDisposable)session;_choices=session.GetType().GetProperty("LastChoices")!.GetMethod!.CreateDelegate<Func<int[]>>(session);_aim=session.GetType().GetProperty("LastAim")!.GetMethod!.CreateDelegate<Func<int>>(session);_endTurn=session.GetType().GetProperty("EndTurn")!.GetMethod!.CreateDelegate<Func<bool>>(session);_rest=session.GetType().GetMethod("Continuation")!.CreateDelegate<Func<(CardModel,int,int[])[]>>(session);_choose=session.GetType().GetMethod("Choose")!.CreateDelegate<Func<decimal[],int[],bool[],int[],Task<CardModel?>>>(session);}
    private static readonly Lazy<Task<Type?>> Ready=new(()=>Task.Run(()=>{
        try{
            var type=typeof(NationalSpire.Solver.LeagueForecast);
            type.GetMethod("Prepare")!.Invoke(null,null);
            _actual=type.GetMethod("SelectActual")!.CreateDelegate<Func<CardModel[],int,string,int,int,int,int[]>>();
            _reportRuns=type.GetMethod("ReportRuns")!.CreateDelegate<Func<int[],(int,int,int)[]>>();
            _menu=type.GetMethod("MenuKey")!.CreateDelegate<Func<IEnumerable<CardModel>,int>>();return type;
        }catch(Exception e){Diagnostics.Error("league-solver",e.GetBaseException());return null;}
    }));
    public static void Prepare()=>_=Ready.Value;
    internal static Task PrepareChoices()=>Ready.Value;
    public static async Task<LeagueSolverLink> Open(Player rival,int tier,string[] setup,int preference){
        try{var adapter=await Ready.Value;if(adapter==null)return new();
            return new(Activator.CreateInstance(adapter,rival,tier,setup,(Func<int,int>)LeagueNativeMatch.AddedDoom,preference,LeagueNativeMatch.For(rival)?.Exit??default(CancellationToken))!);
        }catch(Exception e){Diagnostics.Error("league-solver",e.GetBaseException());return new();}
    }
    public async Task<CardModel?> Choose(decimal[] amounts,int[] properties,bool[] capped,int[] dealers){
        if(_failed||_choose==null)return null;
        try{return await _choose(amounts,properties,capped,dealers);}catch(OperationCanceledException e) when(e.CancellationToken.IsCancellationRequested){throw;}catch(Exception e){_failed=true;Diagnostics.Error("league-solver",e.GetBaseException());return null;}
    }
    public void Dispose()=>_session?.Dispose();
}
