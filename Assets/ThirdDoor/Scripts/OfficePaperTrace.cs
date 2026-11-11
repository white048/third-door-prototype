using static NarrativeText;

// A reconstruction of actual incoming paper, including hybrid ways of carrying it.
// It is presentation data: no additional state is written to the run or its save.
public sealed class OfficePaperTrace
{
    public readonly MessageEnvelope Message;
    public readonly int Bits,Arrivals;
    public readonly bool Quoted,Corrected;
    public readonly CorrespondenceEvent Last;
    public bool Split=>Arrivals>1;
    public bool Assigned=>Message!=null&&Message.TaskActive;
    public bool Returned=>Message!=null&&Message.TaskHandedOff;
    public bool Pencil=>Message!=null&&Message.Assumed;
    public bool HasPaper=>Message!=null&&(Bits!=0||Pencil||Assigned||Returned||Corrected);
    public OfficePaperTrace(RelationshipRun r,MessageEnvelope message)
    {
        Message=message;if(message==null)return;Bits=message.PublicProgress;
        foreach(var e in r.Correspondence)
        {
            if(e.MessageId!=message.Id)continue;
            int gained=e.PublicAfter&~e.PublicBefore;
            if(e.Packet&&gained!=0){Arrivals++;if(e.Combo==DispatchCombo.CheckedQuote)Quoted=true;}
            if(e.CorrectedAssumption)Corrected=true;
            if(IsRecipientEvent(e))Last=e;
        }
    }
    public static bool IsRecipientEvent(CorrespondenceEvent e)=>e!=null&&
        (e.Packet&&e.First!=DispatchFragment.None||e.Action==MessageAction.HandOffTask||e.Packet&&e.Tool==DispatchTool.Handoff);
    public static OfficePaperTrace Current(RelationshipRun r,int voice)=>new OfficePaperTrace(r,r.MessageFrom(1-voice));
    public static OfficePaperTrace Earlier(RelationshipRun r,int voice)
    {
        MessageEnvelope previous=null;
        foreach(var m in r.Messages)
            if(m.Source==1-voice&&m.Phase<r.Phase&&(previous==null||m.Phase>previous.Phase))previous=m;
        return new OfficePaperTrace(r,previous);
    }
    public string Caption=>Assigned?"IN YOUR NAME":Returned?"BACK WITH OWNER":Pencil?"IN PENCIL":Corrected?"PENCIL CROSSED":Split?"TWO ARRIVALS":Quoted?"ORIGINAL WORDS":Bits==3?"KEPT TOGETHER":"ONE SIDE OPEN";
    public string Memory(int voice)
    {
        if(!HasPaper)return "";
        string words=Assigned?L("清单的后续还挂在你名下。","The list's follow-up is still under your name.")
            :Returned?(voice==0?L("方岚收回了清单夹，下一次改动记在自己这份上。","Fang took the list's clip back. The next edit goes on her copy."):L("何川把交回的清单放在草稿旁。","Chuan put the returned list beside his draft."))
            :Pencil?L("那句保证仍用铅笔记着，原话还没对齐。","The guarantee is still in pencil. The original words remain unsettled.")
            :Corrected?(voice==0?L("方岚保留划去的保证，把实际收到的两项放在旁边。","Fang kept the crossed-out guarantee beside the actual items received."):L("何川没撕那张旧保证，划掉后收在实收页旁。","Chuan crossed out the old guarantee and kept it beside the received pages."))
            :Split?(voice==0?L("方岚把分两趟收到的页角分别夹住。","Fang clipped the corners of the two separate arrivals."):L("何川把先到的一张留着，等补页到了才一起夹好。","Chuan kept the first sheet and clipped it to the later supplement."))
            :Quoted?(voice==0?L("方岚留了核对过的原话，沿着同一条边夹齐。","Fang kept the checked wording, clipped along one edge."):L("何川把核对过的原话留在键盘旁，没有另抄。","Chuan kept the checked wording by the keyboard without recopying it."))
            :Bits==3?L("两项放在同一夹里。","Both items are kept in the same clip.")
            :L("只收到的一项还单独夹着，另一栏没有补写。","The one item received is clipped separately. The other box stays empty.");
        return L("手边旧页 / 第 ","EARLIER PAPER / TRIP ")+(Message.Phase+1)+L(" 趟\n","\n")+words;
    }
}
