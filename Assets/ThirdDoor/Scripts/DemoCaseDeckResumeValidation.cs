using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed class DemoCaseDeckResumeValidation : MonoBehaviour
{
    private string output;private List<string> checks;
    public void Configure(string path,List<string> results){output=path;checks=results;DontDestroyOnLoad(gameObject);}
    private void Start(){StartCoroutine(Guard());}
    private void Check(bool ok,string text){checks.Add((ok?"PASS / ":"FAIL / ")+text);Debug.Log(checks[checks.Count-1]);}
    private IEnumerator Guard()
    {
        var stack=new Stack<IEnumerator>();stack.Push(Run());
        while(stack.Count>0)
        {
            bool more=false;object current=null;Exception failure=null;
            try{more=stack.Peek().MoveNext();if(more)current=stack.Peek().Current;}catch(Exception error){failure=error;}
            if(failure!=null){Check(false,"deck continuation: "+failure.Message);Debug.LogException(failure);break;}
            if(!more){stack.Pop();continue;}var nested=current as IEnumerator;if(nested!=null)stack.Push(nested);else yield return current;
        }
        File.WriteAllLines(Path.Combine(output,"checks.txt"),checks);bool ok=checks.TrueForAll(s=>s.StartsWith("PASS"));Debug.Log("DEMO_VALIDATION / "+(ok?"PASS":"FAIL"));yield return new WaitForSecondsRealtime(.3f);Application.Quit(ok?0:2);
    }
    private IEnumerator Run()
    {
        var r=GameStateManager.Instance.Run;string expected=JsonUtility.ToJson(r.ExportSave());
        Check(r.Phase==1&&r.DeckReady&&r.MessageFrom(0).LastTool==DispatchTool.Pause&&r.MessageFrom(0).PublicProgress==2&&r.DeckStock(DispatchTool.Pause)==0,"checkpoint includes a primed combination and a spent card in scene two");
        CaseSession.ReturnToTitle();yield return new WaitForSecondsRealtime(.9f);
        Check(IntroSequence.IsActive&&CheckpointStore.HasCheckpoint,"suspended deck run appears at the real title");
        DemoValidation.Click("Continue saved journey");yield return new WaitForSecondsRealtime(.9f);
        r=GameStateManager.Instance.Run;Check(!IntroSequence.IsActive&&r.DeckRules&&JsonUtility.ToJson(r.ExportSave())==expected,"real Continue restores every deck, card, scene and envelope field");
        if(r.StoryDeck)Check(r.CurrentStory==StoryBeat.DeskReview&&r.StoryAtDesk&&r.History[0].Story==(int)StoryBeat.FirstPlan&&!r.History[0].AtDesk,"Continue preserves the moved meeting without rewriting earlier speech");
        if(r.ResponsiveDeck)Check(r.History[1].Turn==4&&r.History[3].Turn==3&&r.MessageFrom(1).Turn==3,"Continue restores a complete earlier reply and a partial current reply separately");
        Check(FindObjectOfType<PlayerController>().ControlsEnabled,"continued deck run restores exploration");
        bool draftProbe=output.Contains("v18-")||output.Contains("v19-")||output.Contains("v20-")||output.Contains("v21-"),recipientProbe=output.Contains("v16-")||output.Contains("v17-")||draftProbe;
        bool aftermathProbe=output.Contains("v15-")||recipientProbe,motionProbe=output.Contains("v14-")||aftermathProbe;
        if(output.Contains("v13-")||motionProbe)
        {
            var room=FindObjectOfType<OfficeScenography>();
            Check(room.Visible&&room.BorrowedChairVisible&&!room.ClutterVisible&&room.IncomingPieces(1)==1&&!room.WrittenVisible(1),"Continue rebuilds the cleared work bay, one received item and an unfinished reply from the checkpoint");
            Check(FindObjectOfType<ExhibitionHUD>().QuietView,"Continue restores a quiet room without carrying a previous menu's visibility");
            if(motionProbe)Check(room.ReactionsPlayed==0&&room.PendingReaction(0)==DeskReaction.None&&room.PendingReaction(1)==DeskReaction.None&&room.DeskMotionSettled,"Continue restores papers directly without replaying old responses or sounds");
            if(aftermathProbe)Check(room.AftermathVisible&&room.AftermathKind==OfficeAftermathKind.Desk&&room.AftermathHeading=="REVIEW HERE","Continue rebuilds the actual meeting notice as well as the desk");
        }
        if(recipientProbe){var room=FindObjectOfType<OfficeScenography>();Check(room.RecipientMemory(1).Contains("NO FACT"),"Continue restores the reply made before its fact arrived");}
        if(output.Contains("v19-")||output.Contains("v20-")||output.Contains("v21-"))
        {
            var room=FindObjectOfType<OfficeScenography>();var aside=FindObjectOfType<OfficeAsideView>();
            Check(room.EarlierPaperVisible(1)&&room.EarlierPaperPieces(1)==2,"Continue reconstructs the previous trip's actual two-item pocket");
            Check(!aside.Visible&&aside.ShownCount==0,"Continue never replays an old remark as a new character response");
            Check(room.OpenCornerVisible(1)&&!room.SplitClipsVisible(1)&&!room.OwnerTabVisible(1),"Continue distinguishes this scene's half page from the older complete copy");
            if(output.Contains("v20-")||output.Contains("v21-"))Check(room.LampAtList&&room.WorkingPropAtTarget(1)&&!room.CupCornerCleared,"Continue directly reconstructs the partial-page lamp and unoccupied cup corner without replay");
            if(output.Contains("v21-"))Check(room.ReplyDocketVisible(1)&&room.ReplyWindowBits(1)==2&&!room.ReplyAddendumVisible(1),"Continue restores the actual partial reply without inventing a later supplement");
        }
        var m=r.MessageFrom(0);var result=r.SendPacket(m.Id,DispatchFragment.Fact,DispatchFragment.None,DispatchTool.Reframe,1);
        Check(result!=null&&result.Combo==DispatchCombo.PacedReframe&&result.Completed&&r.DeckStock(DispatchTool.Pause)==0&&r.DeckStock(DispatchTool.Reframe)==0,"the saved setup still powers reframe without refunding either card");
        if(r.ResponsiveDeck)Check(r.ReplyAt(1)==ReplyTurn.Complete&&r.History[3].Turn==3&&r.MessageFrom(1).Turn==3,"finishing the carried words cannot rewrite the reply made before they arrived");
        GameStateManager.Instance.RefreshAfterCorrespondence();var book=FindObjectOfType<NarrativeNotebook>();book.Show(false);yield return null;DemoValidation.Click("Rewind response");yield return null;
        if(output.Contains("v21-")){var room=FindObjectOfType<OfficeScenography>();Check(room.ReplyWindowBits(1)==2&&room.ReplyAddendumVisible(1),"a real supplement after Continue adds a separate leaf without rewriting the reply windows");}
        Check(FindObjectOfType<CaseDeckPanel>().IsOpen,"continued hand opens with its actual remaining uses");yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(output,"38-continued-hand.png"));book.Close();
        book.ShowRibbon();yield return null;var ribbon=FindObjectOfType<NarrativeRibbon>();
        Check(ribbon.ResponseCount==r.History.Count&&ribbon.ReceiptCount==r.Correspondence.Count,"continued strip rebuilds both scenes and every card receipt");yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(output,"39-continued-deck-strip.png"));yield return new WaitForSecondsRealtime(.3f);book.Close();
    }
}
