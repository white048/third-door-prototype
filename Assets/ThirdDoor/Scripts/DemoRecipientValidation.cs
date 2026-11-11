using System.Collections;
using UnityEngine;

public partial class DemoValidation
{
    private void CheckRecipientDesk(int voice)
    {
        var room=FindObjectOfType<OfficeScenography>();var r=state.Run;var incoming=r.MessageFrom(1-voice);var own=r.MessageFrom(voice);
        if(r.Ended){CheckClosingDesk(voice);return;}
        Check(!room.RecipientSlipVisible(voice)||incoming!=null||OfficeRecipientText.EarlierReply(r,voice)!=null,"desk question needs actual receipt or a real earlier reply");
        if(incoming!=null&&incoming.PublicProgress==3&&!incoming.TaskActive&&!OfficeRecipientText.PushesBack(OfficeRecipientText.LastAttempt(r,voice)))Check(room.RecipientHeading(voice)!="FACT BOX OPEN"&&room.RecipientHeading(voice)!="PROPOSAL BOX OPEN","completed delivery removes the live missing-box question");
        if(own!=null&&(own.Turn==2||own.Turn==3||own.Turn==5))Check(room.RecipientMemory(voice)==OfficeRecipientText.MemoryLabel(own),"the margin keeps the actual context of this person's reply after later delivery");
        Check(ui.DeskReadingNotes.Contains(room.DoorNote(voice)),"recipient words retain the real door priority or own-part question");
        if(incoming!=null&&incoming.TaskActive)Check(ui.DeskReadingNotes.Contains(NarrativeText.L("后续仍找你","FOLLOW-UP: YOU")),"the speaker's follow-up question leaves the task with its real owner");
        if(scenario.Contains("coalesced")&&r.Phase==0&&incoming!=null&&incoming.PublicProgress!=0)Check((room.LastReaction(voice)&DeskReaction.Question)==0,"a successful retry before looking drops the stale queued rejection");
        if(r.CurrentStory==StoryBeat.ContactSheet&&voice==1&&own!=null&&incoming!=null&&incoming.PublicProgress==2)
        {Check(room.ContactFacingNew,"Chuan's own published copy already names Fang before the courier finishes");Check(ui.DeskReadingNotes.Contains(NarrativeText.L("你带来的联系人那格","contact box on your copy")),"the question concerns the courier's incomplete copy, not a name Chuan already knows");}
    }
    private IEnumerator ProbeRecipientPushback(int source,DispatchFragment first,int phase)
    {
        yield return ComposePacket(phase==0?StoryOther(first):first,phase==0?first:DispatchFragment.None,DispatchTool.None,"90-pushback-"+phase);
        var e=state.Run.Correspondence[state.Run.Correspondence.Count-1];Check(phase==0?e.PriorityMiss:e.CheckMissing,"this is an actual rejected order or unchecked-edition attempt");
        if(scenario.Contains("coalesced")){yield return new WaitForEndOfFrame();Check((FindObjectOfType<OfficeScenography>().PendingReaction(1-source)&DeskReaction.Question)!=0,"the real rejection is queued behind the receipt before a retry");yield break;}
        yield return InspectDeliveredDesk(source,"pushback-"+phase);var room=FindObjectOfType<OfficeScenography>();
        Check(room.RecipientHeading(1-source)==(phase==0?"START WITH THIS":"WHICH COPY?"),"the recipient leaves the specific question at the desk");
        Check((room.LastReaction(1-source)&DeskReaction.Question)!=0,"a rejected attempt has its own physical paper response");
    }
    private IEnumerator ProbeRecipientMemory(int voice,string label)
    {
        var r=state.Run;var own=r.MessageFrom(voice);int turn=own.Turn;string before=JsonUtility.ToJson(r.ExportSave());
        FindObjectOfType<NarrativeNotebook>().Close();yield return null;yield return ReadDesk(voice,label);
        var room=FindObjectOfType<OfficeScenography>();Check(own.Turn==turn&&room.RecipientMemory(voice)==OfficeRecipientText.MemoryLabel(own),"supplementing incoming words cannot rewrite what was known at the reply");
        Check(JsonUtility.ToJson(r.ExportSave())==before,"reading the reply margin cannot send or confirm anything");
        if(label=="after-supplement")yield return DeckOpen(1-voice);
    }
}
