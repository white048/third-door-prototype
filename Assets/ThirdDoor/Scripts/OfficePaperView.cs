using UnityEngine;

public sealed partial class OfficeScenography
{
    private GameObject[] traceRoots,traceClips,traceSplits,traceOpen,traceTask,traceReturned,traceArchives;
    private GameObject[][] archivePieces;
    private TextMesh[] archiveHeads,archiveCaptions;
    private DeskPose[] traceClipPose,traceTabPose;
    private OfficeAsideView aside;
    private RelationshipRun traceRun;private int traceRevision=-1;private bool traceVisible;
    public bool OriginalClipVisible(int v)=>traceClips[v].activeInHierarchy;
    public bool SplitClipsVisible(int v)=>traceSplits[v].activeInHierarchy;
    public bool OpenCornerVisible(int v)=>traceOpen[v].activeInHierarchy;
    public bool OwnerTabVisible(int v)=>traceReturned[v].activeInHierarchy;
    public bool EarlierPaperVisible(int v)=>traceArchives[v].activeInHierarchy;
    public string EarlierPaperCaption(int v)=>archiveCaptions[v].text;
    public int EarlierPaperPieces(int v)=>(archivePieces[v][0].activeInHierarchy?1:0)+(archivePieces[v][1].activeInHierarchy?1:0);
    public void ConfigurePaperTraces(GameObject[] roots,GameObject[] clips,GameObject[] split,GameObject[] open,GameObject[] assigned,GameObject[] returned,GameObject[] archives,GameObject[][] oldPieces,TextMesh[] heads,TextMesh[] captions,OfficeAsideView speech)
    {
        traceRoots=roots;traceClips=clips;traceSplits=split;traceOpen=open;traceTask=assigned;traceReturned=returned;traceArchives=archives;archivePieces=oldPieces;archiveHeads=heads;archiveCaptions=captions;aside=speech;
        traceClipPose=new[]{new DeskPose(clips[0].transform),new DeskPose(clips[1].transform)};
        traceTabPose=new[]{new DeskPose(returned[0].transform),new DeskPose(returned[1].transform)};RefreshPaperTraces();
    }
    private void RefreshPaperTraces()
    {
        if(traceRoots==null||GameStateManager.Instance==null)return;var r=GameStateManager.Instance.Run;
        if(traceRun==r&&traceRevision==r.Revision&&traceVisible==Visible)return;
        traceRun=r;traceRevision=r.Revision;traceVisible=Visible;
        for(int v=0;v<2;v++)
        {
            var now=OfficePaperTrace.Current(r,v);var old=OfficePaperTrace.Earlier(r,v);
            traceRoots[v].SetActive(Visible);traceArchives[v].SetActive(Visible&&old.HasPaper);
            traceClips[v].SetActive(Visible&&now.Bits==3&&now.Quoted&&!now.Split);
            traceSplits[v].SetActive(Visible&&now.Split);
            traceOpen[v].SetActive(Visible&&now.Bits!=0&&now.Bits!=3);
            traceTask[v].SetActive(Visible&&now.Assigned);traceReturned[v].SetActive(Visible&&now.Returned);
            archiveHeads[v].text=old.Message==null?"":"LAST TRIP / 0"+(old.Message.Phase+1);
            archiveCaptions[v].text=old.Caption;
            for(int p=0;p<2;p++)archivePieces[v][p].SetActive(old.HasPaper&&(old.Bits&(1<<p))!=0);
        }
    }
    private void PresentTraceGesture(int voice,DeskReaction flags,float wave,float t)
    {
        if(traceClipPose==null)return;
        if((flags&(DeskReaction.Fact|DeskReaction.Proposal))!=0)
        {var clip=traceClipPose[voice];clip.Target.localRotation=clip.Rotation*Quaternion.Euler(-32*wave,0,0);}
        if((flags&DeskReaction.ReturnedTask)!=0)
        {var tab=traceTabPose[voice];tab.Target.localPosition=tab.At+new Vector3(0,.07f*wave,-.22f*(1-t));}
    }
    private void ResetTracePose(int v){if(traceClipPose!=null){traceClipPose[v].Reset();traceTabPose[v].Reset();}}
    private bool TracePoseSettled(int v)=>traceClipPose==null||traceClipPose[v].Settled&&traceTabPose[v].Settled;
    private void PresentDeskAside(int v,DeskReaction flags)
    {
        if(aside==null||GameStateManager.Instance.Run.Ended)return;
        var r=GameStateManager.Instance.Run;var trace=OfficePaperTrace.Current(r,v);
        var kind=OfficeAsideText.Kind(flags,trace);if(kind!=OfficeAsideKind.None)aside.Show(r,v,kind);
    }
    public string EarlierPaperWords(int voice)=>OfficePaperTrace.Earlier(GameStateManager.Instance.Run,voice).Memory(voice);
}
