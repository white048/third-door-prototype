using System.Collections;
using UnityEngine;

public partial class DemoValidation
{
    private void CheckAftermathState(int phase)
    {
        var room=FindObjectOfType<OfficeScenography>();var r=state.Run;bool assumed=false;for(int v=0;v<2;v++){var m=r.MessageFrom(v);assumed|=m!=null&&m.Assumed;}
        Check(room.AftermathVisible==(r.Phase>0||assumed),"the large notice needs an actual later scene or provisional promise");
        if(assumed)Check(room.AftermathHeading=="IN PENCIL","an active new guarantee cannot keep an old crossed-out headline");
        if(r.Phase==0&&assumed)Check(!room.ReadAftermath().Contains("ROOM B")&&!room.ReadAftermath().Contains("B 会议室"),"first-scene promise notice cannot reveal the later room");
        if(r.CurrentStory==StoryBeat.PostedPlan)Check(room.AftermathKind==OfficeAftermathKind.Notice&&room.AftermathHeading==(r.StoryAtDesk?"CHUAN'S DESK":"ROOM B"),"posted notice retains the real meeting place across strategy changes");
        if(r.CurrentStory==StoryBeat.DeskReview)Check(room.AftermathKind==OfficeAftermathKind.Desk&&room.AftermathHeading=="REVIEW HERE","the moved review has a large desk notice");
        if(r.CurrentStory==StoryBeat.ContactSheet||r.CurrentStory==StoryBeat.DirectInvite)Check(room.AftermathKind==OfficeAftermathKind.Contact,"actual handoff events leave a contact register");
        bool known=false;foreach(var m in r.Messages){if(m.Source==1&&(m.Story==(int)StoryBeat.ContactSheet||m.Story==(int)StoryBeat.DirectInvite))known=true;if(m.Source==0&&((m.Story==(int)StoryBeat.ContactSheet&&(m.PublicProgress&1)!=0)||(m.Story==(int)StoryBeat.DirectInvite&&(m.PublicProgress&2)!=0)))known=true;}
        bool related=r.StoryAt(1)==StoryBeat.ContactSheet||r.CurrentStory==StoryBeat.DirectInvite;
        Check(room.ContactFacingNew==(related&&known),"Chuan's front card needs a real received name or his own published new copy");
        Check(room.PenSetAside==(r.Ended?OfficeClosingText.PenAway(r):r.Phase==2&&r.HearingRoom(1,r.MessageFrom(0))==2),"Chuan's pen follows the live hearing window or actual closing state");
        if(r.StoryAtDesk&&r.Phase>0)Check(room.ReadAftermath().Contains(NarrativeText.L("何川工位","Chuan's desk")),"later actions cannot silently move the desk review back to room B");
        for(int v=0;v<2;v++)Check(room.DoorCaption(v).Contains("CONFIRMED")== (r.Phase==2&&(v==0?r.RedConsents:r.BlueConsents)),"door note never confirms the other person's part / "+v);
    }
    private IEnumerator ProbeEarlyAftermath(int phase,int lead)
    {
        yield return null;yield return new WaitForEndOfFrame();CheckAftermathState(phase);
        if(phase==1&&state.Run.CurrentStory==StoryBeat.ContactSheet)
        {
            var room=FindObjectOfType<OfficeScenography>();Check(room.ContactFacingNew==(lead==1),"before new delivery the contact card reflects which person actually spoke first");
            string save=JsonUtility.ToJson(state.Run.ExportSave());yield return ReadDesk(1,"contact-before-delivery");Check(JsonUtility.ToJson(state.Run.ExportSave())==save,"seeing the old or own-copy contact card cannot deliver a name");
        }
    }
    private IEnumerator ReadAftermathNotice(int phase)
    {
        var room=FindObjectOfType<OfficeScenography>();
        yield return SceneWalk(new Vector3(-5.2f,.05f,1.5f),room.AftermathPosition,"red screen notice");Physics.SyncTransforms();
        var camera=player.PlayerCamera;bool hit=Physics.SphereCast(camera.transform.position,.28f,camera.transform.forward,out RaycastHit ray,5.5f,~0,QueryTriggerInteraction.Collide);
        var notice=hit?ray.collider.GetComponentInParent<OfficeAftermathStation>():null;Check(notice!=null,"large aftermath notice has a real unobstructed reading ray");yield return Shot("80-aftermath-"+phase);
        if(notice==null)yield break;string save=JsonUtility.ToJson(state.Run.ExportSave());notice.Interact(player);yield return null;yield return new WaitForEndOfFrame();
        Check(ui.IsDeskReading&&!player.ControlsEnabled,"notice opens a readable public sheet");CheckTextLayout("aftermath notice");LocalizationManager.ToggleLanguage();yield return null;CheckTextLayout("translated aftermath notice");LocalizationManager.ToggleLanguage();yield return null;
        yield return Shot("81-aftermath-read-"+phase);Click("Continue feedback");yield return null;
        Check(player.ControlsEnabled&&JsonUtility.ToJson(state.Run.ExportSave())==save,"notice reading cannot deliver words, sign a plan or change a resource");
    }
}
