using System.Collections;
using UnityEngine;

public partial class DemoValidation
{
    private void CheckReplyView(int voice)
    {
        var r=state.Run;var room=FindObjectOfType<OfficeScenography>();var m=r.MessageFrom(voice);
        bool shown=m!=null&&m.Turn>=2;
        Check(room.ReplyDocketVisible(voice)==shown,"reply docket requires a reply actually heard from its author / "+voice);
        if(!shown)return;
        int known=m.Turn==2?1:m.Turn==3?2:m.Turn==4?3:0;
        var incoming=r.MessageFrom(1-voice);int later=m.Turn==5?(incoming!=null&&!incoming.Assumed&&incoming.PublicProgress==3?3:0):incoming==null?0:incoming.PublicProgress&~known;
        Check(room.ReplyWindowBits(voice)==known,"physical reply windows keep the information at the actual reply, not today's incoming total");
        Check(room.ReplyQuestionVisible(voice)==(m.Turn==5)&&room.ReplyAddendumVisible(voice)==(later!=0),"pencil question and later supplement remain distinct from the frozen reply");
        if(m.Turn==5)Check(room.ReplyQuestionHeight(voice)>.025f,"pencilled question has a readable world-space glyph, independent of the paper thickness");
        if(later!=0)Check(room.ReplyLeafClearsDesk(voice),"later leaf and its caption clear the actual tabletop instead of clipping through its edge");
        Check(room.ReplyDocketCaption(voice)==(m.Turn==2?"FACT ONLY":m.Turn==3?"PROPOSAL ONLY":m.Turn==4?"BOTH ITEMS":"PENCIL QUESTION"),"the docket cannot turn an early answer into a complete reply");
    }
    private IEnumerator ProbeReplyReading(int voice,string suffix)
    {
        var r=state.Run;var m=r.MessageFrom(voice);bool available=m!=null&&m.Turn>=2;
        Check(ui.CanFlipDesk==available&&!ui.DeskReverse,"desk opens on received items and exposes only an actually authored reply");
        if(!available)yield break;
        string save=JsonUtility.ToJson(r.ExportSave());int motions=FindObjectOfType<OfficeScenography>().ReactionsPlayed;
        Click("Flip desk reply");yield return null;
        Check(ui.IsDeskReading&&ui.DeskReverse&&!player.ControlsEnabled,"actual flip button keeps the same read-only desk open");
        foreach(var part in new[]{DispatchFragment.Fact,DispatchFragment.Request})
            Check(ui.DeskReadingLine.Contains(StoryCaseText.Fragment(m.Story,m.AtDesk,m.Source,part,DispatchTool.None,m.Turn)),"reverse quotes this author's stamped public words / "+part);
        if(m.Story==(int)StoryBeat.ContactSheet&&voice==1&&m.Turn==3)
            Check(ui.DeskReadingNotes.Contains(NarrativeText.L("你带来的联系人栏","contact field on your incoming copy")),"Chuan's own published contact is distinguished from the courier's incomplete incoming copy");
        CheckTextLayout("reply reverse");yield return Shot("83-reply-read-"+voice+"-"+suffix);
        LocalizationManager.ToggleLanguage();yield return null;Check(ui.DeskReverse,"translation keeps the chosen side of the reply paper");CheckTextLayout("translated reply reverse");
        LocalizationManager.ToggleLanguage();yield return null;
        var hud=FindObjectOfType<ExhibitionHUD>();hud.SetPaused(true);yield return null;ui.FlipDesk();Check(ui.DeskReverse,"pause blocks flipping a hidden desk");hud.SetPaused(false);yield return null;
        Click("Flip desk reply");yield return null;
        Check(!ui.DeskReverse&&ui.DeskReadingLine==FindObjectOfType<OfficeScenography>().Describe(voice),"flipping back restores the actual received side");
        Check(JsonUtility.ToJson(r.ExportSave())==save&&FindObjectOfType<OfficeScenography>().ReactionsPlayed==motions,"reply reading, translation and pause cannot send, confirm, consume or replay anything");
    }
    private IEnumerator ProbeReplyTypesetting()
    {
        var view=FindObjectOfType<OfficeAsideView>();var panel=view.GetComponent<CanvasGroup>();var words=GameObject.Find("Office aside words").GetComponent<ExhibitionText>();
        string save=JsonUtility.ToJson(state.Run.ExportSave());
        for(int language=0;language<2;language++)
        {
            for(int phase=0;phase<3;phase++)for(int voice=0;voice<2;voice++)foreach(var turn in new[]{ReplyTurn.Fact,ReplyTurn.Proposal,ReplyTurn.Pencilled})
                foreach(var kind in new[]{OfficeAsideKind.EarlyReply,OfficeAsideKind.Joined,OfficeAsideKind.Corrected})
                {words.text=OfficeContextualAsideText.Words(new OfficeAsideContext(kind,voice,phase,phase==0?StoryBeat.FirstPlan:StoryBeat.DeskReview,phase>0,3,ownReply:turn));panel.alpha=1;yield return null;CheckTextLayout("reply reaction typesetting");}
            LocalizationManager.ToggleLanguage();yield return null;
        }
        view.Clear();panel.alpha=0;Check(JsonUtility.ToJson(state.Run.ExportSave())==save,"108 rendering samples do not create any reply or confirmation");
    }
}
