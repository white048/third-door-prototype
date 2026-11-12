using System.Collections;
using UnityEngine;

public partial class DemoValidation
{
    private void CheckOwnAnswerView(int voice)
    {
        var r=state.Run;var room=FindObjectOfType<OfficeScenography>();var record=OfficeOwnAnswerRecord.Capture(r,voice);
        bool consent=r.Phase==2&&(voice==0?r.RedConsents:r.BlueConsents);
        Check(room.LiveOwnMark(voice)==consent,"live own-page ink requires this person's actual consent, not delivered items or an ending / "+voice);
        Check(room.OwnPageVisible(voice)==(record!=null),"own page also exists for the first speaker whose earlier reply board is absent");
        if(record==null)return;
        Check(room.OwnCaptionHeight(voice)>.012f,"own-page caption retains a readable world size independent of its paper thickness");
        if(record.HasAnswer)Check(record.ProofIndex>=0,"own answer has an actual conversation or correspondence witness");
        if(record.Kind==OfficeOwnAnswerKind.WithHandoff)
        {var e=r.Correspondence[record.ProofIndex];Check(e.Packet&&e.Tool==DispatchTool.Handoff&&e.ConsentRenewed&&1-e.Source==voice,"handoff signature belongs to the recipient actually asked in the proof");}
        if(record.Kind==OfficeOwnAnswerKind.AskedAgain)
        {var e=r.Correspondence[record.ProofIndex];Check(!e.Packet&&e.Action==MessageAction.Reconfirm&&e.ConsentRenewed&&e.Source==voice,"later confirmation quotes this person's real separate question");}
        if(record.Kind==OfficeOwnAnswerKind.Spoken)
        {var h=r.History[record.ProofIndex];Check(h.Phase==2&&h.Voice==voice&&h.VoiceConsentsAfter,"direct answer keeps its own actual conversation witness");}
        if(r.Ended&&record.Kind==OfficeOwnAnswerKind.Waiting)Check(!room.OwnPageCaption(voice).Contains("ASK ME"),"a closed unsigned page keeps its blank box without a live request");
    }
    private IEnumerator ProbeOwnAnswerReading(int voice,string suffix)
    {
        var r=state.Run;var record=OfficeOwnAnswerRecord.Capture(r,voice);bool available=record!=null&&record.HasAnswer;
        Check(ui.CanReadOwnAnswer==available&&!ui.DeskOwnAnswer,"an own-answer reader requires an actual answer witness, never an empty signing line");
        if(!available)yield break;
        string save=JsonUtility.ToJson(r.ExportSave());string before=ui.DeskReadingLine;
        int played=FindObjectOfType<OfficeScenography>().ReactionsPlayed;
        Click("Read own answer");yield return null;
        Check(ui.IsDeskReading&&ui.DeskOwnAnswer&&ui.DeskReadingLine==record.Words&&ui.DeskReadingNotes==record.Notes,"actual own-answer button opens the correct separately dated page");
        CheckTextLayout("own answer page");yield return Shot("90-own-answer-"+voice+"-"+suffix);
        LocalizationManager.ToggleLanguage();yield return null;Check(ui.DeskOwnAnswer&&ui.DeskReadingLine==record.Words,"translation preserves the own-answer page and its captured method");CheckTextLayout("translated own answer page");LocalizationManager.ToggleLanguage();yield return null;
        var hud=FindObjectOfType<ExhibitionHUD>();hud.SetPaused(true);yield return null;ui.ToggleOwnAnswer();Check(ui.DeskOwnAnswer,"pause prevents activating the hidden own-answer button");hud.SetPaused(false);yield return null;
        Click("Read own answer");yield return null;
        Check(!ui.DeskOwnAnswer&&ui.DeskReadingLine==before,"closing the own-answer page returns to the paper previously being read");
        if(ui.CanFlipDesk)
        {
            Click("Flip desk reply");yield return null;string reverse=ui.DeskReadingLine;
            Click("Read own answer");yield return null;Click("Read own answer");yield return null;
            Check(ui.DeskReverse&&ui.DeskReadingLine==reverse,"the later answer does not overwrite an earlier reply or its selected side");Click("Flip desk reply");yield return null;
        }
        Check(JsonUtility.ToJson(r.ExportSave())==save&&FindObjectOfType<OfficeScenography>().ReactionsPlayed==played,"reading the own answer cannot ask again, consume resources or replay a signature");
    }
    private IEnumerator ProbeOwnAnswerTypesetting()
    {
        var view=FindObjectOfType<OfficeAsideView>();var panel=view.GetComponent<CanvasGroup>();var words=GameObject.Find("Office aside words").GetComponent<ExhibitionText>();string save=JsonUtility.ToJson(state.Run.ExportSave());
        for(int language=0;language<2;language++)
        {
            for(int voice=0;voice<2;voice++)foreach(var kind in new[]{OfficeOwnAnswerKind.Spoken,OfficeOwnAnswerKind.AskedAgain,OfficeOwnAnswerKind.WithHandoff,OfficeOwnAnswerKind.Restored,OfficeOwnAnswerKind.Withdrawn})foreach(bool desk in new[]{false,true})
            {words.text=OfficeContextualAsideText.Words(new OfficeAsideContext(OfficeAsideKind.OwnAnswer,voice,2,StoryBeat.HeldMinute,desk,3,ownAnswer:kind));panel.alpha=1;yield return null;CheckTextLayout("own-answer remark typesetting");}
            LocalizationManager.ToggleLanguage();yield return null;
        }
        panel.alpha=0;view.Clear();Check(JsonUtility.ToJson(state.Run.ExportSave())==save,"40 own-answer rendering samples do not invent a confirmation or a disclosure");
    }
}
