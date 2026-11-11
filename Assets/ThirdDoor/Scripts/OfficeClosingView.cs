using UnityEngine;
using static NarrativeText;

public sealed partial class OfficeScenography
{
    private GameObject[] closingFrames,closingChecks;
    private GameObject penCase,benchEnvelope;
    public bool ClosingMarkVisible(int voice)=>closingFrames[voice].activeInHierarchy;
    public bool OwnMarkSigned(int voice)=>closingChecks[voice].activeInHierarchy;
    public bool PenCaseVisible=>penCase.activeInHierarchy;
    public bool RestEnvelopeVisible=>benchEnvelope.activeInHierarchy;
    public void ConfigureClosingView(GameObject[] frames,GameObject[] checks,GameObject pencilCase,GameObject restEnvelope)
    {closingFrames=frames;closingChecks=checks;penCase=pencilCase;benchEnvelope=restEnvelope;recipientRevision=-1;}
    private void RefreshClosingView(RelationshipRun r)
    {
        if(closingFrames==null)return;
        for(int v=0;v<2;v++){closingFrames[v].SetActive(Visible&&r.Ended);closingChecks[v].SetActive(OfficeClosingText.Signed(r,v));}
        penCase.SetActive(Visible&&OfficeClosingText.PenAway(r));
        benchEnvelope.SetActive(Visible&&r.Ending==RelationshipEnding.Exhaustion&&r.Messages.Count>0);
    }
    private string ClosingInventory(int voice)
    {
        var r=GameStateManager.Instance.Run;var memory=OfficeRecipientText.EarlierReply(r,voice);
        return L("本场实际收件 / ","ACTUAL INCOMING / ")+IncomingPieces(voice)+" / 2\n"+OfficeClosingText.OwnPart(r,voice)+"\n\n"+OfficeClosingText.FollowUp(r,voice)+(memory!=null?"\n\n"+OfficeRecipientText.MemoryWords(memory):"");
    }
}
