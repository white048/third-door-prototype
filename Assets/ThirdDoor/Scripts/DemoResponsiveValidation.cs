using System.Collections;
using UnityEngine;
using System.IO;

public partial class DemoValidation
{
    private IEnumerator ResponsiveAnswer(int voice,int option,ReplyTurn expected,bool partial)
    {
        string before=JsonUtility.ToJson(state.Run.ExportSave());
        Click(partial?"Hear recipient now":"Proof composed packet");yield return null;yield return new WaitForEndOfFrame();
        Check(ui.IsChoosing&&!NarrativeNotebook.Open&&!player.ControlsEnabled,"receipt hands input directly to this person's reply without another walk");
        Check(JsonUtility.ToJson(state.Run.ExportSave())==before,"opening the reply cannot spend resources, answer for them or change the draft model");
        Check(state.Run.ReplyAt(voice)==expected,"speaker sees only the words that have actually arrived: "+expected);
        CheckTextLayout("responsive dialogue");yield return Shot("45-reply-"+state.Run.Phase+"-"+voice);
        LocalizationManager.ToggleLanguage();yield return null;CheckTextLayout("translated responsive dialogue");LocalizationManager.ToggleLanguage();yield return null;
        int breath=state.Run.Capacity;int predicted=state.Run.Preview(voice,option)[0];
        Click("Option "+(option+1));yield return null;
        Check(state.Run.Capacity-breath==predicted,"reply choice pays its actual previewed cost");
        if(expected==ReplyTurn.Complete&&state.Run.Phase<2&&option==0&&!state.Run.History[state.Run.History.Count-1].UnderPressure)Check(state.Run.Capacity==breath,"carrying an already written reply saves the explanation step");
        Check(state.Run.MessageFrom(voice).Turn==(int)expected&&state.Run.History[state.Run.History.Count-1].Turn==(int)expected,"reply and conversation record freeze the same actual context");
        Check(ui.AwaitingContinue,"answer waits to be read");CheckTextLayout("responsive feedback");Click("Continue feedback");yield return null;
        if(OfficeReplyProbe)yield return ReadDesk(voice,"spoken-"+state.Run.Phase);
    }
    private IEnumerator ResponsiveHandoff(int source,bool card)
    {
        var r=state.Run;string before=JsonUtility.ToJson(r.ExportSave());int stock=r.DeckStock(DispatchTool.Handoff);int breath=r.Capacity;
        Click("Proof composed packet");yield return null;Check(FindObjectOfType<CorrespondenceFolio>().ProofOpen,"received list opens a full handoff proof");
        CheckTextLayout("received list proof");Click("Cancel dispatch proof");yield return null;
        Check(JsonUtility.ToJson(r.ExportSave())==before,"cancelled receipt action cannot hand back a task or consume a card");
        Click("Proof composed packet");yield return null;yield return Shot("46-task-proof-"+r.Phase);Click("Confirm dispatch proof");yield return null;
        Check(!r.CurrentTasks&&r.MessageFrom(source).TaskHandedOff,"receipt returns the actual delivered task");
        Check(card?r.DeckStock(DispatchTool.Handoff)==stock-1&&r.Capacity==breath:r.DeckStock(DispatchTool.Handoff)==stock&&r.Capacity==breath-1,"card and basic handoff keep their distinct real costs");
        CheckTextLayout("received list handed back");yield return Shot("46-task-returned-"+r.Phase);
    }
    private IEnumerator ResponsiveConfirm(int voice)
    {
        var r=state.Run;var folio=FindObjectOfType<CorrespondenceFolio>();string before=JsonUtility.ToJson(r.ExportSave());
        int events=r.Correspondence.Count,breath=r.Capacity;bool other=voice==0?r.BlueConsents:r.RedConsents;
        Click("Proof composed packet");yield return null;Check(folio.ProofOpen,"receipt opens the explicit remaining own-part question");
        Check(GameObject.Find("Proof actual words").GetComponent<ExhibitionText>().text.Contains(NarrativeText.L("现在可以确认吗","confirm your own part now")),"the question is written out before it is asked");
        LocalizationManager.ToggleLanguage();yield return null;CheckTextLayout("translated own-part proof");LocalizationManager.ToggleLanguage();yield return null;
        Click("Cancel dispatch proof");yield return null;Check(JsonUtility.ToJson(r.ExportSave())==before,"cancelled question gives no consent");
        Click("Proof composed packet");yield return null;yield return Shot("47-own-question");Click("Confirm dispatch proof");yield return null;
        Check((voice==0?r.RedConsents:r.BlueConsents)&&r.Capacity==breath-1&&r.Correspondence.Count==events+1,"asking this person records one answer and spends exactly one breath");
        Check((voice==0?r.BlueConsents:r.RedConsents)==other,"this answer never changes the other person's consent");
        string after=JsonUtility.ToJson(r.ExportSave());folio.ConfirmProof();Check(JsonUtility.ToJson(r.ExportSave())==after,"a stale confirmation cannot ask a second time");
        CheckTextLayout("own answer on receipt");yield return Shot("47-own-answer");
        if(OfficeOwnAnswerProbe)
        {
            FindObjectOfType<NarrativeNotebook>().Close();yield return null;yield return ReadDesk(voice,"confirmed-"+r.Phase);
            Check(OfficeOwnAnswerRecord.Capture(r,voice).Kind==OfficeOwnAnswerKind.AskedAgain,"separate own-part question is filed as this person's actual later answer");
            if(scenario.Contains("own-continue")&&!(r.RedConsents&&r.BlueConsents))
            {var probe=new GameObject("Own answer Continue probe").AddComponent<DemoOwnContinueValidation>();probe.Configure(output,checks,voice);yield return new WaitForSecondsRealtime(10);yield break;}
            yield return DeckOpen(1-voice);
        }
    }
    private IEnumerator RunResponsiveDemo()
    {
        detailed=true;var r=state.Run;Check(r.ResponsiveDeck&&r.ExportSave().Version==5,"production new game uses responsive dialogue and format five");
        int preset=scenario.Contains("room")||scenario.Contains("partial")||scenario.Contains("resume")?1:scenario.Contains("task")||scenario.Contains("uncarded")?2:0;
        int lead=scenario.Contains("reverse")?1:0,reply=1-lead;bool pencil=scenario.Contains("pencil-reply");
        bool changedApproach=scenario.Contains("room-turn");
        bool pacingSwitch=scenario.Contains("quote-turn"),quoteSwitch=scenario.Contains("room-quote");
        bool plain=scenario.Contains("basic");
        var expectedEnding=scenario.Contains("ending-plan")?RelationshipEnding.FalsePeace:scenario.Contains("ending-loop")?RelationshipEnding.Loop:scenario.Contains("ending-alliance")?RelationshipEnding.Alliance:RelationshipEnding.SharedTable;
        bool continuing=expectedEnding!=RelationshipEnding.SharedTable;
        for(int phase=0;phase<3;phase++)
        {
            int playPreset=changedApproach&&phase>0?2:preset;
            if(phase>0){if(pacingSwitch)playPreset=1;if(quoteSwitch)playPreset=0;}
            if(r.CanRest&&!(continuing&&phase==2))yield return RestAtBench(phase*2);
            int leadOption=pencil&&phase==0?1:phase==0||scenario.Contains("misorder")&&phase==1?0:lead==0?1:2;
            if(continuing&&phase==2)leadOption=0;
            if(phase==1&&expectedEnding==RelationshipEnding.FalsePeace)leadOption=0;
            if(phase==1&&expectedEnding==RelationshipEnding.Alliance)leadOption=2;
            yield return DeckTalk(lead,leadOption,preset);
            if(continuing&&phase==2&&r.CanRest)yield return RestAtBench(phase*2+1);
            if(OfficeAftermathProbe)yield return ProbeEarlyAftermath(phase,lead);
            Check(r.MessageFrom(lead).Turn==1,"first speaker does not know words not delivered yet");
            yield return DeckOpen(lead);var first=StoryFirst(lead);
            if(OfficeDraftProbe)Check(FindObjectOfType<DispatchComposer>().First==DispatchFragment.None
                &&FindObjectOfType<DispatchComposer>().Tool==DispatchTool.None&&FindObjectOfType<DispatchComposer>().DraftUndoCount==0,"a new scene's envelope starts without an old local draft or undo history");
            bool partial=(scenario.Contains("partial")&&phase==0)||(scenario.Contains("resume")&&phase==1)||(scenario.Contains("early-final")&&phase==2);
            bool contactGap=scenario.Contains("contact-gap")&&phase==1||scenario.Contains("handoff-own")&&phase==2;
            if(OfficeRecipientProbe&&(scenario.Contains("misorder")&&phase<2||scenario.Contains("coalesced")&&phase==0))yield return ProbeRecipientPushback(lead,first,phase);
            if(pencil&&(phase==0||scenario.Contains("repeat")&&phase==1))
            {
                if(phase==1)Check(FindObjectOfType<OfficeScenography>().PencilCrossed(reply),"the previous scene's crossed promise is already on this desk");
                yield return ComposePacket(DispatchFragment.Guess,DispatchFragment.None,DispatchTool.TakeOver,"48-pencil");
                if(OfficeSceneProbe)yield return InspectDeliveredDesk(lead,"pencil");
                if(scenario.Contains("repeat")&&phase==1)
                {
                    int promises=0;foreach(var e in r.Correspondence)if(e.Provisional)promises++;
                    Check(r.MessageFrom(lead).Assumed&&promises==2,"the second promise is an actual new provisional event, not a restored old note");
                    Check((FindObjectOfType<OfficeScenography>().LastReaction(reply)&DeskReaction.Pencil)!=0,"a new guarantee reacts even when the old pencil paper was already visible");
                    FindObjectOfType<NarrativeNotebook>().Close();yield return null;File.WriteAllLines(Path.Combine(output,"checks.txt"),checks);bool ok=checks.TrueForAll(s=>s.StartsWith("PASS"));Debug.Log("DEMO_VALIDATION / "+(ok?"PASS":"FAIL"));yield return new WaitForSecondsRealtime(.3f);Application.Quit(ok?0:2);yield break;
                }
                yield return ResponsiveAnswer(reply,0,ReplyTurn.Pencilled,true);yield return DeckOpen(lead);
                yield return ComposePacket(first,StoryOther(first),DispatchTool.Quote,"48-pencil-corrected");
                yield return ResponsiveHandoff(lead,false);
            }
            else if(plain)
            {
                if(!r.MessageFrom(lead).SourceChecked)yield return ComposePacket(DispatchFragment.None,DispatchFragment.None,DispatchTool.Check,"44-basic-source");
                yield return ComposePacket(first,StoryOther(first),DispatchTool.None,"44-basic-letter");
                if(!r.PublicPlanVerified(lead))yield return ComposePacket(StoryOther(first),DispatchFragment.None,DispatchTool.None,"44-basic-followup");
            }
            else if(playPreset==0)
            {
                if(!r.MessageFrom(lead).SourceChecked)yield return ComposePacket(DispatchFragment.None,DispatchFragment.None,DispatchTool.Check,"44-source");
                yield return ComposePacket(first,StoryOther(first),DispatchTool.Quote,"44-letter");
            }
            else if(playPreset==1)
            {
                if(!r.MessageFrom(lead).SourceChecked)yield return ComposePacket(DispatchFragment.None,DispatchFragment.None,DispatchTool.Check,"44-source");
                yield return ComposePacket(first,DispatchFragment.None,DispatchTool.Pause,"44-first-item");
                if(OfficeSceneProbe)yield return InspectDeliveredDesk(lead,"partial-"+phase);
                if(partial)
                {
                    yield return ResponsiveAnswer(reply,phase==2?(reply==0?1:2):0,first==DispatchFragment.Fact?ReplyTurn.Fact:ReplyTurn.Proposal,true);
                    if(OfficeRecipientProbe)yield return ProbeRecipientMemory(reply,"before-supplement");
                    if(scenario.Contains("resume"))
                    {var resume=new GameObject("Responsive Continue probe").AddComponent<DemoCaseDeckResumeValidation>();resume.Configure(output,checks);yield break;}
                    yield return DeckOpen(lead);
                }
                yield return ComposePacket(StoryOther(first),DispatchFragment.None,DispatchTool.Reframe,"44-second-item");
                if(OfficeRecipientProbe&&partial)yield return ProbeRecipientMemory(reply,"after-supplement");
                if(OfficeReplyProbe&&partial&&phase==2)
                {Check(r.PendingPlanConfirmation(reply),"late supplement does not silently confirm the early respondent's own box");yield return ResponsiveConfirm(reply);}
            }
            else
            {
                yield return ComposePacket(contactGap?StoryOther(first):first,contactGap?DispatchFragment.None:StoryOther(first),DispatchTool.TakeOver,"44-list");
                if(contactGap)
                {
                    yield return InspectDeliveredDesk(lead,"contact-gap");
                    yield return ResponsiveAnswer(reply,phase==2?(reply==0?1:2):0,phase==2?ReplyTurn.Fact:ReplyTurn.Proposal,true);
                    yield return ProbeRecipientMemory(reply,"before-supplement");yield return DeckOpen(lead);
                    yield return ComposePacket(first,DispatchFragment.None,DispatchTool.None,"44-contact-name");
                    yield return ProbeRecipientMemory(reply,"after-supplement");
                }
                if(OfficeSceneProbe&&!contactGap)yield return InspectDeliveredDesk(lead,"assigned-"+phase);
                yield return ResponsiveHandoff(lead,!scenario.Contains("uncarded")&&!changedApproach);
                if(phase==2)Check(scenario.Contains("handoff-own")?(reply==0?r.RedConsents:r.BlueConsents):!(reply==0?r.RedConsents:r.BlueConsents),"handoff answers only a real earlier own-part question; an unheard person is not confirmed");
                if(OfficeOwnAnswerProbe&&scenario.Contains("handoff-own")&&phase==2)
                {Check(OfficeOwnAnswerRecord.Capture(r,reply).Kind==OfficeOwnAnswerKind.WithHandoff,"handoff confirmation belongs to the recipient, not the letter's source");FindObjectOfType<NarrativeNotebook>().Close();yield return null;yield return ReadDesk(reply,"handoff-own");yield return DeckOpen(lead);}
            }
            Check(r.PublicPlanVerified(lead)&&GameObject.Find("Received paper")!=null,"full delivery becomes a readable receipt instead of an empty draft");
            CheckTextLayout("received paper");yield return Shot("49-received-"+phase);
            if(phase==0&&!partial&&!pencil)
            {
                string beforeRead=JsonUtility.ToJson(r.ExportSave());FindObjectOfType<NarrativeNotebook>().Close();yield return null;
                FindObjectOfType<NarrativeNotebook>().ShowCorrespondence(reply);yield return null;Click("Envelope source / "+lead);yield return null;Click("Message action / Deliver");yield return null;
                Check(FindObjectOfType<DispatchComposer>().IsOpen&&GameObject.Find("Received paper")!=null&&JsonUtility.ToJson(r.ExportSave())==beforeRead,"a delivered envelope reopens its receipt without replaying the delivery");CheckTextLayout("reopened received paper");
            }
            int replyOption=phase==2?(continuing?(expectedEnding==RelationshipEnding.Loop?2:0):reply==0?1:2):0;
            if(!partial&&!contactGap&&!(pencil&&phase==0))yield return ResponsiveAnswer(reply,replyOption,ReplyTurn.Complete,false);
            else {FindObjectOfType<NarrativeNotebook>().Close();yield return null;}
            if(!partial&&!contactGap&&!(pencil&&phase==0))Check(r.MessageFrom(reply).SourceChecked,"a complete written reply is checked at the speaker");
            yield return StoryDeliver(reply,plain||(changedApproach||quoteSwitch)&&phase>0?DispatchTool.None:preset==1?DispatchTool.Listen:DispatchTool.Receipt,"50-reply-delivery",true);
            if(!continuing&&phase==2&&r.CanReconfirmPlan(lead))
            {
                yield return ResponsiveConfirm(lead);
            }
            FindObjectOfType<NarrativeNotebook>().Close();yield return null;
            Check(r.BothPlansVerified&&!r.CurrentTasks,"responsive scene still requires both real messages and returned tasks");
            if(OfficeSceneProbe)yield return ProbeOfficeScene(phase);
            yield return StoryBoard(phase);if(phase<2)yield return DeckNext(phase);
        }
        if(!continuing)Check(r.RedConsents&&r.BlueConsents,"both people actually answer for their own part");
        if(scenario.Contains("partial"))Check(r.History[1].Turn==(lead==0?3:2)&&r.MessageFrom(reply).Turn==(scenario.Contains("early-final")?(lead==0?3:2):4),"early partial reply stays partial in history while later replies keep their own context");
        if(pencil)Check(r.History[1].Turn==5,"earlier pencil question survives the later agreement");
        yield return DeckApproach(2);exit.Interact(player);yield return null;Click(continuing?"Option 1":"Option 2");yield return new WaitForSecondsRealtime(3.1f);
        Check(r.Ending==expectedEnding&&ui.EndingVisible,"responsive three-scene route reaches its actual authored ending: "+expectedEnding);
        if(!continuing&&r.WrittenReplies>=2)Check(StoryCaseText.Ending(r).Contains(NarrativeText.L("纸背","back")),"written replies survive into the ending");
        if(scenario.Contains("early-final")&&!scenario.Contains("own-continue"))
        {
            int asked=0;foreach(var e in r.Correspondence)if(e.Phase==2&&e.Action==MessageAction.Reconfirm)asked++;
            Check(asked==2&&r.MessageFrom(reply).Turn!=(int)ReplyTurn.Complete,"both actual final confirmations preserve the earlier incomplete reply rather than forging a written one");
        }
        if(OfficeSceneProbe)yield return ProbeOfficeScene(3);
        yield return Shot("51-reply-ending");CheckTextLayout("reply ending");LocalizationManager.ToggleLanguage();yield return null;CheckTextLayout("translated reply ending");LocalizationManager.ToggleLanguage();yield return null;
        yield return ProbeRibbon("52-replies");var restart=new GameObject("Responsive restart probe").AddComponent<DemoRestartValidation>();restart.Configure(output,checks);
    }
}
