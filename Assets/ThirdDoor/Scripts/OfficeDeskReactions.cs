using System;
using UnityEngine;

[Flags]
public enum DeskReaction { None=0,Fact=1,Proposal=2,Reply=4,ReturnedTask=8,Pencil=16,Correction=32,Question=64,EarlyReply=128,OwnAnswer=256 }

public sealed partial class OfficeScenography
{
    private sealed class DeskPose
    {
        public readonly Transform Target;public readonly Vector3 At,Size;public readonly Quaternion Rotation;
        public DeskPose(Transform target){Target=target;At=target.localPosition;Size=target.localScale;Rotation=target.localRotation;}
        public void Reset(){Target.localPosition=At;Target.localRotation=Rotation;Target.localScale=Size;}
        public bool Settled=>Vector3.Distance(Target.localPosition,At)<.0001f&&Quaternion.Angle(Target.localRotation,Rotation)<.01f&&Vector3.Distance(Target.localScale,Size)<.0001f;
    }
    private readonly DeskReaction[] pendingDesk=new DeskReaction[2],activeDesk=new DeskReaction[2],lastDesk=new DeskReaction[2];
    private readonly int[] oldPublic=new int[2];
    private readonly bool[] oldEarlyReply=new bool[2];
    private readonly OfficeOwnAnswerKind[] oldOwnAnswer=new OfficeOwnAnswerKind[2];
    private readonly bool[] oldWritten=new bool[2],oldTask=new bool[2],oldPencil=new bool[2],oldCross=new bool[2],oldAssumed=new bool[2];
    private readonly float[] deskTime=new float[2];
    private DeskPose[][] pagePose;
    private DeskPose[] replyPose,returnPose,notePose,crossPose,penPose;
    private AudioSource[] deskAudio;private AudioClip[] deskClips;
    private RelationshipRun reactionRun;private int reactionPhase=-1,reactionRevision=-1;
    private bool reactionVisible;private int reactionEvents;private RelationshipEnding reactionEnding;
    private PlayerController reactionPlayer;private DialogueUI reactionDialogue;private ExhibitionHUD reactionHud;
    public int ReactionsPlayed { get; private set; }
    public DeskReaction PendingReaction(int voice)=>pendingDesk[voice];
    public DeskReaction ActiveReaction(int voice)=>activeDesk[voice];
    public DeskReaction LastReaction(int voice)=>lastDesk[voice];
    public float ReactionTime(int voice)=>deskTime[voice];
    public bool DeskMotionSettled=>pagePose!=null&&Settled(0)&&Settled(1);
    public bool DeskFoleyReady=>deskClips!=null&&deskClips.Length==3&&deskClips[0].samples>0&&deskAudio[0].spatialBlend==1&&deskAudio[1].spatialBlend==1;
    internal AudioClip DeskFoleyClip(int kind)=>deskClips[kind];
    public void ConfigureDeskReactions(GameObject[] returned,Transform[] pens)
    {
        pagePose=new DeskPose[2][];replyPose=new DeskPose[2];returnPose=new DeskPose[2];notePose=new DeskPose[2];crossPose=new DeskPose[2];penPose=new DeskPose[2];deskAudio=new AudioSource[2];
        deskClips=new[]{MakeDeskSound(0),MakeDeskSound(1),MakeDeskSound(2)};
        var owner=new GameObject("Office / owned desk foley");owner.transform.SetParent(transform,false);owner.AddComponent<ExhibitionResourceLifetime>().Own(deskClips);
        reactionPlayer=FindObjectOfType<PlayerController>();reactionDialogue=FindObjectOfType<DialogueUI>();reactionHud=FindObjectOfType<ExhibitionHUD>();
        for(int v=0;v<2;v++)
        {
            pagePose[v]=new[]{new DeskPose(incoming[v][0].transform),new DeskPose(incoming[v][1].transform)};
            replyPose[v]=new DeskPose(written[v].transform);returnPose[v]=new DeskPose(returned[v].transform);notePose[v]=new DeskPose(pencils[v].transform);crossPose[v]=new DeskPose(crosses[v].transform);penPose[v]=new DeskPose(pens[v]);
            var sound=new GameObject("Desk / local paper sounds");sound.transform.SetParent(desks[v],false);sound.transform.localPosition=Vector3.up*1.15f;
            var source=sound.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=1;source.rolloffMode=AudioRolloffMode.Linear;source.minDistance=1.2f;source.maxDistance=8;source.dopplerLevel=0;deskAudio[v]=source;
        }
    }
    private void TickDeskReactions()
    {
        var state=GameStateManager.Instance;if(pagePose==null||state==null)return;var r=state.Run;
        bool reset=reactionRun!=r||reactionPhase!=r.Phase||reactionVisible!=Visible||reactionEnding!=r.Ending;
        if(reset&&aside!=null)aside.Clear();
        if(reset||reactionRevision!=r.Revision)
        {
            if(reactionRun!=r)ReactionsPlayed=0;
            for(int v=0;v<2;v++)
            {
                var m=r.MessageFrom(1-v);int bits=m==null?0:m.PublicProgress;
                var own=r.MessageFrom(v);bool earlyReply=own!=null&&(own.Turn==2||own.Turn==3||own.Turn==5);
                var ownAnswer=OfficeOwnAnswerRecord.Capture(r,v);var ownKind=ownAnswer==null?OfficeOwnAnswerKind.None:ownAnswer.Kind;
                if(reset){ResetDeskPose(v);pendingDesk[v]=activeDesk[v]=lastDesk[v]=DeskReaction.None;deskAudio[v].Stop();}
                else
                {
                    if((activeDesk[v]&DeskReaction.Question)!=0&&!OfficeRecipientText.PushesBack(OfficeRecipientText.LastAttempt(r,v)))
                    {ResetDeskPose(v);activeDesk[v]=DeskReaction.None;deskAudio[v].Stop();}
                    for(int i=reactionEvents;i<r.Correspondence.Count;i++)
                    {var e=r.Correspondence[i];if(e.Phase==r.Phase&&e.Source==1-v&&OfficeRecipientText.PushesBack(e))pendingDesk[v]|=DeskReaction.Question;}
                    int added=bits&~oldPublic[v];if((added&1)!=0)pendingDesk[v]|=DeskReaction.Fact;if((added&2)!=0)pendingDesk[v]|=DeskReaction.Proposal;
                    if(WrittenVisible(v)&&!oldWritten[v])pendingDesk[v]|=DeskReaction.Reply;
                    if(earlyReply&&!oldEarlyReply[v])pendingDesk[v]|=DeskReaction.EarlyReply;
                    if(ownAnswer!=null&&ownAnswer.HasAnswer&&ownKind!=oldOwnAnswer[v])pendingDesk[v]|=DeskReaction.OwnAnswer;
                    if(oldTask[v]&&m!=null&&!m.TaskActive&&m.TaskHandedOff)pendingDesk[v]|=DeskReaction.ReturnedTask;
                    if(PencilVisible(v)&&(!oldPencil[v]||m!=null&&m.Assumed&&!oldAssumed[v]))pendingDesk[v]|=DeskReaction.Pencil;
                    if(PencilCrossed(v)&&!oldCross[v])pendingDesk[v]|=DeskReaction.Correction;
                }
                oldPublic[v]=bits;oldWritten[v]=WrittenVisible(v);oldTask[v]=m!=null&&m.TaskActive;oldPencil[v]=PencilVisible(v);oldCross[v]=PencilCrossed(v);oldAssumed[v]=m!=null&&m.Assumed;
                oldEarlyReply[v]=earlyReply;
                oldOwnAnswer[v]=ownKind;
            }
            reactionRun=r;reactionPhase=r.Phase;reactionRevision=r.Revision;reactionVisible=Visible;reactionEnding=r.Ending;reactionEvents=r.Correspondence.Count;
        }
        if(!Visible)return;
        for(int v=0;v<2;v++)
        {
            if(activeDesk[v]==DeskReaction.None&&pendingDesk[v]!=DeskReaction.None)
            {
                if(!CanPresentDesk(v))continue;
                var cue=pendingDesk[v];pendingDesk[v]=DeskReaction.None;
                if(!OfficeRecipientText.PushesBack(OfficeRecipientText.LastAttempt(r,v)))cue&=~DeskReaction.Question;
                if(!WrittenVisible(v))cue&=~DeskReaction.Reply;if(!PencilCrossed(v))cue&=~DeskReaction.Correction;if(oldTask[v])cue&=~DeskReaction.ReturnedTask;
                if(!(OfficeOwnAnswerRecord.Capture(r,v)?.HasAnswer??false))cue&=~DeskReaction.OwnAnswer;
                if(cue==DeskReaction.None)continue;
                activeDesk[v]=lastDesk[v]=cue;deskTime[v]=0;ReactionsPlayed++;
                BeginWorkingGesture(v);
                PresentDeskAside(v,cue);
                if((cue&DeskReaction.ReturnedTask)!=0)returnPose[v].Target.gameObject.SetActive(true);
                int clip=(cue&DeskReaction.OwnAnswer)!=0?(v==0?1:2):(cue&DeskReaction.ReturnedTask)!=0?1:(cue&(DeskReaction.Correction|DeskReaction.Pencil))!=0?2:0;
                deskAudio[v].PlayOneShot(deskClips[clip],.35f);
            }
            if(activeDesk[v]==DeskReaction.None||!DeskWorldOpen())continue;
            deskTime[v]+=Time.deltaTime;float t=Mathf.Clamp01(deskTime[v]/.85f),wave=Mathf.Sin(t*Mathf.PI);var flags=activeDesk[v];
            for(int part=0;part<2;part++)if((flags&(part==0?DeskReaction.Fact:DeskReaction.Proposal))!=0)
            {var pose=pagePose[v][part];pose.Target.localPosition=pose.At+new Vector3((v==0?-1:1)*.035f*wave,.045f*wave,0);pose.Target.localRotation=pose.Rotation*Quaternion.Euler(0,4*wave,0);}
            if((flags&DeskReaction.Reply)!=0){replyPose[v].Target.localRotation=replyPose[v].Rotation*Quaternion.Euler(6*wave,0,0);replyPose[v].Target.localPosition=replyPose[v].At+Vector3.up*.025f*wave;}
            if((flags&DeskReaction.Pencil)!=0)notePose[v].Target.localRotation=notePose[v].Rotation*Quaternion.Euler(0,5*wave,0);
            if((flags&DeskReaction.Correction)!=0)crossPose[v].Target.localScale=new Vector3(crossPose[v].Size.x*Mathf.SmoothStep(0,1,t),crossPose[v].Size.y,crossPose[v].Size.z);
            if((flags&DeskReaction.Question)!=0)PresentRecipientPushback(v,wave);
            if((flags&DeskReaction.ReturnedTask)!=0){var pose=returnPose[v];pose.Target.localPosition=pose.At+new Vector3(.12f*t,.08f*wave,-.26f*t);pose.Target.localRotation=pose.Rotation*Quaternion.Euler(0,-20*t,0);pose.Target.localScale=new Vector3(pose.Size.x*(1-.8f*t),pose.Size.y,pose.Size.z);}
            penPose[v].Target.localRotation=penPose[v].Rotation*Quaternion.Euler(0,(v==0?-7:11)*wave,0);
            PresentTraceGesture(v,flags,wave,t);
            PresentWorkingGesture(v,t);
            PresentReplyGesture(v,flags,wave);
            PresentOwnGesture(v,flags,t,wave);
            if(t>=1){ResetDeskPose(v);activeDesk[v]=DeskReaction.None;}
        }
    }
    internal bool CanPresentDesk(int voice)
    {
        if(!DeskWorldOpen())return false;
        var camera=reactionPlayer.PlayerCamera;var focus=desks[voice].position+Vector3.up*1.15f;var delta=focus-camera.transform.position;
        return delta.sqrMagnitude<25&&Vector3.Dot(camera.transform.forward,delta.normalized)>.84f&&!Physics.Linecast(camera.transform.position,focus,~0,QueryTriggerInteraction.Ignore);
    }
    internal bool CanReadDeskAside(int voice)
    {
        if(!DeskWorldOpen())return false;
        var camera=reactionPlayer.PlayerCamera;var delta=desks[voice].position+Vector3.up*1.15f-camera.transform.position;
        // The gesture has already passed the visibility ray. Let its line remain readable
        // while the player glances at the paper corner instead of requiring that exact ray again.
        return delta.sqrMagnitude<25&&Vector3.Dot(camera.transform.forward,delta.normalized)>.70f;
    }
    private bool DeskWorldOpen()=>reactionPlayer!=null&&reactionPlayer.ControlsEnabled&&!ExhibitionHUD.Paused&&!IntroSequence.IsActive&&!NarrativeNotebook.Open&&!reactionDialogue.IsDialogueOpen&&(!GameStateManager.Instance.Run.Ended||reactionHud.EndingFolded);
    private void ResetDeskPose(int v)
    {foreach(var pose in pagePose[v])pose.Reset();replyPose[v].Reset();returnPose[v].Reset();returnPose[v].Target.gameObject.SetActive(false);notePose[v].Reset();crossPose[v].Reset();penPose[v].Reset();ResetRecipientPose(v);ResetTracePose(v);ResetReplyPose(v);ResetOwnPose(v);SetWorkingPose(v);}
    private bool Settled(int v)
    {return activeDesk[v]==DeskReaction.None&&pagePose[v][0].Settled&&pagePose[v][1].Settled&&replyPose[v].Settled&&returnPose[v].Settled&&!returnPose[v].Target.gameObject.activeSelf&&notePose[v].Settled&&crossPose[v].Settled&&penPose[v].Settled&&RecipientPoseSettled(v)&&TracePoseSettled(v)&&ReplyPoseSettled(v)&&OwnPoseSettled(v)&&WorkingPoseSettled;}
    private static AudioClip MakeDeskSound(int kind)
    {
        const int rate=22050;int count=kind==1?2205:3969;var data=new float[count];var random=new System.Random(141+kind);float last=0,low=0;
        for(int i=0;i<count;i++)
        {
            float t=i/(float)rate,n=(float)random.NextDouble()*2-1;low=Mathf.Lerp(low,n,.18f);float edge=n-last;last=n;
            float envelope=Mathf.Sin(i/(float)(count-1)*Mathf.PI);
            data[i]=kind==1?(Mathf.Sin(t*2*Mathf.PI*940)*.19f+low*.22f)*Mathf.Exp(-t*65)*envelope:kind==2?edge*.11f*envelope*(.6f+.4f*Mathf.Sin(t*130)):low*.36f*envelope*(.55f+.45f*Mathf.Sin(t*62));
        }
        var clip=AudioClip.Create(kind==0?"Paper settling":kind==1?"Binder released":"Graphite stroke",count,1,rate,false);clip.SetData(data,0);return clip;
    }
}
