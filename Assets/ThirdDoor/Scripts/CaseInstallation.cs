using UnityEngine;

// Physical prints follow the selected case even when the title changes after scene construction.
public sealed class CaseInstallation : MonoBehaviour
{
    private GameObject workplan,agreement;
    private TextMesh[] doorFaces,doorHeadings;
    private TextMesh receipt;
    private TextMesh workHeading,workDetails;
    public string PrintedWorkplan=>workDetails!=null?workDetails.text:"";
    private CaseId selected=(CaseId)(-1);
    private RelationshipRun observed;
    private int revision=-1;

    public void Configure(GameObject board,GameObject tablePaper,TextMesh[] faces,TextMesh[] headings,TextMesh publicReceipt,TextMesh heading,TextMesh details)
    {
        workplan=board;agreement=tablePaper;doorFaces=faces;doorHeadings=headings;receipt=publicReceipt;workHeading=heading;workDetails=details;
        Refresh();
    }

    private void LateUpdate(){Refresh();}
    private void Refresh()
    {
        var state=GameStateManager.Instance;
        CaseId active=CaseInfo.Active;
        RelationshipRun run=state!=null?state.Run:null;
        int nextRevision=run!=null?run.Revision:-1;
        if(selected==active&&observed==run&&revision==nextRevision)return;
        selected=active;observed=run;revision=nextRevision;
        bool office=active==CaseId.Office;
        workplan.SetActive(office);
        agreement.SetActive(office&&run!=null&&run.Case==CaseId.Office&&run.Ending==RelationshipEnding.SharedTable&&!(run.StoryDeck&&run.StoryAtDesk));
        bool story=office&&run!=null&&run.StoryDeck;
        string[] names=story?new[]{"FANG LAN","HE CHUAN"}:office?new[]{"THE MANAGER","THE COLLEAGUE"}:new[]{"THE WEIGHT","THE DISTANCE"};
        for(int i=0;i<2;i++)
        {
            if(doorFaces[i]!=null)doorFaces[i].text=names[i];
            if(doorHeadings[i]!=null)doorHeadings[i].text="0"+(i+1)+" / "+names[i];
        }
        bool delivered=office&&run!=null&&run.Case==CaseId.Office&&run.OfficePublicRequestDelivered;
        bool deck=office&&run!=null&&run.DeckRules&&!IntroSequence.IsActive;
        if(workHeading!=null)workHeading.text=deck?(run.Phase==0?"01 / THE FIRST PLAN":run.Phase==1?"02 / REVISED NOTICE":"03 / HANDOFF"):"DELIVERABLES";
        if(workDetails!=null)workDetails.text=deck?(run.Phase==0?"FRIDAY / DRAFT AT 1\nREVIEW AT 2:30":run.Phase==1?"ROOM B / 2:30\nOLD ROOM A SLIP VOID":"COLLEAGUE / UPLOAD\nMANAGER / INVITE"):"FRIDAY DRAFT\nDAYTIME REVIEW";
        if(story&&deck)
        {
            if(workHeading!=null)workHeading.text=run.Phase==0?"01 / THE PICKUP":run.Phase==1?"02 / NEW COPY":"03 / THEIR REPLIES";
            if(workDetails!=null)workDetails.text=run.Phase==0?"DRAFT 1 / REVIEW 2:30\nPRINT PICKUP / 3 PM":run.StoryAtDesk?"CHUAN'S DESK / 2:30\nTWO CHAIRS / PRINTED DRAFT":run.CurrentStory==StoryBeat.ContactSheet?"ROOM B / 2:30\nCONTACT / FANG LAN":run.CurrentStory==StoryBeat.PencilCorrection?"ROOM B / 2:30\nPENCIL PROMISE / VOID":run.Phase==1?"DATED COPY / ROOM B\nOLD ROOM A SLIP VOID":"CHUAN / UPLOAD\nFANG / INVITE";
        }
        if(receipt!=null)
        {
            receipt.text=delivered?"PUBLIC REQUEST / DELIVERED":"PUBLIC REQUEST / NOT YET CARRIED";
            if(deck)receipt.text="01 "+(run.PublicPlanVerified(0)?"[X]":"[ ]")+"   02 "+(run.PublicPlanVerified(1)?"[X]":"[ ]")+"   TASKS "+run.CurrentTaskCount;
            receipt.color=delivered?ExhibitionDesign.Ink:ExhibitionDesign.Red;
        }
    }
}
