using UnityEngine;
using static NarrativeText;

// A readonly view of the run. Objects remember the same facts as the letters; no world prop advances play.
public sealed partial class OfficeScenography : MonoBehaviour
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
        Refresh();RefreshAftermath();RefreshRecipientView();RefreshPaperTraces();TickDeskReactions();if(!Visible)return;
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
        lifted=OfficeClosingText.PhoneOut(r);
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
        if(recipientSlips!=null)return RecipientInventory(voice);
        var r=GameStateManager.Instance.Run;var m=r.MessageFrom(1-voice);
        return L("本场收件  /  ","THIS SCENE / IN  ")+IncomingPieces(voice)+" / 2\n\n"+
            (WrittenVisible(voice)?L("纸背  /  本人已写答复","REVERSE / THEIR WRITTEN REPLY"):L("纸背  /  尚无完整答复","REVERSE / NO COMPLETE REPLY YET"))+"\n\n"+
            (m!=null&&m.TaskActive?L("清单  /  后续仍由你承担","LIST / FOLLOW-UP STILL YOURS"):m!=null&&m.TaskHandedOff?L("清单  /  已交回本人","LIST / HANDED BACK"):L("清单  /  没有挂在你名下","LIST / NONE UNDER YOUR NAME"))+"\n\n"+
            L("门前便签 / ","AT THE DOOR / ")+DoorNote(voice);
    }
    public string Describe(int voice)
    {
        string objectLine=voice==0?(PhoneLifted?L("听筒放在座机旁，这通电话由方岚自己打。","The receiver rests beside the phone. Fang makes this call herself."):OriginalVisible?L("带日期的原件夹在回执后，杯子搁在一旁。","The dated original is clipped behind the receipt. The cup is beside it."):ContactsVisible?L("旧联系人表压在新版下面，新名字是方岚。","The old contact sheet is under the new one. The new name is Fang Lan."):L("咖啡压着纸角，红笔圈了三点送印。","Coffee holds a paper corner down. A red pen circles the three o'clock pickup."))
            :BorrowedChairVisible?L("桌面清出了位置，第二把椅子借来了。","The desk is cleared. A second chair has been borrowed."):L("第一段还在屏幕上，键盘旁摊着几张草稿。","The first paragraph is on the screen. Draft pages lie beside the keyboard.");
        objectLine=AftermathDeskLine(voice,objectLine);
        if(GameStateManager.Instance.Run.Ended)objectLine=OfficeClosingText.Action(GameStateManager.Instance.Run,voice);
        string received=L("收件 / 来自 ","IN / FROM ")+StoryCaseText.Person(1-voice)+"\n"+ReceivedWords(voice,DispatchFragment.Fact)+"\n\n"+ReceivedWords(voice,DispatchFragment.Request);
        string pencil=PencilVisible(voice)?"\n\n"+(PencilCrossed(voice)?L("铅笔旁注：‘你保证’——已划去。","PENCIL NOTE: 'You guarantee it' — crossed out."):L("铅笔旁注：‘你保证’。","PENCIL NOTE: 'You guarantee it'.")):"";
        string earlier=EarlierPaperWords(voice);
        return objectLine+"\n\n"+received+pencil+(earlier.Length>0?"\n\n"+earlier:"");
    }
    public string ReceivedWords(int voice,DispatchFragment part)
    {
        var m=GameStateManager.Instance.Run.MessageFrom(1-voice);int bit=part==DispatchFragment.Fact?1:2;
        if(m==null||(m.PublicProgress&bit)==0)return part==DispatchFragment.Fact?L("事实 / 这一栏还空着。","FACT / This box is still empty."):L("安排 / 这一栏还空着。","PROPOSAL / This box is still empty.");
        return StoryCaseText.Fragment(m.Story,m.AtDesk,m.Source,part,DispatchTool.None,m.Turn);
    }
}
