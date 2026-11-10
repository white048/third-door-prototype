using static NarrativeText;

public enum OfficeRecipientCue { None, Edition, Order, Question, Provisional, MissingFact, MissingProposal, FollowUp, Reply, Confirm, Filed }

// The desk remembers what this person actually received and what they knew when replying.
public static class OfficeRecipientText
{
    public static CorrespondenceEvent LastAttempt(RelationshipRun r,int voice)
    {
        var m=r.MessageFrom(1-voice);if(m==null)return null;
        for(int i=r.Correspondence.Count-1;i>=0;i--)
        {var e=r.Correspondence[i];if(e.MessageId==m.Id&&e.Packet&&e.First!=DispatchFragment.None)return e;}
        return null;
    }
    public static bool PushesBack(CorrespondenceEvent e)=>e!=null&&(e.CheckMissing||e.PriorityMiss||e.Guarded||e.Unbelieved||e.QuestionedGuess);
    public static OfficeRecipientCue Cue(RelationshipRun r,int voice)
    {
        var m=r.MessageFrom(1-voice);if(m==null)return OfficeRecipientCue.None;
        var e=LastAttempt(r,voice);
        if(PushesBack(e))return e.CheckMissing?OfficeRecipientCue.Edition:e.PriorityMiss?OfficeRecipientCue.Order:OfficeRecipientCue.Question;
        if(m.Assumed)return OfficeRecipientCue.Provisional;
        if(m.PublicProgress==1)return OfficeRecipientCue.MissingProposal;
        if(m.PublicProgress==2)return OfficeRecipientCue.MissingFact;
        if(m.PublicProgress!=3)return OfficeRecipientCue.None;
        if(m.TaskActive)return OfficeRecipientCue.FollowUp;
        if(r.PendingPlanConfirmation(voice))return OfficeRecipientCue.Confirm;
        return r.CanTalk(voice)?OfficeRecipientCue.Reply:OfficeRecipientCue.Filed;
    }
    public static MessageEnvelope EarlierReply(RelationshipRun r,int voice)
    {
        MessageEnvelope latest=null;
        foreach(var m in r.Messages)if(m.Source==voice&&(m.Turn==2||m.Turn==3||m.Turn==5)&&(latest==null||m.Phase>latest.Phase))latest=m;
        return latest;
    }
    public static string Heading(OfficeRecipientCue cue)
    {
        switch(cue)
        {
            case OfficeRecipientCue.Edition:return "WHICH COPY?";
            case OfficeRecipientCue.Order:return "START WITH THIS";
            case OfficeRecipientCue.Question:return "WHO SAID IT?";
            case OfficeRecipientCue.Provisional:return "WHO GUARANTEED?";
            case OfficeRecipientCue.MissingFact:return "FACT BOX OPEN";
            case OfficeRecipientCue.MissingProposal:return "PROPOSAL BOX OPEN";
            case OfficeRecipientCue.FollowUp:return "WHO TAKES THE NEXT ONE?";
            case OfficeRecipientCue.Reply:return "TURN THE PAGE OVER";
            case OfficeRecipientCue.Confirm:return "ASK MY PART";
            case OfficeRecipientCue.Filed:return "THIS SIDE / FILED";
            default:return "EARLIER REPLY";
        }
    }
    public static string Words(RelationshipRun r,int voice)
    {
        var cue=Cue(r,voice);var e=LastAttempt(r,voice);
        if(PushesBack(e))return StoryCaseText.Reaction(e);
        switch(cue)
        {
            case OfficeRecipientCue.Provisional:return L("“保证是谁说的？先别替这句落款。”","Who said 'guarantee'? Leave that line unsigned.");
            case OfficeRecipientCue.MissingFact:
                if(r.Phase==0)return voice==0?L("“他几点交稿，那一格还空着。”","His upload time is still a blank box."):L("“送印几点？这格留着，先别替我补。”","When is pickup? Leave that box open.");
                if(r.CurrentStory==StoryBeat.ContactSheet&&voice==1)return L("“你带来的联系人那格还空着，把新版名字念全。”","The contact box on your copy is still blank. Read the new name.");
                return L("“安排听到了，事实那格还空着。”","I've heard the proposal. The fact box is still empty.");
            case OfficeRecipientCue.MissingProposal:return voice==0?L("“他要商量的那句呢？这格我留着。”","What does he want to arrange? I'll leave this box open."):L("“要我报的那项安排，接着说。”","Tell me what I'm being asked to arrange.");
            case OfficeRecipientCue.FollowUp:return voice==0?L("“清单收到了。下次改稿，找谁？”","I have the list. Who gets the next edit?"):L("“两项到了。前台再问，我报谁的名字？”","Both items arrived. Whose name do I give reception?");
            case OfficeRecipientCue.Reply:return voice==0?L("“两项都看到了。翻过来，我回你这份。”","I've seen both items. Turn it over; I'll reply on this copy."):L("“别再抄一张，纸背给我。”","Don't copy another sheet. Give me the back.");
            case OfficeRecipientCue.Confirm:return L("“现在两项齐了。再问我自己那一格。”","Both items are here now. Ask me about my own box.");
            case OfficeRecipientCue.Filed:return voice==0?L("“这两项收好了。”","I'll keep these two items."):L("“这面我留着，不另抄了。”","I'll keep this side. No extra copy.");
            default:return "";
        }
    }
    public static string MemoryLabel(MessageEnvelope m)=>m==null?"":("AT REPLY "+(m.Phase+1)+" / ")+(m.Turn==2?"NO PROPOSAL":m.Turn==3?"NO FACT":"PENCIL QUESTION");
    public static string MemoryWords(MessageEnvelope m)
    {
        if(m==null)return "";
        return L("第 ","REPLY ")+(m.Phase+1)+L(" 场回话时 / "," / ")+(m.Turn==2?L("那时还没收到安排。","The proposal hadn't arrived then."):m.Turn==3?L("那时还没收到事实。","The fact hadn't arrived then."):L("那时问过附加的保证。","The added guarantee was questioned then."));
    }
}
