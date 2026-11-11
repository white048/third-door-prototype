using UnityEngine;

public sealed partial class OfficeScenography
{
    private Transform workCup,workLamp;
    private Vector3 cupHome,cupTarget,cupFrom;
    private Quaternion lampHome,lampTarget,lampFrom;
    private RelationshipRun workRun;private int workPhase=-1,workRevision=-1;private RelationshipEnding workEnding;private bool workVisible;
    public bool CupCornerCleared {get;private set;}
    public bool LampAtList {get;private set;}
    public bool WorkingPoseSettled=>workCup==null||
        (pendingDesk[0]!=DeskReaction.None&&activeDesk[0]==DeskReaction.None||WorkingPropAtTarget(0))&&
        (pendingDesk[1]!=DeskReaction.None&&activeDesk[1]==DeskReaction.None||WorkingPropAtTarget(1));
    public bool WorkingPropAtTarget(int voice)=>workCup==null||(voice==0?Vector3.Distance(workCup.localPosition,cupTarget)<.0001f:Quaternion.Angle(workLamp.localRotation,lampTarget)<.01f);
    public Vector3 WorkingCupPosition=>workCup.localPosition;
    public Quaternion WorkingLampRotation=>workLamp.localRotation;
    public void ConfigureWorkingProps(Transform cup,Transform lamp)
    {workCup=cup;workLamp=lamp;cupHome=cup.localPosition;lampHome=lamp.localRotation;RefreshWorkingProps();}
    private void RefreshWorkingProps()
    {
        if(workCup==null||GameStateManager.Instance==null)return;var r=GameStateManager.Instance.Run;
        if(workRun==r&&workRevision==r.Revision&&workVisible==Visible)return;
        bool snap=workRun!=r||workPhase!=r.Phase||workEnding!=r.Ending||workVisible!=Visible;
        var fang=r.MessageFrom(1);var chuan=r.MessageFrom(0);
        CupCornerCleared=Visible&&fang!=null&&fang.PublicProgress==3&&!fang.Assumed&&!fang.TaskActive;
        LampAtList=Visible&&chuan!=null&&(chuan.TaskActive||chuan.PublicProgress>0&&chuan.PublicProgress<3);
        cupTarget=cupHome+(CupCornerCleared?new Vector3(-.28f,-.015f,.105f):Vector3.zero);
        float angle=LampAtList?(chuan.TaskActive?-36:-18):0;
        lampTarget=Quaternion.Euler(0,angle,0)*lampHome;
        workRun=r;workPhase=r.Phase;workRevision=r.Revision;workEnding=r.Ending;workVisible=Visible;
        if(snap){SetWorkingPose(0);SetWorkingPose(1);}
    }
    private void BeginWorkingGesture(int voice)
    {if(workCup==null)return;if(voice==0)cupFrom=workCup.localPosition;else lampFrom=workLamp.localRotation;}
    private void PresentWorkingGesture(int voice,float t)
    {
        if(workCup==null)return;float eased=Mathf.SmoothStep(0,1,t);
        if(voice==0)workCup.localPosition=Vector3.Lerp(cupFrom,cupTarget,eased);
        else workLamp.localRotation=Quaternion.Slerp(lampFrom,lampTarget,eased);
    }
    private void SetWorkingPose(int voice)
    {if(workCup==null)return;if(voice==0)workCup.localPosition=cupTarget;else workLamp.localRotation=lampTarget;}
    private string WorkingCupLine()
    {
        if(!CupCornerCleared)return NarrativeText.L("咖啡压着纸角，红笔圈了三点送印。","Coffee holds a paper corner down. A red pen circles the three o'clock pickup.");
        return WorkingPropAtTarget(0)?NarrativeText.L("杯子挪到纸外，取件单旁腾出了一角。","The cup is off the paper, leaving a corner clear beside the pickup slip.")
            :NarrativeText.L("杯子正往纸外挪，收件单先留在手边。","The cup is being moved off the paper. The incoming copy stays close to hand.");
    }
}
