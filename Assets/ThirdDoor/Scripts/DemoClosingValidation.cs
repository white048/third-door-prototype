using System.Collections;
using System.IO;
using UnityEngine;

public partial class DemoValidation
{
    private void CheckClosingDesk(int voice)
    {
        var r=state.Run;var room=FindObjectOfType<OfficeScenography>();bool signed=r.Phase==2&&(voice==0?r.RedConsents:r.BlueConsents);
        Check(room.ClosingMarkVisible(voice)&&room.OwnMarkSigned(voice)==signed,"closing box reflects only this person's actual answer / "+voice);
        Check(!room.RecipientHeading(voice).Contains("ASK MY PART")&&!room.RecipientHeading(voice).Contains("TURN THE PAGE"),"closed trip replaces live interaction prompts");
        Check(ui.DeskReadingNotes.Contains(OfficeClosingText.OwnPart(r,voice)),"closing reader states whether this person actually confirmed");
        Check(room.PenCaseVisible==(r.Ending==RelationshipEnding.SharedTable||r.Ending==RelationshipEnding.Exhaustion),"the pen case belongs to the actual agreement or stopped trip");
        Check(room.RestEnvelopeVisible==(r.Ending==RelationshipEnding.Exhaustion&&r.Messages.Count>0),"only a real exhausted trip leaves an unfinished envelope on the bench");
        Check(room.PendingReaction(0)==DeskReaction.None&&room.PendingReaction(1)==DeskReaction.None&&room.DeskMotionSettled,"closing cannot replay a live rejection or old desk gesture");
        if(r.Messages.Count==0)Check(room.IncomingPieces(0)==0&&room.IncomingPieces(1)==0&&!room.OwnMarkSigned(0)&&!room.OwnMarkSigned(1),"leaving before accepting a page creates no receipt or signature");
        if(scenario.Contains("ending-loop"))Check(!room.OwnMarkSigned(0)&&room.OwnMarkSigned(1),"one actual answer in this loop cannot sign both people's boxes");
    }
    private IEnumerator RunEarlyClosing()
    {
        var r=state.Run;RelationshipEnding expected;
        if(scenario.Contains("empty"))expected=RelationshipEnding.Distance;
        else if(scenario.Contains("boundary"))
        {yield return DeckTalk(0,1,0);yield return DeckTalk(1,2,0);expected=RelationshipEnding.Boundary;}
        else if(scenario.Contains("tired"))
        {
            yield return DeckTalk(0,0,2);yield return DeckTalk(1,0,2);yield return DeckOpen(0);
            yield return ComposePacket(DispatchFragment.Guess,DispatchFragment.None,DispatchTool.TakeOver,"93-tired-guarantee");
            yield return ComposePacket(DispatchFragment.Fact,DispatchFragment.None,DispatchTool.None,"93-tired-first");
            yield return ComposePacket(DispatchFragment.Fact,DispatchFragment.None,DispatchTool.None,"93-tired-second");
            Check(r.Capacity==0&&r.Load>=6&&r.HasAssumedPlan,"the stopped trip comes from actual depleted breath and a real provisional guarantee");expected=RelationshipEnding.Exhaustion;
        }
        else
        {
            yield return DeckTalk(0,0,1);yield return DeckOpen(0);yield return ComposePacket(DispatchFragment.Request,DispatchFragment.None,DispatchTool.Pause,"93-one-item");
            Check(r.MessageFrom(0).PublicProgress==2,"early departure leaves only the actually delivered proposal");expected=RelationshipEnding.Distance;
        }
        FindObjectOfType<NarrativeNotebook>().Close();yield return DeckApproach(2);exit.Interact(player);yield return null;Click("Option 3");yield return new WaitForSecondsRealtime(3.1f);
        Check(r.Ending==expected&&ui.EndingVisible,"leaving uses the real model ending: "+expected);
        CheckTextLayout("early closing");LocalizationManager.ToggleLanguage();yield return null;CheckTextLayout("translated early closing");LocalizationManager.ToggleLanguage();yield return null;
        yield return ProbeOfficeScene(3);
        if(expected==RelationshipEnding.Exhaustion)
        {
            var hud=FindObjectOfType<ExhibitionHUD>();hud.ToggleEndingOverlay();yield return null;
            yield return SceneWalk(new Vector3(-5.8f,.05f,-3),new Vector3(-5.55f,.69f,-1.2f),"unfinished envelope on bench");yield return Shot("94-rest-envelope");hud.ToggleEndingOverlay();
        }
        yield return Shot("95-early-ending");yield return FinishClosingProbe();
    }
    private IEnumerator RunActiveQuestionProbe()
    {
        yield return RestAtBench(0);yield return DeckTalk(0,0,1);yield return DeckOpen(0);
        yield return ComposePacket(DispatchFragment.Fact,DispatchFragment.None,DispatchTool.None,"96-active-rejection");
        FindObjectOfType<NarrativeNotebook>().Close();yield return null;var room=FindObjectOfType<OfficeScenography>();
        var at=new Vector3(8.55f,.05f,1.55f);
        yield return SceneWalk(at,new Vector3(0,1.6f,-8),"approach with the rejected paper out of view");
        Check((room.PendingReaction(1)&DeskReaction.Question)!=0,"looking away keeps the real rejection queued");
        yield return SceneWalk(at,room.DeskPosition(1)+new Vector3(0,1.15f,0),"active rejection");yield return new WaitForEndOfFrame();
        Check((room.ActiveReaction(1)&DeskReaction.Question)!=0,"the rejected paper is already moving before correction");
        var r=state.Run;var m=r.MessageFrom(0);var result=r.SendPacket(m.Id,DispatchFragment.Request,DispatchFragment.Fact,DispatchTool.Listen,1);
        Check(result!=null&&result.Completed,"timing probe commits an actual legal correction through the model API");state.RefreshAfterCorrespondence();yield return null;yield return new WaitForEndOfFrame();
        Check((room.ActiveReaction(1)&DeskReaction.Question)==0&&(room.PendingReaction(1)&DeskReaction.Question)==0,"a successful correction also cancels an already-started rejection");
        yield return ReadDesk(1,"active-corrected");yield return FinishClosingProbe();
    }
    private IEnumerator FinishClosingProbe()
    {File.WriteAllLines(Path.Combine(output,"checks.txt"),checks);bool ok=checks.TrueForAll(s=>s.StartsWith("PASS"));Debug.Log("DEMO_VALIDATION / "+(ok?"PASS":"FAIL"));yield return new WaitForSecondsRealtime(.3f);Application.Quit(ok?0:2);}
}
