using System.Collections;
using UnityEngine;

public partial class DemoValidation
{
    private DispatchFragment StoryFirst(int source)=>state.Run.PriorityAt(1-source);
    private DispatchFragment StoryOther(DispatchFragment f)=>f==DispatchFragment.Fact?DispatchFragment.Request:DispatchFragment.Fact;
    private IEnumerator StoryDeliver(int source,DispatchTool tool,string label,bool stayOpen=false)
    {
        yield return DeckOpen(source);var f=StoryFirst(source);
        yield return ComposePacket(f,StoryOther(f),tool,label);
        if(!state.Run.PublicPlanVerified(source))yield return ComposePacket(StoryOther(f),DispatchFragment.None,DispatchTool.None,label+"-follow");
        Check(state.Run.PublicPlanVerified(source),"the current character hears both actual public items");
        if(!stayOpen)FindObjectOfType<NarrativeNotebook>().Close();yield return null;
    }
    private IEnumerator StoryBoard(int phase)
    {
        yield return Approach(new Vector3(-6.9f,.05f,-2.7f),new Vector3(-9.4f,2.5f,1.6f));yield return new WaitForEndOfFrame();
        var r=state.Run;string print=FindObjectOfType<CaseInstallation>().PrintedWorkplan;
        string expected=phase==0?"PICKUP":r.StoryAtDesk?"CHUAN'S DESK":r.CurrentStory==StoryBeat.ContactSheet?"CONTACT / FANG":r.CurrentStory==StoryBeat.PencilCorrection?"PENCIL PROMISE":phase==1?"DATED COPY":"FANG / INVITE";
        Check(print.Contains(expected),"physical print remembers the actual place, owner or correction: "+expected);yield return Shot("40-story-workplan-"+phase);
        var station=FindObjectOfType<WorkplanStation>();var camera=player.PlayerCamera;
        bool hit=Physics.SphereCast(camera.transform.position,.28f,camera.transform.forward,out RaycastHit ray,5.5f,~0,QueryTriggerInteraction.Collide);
        Check(hit&&ray.collider.GetComponentInParent<WorkplanStation>()==station,"story print is reachable through the interaction ray");
        string before=JsonUtility.ToJson(r.ExportSave());station.Interact(player);yield return null;
        CheckTextLayout("story workplan reader");LocalizationManager.ToggleLanguage();yield return null;CheckTextLayout("translated story workplan reader");LocalizationManager.ToggleLanguage();yield return null;
        yield return Shot("41-story-read-"+phase);Click("Continue feedback");yield return null;
        Check(JsonUtility.ToJson(r.ExportSave())==before,"reading a changed plan cannot spend or alter the event");
    }
    private IEnumerator RunStoryDemo()
    {
        detailed=true;var r=state.Run;
        Check(r.StoryDeck&&r.ExportSave().Deck.Edition==2&&r.CurrentStory==StoryBeat.FirstPlan,"production new game starts a stamped character story");
        bool basic=scenario.Contains("basic"),turn=scenario.Contains("turn"),correction=scenario.Contains("correction");
        int preset=scenario.Contains("room")||scenario.Contains("resume")||scenario.Contains("mixed")||turn?1:scenario.Contains("task")?2:0;
        for(int phase=0;phase<3;phase++)
        {
            yield return RestAtBench(phase*2);
            if(basic&&phase==2){yield return DeckTalk(1,2,preset);yield return StoryDeliver(1,DispatchTool.None,"31-timed-reply");yield return DeckTalk(0,1,preset);}
            else {yield return DeckTalk(0,phase==1?1:phase==2?1:0,preset);yield return DeckTalk(1,phase==1?2:phase==2?2:0,preset);}
            Check(r.Phase==phase&&r.RedDone&&r.BlueDone,"both people speaking never skips the delivery scene");
            if(phase==1)
            {
                StoryBeat expected=correction?StoryBeat.PencilCorrection:preset==0&&!basic?StoryBeat.DatedNotice:preset==1?StoryBeat.DeskReview:preset==2?StoryBeat.ContactSheet:StoryBeat.CarbonCopies;
                Check(r.CurrentStory==expected,"next scene is caused by last scene's actions: "+expected);
                if(expected==StoryBeat.DatedNotice)Check(r.MessageFrom(0).SourceChecked,"Fang hands over a checked dated original");
                if(expected==StoryBeat.DeskReview)Check(r.PriorityAt(0)==DispatchFragment.Request&&DispatchText.Fragment(CaseId.Office,1,DispatchFragment.Fact).Contains(NarrativeText.L("工位","desk")),"moved review changes actual contents and Fang's first question");
                if(expected==StoryBeat.ContactSheet)Check(r.PriorityAt(1)==DispatchFragment.Fact,"Chuan now needs the correct contact before the proposal");
            }
            if(basic)
            {
                yield return StoryDeliver(0,DispatchTool.None,"32-basic-forward");
                if(phase<2)yield return StoryDeliver(1,DispatchTool.None,"33-basic-return");
            }
            else
            {
                bool task=preset==2||(turn&&phase==1);
                if(correction&&phase<2)
                {
                    yield return DeckOpen(0);yield return ComposePacket(DispatchFragment.Guess,DispatchFragment.None,DispatchTool.None,"31-pencil-promise");
                    Check(r.MessageFrom(0).Assumed,"added guarantee leaves an actual provisional pencil mark");FindObjectOfType<NarrativeNotebook>().Close();yield return null;
                }
                yield return DeckOpen(0);var first=StoryFirst(0);
                if(task)
                {
                    yield return ComposePacket(first,StoryOther(first),DispatchTool.TakeOver,"32-task-list");
                    Check(r.CurrentTasks,"making the list leaves responsibility under the courier's name");
                    if(turn){FindObjectOfType<NarrativeNotebook>().Close();yield return null;yield return DeckBasic(0,MessageAction.HandOffTask);}
                    else {yield return ComposePacket(DispatchFragment.None,DispatchFragment.None,DispatchTool.Handoff,"33-task-handoff");FindObjectOfType<NarrativeNotebook>().Close();yield return null;}
                }
                else
                {
                    if(!r.MessageFrom(0).SourceChecked)yield return ComposePacket(DispatchFragment.None,DispatchFragment.None,DispatchTool.Check,"32-source-check");
                    if(preset==0)
                    {
                        yield return ComposePacket(first,StoryOther(first),DispatchTool.Quote,"33-dated-quote");
                        if(correction&&phase<2)Check(r.Correspondence[r.Correspondence.Count-1].CorrectedAssumption,"actual quoted words cross out the promise without closing the run");
                    }
                    else
                    {
                        yield return ComposePacket(first,DispatchFragment.None,DispatchTool.Pause,"32-leave-a-turn");
                        if(scenario.Contains("resume")&&phase==1)
                        {FindObjectOfType<NarrativeNotebook>().Close();yield return null;var resume=new GameObject("Story Continue probe").AddComponent<DemoCaseDeckResumeValidation>();resume.Configure(output,checks);yield break;}
                        yield return ComposePacket(StoryOther(first),DispatchFragment.None,DispatchTool.Reframe,"33-finish-the-thought");
                        Check(r.Correspondence[r.Correspondence.Count-1].Combo==DispatchCombo.PacedReframe,"listener responds to separated turns");
                    }
                    FindObjectOfType<NarrativeNotebook>().Close();yield return null;
                }
                if(phase==1&&!r.MessageFrom(1).SourceChecked)yield return DeckBasic(1,MessageAction.CheckFacts);
                if(phase==1&&preset==1&&!turn)
                {
                    yield return DeckOpen(1);yield return ComposePacket(DispatchFragment.Fact,DispatchFragment.None,DispatchTool.None,"34-wrong-first-question");
                    Check(r.Correspondence[r.Correspondence.Count-1].PriorityMiss,"Fang interrupts the old opening because she now needs the desk arrangement first");
                    FindObjectOfType<NarrativeNotebook>().Close();yield return null;
                }
                var returning=turn?DispatchTool.Boundary:preset==1?(scenario.Contains("mixed")?DispatchTool.Quote:DispatchTool.Listen):DispatchTool.Receipt;
                yield return StoryDeliver(1,returning,"34-character-reply");
            }
            Check(r.BothPlansVerified&&!r.CurrentTasks,"both real messages arrive and every task is returned");
            foreach(var m in r.Messages)Check(m.Story==(int)r.StoryAt(m.Phase)&&m.AtDesk==(m.Phase>0&&r.StoryAtDesk),"old envelope retains its scene and actual location");
            yield return DeckReadHand();yield return StoryBoard(phase);
            if(phase<2)yield return DeckNext(phase);
        }
        if(preset==0&&!basic&&!correction)Check(r.CurrentStory==StoryBeat.PostedPlan&&r.PriorityAt(1)==DispatchFragment.Fact,"dated receipts lead to a posted notice and a new first question");
        if(preset==1&&!turn)Check(r.CurrentStory==StoryBeat.HeldMinute&&r.StoryAtDesk&&r.HearingRoom(1,r.MessageFrom(0))==2,"desk and held minute survive into the last hand");
        if(preset==2||turn)Check(r.CurrentStory==StoryBeat.DirectInvite&&r.HearingRoom(0,r.MessageFrom(1))==2,"returned task makes Fang put down the phone for the final reply");
        if(turn)Check(r.StoryAtDesk&&r.HearingRoom(1,r.MessageFrom(0))==2,"changing approach preserves the borrowed chairs as well as the direct call");
        if(basic)Check(r.CurrentStory==StoryBeat.LastMinute,"unused paper cards do not generate a paper story");
        for(int v=0;v<2;v++)if(r.CanReconfirmPlan(v))yield return DeckBasic(v,MessageAction.Reconfirm);
        Check(r.RedConsents&&r.BlueConsents,"each character gives their own final answer");
        Check(NarrativeText.RecordedLine(r.History[0]).Contains(NarrativeText.L("咖啡","coffee")),"later events never rewrite Fang's original coffee line");
        yield return DeckApproach(2);exit.Interact(player);yield return null;Click("Option 2");yield return new WaitForSecondsRealtime(3.1f);
        Check(r.Ending==RelationshipEnding.SharedTable&&ui.EndingVisible,"this different character route reaches a playable authored afterword");
        yield return Shot("36-story-afterword");CheckTextLayout("story afterword");LocalizationManager.ToggleLanguage();yield return null;CheckTextLayout("translated story afterword");LocalizationManager.ToggleLanguage();yield return null;
        yield return ProbeDispatchArchive();yield return ProbeRibbon("37-story-paper-trail");
        var restart=new GameObject("Story restart verification").AddComponent<DemoRestartValidation>();restart.Configure(output,checks);
    }
}
