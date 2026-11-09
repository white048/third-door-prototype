using System.Collections;
using System.IO;
using UnityEngine;

public partial class DemoValidation
{
    private IEnumerator SceneWalk(Vector3 destination,Vector3 look,string label)
    {
        yield return Approach(destination,look);
        yield return new WaitForEndOfFrame();
        Check(Vector2.Distance(new Vector2(player.transform.position.x,player.transform.position.z),new Vector2(destination.x,destination.z))<.25f,"scene walk reaches "+label+" without a prop blocking the aisle");
        Check(Vector3.Angle(player.PlayerCamera.transform.forward,look-player.PlayerCamera.transform.position)<1,"view resumes at the intended point without a mouse-lock jump / "+label);
    }
    private IEnumerator ReadDesk(int voice,string suffix)
    {
        var office=FindObjectOfType<OfficeScenography>();var at=voice==0?new Vector3(-6.6f,.05f,2.4f):new Vector3(8.55f,.05f,1.55f);
        yield return SceneWalk(at,office.DeskPosition(voice)+new Vector3(0,1.15f,0),"desk "+voice);
        yield return new WaitForEndOfFrame();Physics.SyncTransforms();var camera=player.PlayerCamera;
        bool hit=Physics.SphereCast(camera.transform.position,.28f,camera.transform.forward,out RaycastHit ray,5.5f,~0,QueryTriggerInteraction.Collide);
        var reader=hit?ray.collider.GetComponentInParent<OfficeDeskStation>():null;
        Check(reader!=null,"desk papers are reached by the actual interaction ray / "+voice);
        yield return Shot("60-desk-"+voice+"-"+suffix);
        if(reader==null)yield break;
        string before=JsonUtility.ToJson(state.Run.ExportSave());reader.Interact(player);yield return null;yield return new WaitForEndOfFrame();
        Check(ui.IsDeskReading&&!player.ControlsEnabled,"desk paper opens its own readonly inventory instead of the card hand");CheckTextLayout("desk paper reader");
        LocalizationManager.ToggleLanguage();yield return null;CheckTextLayout("translated desk paper reader");LocalizationManager.ToggleLanguage();yield return null;
        yield return Shot("61-desk-read-"+voice+"-"+suffix);Click("Continue feedback");yield return null;
        Check(player.ControlsEnabled&&JsonUtility.ToJson(state.Run.ExportSave())==before,"reading and translating a physical desk changes no letter, card or resource");
    }
    private IEnumerator InspectDeliveredDesk(int source,string label)
    {
        var r=state.Run;string before=JsonUtility.ToJson(r.ExportSave());
        FindObjectOfType<NarrativeNotebook>().Close();yield return null;
        var scene=FindObjectOfType<OfficeScenography>();var m=r.MessageFrom(source);
        Check(scene.IncomingPieces(1-source)==((m.PublicProgress&1)+((m.PublicProgress&2)>>1)),"mid-delivery tray shows only received pieces / "+label);
        Check(scene.TaskBands==r.CurrentTaskCount,"task band follows the live assignment / "+label);
        if(m.Assumed)Check(scene.PencilVisible(1-source)&&!scene.PencilCrossed(1-source),"an uncorrected promise stays pencilled at its actual recipient");
        yield return ReadDesk(1-source,label);
        Check(JsonUtility.ToJson(r.ExportSave())==before,"inspecting an unfinished delivery cannot complete it");
        yield return DeckOpen(source);
    }
    private IEnumerator ProbeOfficeScene(int phase)
    {
        yield return null;yield return new WaitForEndOfFrame();
        var scene=FindObjectOfType<OfficeScenography>();var r=state.Run;var view=FindObjectOfType<ExhibitionHUD>();
        Check(scene!=null&&scene.Visible,"work case has two distinct physical work bays");
        Check(scene.BorrowedChairVisible==r.StoryAtDesk&&scene.ClutterVisible!=r.StoryAtDesk,"cleared desk and borrowed chair match the actual meeting location");
        Check(scene.ContactsVisible==(r.StoryAt(1)==StoryBeat.ContactSheet||r.CurrentStory==StoryBeat.DirectInvite),"contact papers appear only after the corresponding event");
        Check(scene.OriginalVisible==(r.StoryAt(1)==StoryBeat.DatedNotice||r.CurrentStory==StoryBeat.PostedPlan),"dated original follows the actual paper trail");
        Check(scene.PhoneLifted==(r.CurrentStory==StoryBeat.DirectInvite),"telephone comes off its cradle only for the direct call");
        Check(scene.CordConnected,"both telephone cord endpoints remain attached after the receiver moves");
        Check(scene.TaskBands==r.CurrentTaskCount,"red task bands cannot silently reassign a handed-back list");
        for(int voice=0;voice<2;voice++)
        {
            var m=r.MessageFrom(1-voice);int bits=m==null?0:m.PublicProgress;int pieces=(bits&1)+((bits&2)>>1);
            Check(scene.IncomingPieces(voice)==pieces,"only actually received public pieces enter desk tray "+voice);
            var sent=r.MessageFrom(voice);Check(scene.WrittenVisible(voice)==(sent!=null&&sent.Turn==4),"paper reverse appears only for an actual written reply "+voice);
            bool corrected=false;foreach(var e in r.Correspondence)if(e.Source==1-voice&&e.CorrectedAssumption)corrected=true;
            if(corrected&&(m==null||!m.Assumed))Check(scene.PencilVisible(voice)&&scene.PencilCrossed(voice),"the actual corrected promise keeps its crossed pencil note at recipient "+voice);
        }
        if(phase==3&&r.StoryAtDesk)Check(scene.PrintoutVisible&&scene.PrintoutCaption.Contains("CONFIRMED"),"shared desk ending keeps its own confirmed printout");
        if(phase==-1)
        {
            Check(view.QuietView&&view.WorldPanelsHidden,"office exploration starts with a clear view of the room");
            string before=JsonUtility.ToJson(r.ExportSave());view.ToggleWorldView();yield return null;
            Check(!view.QuietView&&!view.WorldPanelsHidden,"H control restores goals and meters");CheckTextLayout("expanded world HUD");
            view.ToggleWorldView();yield return null;Check(JsonUtility.ToJson(r.ExportSave())==before,"view control never changes game state");
        }
        bool folded=phase==3;if(folded){view.ToggleEndingOverlay();yield return null;}
        if(phase==3)
        {
            yield return SceneWalk(new Vector3(2.9f,.05f,7),blue.transform.position+Vector3.up,"behind the meeting table");
            yield return SceneWalk(new Vector3(2.9f,.05f,2.6f),blue.transform.position+Vector3.up,"between table and door frame");
        }
        yield return SceneWalk(new Vector3(0,.05f,-5),new Vector3(0,2.3f,5.5f),"entry panorama");
        yield return Shot("62-room-"+phase);CheckTextLayout("scene view controls");
        if(phase>=0)
        {yield return ReadDesk(0,phase.ToString());yield return ReadDesk(1,phase.ToString());yield return SceneWalk(new Vector3(0,.05f,-3),Vector3.forward*4,"front cross aisle");}
        if(folded){view.ToggleEndingOverlay();yield return null;}
    }
    private IEnumerator RunOfficeTour()
    {
        string before=JsonUtility.ToJson(state.Run.ExportSave());
        yield return SceneWalk(new Vector3(-3.3f,.05f,1.8f),red.transform.position+Vector3.up*1.8f,"door 01");CheckSight(red,"new room / door 01");
        yield return SceneWalk(new Vector3(3.3f,.05f,1.8f),blue.transform.position+Vector3.up*1.8f,"door 02");CheckSight(blue,"new room / door 02");
        yield return SceneWalk(new Vector3(0,.05f,9.5f),exit.transform.position+Vector3.up*1.8f,"door 03");CheckSight(exit,"new room / door 03");
        yield return SceneWalk(new Vector3(3.3f,.05f,1.8f),blue.transform.position+Vector3.up,"return aisle");
        yield return SceneWalk(new Vector3(0,.05f,-3),Vector3.forward*4,"bench cross aisle");
        var bench=FindObjectOfType<RestStation>();yield return SceneWalk(bench.transform.position+new Vector3(0,.05f,-1.25f),bench.transform.position+Vector3.up,"bench 00");
        Physics.SyncTransforms();bool restHit=Physics.SphereCast(player.PlayerCamera.transform.position,.28f,player.PlayerCamera.transform.forward,out RaycastHit restRay,5.5f,~0,QueryTriggerInteraction.Collide);
        Check(restHit&&restRay.collider.GetComponentInParent<RestStation>()==bench,"new props preserve the bench interaction ray");
        yield return SceneWalk(new Vector3(-3.8f,.05f,-2.6f),red.transform.position+Vector3.up,"around the bench end");
        yield return SceneWalk(new Vector3(-3.8f,.05f,1.8f),red.transform.position+Vector3.up,"left work bay approach");
        yield return ReadDesk(0,"tour");yield return ReadDesk(1,"tour");
        var scene=FindObjectOfType<OfficeScenography>();
        yield return Approach(scene.DeskPosition(1)+new Vector3(0,.05f,0),scene.DeskPosition(1)+Vector3.up, .65f);
        Check(Vector2.Distance(new Vector2(player.transform.position.x,player.transform.position.z),new Vector2(scene.DeskPosition(1).x,scene.DeskPosition(1).z))>.7f,"solid desk stops the character instead of allowing a walk through the tabletop");
        yield return SceneWalk(new Vector3(8.55f,.05f,1.55f),scene.DeskPosition(1)+Vector3.up,"clear space in front of desk");
        yield return SceneWalk(new Vector3(-6.9f,.05f,-2.7f),new Vector3(-9.4f,2.5f,1.6f),"workplan");
        var station=FindObjectOfType<WorkplanStation>();Physics.SyncTransforms();bool boardHit=Physics.SphereCast(player.PlayerCamera.transform.position,.28f,player.PlayerCamera.transform.forward,out RaycastHit boardRay,5.5f,~0,QueryTriggerInteraction.Collide);
        Check(boardHit&&boardRay.collider.GetComponentInParent<WorkplanStation>()==station,"rescaled workplan stays readable through the actual ray");yield return Shot("63-workplan-framing");
        Check(JsonUtility.ToJson(state.Run.ExportSave())==before,"walking and inspecting the room cannot manufacture a story event");
        var home=new RelationshipRun(CaseId.Home);state.RestoreRun(home);yield return null;Check(!scene.Visible,"switching to family case removes all office colliders and props");
        state.RestoreRun(RelationshipRun.DeckCase());yield return null;Check(scene.Visible&&!scene.BorrowedChairVisible&&!scene.PhoneLifted&&scene.IncomingPieces(0)==0&&scene.IncomingPieces(1)==0,"new game clears physical history, borrowed chair and off-hook telephone");
        File.WriteAllLines(Path.Combine(output,"checks.txt"),checks);bool ok=checks.TrueForAll(s=>s.StartsWith("PASS"));Debug.Log("DEMO_VALIDATION / "+(ok?"PASS":"FAIL"));yield return new WaitForSecondsRealtime(.3f);Application.Quit(ok?0:2);
    }
}
