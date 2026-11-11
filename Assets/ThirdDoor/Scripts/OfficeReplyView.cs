using UnityEngine;

public sealed partial class OfficeScenography
{
    private GameObject[] replyDockets,replyAddenda,replyQuestions;
    private GameObject[][] replyWindows;
    private TextMesh[] replyTitles,replyCaptions,addendumCaptions;
    private DeskPose[] replyDocketPoses;
    private RelationshipRun replyViewRun;private int replyViewRevision=-1;private bool replyViewVisible;
    public bool ReplyDocketVisible(int voice)=>replyDockets[voice].activeInHierarchy;
    public bool ReplyAddendumVisible(int voice)=>replyAddenda[voice].activeInHierarchy;
    public bool ReplyQuestionVisible(int voice)=>replyQuestions[voice].activeInHierarchy;
    public float ReplyQuestionHeight(int voice)=>replyQuestions[voice].GetComponentInChildren<TextMesh>().GetComponent<Renderer>().bounds.size.y;
    public bool ReplyLeafClearsDesk(int voice)
    {
        float bottom=float.MaxValue;foreach(var mesh in replyAddenda[voice].GetComponentsInChildren<Renderer>())bottom=Mathf.Min(bottom,mesh.bounds.min.y);
        foreach(var collider in desks[voice].GetComponentsInChildren<Collider>())if(collider.name=="Desk / top")return bottom>collider.bounds.max.y+.005f;
        return false;
    }
    public string ReplyDocketCaption(int voice)=>replyCaptions[voice].text;
    public int ReplyWindowBits(int voice)=>(replyWindows[voice][0].activeInHierarchy?1:0)|(replyWindows[voice][1].activeInHierarchy?2:0);
    public void ConfigureReplyView(GameObject[] dockets,GameObject[] addenda,GameObject[] questions,GameObject[][] windows,TextMesh[] titles,TextMesh[] captions,TextMesh[] extras)
    {replyDockets=dockets;replyAddenda=addenda;replyQuestions=questions;replyWindows=windows;replyTitles=titles;replyCaptions=captions;addendumCaptions=extras;replyDocketPoses=new[]{new DeskPose(dockets[0].transform),new DeskPose(dockets[1].transform)};RefreshReplyView();}
    private void RefreshReplyView()
    {
        if(replyDockets==null||GameStateManager.Instance==null)return;var r=GameStateManager.Instance.Run;
        if(replyViewRun==r&&replyViewRevision==r.Revision&&replyViewVisible==Visible)return;
        replyViewRun=r;replyViewRevision=r.Revision;replyViewVisible=Visible;
        for(int v=0;v<2;v++)
        {
            var record=OfficeReplyRecord.Capture(r,v);replyDockets[v].SetActive(Visible&&record!=null);
            if(record==null)continue;
            replyTitles[v].text="AT REPLY / "+(record.Phase+1).ToString("00");replyCaptions[v].text=record.Label;
            for(int p=0;p<2;p++)replyWindows[v][p].SetActive((record.KnownBits&(1<<p))!=0);
            replyQuestions[v].SetActive(record.Turn==5);
            int later=record.LaterBits(r);replyAddenda[v].SetActive(later!=0);addendumCaptions[v].text=later==3?"LATER / 01 + 02":later==1?"LATER / 01":"LATER / 02";
        }
    }
    private void ResetReplyPose(int v){if(replyDocketPoses!=null)replyDocketPoses[v].Reset();}
    private bool ReplyPoseSettled(int v)=>replyDocketPoses==null||replyDocketPoses[v].Settled;
    private void PresentReplyGesture(int v,DeskReaction flags,float wave)
    {
        if(replyDocketPoses==null||(flags&DeskReaction.EarlyReply)==0)return;
        var pose=replyDocketPoses[v];pose.Target.localRotation=pose.Rotation*Quaternion.Euler(-9*wave,0,0);
    }
}
