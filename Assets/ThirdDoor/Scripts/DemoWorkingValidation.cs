using System.Collections;
using UnityEngine;

public partial class DemoValidation
{
    private void CheckWorkingState(int voice)
    {
        var r=state.Run;var room=FindObjectOfType<OfficeScenography>();var fang=r.MessageFrom(1);var chuan=r.MessageFrom(0);
        Check(room.CupCornerCleared==(fang!=null&&fang.PublicProgress==3&&!fang.Assumed&&!fang.TaskActive),"Fang clears the cup corner only for actual full unassigned incoming paper");
        Check(room.LampAtList==(chuan!=null&&(chuan.TaskActive||chuan.PublicProgress>0&&chuan.PublicProgress<3)),"Chuan's lamp follows an actual partial page or active assigned list");
        if(voice==0&&room.CupCornerCleared&&room.WorkingPropAtTarget(0))
        {
            Renderer cupBody=null;Collider deskTop=null;
            foreach(var mesh in FindObjectsOfType<Renderer>())if(mesh.name=="Fang / coffee cup"){cupBody=mesh;break;}
            if(cupBody!=null)foreach(var collider in cupBody.transform.parent.parent.GetComponentsInChildren<Collider>())if(collider.name=="Desk / top"){deskTop=collider;break;}
            Check(cupBody!=null&&deskTop!=null,"geometry probe locates the actual cup renderer and its own tabletop collider");
            if(cupBody!=null&&deskTop!=null)
            {
                var body=cupBody.bounds;var desk=deskTop.bounds;
                Check(Mathf.Abs(body.min.y-desk.max.y)<.008f&&body.min.x>=desk.min.x&&body.max.x<=desk.max.x&&body.min.z>=desk.min.z&&body.max.z<=desk.max.z,"cleared cup rests on the real tabletop and stays inside its edges");
            }
        }
    }
    private IEnumerator ProbeWorkingAside(OfficeAsideView view,int voice)
    {
        var r=state.Run;var c=view.Context;var m=r.MessageFrom(1-voice);var previous=OfficePaperTrace.Earlier(r,voice);
        Check(c.Phase==m.Phase&&c.Story==(StoryBeat)m.Story&&c.AtDesk==m.AtDesk&&c.Bits==m.PublicProgress,"remark captures the actual incoming envelope's scene, place and received items");
        if(OfficeReplyProbe)Check(c.OwnReply==(r.MessageFrom(voice)==null?ReplyTurn.Legacy:(ReplyTurn)r.MessageFrom(voice).Turn),"remark captures this speaker's actual frozen reply context");
        if(OfficeOwnAnswerProbe)Check(c.OwnAnswer==(OfficeOwnAnswerRecord.Capture(r,voice)?.Kind??OfficeOwnAnswerKind.None),"remark captures this person's actual own-answer method");
        Check(c.PriorSplit==(previous.HasPaper&&previous.Split)&&c.PriorQuoted==(previous.HasPaper&&previous.Quoted&&!previous.Split&&previous.Bits==3),"a remembered method belongs to this recipient's previous real paper");
        string before=JsonUtility.ToJson(r.ExportSave());var hud=FindObjectOfType<ExhibitionHUD>();bool quiet=hud.QuietView;
        if(quiet)hud.ToggleWorldView();yield return null;
        var resources=GameObject.Find("Exhibition / Graphic system").transform.Find("Relationship resources").gameObject;
        Check(view.WantsVisible&&!resources.activeSelf,"visible character words take precedence over the expanded resource readout");
        if(quiet)hud.ToggleWorldView();yield return null;
        Check(ReferenceEquals(view.Context,c)&&JsonUtility.ToJson(r.ExportSave())==before,"view controls preserve the captured context and the entire run");
        if(c.Kind==OfficeAsideKind.Original&&c.PriorSplit)Check(view.Words.Contains(NarrativeText.L("上趟","last trip")),"switching from two arrivals to original words is acknowledged locally");
        if(c.Kind==OfficeAsideKind.Joined&&c.PriorQuoted)Check(view.Words.Contains(NarrativeText.L("上趟","Last trip")),"switching from original words to separate arrivals is acknowledged locally");
        if(c.AtDesk&&c.Phase>0&&(c.Kind==OfficeAsideKind.Paired||c.Kind==OfficeAsideKind.Reply)&&!c.PriorCorrected)
            Check(!view.Words.Contains("Room B")&&!view.Words.Contains("B 室"),"later copying strategies cannot move the actual desk meeting back to Room B");
    }
    private IEnumerator ProbeContextTypesetting()
    {
        var view=FindObjectOfType<OfficeAsideView>();var panel=view.GetComponent<CanvasGroup>();var label=GameObject.Find("Office aside words").GetComponent<ExhibitionText>();
        string saved=JsonUtility.ToJson(state.Run.ExportSave());int count=view.ShownCount;
        for(int language=0;language<2;language++)
        {
            for(int beat=1;beat<=11;beat++)for(int voice=0;voice<2;voice++)for(int k=1;k<=12;k++)
            {
                var story=(StoryBeat)beat;int phase=beat==1?0:beat<=6?1:2;
                bool desk=story==StoryBeat.DeskReview||story==StoryBeat.HeldMinute;
                var c=new OfficeAsideContext((OfficeAsideKind)k,voice,phase,story,desk,k==(int)OfficeAsideKind.Half?2:3);
                label.text=OfficeContextualAsideText.Words(c);panel.alpha=1;yield return null;CheckTextLayout("context typesetting / "+beat+" / "+voice+" / "+k);
            }
            foreach(bool desk in new[]{false,true})foreach(bool quoted in new[]{false,true})foreach(var kind in new[]{OfficeAsideKind.Half,OfficeAsideKind.Joined,OfficeAsideKind.Original,OfficeAsideKind.Returned,OfficeAsideKind.Paired})
            {
                var c=new OfficeAsideContext(kind,1,2,StoryBeat.PostedPlan,desk,kind==OfficeAsideKind.Half?1:3,!quoted,quoted,true,kind==OfficeAsideKind.Paired);
                label.text=OfficeContextualAsideText.Words(c);panel.alpha=1;yield return null;CheckTextLayout("remembered method typesetting");
            }
            LocalizationManager.ToggleLanguage();yield return null;
        }
        panel.alpha=0;view.Clear();Check(JsonUtility.ToJson(state.Run.ExportSave())==saved&&view.ShownCount==count,"context rendering catalogue creates no actual conversation or desk history");
    }
}
