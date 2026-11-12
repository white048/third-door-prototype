// Only facts already known when the visible desk gesture starts. Language may change;
// later conversations and delivery cannot rewrite this remark's context.
public sealed class OfficeAsideContext
{
    public readonly OfficeAsideKind Kind;
    public readonly int Voice,Phase,Bits;
    public readonly StoryBeat Story;
    public readonly bool AtDesk,PriorSplit,PriorQuoted,PriorReturned,PriorCorrected;
    public readonly ReplyTurn OwnReply;
    public readonly OfficeOwnAnswerKind OwnAnswer;
    public OfficeAsideContext(OfficeAsideKind kind,int voice,int phase,StoryBeat story,bool atDesk,int bits,bool split=false,bool quoted=false,bool returned=false,bool corrected=false,ReplyTurn ownReply=ReplyTurn.Legacy,OfficeOwnAnswerKind ownAnswer=OfficeOwnAnswerKind.None)
    {Kind=kind;Voice=voice;Phase=phase;Story=story;AtDesk=atDesk;Bits=bits;PriorSplit=split;PriorQuoted=quoted;PriorReturned=returned;PriorCorrected=corrected;OwnReply=ownReply;OwnAnswer=ownAnswer;}
    public static OfficeAsideContext Capture(RelationshipRun run,int voice,OfficeAsideKind kind)
    {
        var m=run.MessageFrom(1-voice);var old=OfficePaperTrace.Earlier(run,voice);
        return new OfficeAsideContext(kind,voice,m==null?run.Phase:m.Phase,m==null?run.CurrentStory:(StoryBeat)m.Story,m!=null&&m.AtDesk,m==null?0:m.PublicProgress,
            old.HasPaper&&old.Split,old.HasPaper&&old.Quoted&&!old.Split&&old.Bits==3,old.HasPaper&&old.Returned,old.HasPaper&&old.Corrected,
            run.MessageFrom(voice)==null?ReplyTurn.Legacy:(ReplyTurn)run.MessageFrom(voice).Turn,OfficeOwnAnswerRecord.Capture(run,voice)?.Kind??OfficeOwnAnswerKind.None);
    }
}
