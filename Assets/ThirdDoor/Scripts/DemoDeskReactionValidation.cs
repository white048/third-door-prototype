using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

public partial class DemoValidation
{
    private void ExportDeskAudio()
    {
        var room=FindObjectOfType<OfficeScenography>();var names=new[]{"desk-paper","desk-clip","desk-pencil"};
        for(int i=0;i<3;i++)
        {
            var clip=room.DeskFoleyClip(i);var samples=new float[clip.samples*clip.channels];bool readable=clip.GetData(samples,0);double energy=0;float peak=0;
            foreach(float sample in samples){energy+=sample*sample;peak=Mathf.Max(peak,Mathf.Abs(sample));}
            double rms=System.Math.Sqrt(energy/samples.Length);
            Check(readable&&clip.channels==1&&rms>.003&&peak<.9f&&Mathf.Abs(samples[0])<.001f&&Mathf.Abs(samples[samples.Length-1])<.001f,"desk sound is readable, nonempty and fades at both ends / "+names[i]);
            using(var writer=new BinaryWriter(File.Create(Path.Combine(output,names[i]+".wav"))))
            {
                writer.Write(Encoding.ASCII.GetBytes("RIFF"));writer.Write(36+samples.Length*2);writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));writer.Write(16);writer.Write((short)1);writer.Write((short)clip.channels);writer.Write(clip.frequency);writer.Write(clip.frequency*clip.channels*2);writer.Write((short)(clip.channels*2));writer.Write((short)16);writer.Write(Encoding.ASCII.GetBytes("data"));writer.Write(samples.Length*2);
                foreach(float sample in samples)writer.Write((short)Mathf.RoundToInt(Mathf.Clamp(sample,-1,1)*32767));
            }
        }
    }
    private void CheckDeskWords(int voice)
    {
        var room=FindObjectOfType<OfficeScenography>();var m=state.Run.MessageFrom(1-voice);string text=room.Describe(voice);
        foreach(var part in new[]{DispatchFragment.Fact,DispatchFragment.Request})
        {
            int bit=part==DispatchFragment.Fact?1:2;bool received=m!=null&&(m.PublicProgress&bit)!=0;
            if(m!=null){string words=StoryCaseText.Fragment(m.Story,m.AtDesk,m.Source,part,DispatchTool.None,m.Turn);Check(text.Contains(words)==received,"desk quotes this actual stamped item only after it arrives / "+voice+" / "+part);}
            Check(text.Contains(room.ReceivedWords(voice,part)),"desk sheet retains its real item or empty box / "+part);
        }
    }
    private IEnumerator ProbeDeskMotion(int voice,DeskReaction expected,int before,string label)
    {
        var room=FindObjectOfType<OfficeScenography>();string save=JsonUtility.ToJson(state.Run.ExportSave());
        if(expected!=DeskReaction.None)
        {
            Check(room.ActiveReaction(voice)!=DeskReaction.None||room.ReactionsPlayed>before,"looking at the actual work bay releases its pending response / "+label);
            Check((room.LastReaction(voice)&expected)==expected,"desk responds to the actual received words, reply, handoff or correction / "+label);
            yield return Shot("70-desk-motion-"+voice+"-"+label);
            if(OfficePaperProbe)yield return ProbeActualAside(voice,expected);
            var hud=FindObjectOfType<ExhibitionHUD>();hud.SetPaused(true);float pausedAt=room.ReactionTime(voice);yield return new WaitForSecondsRealtime(.08f);
            Check(room.ReactionTime(voice)==pausedAt,"pause also freezes the current paper gesture");hud.SetPaused(false);
        }
        yield return new WaitForSecondsRealtime(1);
        Check(room.DeskMotionSettled,"paper, pencil and returned band settle at their authored positions");
        if(OfficeWorkProbe)Check(room.WorkingPropAtTarget(voice),"the viewed person's cup or lamp finishes at its actual work pose");
        Check(JsonUtility.ToJson(state.Run.ExportSave())==save,"a desk response cannot complete a message or change a resource");
    }
}
