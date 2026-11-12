using static NarrativeText;

public enum OfficeOwnAnswerKind { None,Waiting,Spoken,AskedAgain,WithHandoff,Restored,Withdrawn }

// The signed page records an actual answer. It cannot be inferred from a full tray.
public sealed class OfficeOwnAnswerRecord
{
    public readonly int Voice,ReplyTurn,ProofIndex;
    public readonly bool AtDesk,Active;
    public readonly bool Closed;
    public readonly OfficeOwnAnswerKind Kind,Origin;
    public bool HasAnswer=>Kind!=OfficeOwnAnswerKind.None&&Kind!=OfficeOwnAnswerKind.Waiting;
    public OfficeOwnAnswerRecord(int voice,OfficeOwnAnswerKind kind,bool desk,int replyTurn,int proof=-1,OfficeOwnAnswerKind origin=OfficeOwnAnswerKind.None,bool closed=false)
    {Voice=voice;Kind=kind;AtDesk=desk;ReplyTurn=replyTurn;ProofIndex=proof;Origin=origin==OfficeOwnAnswerKind.None?kind:origin;Active=HasAnswer&&kind!=OfficeOwnAnswerKind.Withdrawn;Closed=closed;}
    public static OfficeOwnAnswerRecord Capture(RelationshipRun r,int voice)
    {
        if(!r.StoryDeck||r.Phase!=2)return null;
        var kind=OfficeOwnAnswerKind.None;int proof=-1;
        for(int i=0;i<r.History.Count;i++){var h=r.History[i];if(h.Phase==2&&h.Voice==voice&&h.VoiceConsentsAfter){kind=OfficeOwnAnswerKind.Spoken;proof=i;}}
        // A renewed answer necessarily follows this person's once-per-scene conversation.
        for(int i=0;i<r.Correspondence.Count;i++)
        {
            var e=r.Correspondence[i];if(e.Phase!=2||!e.ConsentRenewed)continue;
            if(e.Packet&&e.Tool==DispatchTool.Handoff&&1-e.Source==voice){kind=OfficeOwnAnswerKind.WithHandoff;proof=i;}
            else if(!e.Packet&&e.Source==voice&&(e.Action==MessageAction.Reconfirm||e.Action==MessageAction.Repair))
            {kind=e.Action==MessageAction.Reconfirm?OfficeOwnAnswerKind.AskedAgain:OfficeOwnAnswerKind.Restored;proof=i;}
        }
        bool active=voice==0?r.RedConsents:r.BlueConsents;var own=r.MessageFrom(voice);int turn=own==null?0:own.Turn;
        if(kind==OfficeOwnAnswerKind.None)return r.PendingPlanConfirmation(voice)||r.Ended&&own!=null&&r.PublicPlanVerified(1-voice)?new OfficeOwnAnswerRecord(voice,OfficeOwnAnswerKind.Waiting,r.StoryAtDesk,turn,closed:r.Ended):null;
        return new OfficeOwnAnswerRecord(voice,active?kind:OfficeOwnAnswerKind.Withdrawn,r.StoryAtDesk,turn,proof,kind);
    }
    public string Label=>Kind==OfficeOwnAnswerKind.Waiting?(Closed?"MY PART / LEFT BLANK":"MY PART / ASK ME"):Kind==OfficeOwnAnswerKind.Withdrawn?"OLD ANSWER / VOID":Voice==0?"INVITE / SIGNED":"UPLOAD / SIGNED";
    public string Method=>Origin==OfficeOwnAnswerKind.Spoken?L("两项齐后，当面回话时确认。","Confirmed while replying after both items arrived.")
        :Origin==OfficeOwnAnswerKind.AskedAgain?L("补齐后，另外问过本人这一格。","Confirmed in a separate own-part question after delivery.")
        :Origin==OfficeOwnAnswerKind.WithHandoff?L("交回清单时，实际再问过本人。","Actually asked again while handing back the list.")
        :L("修复披露后，原有确认恢复。","The earlier answer was restored after the disclosure was repaired.");
    public string Words=>Kind==OfficeOwnAnswerKind.Withdrawn?L("这张旧确认已停用。纸留着，签格划去。","This earlier confirmation is no longer active. The paper stays; its mark is crossed out.")
        :Voice==0?L("方岚：“邀请我发。后面的变更直接找我。”","Fang: I'll send the invite. Send later changes directly to me.")
        :AtDesk?L("何川：“一点上传，两点半在工位看稿。新的回信我自己回。”","Chuan: Upload at one, desk review at 2:30. I'll answer the next message myself.")
        :L("何川：“一点上传，两点半到。新的回信我自己回。”","Chuan: Upload at one, there at 2:30. I'll answer the next message myself.");
    public string Notes=>L("第 3 场 / ","TRIP 3 / ")+StoryCaseText.Person(Voice)+"\n\n"+Method+"\n\n"+
        (ReplyTurn==2||ReplyTurn==3||ReplyTurn==5?L("这份确认另留一页。较早的回话保持原样。","This answer gets its own page. The earlier reply stays as it was."):L("来信和本人确认分别留档。","The incoming copy and the owner's answer are filed separately."))+"\n\n"+
        (Active?L("这一页只确认本人的安排。","This page confirms only this person's part."):L("旧签格已划去，当前没有有效确认。","The old mark is crossed out. There is no active confirmation."));
}
