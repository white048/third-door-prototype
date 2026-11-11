using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static NarrativeText;

// Unspoken words live in this view only. A sent packet never enters the undo stack.
public partial class DispatchComposer
{
    private struct DraftWords
    {
        public DispatchFragment First,Second;
        public DispatchTool Tool;
        public DraftWords(DispatchFragment a,DispatchFragment b,DispatchTool t){First=a;Second=b;Tool=t;}
    }
    private sealed class DraftBuffer
    {
        public RelationshipRun Owner;
        public int MessageId=-1;
        public DraftWords Words;
        public readonly List<DraftWords> Undo=new List<DraftWords>();
    }
    private readonly DraftBuffer[] drafts={new DraftBuffer(),new DraftBuffer()};
    private Button swapDraft,undoDraft;
    private int inspectedTool=-1,draftNotice;
    private bool ModernDraft=>GameStateManager.Instance.Run.ResponsiveDeck;
    private DraftBuffer CurrentDraft=>drafts[source];
    public int DraftUndoCount=>ModernDraft?CurrentDraft.Undo.Count:0;
    public void ConfigureDraftEditor(Button swap,Button undo)
    {
        swapDraft=swap;undoDraft=undo;swap.onClick.AddListener(SwapDraft);undo.onClick.AddListener(UndoDraft);
        for(int i=0;i<tools.Length;i++)tools[i].gameObject.AddComponent<ComposerToolFocus>().Configure(this,(DispatchTool)i);
    }
    private void OpenDraft()
    {
        inspectedTool=-1;draftNotice=0;if(!ModernDraft)return;
        var r=GameStateManager.Instance.Run;var m=r.MessageFrom(source);var b=CurrentDraft;
        if(!ReferenceEquals(b.Owner,r)||m==null||b.MessageId!=m.Id)
        {b.Owner=r;b.MessageId=m==null?-1:m.Id;b.Words=new DraftWords();b.Undo.Clear();}
        first=b.Words.First;second=b.Words.Second;tool=b.Words.Tool;
    }
    private void BeforeDraftChange()
    {
        if(!ModernDraft)return;
        inspectedTool=-1;draftNotice=0;var b=CurrentDraft;
        if(b.Undo.Count==8)b.Undo.RemoveAt(0);
        b.Undo.Add(new DraftWords(first,second,tool));
    }
    private void SaveDraft(){if(ModernDraft)CurrentDraft.Words=new DraftWords(first,second,tool);}
    private void ResetDraft(){if(!ModernDraft)return;CurrentDraft.Undo.Clear();SaveDraft();inspectedTool=-1;draftNotice=0;}
    private void SelectTool(DispatchTool value)
    {if(value!=tool){BeforeDraftChange();tool=value;SaveDraft();}inspectedTool=-1;Refresh();}
    private void ClearDraftOrder()
    {if(first!=DispatchFragment.None||second!=DispatchFragment.None){BeforeDraftChange();first=second=DispatchFragment.None;SaveDraft();}Refresh();}
    private bool CanEditDraft=>IsOpen&&ModernDraft&&!folio.ProofOpen&&!ExhibitionHUD.Paused
        &&!Received(GameStateManager.Instance.Run,GameStateManager.Instance.Run.MessageFrom(source));
    private void SwapDraft()
    {
        if(!CanEditDraft||first==DispatchFragment.None||second==DispatchFragment.None)return;
        BeforeDraftChange();var old=first;first=second;second=old;SaveDraft();Refresh();
    }
    private void UndoDraft()
    {
        if(!CanEditDraft||CurrentDraft.Undo.Count==0)return;
        var b=CurrentDraft;var old=b.Undo[b.Undo.Count-1];b.Undo.RemoveAt(b.Undo.Count-1);
        first=old.First;second=old.Second;tool=old.Tool;SaveDraft();inspectedTool=-1;draftNotice=2;Refresh();
    }
    public void InspectTool(DispatchTool value,bool focus)
    {
        if(!CanEditDraft)return;
        if(focus)inspectedTool=(int)value;else if(inspectedTool==(int)value)inspectedTool=-1;else return;
        Refresh();
    }
    private void PresentDraft(RelationshipRun r,MessageEnvelope m,CorrespondenceEvent preview,bool received)
    {
        bool modern=r.ResponsiveDeck,editing=modern&&!received;
        title.rectTransform.sizeDelta=new Vector2(modern?1430:1720,60);
        close.GetComponent<RectTransform>().anchoredPosition=modern?new Vector2(1500,-22):new Vector2(315,-870);
        close.GetComponent<RectTransform>().sizeDelta=modern?new Vector2(235,50):new Vector2(535,67);
        close.GetComponentInChildren<ExhibitionText>().fontSize=modern?18:26;
        close.GetComponentInChildren<ExhibitionText>().rectTransform.sizeDelta=new Vector2(modern?187:487,modern?50:67);
        clear.GetComponent<RectTransform>().sizeDelta=new Vector2(modern?250:260,67);
        clear.GetComponentInChildren<ExhibitionText>().fontSize=modern?20:26;
        clear.GetComponentInChildren<ExhibitionText>().rectTransform.sizeDelta=new Vector2(modern?202:212,67);
        if(swapDraft!=null){swapDraft.gameObject.SetActive(editing);undoDraft.gameObject.SetActive(editing);
            swapDraft.interactable=first!=DispatchFragment.None&&second!=DispatchFragment.None;
            undoDraft.interactable=CurrentDraft.Undo.Count>0;
            swapDraft.GetComponentInChildren<ExhibitionText>().text=L("交换 / X","SWAP / X");
            undoDraft.GetComponentInChildren<ExhibitionText>().text=L("撤销 / 退格","UNDO / BACKSPACE");}
        cost.fontSize=modern?20:22;cost.rectTransform.anchoredPosition=new Vector2(35,modern?-710:-725);
        cost.rectTransform.sizeDelta=new Vector2(810,modern?145:125);
        help.fontSize=modern?20:22;help.rectTransform.anchoredPosition=new Vector2(925,modern?-690:-705);
        help.rectTransform.sizeDelta=new Vector2(810,modern?105:125);
        if(!modern)return;
        close.GetComponentInChildren<ExhibitionText>().text=L("返回 / ESC","BACK / ESC");
        if(received)return;
        var shown=inspectedTool<0?tool:(DispatchTool)inspectedTool;
        cost.text=(inspectedTool>=0?L("查看 / ","VIEW / "):L("已选 / ","SELECTED / "))+DispatchText.ToolName(shown)+"\n"
            +DispatchDraftText.Detail(shown)+"\n"+DispatchDraftText.Availability(r,m,shown);
        help.text=DispatchDraftText.Payment(r,m,tool,preview)+"\n"+(inspectedTool>=0
            ?L("查看不改选牌。点击卡牌才会选用。","Viewing keeps your selection. Click a card to select it.")
            :draftNotice==1
            ?L("两格已满。先移除一段，或清空顺序。","Both slots are full. Remove a piece or clear the order.")
            :draftNotice==2?L("已撤销草稿修改。","Draft change undone.")
            :L("草稿暂存于本次游玩；返回后可继续改。","Draft kept for this session; return here to keep editing."));
    }
}
