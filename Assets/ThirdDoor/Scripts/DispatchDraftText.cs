using static NarrativeText;

// Only known costs and prerequisites. Reception and relationship outcomes remain off the draft.
public static class DispatchDraftText
{
    public static string Detail(DispatchTool t)
    {
        switch(t)
        {
            case DispatchTool.Quote:return L("保留原句，给两段话留出工夫。已核对的原话不加额外承重。","Keep the original words and make room for both pieces. A checked quote adds no extra load.");
            case DispatchTool.Pause:return L("开口前恢复 2 余力，为这封话下一次翻译铺垫。","Recover 2 BREATH before speaking. Set up this envelope's next REFRAME.");
            case DispatchTool.Listen:return L("先问眼下要紧的是哪一项。可以空着两格用。","Ask which item matters now. Can be used with both slots empty.");
            case DispatchTool.Reframe:return L("把补出的保证改成待确认的问题。接在停顿之后可省余力。","Turn your added promise into a question. Following PAUSE saves breath.");
            case DispatchTool.Boundary:return L("限定这一趟承接的范围，承重减 2。","Limit what you take on this trip. Reduce LOAD by 2.");
            case DispatchTool.TakeOver:return L("用自己的名字担保，承重加 3。未核对时多花 1 余力；可换第五次接话。","Put your name behind it: LOAD +3. An unchecked source costs 1 extra BREATH. Allows a fifth attempt.");
            case DispatchTool.Check:return L("向说话人核对版本。可以空着两格用。","Check the version with the speaker. Can be used with empty slots.");
            case DispatchTool.Receipt:return L("凭已经送到的项带回回执，恢复余力。不会替本人确认。","Carry back a receipt for actual delivered items and recover breath. Gives no one's consent.");
            case DispatchTool.Handoff:return L("交回已经送齐的代办，不花余力、不占接话次数。","Return a fully delivered task. Costs no BREATH or attempt.");
            default:return L("直接说所选片段。通常花 1 余力，先选的先说。","Speak the selected pieces directly. Usually costs 1 BREATH; first picked, first spoken.");
        }
    }
    public static string Availability(RelationshipRun r,MessageEnvelope m,DispatchTool t)
    {
        if(r.CanUseDispatchTool(m.Source,t))return L("可用；确认开口后才消耗。","Available; spent only when you confirm.");
        if(!r.DeckReady)return L("先准备本场牌组。","Prepare this scene's hand first.");
        if(!r.InDeck(t))return L("未带这张牌。","This card is outside your hand.");
        if(r.DeckStock(t)==0)return L("本场已用；下一场恢复。","Spent this scene; returns next scene.");
        if(t==DispatchTool.Check&&m.SourceChecked)return L("这封话已经核对过。","This message is already checked.");
        if(t==DispatchTool.Quote||t==DispatchTool.Reframe)return L("先了解说话人。","Get to know the speaker first.");
        if(t==DispatchTool.Boundary)return L("先了解收信人。","Get to know the recipient first.");
        if(t==DispatchTool.Receipt)return L("先实际送到一项，才有回执可带。","Deliver an item first; then there is a receipt to carry.");
        if(t==DispatchTool.Handoff)return L("先接下代办，并把两项都送到。","Take on a task and deliver both items first.");
        if(t==DispatchTool.TakeOver)return L("当前余力不够担保。","Not enough BREATH to guarantee this.");
        return L("眼下不可用。","Unavailable right now.");
    }
    public static string Payment(RelationshipRun r,MessageEnvelope m,DispatchTool t,CorrespondenceEvent preview)
    {
        string line=L("草稿 / ","DRAFT / ")+DispatchText.ToolName(t)+" · ";
        if(preview==null)return line+L("暂不能开口","NOT READY")+"\n"+L("当前余力 ","CURRENT BREATH ")+r.Capacity+" / 8 · "+L("承重 ","LOAD ")+r.Load+" / 8";
        int attempt=m.DispatchAttempts+(t==DispatchTool.Handoff?0:1);
        return line+L("余力 ","BREATH ")+r.Capacity+" → "+(r.Capacity+preview.CapacityDelta)+"\n"
            +L("接话 ","ATTEMPT ")+m.DispatchAttempts+" → "+attempt+" · "+L("当前承重 ","CURRENT LOAD ")+r.Load+" / 8"
            +(t==DispatchTool.None?"":L(" · 确认消耗 1 张"," · 1 CARD ON CONFIRM"));
    }
}
