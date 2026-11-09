using UnityEngine;
using static NarrativeText;

// A readonly view of the run. Objects remember the same facts as the letters; no world prop advances play.
public sealed class OfficeScenography : MonoBehaviour
{
    private GameObject visible,clutter,borrowed,original,contacts,printout;
    private Transform[] desks;
    private GameObject[][] incoming;
    private GameObject[] outgoing,written,bands,pencils,crosses,carried;
    private Transform handset;
    private LineRenderer phoneCord;
    private TextMesh exitLegend,printoutLabel;
    private RelationshipRun observed;
    private CaseId active=(CaseId)(-1);
    private int revision=-1;
    private bool lifted;
    public bool Visible=>visible!=null&&visible.activeSelf;
    public bool BorrowedChairVisible=>borrowed!=null&&borrowed.activeInHierarchy;
    public bool ClutterVisible=>clutter!=null&&clutter.activeInHierarchy;
    public bool OriginalVisible=>original!=null&&original.activeInHierarchy;
    public bool ContactsVisible=>contacts!=null&&contacts.activeInHierarchy;
    public bool PhoneLifted=>Visible&&lifted;
    public bool PrintoutVisible=>printout!=null&&printout.activeInHierarchy;
    public Vector3 DeskPosition(int voice)=>desks[voice].position;
    public int IncomingPieces(int voice){int count=0;foreach(var page in incoming[voice])if(page.activeInHierarchy)count++;return count;}
    public int TaskBands{get{int count=0;foreach(var band in bands)if(band.activeInHierarchy)count++;return count;}}
    public bool WrittenVisible(int voice)=>written[voice].activeInHierarchy;
    public bool PencilVisible(int voice)=>pencils[voice].activeInHierarchy;
    public bool PencilCrossed(int voice)=>crosses[voice].activeInHierarchy;
    public string PrintoutCaption=>printoutLabel!=null?printoutLabel.text:"";
    public bool CordConnected=>phoneCord!=null&&Vector3.Distance(phoneCord.GetPosition(phoneCord.positionCount-1),new Vector3(-.24f,.055f,.08f))<.001f&&Vector3.Distance(phoneCord.GetPosition(0),handset.localPosition+handset.localRotation*new Vector3(-.21f,-.025f,0))<.001f;
    public void Configure(GameObject artwork,Transform[] workdesks,GameObject[][] inPages,GameObject[] outPages,GameObject[] replies,GameObject[] taskBands,GameObject[] pencilNotes,GameObject[] pencilLines,GameObject[] loadLetters,GameObject paperPile,GameObject extraChair,GameObject dated,GameObject register,GameObject printed,Transform receiver,TextMesh legend)
    {
        visible=artwork;desks=workdesks;incoming=inPages;outgoing=outPages;written=replies;bands=taskBands;pencils=pencilNotes;crosses=pencilLines;carried=loadLetters;
        clutter=paperPile;borrowed=extraChair;original=dated;contacts=register;printout=printed;handset=receiver;exitLegend=legend;
        printoutLabel=printout.GetComponentInChildren<TextMesh>(true);phoneCord=handset.parent.GetComponentInChildren<LineRenderer>(true);Refresh();
    }
    private void LateUpdate()
    {
        Refresh();if(!Visible)return;
        var at=lifted?new Vector3(.16f,.08f,-.24f):new Vector3(0,.18f,.12f);
        var angle=lifted?Quaternion.Euler(0,-18,0):Quaternion.identity;
        handset.localPosition=Vector3.Lerp(handset.localPosition,at,Time.deltaTime*6);
        handset.localRotation=Quaternion.Slerp(handset.localRotation,angle,Time.deltaTime*6);
        if(phoneCord!=null)for(int i=0;i<phoneCord.positionCount;i++)
        {float t=i/(float)(phoneCord.positionCount-1);float sag=Mathf.Sin(t*Mathf.PI);var p=Vector3.Lerp(handset.localPosition+handset.localRotation*new Vector3(-.21f,-.025f,0),new Vector3(-.24f,.055f,.08f),t);p.y-=sag*.25f;p.x+=Mathf.Sin(t*46)*.018f*sag;p.z+=Mathf.Cos(t*46)*.018f*sag;phoneCord.SetPosition(i,p);}
    }
    private void Refresh()
    {
        var state=GameStateManager.Instance;if(state==null||visible==null)return;var r=state.Run;
        if(observed==r&&revision==r.Revision&&active==CaseInfo.Active)return;
        observed=r;revision=r.Revision;active=CaseInfo.Active;
        bool office=active==CaseId.Office&&r.Case==CaseId.Office&&r.StoryDeck;visible.SetActive(office);
        if(exitLegend!=null)exitLegend.text=!office?"YOU MAY CARE.\nYOU MAY LEAVE.":r.Phase==0?"FRIDAY\nPRINT PICKUP / 15:00":r.StoryAtDesk?"CHUAN'S DESK\nREVIEW / 14:30":"ROOM B\nREVIEW / 14:30";
        if(!office){lifted=false;return;}
        clutter.SetActive(!r.StoryAtDesk);borrowed.SetActive(r.StoryAtDesk);
        original.SetActive(r.StoryAt(1)==StoryBeat.DatedNotice||r.CurrentStory==StoryBeat.PostedPlan);
        contacts.SetActive(r.StoryAt(1)==StoryBeat.ContactSheet||r.CurrentStory==StoryBeat.DirectInvite);
        printout.SetActive(r.StoryAtDesk&&r.Phase>=2);
        if(printoutLabel!=null)printoutLabel.text=r.Ending==RelationshipEnding.SharedTable?"CONFIRMED / 14:30":"REVIEW / 14:30";
        lifted=r.CurrentStory==StoryBeat.DirectInvite;
        int promised=0,corrected=0;
        foreach(var e in r.Correspondence)
        {if(e.Provisional||e.CorrectedAssumption)promised|=1<<(1-e.Source);if(e.CorrectedAssumption)corrected|=1<<(1-e.Source);}
        for(int voice=0;voice<2;voice++)
        {
            var received=r.MessageFrom(1-voice);var sent=r.MessageFrom(voice);int bits=received==null?0:received.PublicProgress;
            for(int part=0;part<2;part++)incoming[voice][part].SetActive((bits&(1<<part))!=0);
            outgoing[voice].SetActive(sent!=null);written[voice].SetActive(sent!=null&&sent.Turn==(int)ReplyTurn.Complete);
            bands[voice].SetActive(received!=null&&received.TaskActive);
            pencils[voice].SetActive((promised&(1<<voice))!=0);
            crosses[voice].SetActive((corrected&(1<<voice))!=0&&(received==null||!received.Assumed));
        }
        for(int i=0;i<carried.Length;i++)carried[i].SetActive(i<r.Load&&!RelationshipRun.OpensExit(r.Ending));
    }
    public string Inventory(int voice)
    {
        var r=GameStateManager.Instance.Run;var m=r.MessageFrom(1-voice);
        return L("本场收件  /  ","THIS SCENE / IN  ")+IncomingPieces(voice)+" / 2\n\n"+
            (WrittenVisible(voice)?L("纸背  /  本人已写答复","REVERSE / THEIR WRITTEN REPLY"):L("纸背  /  尚无完整答复","REVERSE / NO COMPLETE REPLY YET"))+"\n\n"+
            (m!=null&&m.TaskActive?L("清单  /  后续仍由你承担","LIST / FOLLOW-UP STILL YOURS"):m!=null&&m.TaskHandedOff?L("清单  /  已交回本人","LIST / HANDED BACK"):L("清单  /  没有挂在你名下","LIST / NONE UNDER YOUR NAME"))+"\n\n"+
            L("空格或 E 返回，随时可以再看。","SPACE or E returns. Come back any time.");
    }
    public string Describe(int voice)
    {
        var r=GameStateManager.Instance.Run;var m=r.MessageFrom(1-voice);var reply=r.MessageFrom(voice);
        string objectLine=voice==0?(PhoneLifted?L("听筒离开了底座，方岚接下这通电话。","The receiver is off its cradle. Fang is taking this call."):OriginalVisible?L("带日期的原件夹在回执后，杯子挪到一旁。","The dated original is clipped behind the receipt. The cup is set aside."):ContactsVisible?L("旧联系人表压在新版下面，新名字是方岚。","The old contact sheet is under the new one. The new name is Fang Lan."):L("咖啡压着纸角，红笔圈了三点送印。","Coffee holds a paper corner down. A red pen circles the three o'clock pickup."))
            :BorrowedChairVisible?L("桌面清出了位置，第二把椅子借来了。","The desk is cleared. A second chair has been borrowed."):L("第一段还在屏幕上，键盘旁摊着几张草稿。","The first paragraph is on the screen. Draft pages lie beside the keyboard.");
        string received=m==null||m.PublicProgress==0?L("收件夹还没有两项原话。","The incoming tray has no public items yet."):m.PublicProgress==1?L("收件页填了事实，安排一栏还空着。","The fact is on the page. The proposal box is still empty."):m.PublicProgress==2?L("安排已经收到，事实那一栏还空着。","The proposal has arrived. The fact box is still empty."):L("两项原话都已收到。","Both public items have arrived.");
        if(m!=null&&m.Assumed)received=L("角上添了一句铅笔保证，原话还没送齐。","A pencilled guarantee is in the corner. The actual items haven't both arrived.");
        string back=m!=null&&m.TaskActive?L("清单后续仍挂在你名下。","The list's follow-up is still under your name."):reply!=null&&reply.Turn==4?L("纸背留着本人写给这一版的答复。","The reverse holds their own reply to this edition."):PencilVisible(voice)?L("铅笔印还在，原话的记录留在长卷里。","The pencil mark remains. The actual words stay in the paper trail."):L("纸可以慢慢读，不花余力。","Take your time reading. No BREATH is spent.");
        return objectLine+"\n"+received+"\n"+back;
    }
}
