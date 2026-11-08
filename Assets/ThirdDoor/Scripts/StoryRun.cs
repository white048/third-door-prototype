using System;

// Episodes remember actions that happened, not the names of equipped presets.
public enum StoryBeat
{
    None, FirstPlan, CarbonCopies, DatedNotice, DeskReview, ContactSheet, PencilCorrection,
    PostedPlan, HeldMinute, DirectInvite, CorrectionCall, LastMinute
}

public sealed partial class RelationshipRun
{
    public bool StoryDeck=>DeckRules&&caseDeck.Edition>=2;
    public StoryBeat CurrentStory=>StoryAt(Phase);
    public StoryBeat StoryAt(int phase)=>StoryDeck&&phase>=0&&phase<3?(StoryBeat)caseDeck.StoryEvents[phase]:StoryBeat.None;
    public bool StoryAtDesk=>StoryAt(1)==StoryBeat.DeskReview;
    public static RelationshipRun PreviousTunedCase(){var run=DeckCase();run.caseDeck.Edition=1;return run;}
    private void FreezeNextStory(int next)
    {
        if(!StoryDeck)return;
        bool quote=false,receipt=false,paced=false,handed=false,corrected=false;
        foreach(var e in correspondence)if(e.Phase==Phase)
        {
            quote|=e.Combo==DispatchCombo.CheckedQuote&&e.Completed;receipt|=e.Combo==DispatchCombo.ReceiptChain;
            paced|=e.Combo==DispatchCombo.PacedReframe&&e.Completed;corrected|=e.CorrectedAssumption;
            handed|=e.Tool==DispatchTool.Handoff||e.Action==MessageAction.HandOffTask;
        }
        StoryBeat beat=next==1
            ?corrected?StoryBeat.PencilCorrection:handed?StoryBeat.ContactSheet:paced?StoryBeat.DeskReview:quote&&receipt?StoryBeat.DatedNotice:StoryBeat.CarbonCopies
            :corrected?StoryBeat.CorrectionCall:handed?StoryBeat.DirectInvite:paced?StoryBeat.HeldMinute:quote&&receipt?StoryBeat.PostedPlan:StoryBeat.LastMinute;
        caseDeck.StoryEvents[next]=(int)beat;
    }
    private void ObserveStoryMessage(MessageEnvelope m)
    {
        if(!StoryDeck)return;
        m.Story=(int)CurrentStory;m.AtDesk=StoryAtDesk;m.Turn=(int)ReplyAt(m.Source);
        if(m.Turn==(int)ReplyTurn.Complete)m.SourceChecked=true;
        // Fang hands over the dated original herself; no card is allowed to invent a checked source.
        if(CurrentStory==StoryBeat.DatedNotice&&m.Source==0)m.SourceChecked=true;
    }
    private DispatchFragment StoryPriority(int recipient)
    {
        if(Phase==1&&CurrentStory==StoryBeat.DeskReview&&recipient==0)return DispatchFragment.Request;
        if((Phase==1&&CurrentStory==StoryBeat.ContactSheet&&recipient==1)||(Phase==2&&CurrentStory==StoryBeat.PostedPlan&&recipient==1))return DispatchFragment.Fact;
        return recipient==0?DispatchFragment.Fact:DispatchFragment.Request;
    }
    private int StoryHearingRoom(int recipient)
    {
        if(Phase!=2)return -1;
        if((recipient==1&&(StoryAtDesk||CurrentStory==StoryBeat.HeldMinute))||(recipient==0&&CurrentStory==StoryBeat.DirectInvite))return 2;
        return 1;
    }
    private static bool ValidStoryStamp(int stamp,bool desk,int phase,RelationshipSaveData d)
    {
        if(!d.CaseDeckRules||d.Deck==null||d.Deck.Edition<2)return stamp==0&&!desk;
        return stamp==d.Deck.StoryEvents[phase]&&desk==(phase>0&&d.Deck.StoryEvents[1]==(int)StoryBeat.DeskReview);
    }
    private static bool ValidStorySave(RelationshipSaveData d)
    {
        if(d.CaseDeckRules&&d.Deck.Edition>=2)
        {
            var beats=d.Deck.StoryEvents;if(d.Version<4||beats==null||beats.Length!=3||beats[0]!=(int)StoryBeat.FirstPlan)return false;
            for(int phase=1;phase<3;phase++)
            {
                if(phase>d.State.Phase){if(beats[phase]!=0)return false;}
                else if(phase==1?(beats[phase]<(int)StoryBeat.CarbonCopies||beats[phase]>(int)StoryBeat.PencilCorrection):(beats[phase]<(int)StoryBeat.PostedPlan||beats[phase]>(int)StoryBeat.LastMinute))return false;
            }
        }
        foreach(var record in d.History)if(!ValidStoryStamp(record.Story,record.AtDesk,record.Phase,d))return false;
        foreach(var message in d.Messages)if(!ValidStoryStamp(message.Story,message.AtDesk,message.Phase,d))return false;
        foreach(var receipt in d.Correspondence)if(!ValidStoryStamp(receipt.Story,receipt.AtDesk,receipt.Phase,d))return false;
        return ValidReplySave(d);
    }
}
