using System.Collections;
using UnityEngine;

public partial class DemoValidation
{
    private void CheckPaperTrace(int voice)
    {
        var r=state.Run;var room=FindObjectOfType<OfficeScenography>();var m=r.MessageFrom(1-voice);
        if(OfficeWorkProbe)CheckWorkingState(voice);
        if(OfficeReplyProbe)CheckReplyView(voice);
        if(OfficeOwnAnswerProbe)CheckOwnAnswerView(voice);
        int arrivals=0;bool quoted=false;
        foreach(var e in r.Correspondence)if(m!=null&&e.MessageId==m.Id&&e.Packet&&(e.PublicAfter&~e.PublicBefore)!=0)
        {arrivals++;if(e.Combo==DispatchCombo.CheckedQuote)quoted=true;}
        Check(room.OriginalClipVisible(voice)==(m!=null&&m.PublicProgress==3&&quoted&&arrivals==1),"one original binder needs a checked quote that really delivered both items");
        Check(room.SplitClipsVisible(voice)==(arrivals>1),"separate clips need separate actual arrivals, not a pacing preset");
        Check(room.OpenCornerVisible(voice)==(m!=null&&m.PublicProgress>0&&m.PublicProgress<3),"open paper corner follows the actual incomplete item");
        Check(room.OwnerTabVisible(voice)==(m!=null&&m.TaskHandedOff),"the owner's next-edit tab appears only after actual handoff");
        var old=OfficePaperTrace.Earlier(r,voice);
        Check(room.EarlierPaperVisible(voice)==old.HasPaper,"previous pocket is empty until this person has an earlier incoming page");
        if(old.HasPaper)
        {
            int bits=old.Message.PublicProgress;
            Check(room.EarlierPaperPieces(voice)==((bits&1)+((bits&2)>>1))&&room.EarlierPaperCaption(voice)==old.Caption,"earlier pocket reconstructs only that trip's actual items and handling");
            Check(room.Describe(voice).Contains(old.Memory(voice)),"the readable desk retains the same earlier handling as its physical pocket");
            Check(old.Message.Phase<r.Phase,"earlier paper cannot stand in for this scene's receipt");
        }
    }
    private IEnumerator ProbeActualAside(int voice,DeskReaction flags)
    {
        var r=state.Run;var view=FindObjectOfType<OfficeAsideView>();var trace=OfficePaperTrace.Current(r,voice);
        var expected=OfficeAsideText.Kind(flags,trace);if(r.Ended||expected==OfficeAsideKind.None)yield break;
        yield return null;
        Check(view.Visible&&view.Voice==voice&&view.Kind==expected,"actual visible desk gesture carries this person's matching short remark / kind="+view.Kind+" expected="+expected+" voice="+view.Voice+" time="+view.Elapsed+" gaze="+FindObjectOfType<OfficeScenography>().CanPresentDesk(voice)+" controls="+player.ControlsEnabled);
        string before=JsonUtility.ToJson(r.ExportSave());int count=view.ShownCount;
        CheckTextLayout("actual desk aside");LocalizationManager.ToggleLanguage();yield return null;
        Check(view.Context!=null&&view.Context.Kind==expected&&view.Context.Voice==voice&&view.Words==OfficeContextualAsideText.Words(view.Context),"language switch keeps the same captured remark, history and speaker");CheckTextLayout("translated actual aside");
        if(OfficeWorkProbe)yield return ProbeWorkingAside(view,voice);
        LocalizationManager.ToggleLanguage();yield return null;
        var hud=FindObjectOfType<ExhibitionHUD>();hud.SetPaused(true);yield return null;float paused=view.Elapsed;
        yield return new WaitForSecondsRealtime(.08f);
        Check(view.Elapsed==paused&&!view.Visible,"pause hides the aside and freezes its reading time");hud.SetPaused(false);yield return null;
        Check(view.ShownCount==count&&JsonUtility.ToJson(r.ExportSave())==before,"aside translation and pause consume no card, attempt, confirmation or resource");
    }
    private IEnumerator ProbeAsideTypesetting()
    {
        if(OfficeWorkProbe){yield return ProbeContextTypesetting();if(OfficeReplyProbe)yield return ProbeReplyTypesetting();if(OfficeOwnAnswerProbe)yield return ProbeOwnAnswerTypesetting();yield break;}
        var view=FindObjectOfType<OfficeAsideView>();var panel=view.GetComponent<CanvasGroup>();var label=GameObject.Find("Office aside words").GetComponent<ExhibitionText>();
        string saved=JsonUtility.ToJson(state.Run.ExportSave());int count=view.ShownCount;
        // A rendering catalogue, not a fabricated event in the journey.
        for(int language=0;language<2;language++)
        {
            for(int voice=0;voice<2;voice++)for(int k=1;k<=12;k++)
            {label.text=OfficeAsideText.Words((OfficeAsideKind)k,voice);panel.alpha=1;yield return null;CheckTextLayout("aside catalogue / "+voice+" / "+k);}
            LocalizationManager.ToggleLanguage();yield return null;
        }
        panel.alpha=0;view.Clear();
        Check(JsonUtility.ToJson(state.Run.ExportSave())==saved&&view.ShownCount==count,"bilingual typesetting catalogue cannot create any received paper or spoken remark");
    }
    private IEnumerator RunPaperTraceProbe()
    {
        detailed=true;bool split=scenario.Contains("split");yield return RestAtBench(0);yield return DeckTalk(0,0,split?1:0);yield return DeckOpen(0);
        var view=FindObjectOfType<OfficeAsideView>();int count=view.ShownCount;
        if(!state.Run.MessageFrom(0).SourceChecked)yield return ComposePacket(DispatchFragment.None,DispatchFragment.None,DispatchTool.Check,"80-source-only");
        Check(state.Run.MessageFrom(0).SourceChecked&&state.Run.DeckStock(DispatchTool.Check)==0&&view.ShownCount==count,"actually checking the source spends its card without producing a recipient's remark or receipt");
        if(split)
        {
            yield return ComposePacket(DispatchFragment.Fact,DispatchFragment.None,DispatchTool.None,"80-rejected");yield return InspectDeliveredDesk(0,"rejected");
            Check(state.Run.MessageFrom(0).PublicProgress==0,"focused rejection never creates an incoming item");
            yield return ComposePacket(DispatchFragment.Request,DispatchFragment.None,DispatchTool.Pause,"81-held");yield return InspectDeliveredDesk(0,"held");
            Check(FindObjectOfType<OfficeScenography>().OpenCornerVisible(1),"first arrival leaves a physically open corner");
            yield return ComposePacket(DispatchFragment.Fact,DispatchFragment.None,DispatchTool.Reframe,"82-joined");yield return InspectDeliveredDesk(0,"joined");
            Check(FindObjectOfType<OfficeScenography>().SplitClipsVisible(1)&&!FindObjectOfType<OfficeScenography>().OpenCornerVisible(1),"supplement closes the open corner and leaves the two-arrival clips");
        }
        else
        {
            yield return ComposePacket(DispatchFragment.Request,DispatchFragment.Fact,DispatchTool.Quote,"82-original");yield return InspectDeliveredDesk(0,"original");
            Check(FindObjectOfType<OfficeScenography>().OriginalClipVisible(1),"actual checked original closes its single binder");
        }
        FindObjectOfType<NarrativeNotebook>().Close();yield return null;
        // A restored run reconstructs the objects directly and clears the transient line.
        RelationshipRun restored;Check(RelationshipRun.TryRestoreSave(state.Run.ExportSave(),out restored),"paper lifecycle probe restores the real received record");
        state.RestoreRun(restored);yield return null;yield return new WaitForEndOfFrame();
        Check(!view.Visible&&view.ShownCount==0&&FindObjectOfType<OfficeScenography>().DeskMotionSettled,"restoring this record makes no new desk gesture or character remark");
        CheckPaperTrace(1);yield return FinishClosingProbe();
    }
}
