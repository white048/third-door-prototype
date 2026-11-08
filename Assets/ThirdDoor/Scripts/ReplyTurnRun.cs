using System;

// What the speaker had actually received before writing this reply. It never refreshes from later delivery.
public enum ReplyTurn { Legacy, Unheard, Fact, Proposal, Complete, Pencilled }

public sealed partial class RelationshipRun
{
    public bool ResponsiveDeck=>DeckRules&&caseDeck.Edition==3;
    public static RelationshipRun PreviousStoryCase(){var r=DeckCase();r.caseDeck.Edition=2;return r;}
    private bool CarryWrittenReply(int voice,int option)=>ResponsiveDeck&&Phase<2&&option==0&&ReplyAt(voice)==ReplyTurn.Complete;
    public ReplyTurn ReplyAt(int voice)
    {
        if(!ResponsiveDeck)return ReplyTurn.Legacy;
        var incoming=MessageFrom(1-voice);
        if(incoming==null)return ReplyTurn.Unheard;
        if(incoming.Assumed)return ReplyTurn.Pencilled;
        return incoming.PublicProgress==3?ReplyTurn.Complete:incoming.PublicProgress==1?ReplyTurn.Fact:incoming.PublicProgress==2?ReplyTurn.Proposal:ReplyTurn.Unheard;
    }
    public int WrittenReplies
    {get{int count=0;foreach(var m in messages)if(m.Turn==(int)ReplyTurn.Complete)count++;return count;}}
    private static bool ValidReplySave(RelationshipSaveData d)
    {
        bool responsive=d.CaseDeckRules&&d.Deck.Edition==3;
        if(responsive&&d.Version<5)return false;
        for(int index=0;index<d.History.Length;index++)
        {
            var h=d.History[index];
            if(!responsive){if(h.Turn!=0)return false;continue;}
            if(h.Turn<1||h.Turn>5)return false;
            if(index%2==0&&h.Turn!=1)return false;
            int receipt=h.Turn==1?0:h.Turn==4?2:h.Turn==5?3:1;
            if(h.PriorReceipt!=receipt)return false;
            if(h.CreatedMessageId>=0&&d.Messages[h.CreatedMessageId].Turn!=h.Turn)return false;
        }
        foreach(var m in d.Messages)
        {
            if(responsive?(m.Turn<1||m.Turn>5):m.Turn!=0)return false;
            if(responsive&&m.Turn==4&&!m.SourceChecked)return false;
        }
        foreach(var e in d.Correspondence)
            if(responsive?(e.Turn!=d.Messages[e.MessageId].Turn||e.Phase!=d.Messages[e.MessageId].Phase):e.Turn!=0)return false;
        if(d.HasUndo)foreach(var m in d.Undo.Messages)if(m.Turn!=0)return false;
        return true;
    }
}
