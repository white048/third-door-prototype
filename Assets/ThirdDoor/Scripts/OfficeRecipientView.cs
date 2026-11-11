using UnityEngine;
using static NarrativeText;

public sealed partial class OfficeScenography
{
    private GameObject[] recipientSlips;
    private TextMesh[] recipientHeads,recipientMemories;
    private DeskPose[] recipientPoses;
    private RelationshipRun recipientRun;private int recipientRevision=-1;private bool recipientVisible;
    public bool RecipientSlipVisible(int voice)=>recipientSlips[voice].activeInHierarchy;
    public string RecipientHeading(int voice)=>recipientHeads[voice].text;
    public string RecipientMemory(int voice)=>recipientMemories[voice].text;
    public void ConfigureRecipientView(GameObject[] slips,TextMesh[] heads,TextMesh[] memories)
    {
        recipientSlips=slips;recipientHeads=heads;recipientMemories=memories;recipientPoses=new[]{new DeskPose(slips[0].transform),new DeskPose(slips[1].transform)};RefreshRecipientView();
    }
    private void RefreshRecipientView()
    {
        if(recipientSlips==null||GameStateManager.Instance==null)return;var r=GameStateManager.Instance.Run;
        if(recipientRun==r&&recipientRevision==r.Revision&&recipientVisible==Visible)return;
        recipientRun=r;recipientRevision=r.Revision;recipientVisible=Visible;
        for(int v=0;v<2;v++)
        {
            var cue=OfficeRecipientText.Cue(r,v);var memory=OfficeRecipientText.EarlierReply(r,v);
            recipientSlips[v].SetActive(Visible&&(r.Ended||cue!=OfficeRecipientCue.None||memory!=null));
            recipientHeads[v].text=r.Ended?OfficeClosingText.Heading(r,v):OfficeRecipientText.Heading(cue);
            recipientMemories[v].text=memory!=null?OfficeRecipientText.MemoryLabel(memory):r.Ended?OfficeClosingText.Footer(r,v):v==0?"FANG LAN / RECEIVED SIDE":"HE CHUAN / RECEIVED SIDE";
        }
        RefreshClosingView(r);
    }
    private void ResetRecipientPose(int voice){if(recipientPoses!=null)recipientPoses[voice].Reset();}
    private bool RecipientPoseSettled(int voice)=>recipientPoses==null||recipientPoses[voice].Settled;
    private void PresentRecipientPushback(int voice,float wave)
    {if(recipientPoses!=null){var p=recipientPoses[voice];p.Target.localPosition=p.At+new Vector3(0,.035f*wave,-.09f*wave);p.Target.localRotation=p.Rotation*Quaternion.Euler(-5*wave,0,0);}}
    private string RecipientInventory(int voice)
    {
        var r=GameStateManager.Instance.Run;var m=r.MessageFrom(1-voice);var memory=OfficeRecipientText.EarlierReply(r,voice);
        if(r.Ended)return ClosingInventory(voice);
        string words=OfficeRecipientText.Words(r,voice);
        string list=m!=null&&m.TaskActive?L("后续仍找你","FOLLOW-UP: YOU"):m!=null&&m.TaskHandedOff?L("清单已交回","LIST HANDED BACK"):L("没有代办清单","NO ASSIGNED LIST");
        string counts=L("收件 ","IN ")+IncomingPieces(voice)+" / 2  ·  "+list;
        string reply=WrittenVisible(voice)?L("纸背 / 本人完整答复","REVERSE / THEIR REPLY"):L("纸背 / 尚无完整答复","REVERSE / NO COMPLETE REPLY");
        return (words.Length>0?StoryCaseText.Person(voice)+"\n"+words+"\n\n":"")+counts+"\n"+reply+(memory!=null?"\n\n"+OfficeRecipientText.MemoryWords(memory):"")+"\n\n"+DoorNote(voice);
    }
}
