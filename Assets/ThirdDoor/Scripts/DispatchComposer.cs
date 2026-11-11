using UnityEngine;
using UnityEngine.UI;
using static NarrativeText;

// The same finite deck is used here and in door replies. Opening a draft spends nothing.
public partial class DispatchComposer : MonoBehaviour
{
    private GameObject panel;
    private CorrespondenceFolio folio;
    private PlayerController player;
    private Button[] parts,tools;
    private Button send,close,clear;
    private ExhibitionText title,actor,progress,words,cost,response,help;
    private int source,revision=-1;
    private Language language;
    private DispatchFragment first,second;
    private DispatchTool tool;
    private CorrespondenceEvent last;
    private DispatchReceiptView receipt;
    private Button hear;
    public bool IsOpen=>panel!=null&&panel.activeSelf;
    public DispatchFragment First=>first;
    public DispatchFragment Second=>second;
    public DispatchTool Tool=>tool;
    public void Configure(GameObject root,CorrespondenceFolio f,PlayerController p,Button[] fragments,Button[] cards,Button submit,Button back,Button reset,ExhibitionText heading,ExhibitionText recipient,ExhibitionText status,ExhibitionText packet,ExhibitionText price,ExhibitionText reaction,ExhibitionText instructions)
    {
        panel=root;folio=f;player=p;parts=fragments;tools=cards;send=submit;close=back;clear=reset;
        title=heading;actor=recipient;progress=status;words=packet;cost=price;response=reaction;help=instructions;
        for(int i=0;i<4;i++){var part=(DispatchFragment)(i+1);parts[i].onClick.AddListener(()=>Toggle(part));}
        for(int i=0;i<tools.Length;i++){var card=(DispatchTool)i;tools[i].onClick.AddListener(()=>SelectTool(card));}
        send.onClick.AddListener(SubmitOrFollow);
        close.onClick.AddListener(Close);clear.onClick.AddListener(ClearDraftOrder);
        panel.SetActive(false);
    }
    public void ConfigureReceipt(DispatchReceiptView view,Button reply)
    {receipt=view;hear=reply;hear.gameObject.SetActive(false);hear.onClick.AddListener(()=>folio.BeginReply(1-source));}
    private bool Received(RelationshipRun r,MessageEnvelope m)=>r.ResponsiveDeck&&m!=null&&m.PublicProgress==3&&!m.Assumed;
    private void SubmitOrFollow()
    {
        var r=GameStateManager.Instance.Run;var m=r.MessageFrom(source);if(m==null||CorrespondenceFolio.NearbyVoice(player)!=1-source)return;
        if(!Received(r,m)){folio.OpenPacketProof(source,first,second,tool);return;}
        if(m.TaskActive)
        {
            if(r.CanSendPacket(m.Id,DispatchFragment.None,DispatchFragment.None,DispatchTool.Handoff,1-source))folio.OpenPacketProof(source,DispatchFragment.None,DispatchFragment.None,DispatchTool.Handoff);
            else folio.OpenActionProof(source,MessageAction.HandOffTask);
        }
        else if(r.CanTalk(1-source))folio.BeginReply(1-source);
        else if(r.CanReconfirmPlan(1-source))folio.OpenActionProof(1-source,MessageAction.Reconfirm);
        else FindObjectOfType<NarrativeNotebook>().Close();
    }
    public void Show(int voice)
    {
        source=voice;first=second=DispatchFragment.None;tool=DispatchTool.None;last=null;
        OpenDraft();
        panel.SetActive(true);Refresh();
    }
    public void Close(){inspectedTool=-1;if(panel!=null)panel.SetActive(false);folio.CloseProof();}
    private void Toggle(DispatchFragment part)
    {
        if(ModernDraft&&first!=part&&second!=part&&first!=DispatchFragment.None&&second!=DispatchFragment.None)
        {draftNotice=1;Refresh();return;}
        BeforeDraftChange();
        if(first==part){first=second;second=DispatchFragment.None;}
        else if(second==part)second=DispatchFragment.None;
        else if(first==DispatchFragment.None)first=part;
        else if(second==DispatchFragment.None)second=part;
        else {first=second;second=part;}
        SaveDraft();
        Refresh();
    }
    public void Resolved(CorrespondenceEvent result)
    {last=result;first=second=DispatchFragment.None;tool=DispatchTool.None;ResetDraft();Refresh();}
    private void Update()
    {
        if(!IsOpen)return;
        if(revision!=GameStateManager.Instance.Run.Revision||language!=LocalizationManager.Current)Refresh();
        if(ModernDraft&&!folio.ProofOpen&&!ExhibitionHUD.Paused)
        {if(Input.GetKeyDown(KeyCode.X))SwapDraft();else if(Input.GetKeyDown(KeyCode.Backspace))UndoDraft();}
    }
    private static void Style(Button b,bool selected)
    {
        var c=b.colors;c.normalColor=selected?ExhibitionDesign.Red:ExhibitionDesign.Ink;c.selectedColor=c.normalColor;c.highlightedColor=Color.Lerp(c.normalColor,ExhibitionDesign.Red,.25f);b.colors=c;
        b.GetComponentInChildren<ExhibitionText>().color=b.interactable?ExhibitionDesign.Paper:ExhibitionDesign.Ink;
    }
    public void Refresh()
    {
        if(!IsOpen)return;
        var run=GameStateManager.Instance.Run;var m=run.MessageFrom(source);
        if(m==null){Close();return;}
        bool received=Received(run,m);
        words.fontSize=run.ResponsiveDeck?26:27;words.rectTransform.sizeDelta=new Vector2(810,run.ResponsiveDeck?185:175);
        if(receipt!=null)receipt.Present(run,m,received);
        revision=run.Revision;language=LocalizationManager.Current;
        title.text="01 / 02    "+L("把话带到","MAKE IT HEARD")+"     "+CorrespondenceText.Source(source)+" → "+CorrespondenceText.Source(1-source);
        if(run.DeckRules)title.text=(run.Phase+1)+" / 3   "+CaseDeckText.Phase(run.Phase)+"    "+CorrespondenceText.Source(source)+" → "+CorrespondenceText.Source(1-source);
        actor.text=DispatchText.Actor(run,m)+"\n"+DispatchText.TimeClue(run,m);
        progress.text=DispatchText.Progress(m)+"\n"+L("接话次数 ","ATTEMPTS ")+m.DispatchAttempts+" / 4"+(m.DispatchAttempts==4?L(" · 代偿可再接一次"," · TAKE OVER ALLOWS ONE MORE"):"");
        for(int i=0;i<4;i++)
        {
            var p=(DispatchFragment)(i+1);bool available=run.FragmentAvailable(m,p);
            parts[i].gameObject.SetActive(!received);
            parts[i].interactable=available&&run.CanDraft(m.Id,1-source);
            string slot=first==p?"1 → ":second==p?"2 → ":"";
            parts[i].GetComponentInChildren<ExhibitionText>().text=slot+DispatchText.Name(p)+"\n"+(p==DispatchFragment.Need&&!m.HasNeed?L("这句还没听到。","You haven't heard this yet."):DispatchText.Fragment(run.Case,source,p,tool));
            Style(parts[i],first==p||second==p);
        }
        int visibleTool=0;
        for(int i=0;i<tools.Length;i++)
        {
            var t=(DispatchTool)i;bool visible=!received&&(run.DeckRules?(i==0||run.InDeck(t)):i<7);tools[i].gameObject.SetActive(visible);if(!visible)continue;
            if(run.DeckRules)
            {
                var rect=tools[i].GetComponent<RectTransform>();rect.anchoredPosition=new Vector2(35+(visibleTool%3)*275,-(run.ResponsiveDeck?570:590)-(visibleTool/3)*62);rect.sizeDelta=new Vector2(260,52);
                var label=tools[i].GetComponentInChildren<ExhibitionText>();label.rectTransform.sizeDelta=new Vector2(232,52);visibleTool++;
            }
            tools[i].interactable=run.CanUseDispatchTool(source,t);
            tools[i].GetComponentInChildren<ExhibitionText>().text=DispatchText.ToolName(t)+(i==0?"":"  ×"+(run.DeckRules?run.DeckStock(t):run.Stock(RelationshipRun.CardFor(t))));
            Style(tools[i],tool==t);
        }
        bool emptyAction=tool==DispatchTool.Listen||(run.DeckRules&&(tool==DispatchTool.Check||tool==DispatchTool.Receipt||tool==DispatchTool.Handoff));
        var preview=run.PreviewPacket(m.Id,first,second,tool,CorrespondenceFolio.NearbyVoice(player));
        words.text=first==DispatchFragment.None&&!emptyAction?L("先点一段，再点一段。\n点击已选的话可移除；先选的先说。","Choose a piece, then another.\nTap a selected piece to remove it. First picked, first spoken."):DispatchText.Packet(run.Case,source,first,second,tool,run.Phase,preview!=null&&preview.ConsentRenewed);
        send.interactable=preview!=null;
        // Do not solve the encounter by revealing the recipient's future answer in a preview.
        cost.text=DispatchText.ToolDetail(tool)+"\n"+L("余力 ","BREATH ")+run.Capacity+" / 8    "+L("承重 ","LOAD ")+run.Load+" / 8";
        response.text=last==null?L("门里还有动静。先说哪句？","You can hear someone inside. What do you lead with?"):CorrespondenceText.Outcome(last)+"\n\n"+CorrespondenceText.Delta(last);
        if(run.DeckRules&&m.TaskActive&&m.PublicProgress==3)response.text=L("你整理的清单已送到，但这件事还挂在你名下。\n可空着两格用交接卡，或返回信封点交接按钮。","Your list arrived, but the task is still under your name.\nUse HANDOFF with empty slots, or return to the envelope's task button.");
        if(preview==null&&(first==DispatchFragment.Guess||second==DispatchFragment.Guess)&&(first==DispatchFragment.Fact||first==DispatchFragment.Request||second==DispatchFragment.Fact||second==DispatchFragment.Request)&&tool!=DispatchTool.Reframe)
            response.text=L("补出的保证要单独说。\n或用“翻译”，把它改成待确认的问题。","Make your added promise separately.\nOr use REFRAME to turn it into an unconfirmed question.");
        if(preview==null&&!run.PublicPlanVerified(source))response.text+="\n"+(m.DispatchAttempts>=4?L("这封话的接话次数已用完，可以离开，或用代偿再试一次。","No ordinary attempts left. Leave, or use TAKE OVER for one more."):run.Capacity==0?L("没有余力了。去长椅歇歇，或用停顿。","No breath left. Rest at the bench, or use PAUSE."):"");
        send.GetComponentInChildren<ExhibitionText>().text=L("看一遍，再开口 →","READ IT BACK, THEN SPEAK →");
        close.GetComponentInChildren<ExhibitionText>().text=L("返回信封 / ESC","BACK TO ENVELOPE / ESC");
        clear.GetComponentInChildren<ExhibitionText>().text=L("清空顺序","CLEAR ORDER");
        help.text=L("每封信最多接话四次，没听完的部分会留下。\n原话 / 翻译：先了解说话人；界限：先了解收信人。\n卡牌与门前回应共用，每种一张。","Four attempts per envelope. Unfinished words stay with you.\nQUOTE / REFRAME: know the speaker; BOUNDARY: know the recipient.\nThese are the same single-use cards as in your door replies.");
        if(run.DeckRules)help.text=L("本场五张牌各用一次，下一场恢复。\n已核对 → 原话省承重；停顿 → 翻译省余力。\n代办清单送达后须交接；核对与交接也有基本动作。","Five cards, once each this scene; refresh next scene.\nChecked → QUOTE saves load; PAUSE → REFRAME saves breath.\nHand back your list. Basic checking and handoff are also available.");
        if(hear!=null)
        {
            bool canHear=run.ResponsiveDeck&&run.CanTalk(1-source)&&(m.PublicProgress>0||m.Assumed);
            hear.gameObject.SetActive(canHear&&(!received||m.TaskActive));hear.interactable=canHear;
            hear.GetComponentInChildren<ExhibitionText>().text=L("先听","HEAR ")+StoryCaseText.Person(1-source)+L("怎么回 →","'S REPLY →");
        }
        help.rectTransform.sizeDelta=new Vector2(810,run.ResponsiveDeck?90:125);
        if(run.ResponsiveDeck)help.text=L("本场五张牌各用一次。核对 → 原话；停顿 → 翻译。\n清单送齐后交接。没送到的项仍留在信封里。","Five cards, once each. VERIFY → QUOTE; PAUSE → REFRAME.\nHand back delivered tasks. Missing items stay in the envelope.");
        clear.gameObject.SetActive(!received);
        if(received)
        {
            if(last==null)response.text=L("这两项已经留在对方手里。","Both items are with the recipient.");
            cost.text=L("这封话已送到，查看回执不占接话次数。\n余力 ","Received. Reading the receipt spends no attempt.\nBREATH ")+run.Capacity+" / 8    "+L("承重 ","LOAD ")+run.Load+" / 8";
            bool canHand=run.CanActOnMessage(m.Id,MessageAction.HandOffTask,MessagePayload.Request,1-source);
            bool cardHand=run.CanSendPacket(m.Id,DispatchFragment.None,DispatchFragment.None,DispatchTool.Handoff,1-source);
            send.interactable=m.TaskActive?(canHand||cardHand):!run.PendingPlanConfirmation(1-source)||run.CanReconfirmPlan(1-source);
            clear.interactable=canHand;
            clear.GetComponentInChildren<ExhibitionText>().text=L("基本交接 / 1 余力","BASIC HANDOFF\n1 BREATH");
            string person=StoryCaseText.Person(1-source);
            words.text=m.TaskActive?L("两项都到了。清单后续还在你名下。","Both items arrived. The list's follow-up is still under your name."):run.CanTalk(1-source)?person+L("还没回话。纸已经翻到了背面。"," hasn't replied yet. The page is turned over."):run.CanReconfirmPlan(1-source)?L("两项到了。可以再问本人确认刚才留空的那一格。","Both items arrived. Ask them about their own box left open earlier."):L("这封话的收件记录已留下。","The receipt for this message is filed.");
            send.GetComponentInChildren<ExhibitionText>().text=m.TaskActive?(cardHand?L("用交接卡，把后续交回 →","HAND BACK WITH YOUR CARD →"):L("基本交接 / 1 余力 →","BASIC HANDOFF / 1 BREATH →")):run.CanTalk(1-source)?L("听","HEAR ")+person+L("的答复 →","'S REPLY →"):run.CanReconfirmPlan(1-source)?L("问","ASK ")+person+L("确认自己这一项 →"," TO CONFIRM THEIR PART →"):L("收好回执，返回门前 →","FILE THE RECEIPT; RETURN TO THE DOOR →");
            help.text=m.TaskActive?(cardHand?L("本次用交接卡归还清单，不花余力。","Return this list with HANDOFF; no BREATH spent."):L("本次没有可用的交接卡，基础交接花 1 余力。","No HANDOFF card available. Basic handoff costs 1 BREATH.")):L("听答复不代替选回应；确认仍要当面问一句。","Hearing a reply leaves the response for you to choose. Confirmation still needs an explicit question.");
            if(!m.TaskActive&&run.PendingPlanConfirmation(1-source)&&!run.CanReconfirmPlan(1-source))
            {words.text=L("本人那一格还没确认。先恢复余力，再回来问。","Their own box is still unconfirmed. Recover some BREATH before asking.");send.GetComponentInChildren<ExhibitionText>().text=L("当面确认需要 1 余力","ASKING IN PERSON NEEDS 1 BREATH");}
        }
        else clear.interactable=true;
        PresentDraft(run,m,preview,received);
    }
}
