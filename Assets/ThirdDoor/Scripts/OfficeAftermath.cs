using UnityEngine;
using static NarrativeText;

public enum OfficeAftermathKind { None,Copies,Original,Desk,Contact,Correction,Notice }

public sealed partial class OfficeScenography
{
    private GameObject editionRail,secondCopy,largePromise,largeStrike,contactCard,oldContactCard,oldRoomCopy,blankRoomCopy;
    private GameObject[] doorPlates;
    private TextMesh editionHeading,editionDetails,editionFooter,contactCaption,monitorCaption;
    private TextMesh[] doorCues;
    private Transform restingPen;
    private RelationshipRun aftermathRun;private int aftermathRevision=-1;private bool aftermathVisible;
    public OfficeAftermathKind AftermathKind {get;private set;}
    public bool AftermathVisible=>editionRail!=null&&editionRail.activeInHierarchy;
    public bool ContactFacingNew {get;private set;}
    public bool EditionTurnedOver {get;private set;}
    public bool PenSetAside {get;private set;}
    public string AftermathHeading=>editionHeading!=null?editionHeading.text:"";
    public string DoorCaption(int voice)=>doorCues[voice].text;
    public Vector3 AftermathPosition=>editionRail.transform.position;
    public void ConfigureAftermath(GameObject rail,TextMesh title,TextMesh detail,TextMesh foot,GameObject duplicate,GameObject promise,GameObject cross,GameObject[] plates,TextMesh[] cueText,GameObject contact,TextMesh name,GameObject oldName,GameObject oldEdition,GameObject reverse,TextMesh screen,Transform pen)
    {editionRail=rail;editionHeading=title;editionDetails=detail;editionFooter=foot;secondCopy=duplicate;largePromise=promise;largeStrike=cross;doorPlates=plates;doorCues=cueText;contactCard=contact;contactCaption=name;oldContactCard=oldName;oldRoomCopy=oldEdition;blankRoomCopy=reverse;monitorCaption=screen;restingPen=pen;RefreshAftermath();}
    public static OfficeAftermathKind KindFor(RelationshipRun r)
    {
        for(int v=0;v<2;v++){var m=r.MessageFrom(v);if(m!=null&&m.Assumed)return OfficeAftermathKind.Correction;}
        if(r.Phase==0)return OfficeAftermathKind.None;
        if(r.CurrentStory==StoryBeat.PostedPlan)return OfficeAftermathKind.Notice;
        if(r.CurrentStory==StoryBeat.DirectInvite)return OfficeAftermathKind.Contact;
        if(r.CurrentStory==StoryBeat.CorrectionCall)return OfficeAftermathKind.Correction;
        switch(r.StoryAt(1))
        {
            case StoryBeat.DeskReview:return OfficeAftermathKind.Desk;
            case StoryBeat.ContactSheet:return OfficeAftermathKind.Contact;
            case StoryBeat.PencilCorrection:return OfficeAftermathKind.Correction;
            case StoryBeat.DatedNotice:return OfficeAftermathKind.Original;
            default:return OfficeAftermathKind.Copies;
        }
    }
    public static bool ContactHasReachedDesk(RelationshipRun r)
    {
        foreach(var m in r.Messages)
        {
            if(m.Source==1&&(m.Story==(int)StoryBeat.ContactSheet||m.Story==(int)StoryBeat.DirectInvite))return true;
            if(m.Source==0&&((m.Story==(int)StoryBeat.ContactSheet&&(m.PublicProgress&1)!=0)||(m.Story==(int)StoryBeat.DirectInvite&&(m.PublicProgress&2)!=0)))return true;
        }
        return false;
    }
    private void RefreshAftermath()
    {
        if(editionRail==null||GameStateManager.Instance==null)return;var r=GameStateManager.Instance.Run;
        if(aftermathRun==r&&aftermathRevision==r.Revision&&aftermathVisible==Visible)return;
        aftermathRun=r;aftermathRevision=r.Revision;aftermathVisible=Visible;
        AftermathKind=Visible?KindFor(r):OfficeAftermathKind.None;editionRail.SetActive(Visible&&AftermathKind!=OfficeAftermathKind.None);
        bool assumed=false,corrected=false;foreach(var m in r.Messages)if(m.Phase==r.Phase&&m.Assumed)assumed=true;foreach(var e in r.Correspondence)if(e.CorrectedAssumption)corrected=true;
        string place=r.StoryAtDesk?"CHUAN'S DESK":"ROOM B";
        editionHeading.text=AftermathKind==OfficeAftermathKind.Copies?"FINAL / FINAL":AftermathKind==OfficeAftermathKind.Original?"DATED ORIGINAL":AftermathKind==OfficeAftermathKind.Desk?"REVIEW HERE":AftermathKind==OfficeAftermathKind.Contact?"CONTACT REVISED":AftermathKind==OfficeAftermathKind.Correction?(assumed?"IN PENCIL":"PROMISE CROSSED"):place;
        editionDetails.text=r.Phase==0?"ORIGINAL WORDS\nPENDING":AftermathKind==OfficeAftermathKind.Copies?"ROOM A / OLD\nROOM B / CURRENT":AftermathKind==OfficeAftermathKind.Contact?"FANG LAN\n"+place+" / 14:30":place+"\nREVIEW / 14:30";
        editionFooter.text=AftermathKind==OfficeAftermathKind.Copies?"CHECK THE CORNER / KEEP THE BACK":AftermathKind==OfficeAftermathKind.Original?"DATED COPY / RECEIPT BEHIND":AftermathKind==OfficeAftermathKind.Contact?"INVITE + REPLIES / FANG LAN":AftermathKind==OfficeAftermathKind.Correction?(assumed?"COURIER'S NOTE / NOT THEIR REPLY":"ACTUAL WORDS ON THE NEW SHEET"):AftermathKind==OfficeAftermathKind.Notice?"POSTED COPY / KEEP THIS ONE":"FANG / BRINGS THE PRINTOUT";
        secondCopy.SetActive(AftermathKind==OfficeAftermathKind.Copies);largePromise.SetActive(AftermathKind==OfficeAftermathKind.Correction);largeStrike.SetActive(corrected&&!assumed);
        for(int v=0;v<2;v++){doorPlates[v].SetActive(Visible&&!r.Ended);doorCues[v].text=DoorCue(r,v);}
        bool contactRelated=r.StoryAt(1)==StoryBeat.ContactSheet||r.CurrentStory==StoryBeat.DirectInvite;
        ContactFacingNew=Visible&&contactRelated&&ContactHasReachedDesk(r);contactCard.SetActive(Visible&&contactRelated);contactCaption.text=ContactFacingNew?"FANG LAN":"COURIER / OLD";oldContactCard.SetActive(Visible&&contactRelated&&!ContactFacingNew);
        bool editionRelated=!r.StoryAtDesk&&(r.StoryAt(1)==StoryBeat.DatedNotice||r.StoryAt(1)==StoryBeat.CarbonCopies||r.CurrentStory==StoryBeat.PostedPlan);
        bool editionReceived=false;foreach(var m in r.Messages)if(m.Source==0&&m.Phase>0&&!m.AtDesk&&(m.PublicProgress&1)!=0)editionReceived=true;
        EditionTurnedOver=Visible&&editionRelated&&editionReceived;
        oldRoomCopy.SetActive(Visible&&editionRelated&&!EditionTurnedOver);blankRoomCopy.SetActive(Visible&&editionRelated&&EditionTurnedOver);
        PenSetAside=Visible&&(r.Ended?OfficeClosingText.PenAway(r):r.Phase==2&&r.HearingRoom(1,r.MessageFrom(0))==2);
        restingPen.localPosition=PenSetAside?new Vector3(.32f,1.09f,.35f):new Vector3(-.42f,1.123f,-.25f);
        if(monitorCaption!=null)monitorCaption.text=r.StoryAtDesk?"PARAGRAPH 01 / READY":"DRAFT 01";
    }
    public static string DoorCue(RelationshipRun r,int voice)
    {
        if(r.Phase==2&&(voice==0?r.RedConsents:r.BlueConsents))return "MY PART / CONFIRMED";
        if(r.PendingPlanConfirmation(voice))return "MY PART / ASK ME";
        var own=r.MessageFrom(voice);if(own!=null&&own.Turn==(int)ReplyTurn.Complete)return "REPLY / WRITTEN";
        string first=r.PriorityAt(voice)==DispatchFragment.Request?(r.Phase==2?"INVITE":"REVIEW"):(r.Phase==0?"UPLOAD":r.Phase==1?(r.CurrentStory==StoryBeat.ContactSheet?"CONTACT":"EDITION"):voice==1?(r.StoryAtDesk?"READINESS":"PLACE"):"ATTENDANCE");
        int room=r.HearingRoom(voice,r.MessageFrom(1-voice));return first+" FIRST / "+room+(room==1?" ITEM":" ITEMS");
    }
    public string DoorNote(int voice)
    {
        var r=GameStateManager.Instance.Run;
        if(r.Phase==2&&(voice==0?r.RedConsents:r.BlueConsents))return L("本人已确认自己的那一项。","They confirmed their own part.");
        if(r.PendingPlanConfirmation(voice))return L("本人的那一项还需当面确认。","Their own part still needs asking.");
        var own=r.MessageFrom(voice);if(own!=null&&own.Turn==4)return L("本人的完整答复已写在纸背。","Their complete reply is on the back.");
        int room=r.HearingRoom(voice,r.MessageFrom(1-voice));return (r.PriorityAt(voice)==DispatchFragment.Fact?L("先说事实","Fact first"):L("先说安排","Proposal first"))+L("，基础接话可听 ","; room for ")+room+(room==1?L(" 项。"," basic item."):L(" 项。"," basic items."));
    }
    private string AftermathDeskLine(int voice,string fallback)
    {
        if(editionRail==null)return fallback;var r=GameStateManager.Instance.Run;
        if(voice==1&&contactCard.activeSelf)return ContactFacingNew?L("何川把写着方岚的那面翻过来，旧经手人栏朝下。","Chuan turns the Fang Lan card to the front. The old courier entry faces down."):L("何川屏幕旁仍朝外摆着旧登记那一面。","The old register still faces out beside Chuan's screen.");
        if(voice==1&&PenSetAside)return L("何川把笔搁到屏幕边，这次留出了两项工夫。","Chuan rests the pencil by the screen. There is room for two items this time.");
        if(voice==1&&EditionTurnedOver)return L("何川把旧 A 室单翻过去，留着背面写字。","Chuan turns the old room A slip over, keeping its back for notes.");
        if(voice==0&&r.CurrentStory==StoryBeat.PostedPlan)return L("方岚把新版钉在门边，桌上不再多抄一张。","Fang pins the new copy by the door. She leaves the desk copy alone.");
        return fallback;
    }
    public string ReadAftermath()
    {
        var r=GameStateManager.Instance.Run;
        string line=AftermathKind==OfficeAftermathKind.Copies?L("两张都写着‘最终版’。旧 A 室单留作背纸，当前安排用 B 室两点半。","Both say 'final'. Keep the old room A slip for its back; the current plan uses room B at 2:30."):AftermathKind==OfficeAftermathKind.Original?L("方岚把实际回执夹在日期原件后。B 室，两点半。","Fang clips the actual receipt behind the dated original. Room B, 2:30."):AftermathKind==OfficeAftermathKind.Desk?L("B 室被借走后，何川清出工位。方岚带打印稿，两点半在这里看稿。","Room B was taken. Chuan clears the desk; Fang brings the printout for a 2:30 review here."):AftermathKind==OfficeAftermathKind.Contact?L("新版登记写方岚。邀请和回信由她接手，旧经手人栏作废。","The new register names Fang. She handles the invite and replies; the old courier entry is void."):AftermathKind==OfficeAftermathKind.Correction?L("纸角保留附加保证的痕迹，当前保证状态仍以收件夹为准。","The margin keeps the added promise. The incoming trays show whether a guarantee is still in force."):L("这份新版留在门边。何川上传，方岚发邀请。","This copy stays beside the door. Chuan uploads; Fang sends the invitation.");
        string place=r.Phase==0?L("本场 / 周五草稿与白天评审。","THIS SCENE / Friday draft and daytime review."):L("当前地点 / ","CURRENT PLACE / ")+(r.StoryAtDesk?L("何川工位","Chuan's desk"):L("B 会议室","Room B"))+L("，两点半。"," at 2:30.");
        return line+"\n\n"+place+"\n\n"+L("这是门边的公开工作单。收信人实际收到的部分，留在各自收件夹中。","This is the public work sheet by the door. Each person's tray holds the items actually received.");
    }
}
