using System;
using System.Collections.Generic;

public static class StoryTests
{
    public static int Checks, Journeys;
    public static Action<RelationshipRun> Inspect;
    private static void Check(bool value,string label){Checks++;if(!value)throw new Exception("STORY FAIL / "+label);}
    private static void Save(RelationshipRun r)
    {
        RelationshipRun loaded;var data=r.ExportSave();
        Check(RelationshipRun.TryRestoreSave(data,out loaded),"story save accepted");
        Check(DispatchTests.Fingerprint(data)==DispatchTests.Fingerprint(loaded.ExportSave()),"story stamps and old papers roundtrip");
        int old=(int)r.CurrentStory;data.Deck.StoryEvents[r.Phase]=0;
        Check((int)r.CurrentStory==old,"exported scene array is a deep copy");
        Inspect?.Invoke(r);
    }
    private static CorrespondenceEvent Send(RelationshipRun r,int source,DispatchFragment first,DispatchFragment second=DispatchFragment.None,DispatchTool tool=DispatchTool.None)
    {
        string before=DispatchTests.Fingerprint(r.ExportSave());var m=r.MessageFrom(source);
        var preview=r.PreviewPacket(m.Id,first,second,tool,1-source);
        Check(before==DispatchTests.Fingerprint(r.ExportSave()),"preview cannot change an episode");
        var result=r.SendPacket(m.Id,first,second,tool,1-source);
        Check(preview!=null&&result!=null,"action available / phase "+r.Phase+" source "+source+" "+tool);
        Check(DispatchTests.Fingerprint(preview)==DispatchTests.Fingerprint(result),"authored reaction matches preview");
        Check(result.Story==(int)r.CurrentStory&&result.AtDesk==r.StoryAtDesk,"receipt freezes this scene and place");Save(r);return result;
    }
    private static void CheckSource(RelationshipRun r,int source)
    {
        var m=r.MessageFrom(source);if(m.SourceChecked)return;
        var e=r.ActOnMessage(m.Id,MessageAction.CheckFacts,MessagePayload.Request,source);
        Check(e!=null&&e.Story==(int)r.CurrentStory&&e.AtDesk==r.StoryAtDesk,"basic source check keeps the same episode");Save(r);
    }
    private static DispatchFragment First(RelationshipRun r,int source)=>r.PriorityAt(1-source);
    private static DispatchFragment Other(DispatchFragment first)=>first==DispatchFragment.Fact?DispatchFragment.Request:DispatchFragment.Fact;
    private static void Finish(RelationshipRun r,int source,DispatchTool tool)
    {
        var f=First(r,source);Send(r,source,f,Other(f),tool);
        if(!r.PublicPlanVerified(source))Send(r,source,Other(f));
        Check(r.PublicPlanVerified(source),"real public pieces arrive in the current order");
    }
    // Style is an action plan, deliberately independent of the equipped preset's label.
    private static void Scene(RelationshipRun r,int style)
    {
        r.Rest();bool timed=style==3&&r.Phase==2;
        if(!timed)r.Respond(0,r.Phase==1?1:r.Phase==2?1:0);r.Respond(1,r.Phase==1?2:r.Phase==2?2:0);
        if(timed){Finish(r,1,DispatchTool.None);r.Respond(0,1);}
        if(style==4&&r.Phase<2)
        {
            var provisional=Send(r,0,DispatchFragment.Guess);
            Check(provisional.Provisional&&r.MessageFrom(0).Assumed,"a promise is really written in pencil");
        }
        if(style==0||style==4)
        {
            CheckSource(r,0);var f=First(r,0);
            var quote=Send(r,0,f,Other(f),DispatchTool.Quote);
            Check(quote.Combo==DispatchCombo.CheckedQuote,"dated words require checked quote");
            if(style==4&&r.Phase<2)Check(quote.CorrectedAssumption,"actual words correct the added promise");
            Finish(r,1,DispatchTool.Receipt);
        }
        else if(style==1)
        {
            CheckSource(r,0);var f=First(r,0);
            Send(r,0,f,DispatchFragment.None,DispatchTool.Pause);
            Check(Send(r,0,Other(f),DispatchFragment.None,DispatchTool.Reframe).Combo==DispatchCombo.PacedReframe,"separate turns give the listener room");
            if(r.Phase==1)CheckSource(r,1);Finish(r,1,DispatchTool.Listen);
        }
        else if(style==2)
        {
            Finish(r,0,DispatchTool.TakeOver);
            Send(r,0,DispatchFragment.None,DispatchFragment.None,DispatchTool.Handoff);
            Check(!r.CurrentTasks,"the task is actually returned");Finish(r,1,DispatchTool.Receipt);
        }
        else
        {
            if(r.Phase==1){CheckSource(r,0);CheckSource(r,1);}
            Finish(r,0,DispatchTool.None);if(!timed)Finish(r,1,DispatchTool.None);
        }
        Check(r.BothPlansVerified&&r.CanAdvanceEncounter==(r.Phase<2),"scene closes on delivery, never on dialogue alone");Save(r);
    }
    private static int Preset(int style)=>style==1?1:style==2?2:0;
    private static StoryBeat Expected(int stage,int style)=>stage==1?(style==0?StoryBeat.DatedNotice:style==1?StoryBeat.DeskReview:style==2?StoryBeat.ContactSheet:style==4?StoryBeat.PencilCorrection:StoryBeat.CarbonCopies):(style==0?StoryBeat.PostedPlan:style==1?StoryBeat.HeldMinute:style==2?StoryBeat.DirectInvite:style==4?StoryBeat.CorrectionCall:StoryBeat.LastMinute);
    public static void Run()
    {
        var endings=new HashSet<string>();
        // Same hands, different use; all five variants get a full ending and save roundtrips.
        for(int style=0;style<5;style++)
        {
            var r=RelationshipRun.PreviousStoryCase();r.PrepareDeck(RelationshipRun.DeckPreset(Preset(style)));
            for(int phase=0;phase<3;phase++)
            {
                if(phase>0)Check(r.CurrentStory==Expected(phase,style),"actual prior actions select the next event");
                Scene(r,style);
                if(phase<2)
                {
                    var first=r.History[0];r.Decide(1);
                    Check(first.Story==(int)StoryBeat.FirstPlan&&!first.AtDesk,"a later event cannot rewrite a remembered line");
                    Check(r.PrepareDeck(r.DeckMask),"same hand refills without overwriting the episode");
                    if(phase==0&&style==0){r.Respond(0,0);Check(r.MessageFrom(0).SourceChecked,"dated original is verified by its speaker");r.Respond(1,0);}
                }
                else
                {
                    for(int v=0;v<2;v++)if(r.CanReconfirmPlan(v))Check(r.ActOnMessage(r.MessageFrom(v).Id,MessageAction.Reconfirm,MessagePayload.Request,v)!=null,"late arrival can be confirmed by its owner");
                    Check(r.Decide(1)==RelationshipEnding.SharedTable,"every event remains recoverable / style "+style+" ending "+r.Ending+" breath "+r.Capacity+" load "+r.Load+" bridge "+r.Bridge+" consents "+r.RedConsents+"/"+r.BlueConsents);Save(r);
                }
            }
            endings.Add(r.StoryAt(1)+"/"+r.CurrentStory);Journeys++;
        }
        Check(endings.Count==5,"five different episode chains, same thematic ending");
        // Equip the paper hand but never use a card: it must not generate the paper event.
        var plain=RelationshipRun.PreviousStoryCase();plain.PrepareDeck(RelationshipRun.DeckPreset(0));Scene(plain,3);plain.Decide(1);
        Check(plain.CurrentStory==StoryBeat.CarbonCopies,"loadout labels do not trigger a consequence");
        var bad=plain.ExportSave();RelationshipRun ignored;bad.Deck.StoryEvents[2]=(int)StoryBeat.PostedPlan;
        Check(!RelationshipRun.TryRestoreSave(bad,out ignored),"future events cannot appear in a checkpoint");
        bad=plain.ExportSave();bad.History[0].Story=(int)StoryBeat.DatedNotice;
        Check(!RelationshipRun.TryRestoreSave(bad,out ignored),"record cannot claim a different edition");
        bad=plain.ExportSave();bad.Messages[0].AtDesk=true;
        Check(!RelationshipRun.TryRestoreSave(bad,out ignored),"old message cannot move to a later desk");
        bad=plain.ExportSave();bad.Deck.StoryEvents=new int[2];Check(!RelationshipRun.TryRestoreSave(bad,out ignored),"malformed scene arrays rejected");
        bad=plain.ExportSave();bad.Version=3;Check(!RelationshipRun.TryRestoreSave(bad,out ignored),"story edition requires stamped save format");
        var legacy=RelationshipRun.PreviousTunedCase().ExportSave();legacy.Version=3;
        Check(RelationshipRun.TryRestoreSave(legacy,out ignored)&&!ignored.StoryDeck,"V10 remains V10 after loading");
        // Mixed hand can choose room or paper actions without changing any card slot.
        int mixed=(RelationshipRun.DeckPreset(1)&~(1<<((int)DispatchTool.Listen-1)))|(1<<((int)DispatchTool.Quote-1));
        var a=RelationshipRun.PreviousStoryCase();a.PrepareDeck(mixed);a.Rest();a.Respond(0,0);a.Respond(1,0);CheckSource(a,0);
        Send(a,0,DispatchFragment.Request,DispatchFragment.None,DispatchTool.Pause);Send(a,0,DispatchFragment.Fact,DispatchFragment.None,DispatchTool.Reframe);Finish(a,1,DispatchTool.Quote);a.Decide(1);
        Check(a.CurrentStory==StoryBeat.DeskReview&&a.PriorityAt(0)==DispatchFragment.Request,"desk arrangement changes Fang's requested opening");a.PrepareDeck(mixed);Scene(a,3);a.Decide(1);
        Check(a.CurrentStory==StoryBeat.LastMinute&&a.StoryAtDesk&&a.HearingRoom(1,null)==2&&a.HearingRoom(0,null)==1,"desk persists when next action plan changes");Save(a);Journeys++;
        // A paper opening can become a held-minute ending with one legal swap, without moving the review.
        var held=RelationshipRun.PreviousStoryCase();held.PrepareDeck(RelationshipRun.DeckPreset(0));Scene(held,0);held.Decide(1);
        int heldMask=(held.DeckMask&~(1<<((int)DispatchTool.Boundary-1)))|(1<<((int)DispatchTool.Reframe-1));
        Check(held.PrepareDeck(heldMask),"paper can add reframe with one swap");held.Rest();held.Respond(0,1);held.Respond(1,2);
        Send(held,0,DispatchFragment.Request,DispatchFragment.None,DispatchTool.Pause);Send(held,0,DispatchFragment.Fact,DispatchFragment.None,DispatchTool.Reframe);Finish(held,1,DispatchTool.Quote);held.Decide(1);
        Check(held.CurrentStory==StoryBeat.HeldMinute&&!held.StoryAtDesk,"held minute does not invent a desk move");held.PrepareDeck(heldMask);Scene(held,0);
        for(int v=0;v<2;v++)if(held.CanReconfirmPlan(v))held.ActOnMessage(held.MessageFrom(v).Id,MessageAction.Reconfirm,MessagePayload.Request,v);
        Check(held.Decide(1)==RelationshipEnding.SharedTable,"held-minute-only afterword is reachable");Save(held);Journeys++;
        // Deterministic legal action fuzz: previews, stage breaks and stamps survive varied play.
        var random=new Random(1107);
        for(int journey=0;journey<240;journey++)
        {
            var r=RelationshipRun.PreviousStoryCase();r.PrepareDeck(RelationshipRun.DeckPreset(random.Next(3)));
            for(int step=0;step<40&&!r.Ended;step++)
            {
                if(!r.DeckReady){r.PrepareDeck(r.DeckMask);Save(r);}
                if(r.CanRest&&random.Next(3)==0)r.Rest();
                int voice=random.Next(2);if(r.CanTalk(voice))r.Respond(voice,random.Next(3));
                var m=r.MessageFrom(random.Next(2));if(m!=null)
                {
                    var f=(DispatchFragment)random.Next(5);var s=(DispatchFragment)random.Next(5);var t=(DispatchTool)random.Next(10);
                    string before=DispatchTests.Fingerprint(r.ExportSave());var p=r.PreviewPacket(m.Id,f,s,t,1-m.Source);
                    Check(before==DispatchTests.Fingerprint(r.ExportSave()),"random preview keeps story immutable");
                    if(p!=null)Send(r,m.Source,f,s,t);
                }
                if(r.CanAdvanceEncounter)r.Decide(1);else if(step==39)r.Decide(2);
                Save(r);
            }
            Journeys++;
        }
    }
}
