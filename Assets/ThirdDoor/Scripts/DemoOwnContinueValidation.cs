using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed class DemoOwnContinueValidation : MonoBehaviour
{
    private string output,expected;private List<string> checks;private int voice;
    public void Configure(string path,List<string> results,int person)
    {output=path;checks=results;voice=person;expected=JsonUtility.ToJson(GameStateManager.Instance.Run.ExportSave());DontDestroyOnLoad(gameObject);}
    private void Check(bool ok,string label){checks.Add((ok?"PASS / ":"FAIL / ")+label);Debug.Log(checks[checks.Count-1]);}
    private void Start(){StartCoroutine(Guard());}
    private IEnumerator Guard()
    {
        var stack=new Stack<IEnumerator>();stack.Push(Run());
        while(stack.Count>0)
        {
            bool more=false;object current=null;System.Exception failure=null;try{more=stack.Peek().MoveNext();if(more)current=stack.Peek().Current;}catch(System.Exception e){failure=e;}
            if(failure!=null){Check(false,"own-answer Continue: "+failure.Message);Debug.LogException(failure);File.WriteAllLines(Path.Combine(output,"checks.txt"),checks);Application.Quit(2);yield break;}
            if(!more){stack.Pop();continue;}if(current is IEnumerator nested)stack.Push(nested);else yield return current;
        }
    }
    private IEnumerator Run()
    {
        CaseSession.ReturnToTitle();yield return new WaitForSecondsRealtime(.9f);
        Check(IntroSequence.IsActive&&CheckpointStore.HasCheckpoint,"actual own answer remains available at the real Continue screen");
        DemoValidation.Click("Continue saved journey");yield return new WaitForSecondsRealtime(.9f);
        var r=GameStateManager.Instance.Run;var room=FindObjectOfType<OfficeScenography>();var answer=OfficeOwnAnswerRecord.Capture(r,voice);
        Check(JsonUtility.ToJson(r.ExportSave())==expected,"Continue restores every field after one person's actual final answer");
        Check(answer!=null&&answer.Kind==OfficeOwnAnswerKind.AskedAgain&&room.OwnPageVisible(voice)&&room.LiveOwnMark(voice),"Continue rebuilds the real later signature and its provenance");
        Check(!room.LiveOwnMark(1-voice),"one restored answer cannot sign the other person's page");
        Check(room.ReactionsPlayed==0&&room.OwnStampSettled&&room.DeskMotionSettled&&!FindObjectOfType<OfficeAsideView>().Visible,"Continue restores ink and stamp directly without replaying an old answer");
        Check(room.ReplyWindowBits(voice)==2&&room.ReplyAddendumVisible(voice),"the restored confirmation stays separate from the earlier incomplete reply");
        var player=FindObjectOfType<PlayerController>();foreach(var station in FindObjectsOfType<OfficeDeskStation>())if((station.transform.position-room.DeskPosition(voice)).sqrMagnitude<.01f){station.Interact(player);break;}
        yield return null;Check(FindObjectOfType<DialogueUI>().CanReadOwnAnswer,"restored desk exposes the actual own-answer button");DemoValidation.Click("Read own answer");yield return null;
        Check(FindObjectOfType<DialogueUI>().DeskReadingLine==answer.Words&&JsonUtility.ToJson(r.ExportSave())==expected,"reading the continued answer keeps the exact saved run");
        yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(output,"93-own-continued.png"));yield return new WaitForSecondsRealtime(.3f);
        File.WriteAllLines(Path.Combine(output,"checks.txt"),checks);bool ok=checks.TrueForAll(x=>x.StartsWith("PASS"));Debug.Log("DEMO_VALIDATION / "+(ok?"PASS":"FAIL"));Application.Quit(ok?0:2);
    }
}
