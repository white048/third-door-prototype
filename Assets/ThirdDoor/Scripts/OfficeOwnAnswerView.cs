using UnityEngine;

public sealed partial class OfficeScenography
{
    private GameObject[] ownPages,ownMarks,ownStrikes;
    private TextMesh[] ownCaptions;
    private Transform ownStamp;
    private DeskPose[] ownPagePoses;
    private DeskPose ownStampPose;
    private RelationshipRun ownViewRun;private int ownViewRevision=-1;private bool ownViewVisible;
    public bool OwnPageVisible(int voice)=>ownPages[voice].activeInHierarchy;
    public bool LiveOwnMark(int voice)=>ownMarks[voice].activeInHierarchy&&!ownStrikes[voice].activeInHierarchy;
    public string OwnPageCaption(int voice)=>ownCaptions[voice].text;
    public float OwnCaptionHeight(int voice)=>ownCaptions[voice].GetComponent<Renderer>().bounds.size.y;
    public OfficeOwnAnswerKind OwnAnswerKind(int voice)=>OfficeOwnAnswerRecord.Capture(GameStateManager.Instance.Run,voice)?.Kind??OfficeOwnAnswerKind.None;
    public bool OwnStampSettled=>ownStampPose==null||ownStampPose.Settled;
    public Vector3 OwnStampPosition=>ownStamp.position;
    public void ConfigureOwnAnswers(GameObject[] pages,GameObject[] marks,GameObject[] strikes,TextMesh[] labels,Transform stamp,Transform[] leaves)
    {ownPages=pages;ownMarks=marks;ownStrikes=strikes;ownCaptions=labels;ownStamp=stamp;ownPagePoses=new[]{new DeskPose(leaves[0]),new DeskPose(leaves[1])};ownStampPose=new DeskPose(stamp);RefreshOwnAnswers();}
    private void RefreshOwnAnswers()
    {
        if(ownPages==null||GameStateManager.Instance==null)return;var r=GameStateManager.Instance.Run;
        if(ownViewRun==r&&ownViewRevision==r.Revision&&ownViewVisible==Visible)return;
        ownViewRun=r;ownViewRevision=r.Revision;ownViewVisible=Visible;
        for(int v=0;v<2;v++)
        {
            var record=OfficeOwnAnswerRecord.Capture(r,v);ownPages[v].SetActive(Visible&&record!=null);
            if(record==null)continue;
            ownCaptions[v].text=record.Label;ownMarks[v].SetActive(record.HasAnswer);ownStrikes[v].SetActive(!record.Active&&record.HasAnswer);
        }
    }
    private void ResetOwnPose(int v){if(ownPagePoses==null)return;ownPagePoses[v].Reset();if(v==0)ownStampPose.Reset();}
    private bool OwnPoseSettled(int v)=>ownPagePoses==null||ownPagePoses[v].Settled&&(v!=0||ownStampPose.Settled);
    private void PresentOwnGesture(int v,DeskReaction flags,float t,float wave)
    {
        if(ownPagePoses==null||(flags&DeskReaction.OwnAnswer)==0)return;
        var page=ownPagePoses[v];if(v==1)page.Target.localRotation=page.Rotation*Quaternion.Euler(-7*wave,0,0);
        if(v!=0)return;
        // A short movement over the ink pad; the separate signed page preserves the actual answer.
        float lift=t<.5f?Mathf.Sin(t*2*Mathf.PI)*.085f:Mathf.Sin((t-.5f)*2*Mathf.PI)*.035f;
        ownStamp.localPosition=ownStampPose.At+Vector3.up*lift;
    }
}
