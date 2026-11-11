using static NarrativeText;

// A value copy of a reply's public wording. Incoming supplements cannot rewrite it.
public sealed class OfficeReplyRecord
{
    public readonly int Voice,Phase,Story,Turn;
    public readonly bool AtDesk;
    public int KnownBits=>Turn==2?1:Turn==3?2:Turn==4?3:0;
    public OfficeReplyRecord(MessageEnvelope m){Voice=m.Source;Phase=m.Phase;Story=m.Story;Turn=m.Turn;AtDesk=m.AtDesk;}
    public static OfficeReplyRecord Capture(RelationshipRun r,int voice)
    {var m=r.MessageFrom(voice);return m!=null&&m.Turn>=2?new OfficeReplyRecord(m):null;}
    public int LaterBits(RelationshipRun r)
    {
        var incoming=r.MessageFrom(1-Voice);if(incoming==null||incoming.Phase!=Phase)return 0;
        if(Turn==5)return !incoming.Assumed&&incoming.PublicProgress==3?3:0;
        return incoming.PublicProgress&~KnownBits;
    }
    public string Label=>Turn==2?"FACT ONLY":Turn==3?"PROPOSAL ONLY":Turn==4?"BOTH ITEMS":"PENCIL QUESTION";
    public string Context=>Turn==2?L("回话时，这份来信的安排栏还空着。","The incoming copy still had an empty proposal box when they replied.")
        :Turn==3?Story==(int)StoryBeat.ContactSheet&&Voice==1?L("回话时，你带来的联系人栏还空着。","The contact field on your incoming copy was still empty when they replied.")
            :L("回话时，这份来信的事实栏还空着。","The incoming copy still had an empty fact box when they replied.")
        :Turn==4?L("回话时，这份来信的两项已经收齐。","Both items on the incoming copy had arrived when they replied.")
        :L("回话时，人物正在追问纸角的保证。","This reply was given while questioning the pencilled guarantee.");
    public string Words=>L("回话纸背","ON THE REVERSE")+"\n\n"+
        StoryCaseText.Fragment(Story,AtDesk,Voice,DispatchFragment.Fact,DispatchTool.None,Turn)+"\n\n"+
        StoryCaseText.Fragment(Story,AtDesk,Voice,DispatchFragment.Request,DispatchTool.None,Turn);
    public string Notes(RelationshipRun r)
    {
        string later=LaterBits(r)==0?L("没有后来补夹的纸。","No later supplement clipped here.")
            :Turn==5?L("保证后补到的原话另夹在后面。","The actual words received after the guarantee are clipped behind it.")
            :L("后来补到的", "The later ")+(LaterBits(r)==1?L("事实", "fact"):L("安排", "proposal"))+L("另夹在后面，旧回话保留。"," is clipped behind it; the earlier reply stays.");
        string own=Phase==2?(Voice==0?r.RedConsents:r.BlueConsents)?L("本人格 / 已当面确认。","OWN BOX / Actually confirmed.")
            :r.PendingPlanConfirmation(Voice)?L("本人格 / 两项齐了，还需再问本人。","OWN BOX / Both items are here. Ask this person again.")
            :L("本人格 / 尚无本人确认。","OWN BOX / No personal confirmation.") : L("本场公开答复留在这里。","This scene's public reply stays here.");
        return L("第 ","TRIP ")+(Phase+1)+" / "+StoryCaseText.Person(Voice)+"\n\n"+Context+"\n\n"+later+"\n\n"+own;
    }
}
