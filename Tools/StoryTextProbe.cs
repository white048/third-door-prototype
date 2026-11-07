using System;
using System.Collections.Generic;
using System.IO;

// Standalone text adapter: compiles the real authored text and model without Unity's renderer.
public static class NarrativeText
{
    public static bool English;
    public static string L(string cn,string en)=>English?en:cn;
}
public sealed class GameStateManager
{
    public static GameStateManager Instance;
    public RelationshipRun Run;
}
public static class StoryTextProbe
{
    private static int checks;
    private static readonly HashSet<string> afterwords=new HashSet<string>();
    private static void Check(bool ok,string label){checks++;if(!ok)throw new Exception("STORY TEXT FAIL / "+label);}
    private static void Inspect(RelationshipRun r)
    {
        GameStateManager.Instance=new GameStateManager{Run=r};
        for(int locale=0;locale<2;locale++)
        {
            NarrativeText.English=locale==1;
            Check(StoryCaseText.Speaker(0)!=StoryCaseText.Speaker(1),"characters have distinct names");
            foreach(var m in r.Messages)
            {
                string fact=StoryCaseText.Fragment(m.Story,m.AtDesk,m.Source,DispatchFragment.Fact,DispatchTool.None);
                Check(!string.IsNullOrEmpty(fact),"actual envelope has authored words in both languages");
                if(m.Source==0&&m.Phase>0&&m.AtDesk)Check(fact.Contains(NarrativeText.L("工位","desk")),"old and current public facts retain the moved location");
                if(m.Source==0&&m.Story==(int)StoryBeat.ContactSheet)Check(fact.Contains(NarrativeText.L("方岚","Fang")),"actual fact names the replacement contact");
                string quote=StoryCaseText.Packet(m.Story,m.AtDesk,m.Source,DispatchFragment.Fact,DispatchFragment.Request,DispatchTool.Quote,false);
                Check(!quote.Contains(NarrativeText.L("保证","guarantees"))||quote.Contains(NarrativeText.L("不附加保证","without an added guarantee")),"public quote cannot speak an invented guarantee");
            }
            if(r.Ending==RelationshipEnding.SharedTable)
            {
                string ending=StoryCaseText.Ending(r);Check(!string.IsNullOrEmpty(ending),"completed route has an afterword");
                if(locale==1)afterwords.Add(ending);
                if(r.CurrentStory==StoryBeat.DirectInvite&&r.StoryAtDesk)Check(ending.Contains(NarrativeText.L("电话","call"))&&ending.Contains(NarrativeText.L("椅子","chair")),"mixed afterword keeps both concrete consequences");
                if(r.CurrentStory==StoryBeat.HeldMinute&&!r.StoryAtDesk)Check(!ending.Contains(NarrativeText.L("工位","desk review")),"held-minute-only ending does not claim a desk review");
            }
        }
    }
    public static void Main(string[] args)
    {
        StoryTests.Inspect=Inspect;StoryTests.Run();
        Check(afterwords.Count>=6,"six distinct afterwords have executable model certificates");
        string result="STORY TEXT V11 / PASS / checks="+checks+" / distinct reachable afterwords="+afterwords.Count;
        Console.WriteLine(result);if(args.Length>0)File.WriteAllText(args[0],result+Environment.NewLine);
    }
}
