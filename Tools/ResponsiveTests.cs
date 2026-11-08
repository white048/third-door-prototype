using System;

public static class ResponsiveTests
{
    public static int Checks,Journeys;
    public static Action<RelationshipRun> Inspect;
    private static void Check(bool ok,string label){Checks++;if(!ok)throw new Exception("RESPONSIVE FAIL / "+label);}
    private static void Save(RelationshipRun r)
    {
        RelationshipRun copy;var data=r.ExportSave();Check(data.Version==5&&RelationshipRun.TryRestoreSave(data,out copy),"version five accepts actual reply contexts");
        RelationshipRun.TryRestoreSave(data,out copy);Check(DispatchTests.Fingerprint(data)==DispatchTests.Fingerprint(copy.ExportSave()),"reply contexts roundtrip with the whole run");Inspect?.Invoke(r);
    }
    private static CorrespondenceEvent Send(RelationshipRun r,int source,DispatchFragment first,DispatchFragment second=DispatchFragment.None,DispatchTool tool=DispatchTool.None)
    {
        var m=r.MessageFrom(source);string before=DispatchTests.Fingerprint(r.ExportSave());var p=r.PreviewPacket(m.Id,first,second,tool,1-source);
        Check(before==DispatchTests.Fingerprint(r.ExportSave()),"preview keeps all reply contexts unchanged");
        var e=r.SendPacket(m.Id,first,second,tool,1-source);Check(e!=null&&p!=null,"actual packet is available / "+r.Phase+" "+source+" "+tool);
        Check(DispatchTests.Fingerprint(p)==DispatchTests.Fingerprint(e),"preview matches actual resolution");
        Check(e.Turn==m.Turn,"spoken reply keeps its source snapshot");Save(r);return e;
    }
    private static DispatchFragment First(RelationshipRun r,int source)=>r.PriorityAt(1-source);
    private static DispatchFragment Other(DispatchFragment f)=>f==DispatchFragment.Fact?DispatchFragment.Request:DispatchFragment.Fact;
    private static void Deliver(RelationshipRun r,int source,DispatchTool t)
    {
        var f=First(r,source);Send(r,source,f,Other(f),t);if(!r.PublicPlanVerified(source))Send(r,source,Other(f));
        Check(r.PublicPlanVerified(source),"public pieces arrive");
    }
    private static void CheckSource(RelationshipRun r,int source)
    {
        var m=r.MessageFrom(source);if(!m.SourceChecked)Check(r.ActOnMessage(m.Id,MessageAction.CheckFacts,MessagePayload.Request,source)!=null,"basic check can prepare the first letter");
    }
    public static void Run()
    {
        for(int lead=0;lead<2;lead++)for(int style=0;style<3;style++)
        {
            var r=RelationshipRun.DeckCase();Check(r.ResponsiveDeck&&r.StoryDeck,"new work run uses responsive story rules");r.PrepareDeck(RelationshipRun.DeckPreset(style));
            int reply=1-lead;
            for(int phase=0;phase<3;phase++)
            {
                r.Rest();r.Respond(lead,phase==0?0:lead==0?1:2);
                Check(r.History[r.History.Count-1].Turn==(int)ReplyTurn.Unheard,"first speaker has not received any invented words");
                if(style==0){CheckSource(r,lead);Deliver(r,lead,DispatchTool.Quote);}
                else if(style==1)
                {
                    CheckSource(r,lead);var f=First(r,lead);Send(r,lead,f,DispatchFragment.None,DispatchTool.Pause);Send(r,lead,Other(f),DispatchFragment.None,DispatchTool.Reframe);
                }
                else
                {
                    Deliver(r,lead,DispatchTool.TakeOver);Send(r,lead,DispatchFragment.None,DispatchFragment.None,DispatchTool.Handoff);
                    if(phase==2)Check(!(reply==0?r.RedConsents:r.BlueConsents),"handoff cannot invent a confirmation from a person not asked yet");
                }
                Check(r.ReplyAt(reply)==ReplyTurn.Complete,"recipient has both actual items before speaking");
                int[] predicted=r.Preview(reply,phase==2?(reply==0?1:2):0);int replyBreath=r.Capacity;
                r.Respond(reply,phase==2?(reply==0?1:2):0);
                Check(r.Capacity-replyBreath==predicted[0],"written reply's preview matches its actual breath cost");
                if(phase<2&&!r.History[r.History.Count-1].UnderPressure)Check(r.Capacity==replyBreath,"carrying an already written complete reply saves the explanation step");
                var message=r.MessageFrom(reply);Check(message.Turn==4&&message.SourceChecked,"written reply to both items is checked at its source");
                if(phase==2)Check(reply==0?r.RedConsents:r.BlueConsents,"replying after receipt permits an actual own-part confirmation");
                Deliver(r,reply,style==1?DispatchTool.Listen:DispatchTool.Receipt);
                if(phase<2){Check(r.CanAdvanceEncounter,"actual replies settle the scene");r.Decide(1);r.PrepareDeck(r.DeckMask);}
                else
                {
                    if(r.CanReconfirmPlan(lead))r.ActOnMessage(r.MessageFrom(lead).Id,MessageAction.Reconfirm,MessagePayload.Request,lead);
                    Check(r.Decide(1)==RelationshipEnding.SharedTable,"both leading directions and all three hands reach agreement");Save(r);
                }
            }
            Check(r.WrittenReplies==3,"one real written reply per scene");Journeys++;
        }
        for(int partial=1;partial<=2;partial++)
        {
            var r=RelationshipRun.DeckCase();r.PrepareDeck(RelationshipRun.DeckPreset(1));r.Rest();r.Respond(0,0);
            Send(r,0,partial==1?DispatchFragment.Fact:DispatchFragment.Request,DispatchFragment.None,partial==1?DispatchTool.Listen:DispatchTool.Pause);
            ReplyTurn expected=partial==1?ReplyTurn.Fact:ReplyTurn.Proposal;
            Check(r.ReplyAt(1)==expected,"partial receipt distinguishes fact from proposal");r.Respond(1,0);
            Check(r.MessageFrom(1).Turn==(int)expected&&!r.MessageFrom(1).SourceChecked,"partial knowledge cannot create a checked written reply");
            Send(r,0,partial==1?DispatchFragment.Request:DispatchFragment.Fact);
            Check(r.ReplyAt(1)==ReplyTurn.Complete&&r.MessageFrom(1).Turn==(int)expected,"later delivery cannot rewrite what they knew when replying");Save(r);
            var bad=r.ExportSave();RelationshipRun ignored;bad.Messages[1].Turn=4;Check(!RelationshipRun.TryRestoreSave(bad,out ignored),"message cannot claim a complete reply absent from its record");
            bad=r.ExportSave();bad.History[1].Turn=4;Check(!RelationshipRun.TryRestoreSave(bad,out ignored),"partial prior receipt cannot claim full incoming words");Journeys++;
        }
        var pencil=RelationshipRun.DeckCase();int mask=(RelationshipRun.DeckPreset(0)&~(1<<((int)DispatchTool.Boundary-1)))|(1<<((int)DispatchTool.TakeOver-1));pencil.PrepareDeck(mask);pencil.Rest();pencil.Respond(0,1);
        Send(pencil,0,DispatchFragment.Guess,DispatchFragment.None,DispatchTool.TakeOver);Check(pencil.ReplyAt(1)==ReplyTurn.Pencilled,"guarantee is not mistaken for both public items");pencil.Respond(1,0);
        Check(pencil.MessageFrom(1).Turn==5&&!pencil.MessageFrom(1).SourceChecked,"person can question the pencil without verifying it");
        Deliver(pencil,0,DispatchTool.Quote);Check(pencil.MessageFrom(1).Turn==5,"correcting the first letter keeps the actual earlier question");Save(pencil);Journeys++;
        var invalid=pencil.ExportSave();RelationshipRun restored;invalid.Version=4;Check(!RelationshipRun.TryRestoreSave(invalid,out restored),"responsive mode needs its save format");
        invalid=pencil.ExportSave();invalid.Correspondence[0].Turn=4;Check(!RelationshipRun.TryRestoreSave(invalid,out restored),"receipt cannot borrow another reply's context");
        var old=RelationshipRun.PreviousStoryCase();old.PrepareDeck(RelationshipRun.DeckPreset(0));old.Respond(0,0);var oldData=old.ExportSave();oldData.Version=4;
        Check(RelationshipRun.TryRestoreSave(oldData,out restored)&&restored.StoryDeck&&!restored.ResponsiveDeck,"V11 continues with its own static dialogue rules");
        var random=new Random(1208);
        for(int journey=0;journey<180;journey++)
        {
            var r=RelationshipRun.DeckCase();r.PrepareDeck(RelationshipRun.DeckPreset(random.Next(3)));
            for(int step=0;step<40&&!r.Ended;step++)
            {
                if(!r.DeckReady)r.PrepareDeck(r.DeckMask);
                if(r.CanRest&&random.Next(3)==0)r.Rest();int voice=random.Next(2);if(r.CanTalk(voice))r.Respond(voice,random.Next(3));
                var m=r.MessageFrom(random.Next(2));if(m!=null)
                {
                    var f=(DispatchFragment)random.Next(5);var s=(DispatchFragment)random.Next(5);var t=(DispatchTool)random.Next(10);
                    if(r.PreviewPacket(m.Id,f,s,t,1-m.Source)!=null)Send(r,m.Source,f,s,t);
                }
                if(r.CanAdvanceEncounter)r.Decide(1);else if(step==39)r.Decide(2);Save(r);
            }
            Journeys++;
        }
    }
}
