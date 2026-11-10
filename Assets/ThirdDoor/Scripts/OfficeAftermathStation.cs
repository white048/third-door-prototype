using UnityEngine;
using static NarrativeText;

public sealed class OfficeAftermathStation : Interactable
{
    public override string PromptText=>L("[ E ]  读门边留下的工作单","[ E ]  READ THE NOTICE BY THE DOOR");
    public override bool CanInteract(PlayerController player)=>player!=null&&player.ControlsEnabled&&CaseInfo.Active==CaseId.Office&&GameStateManager.Instance.Run.StoryDeck&&!IntroSequence.IsActive&&!ExhibitionHUD.Paused&&!NarrativeNotebook.Open;
    public override void Interact(PlayerController player)
    {
        if(!CanInteract(player))return;var office=FindObjectOfType<OfficeScenography>();
        FindObjectOfType<DialogueUI>().ShowDeskReading(()=>L("门边工作单 / ","DOOR NOTICE / ")+StoryCaseText.Title(GameStateManager.Instance.Run.CurrentStory),office.ReadAftermath,()=>L("方岚的公开安排\n\n收件和本人确认分别记录。\n\n空格或 E 返回。","FANG'S PUBLIC PLAN\n\nDelivery and each person's confirmation are recorded separately.\n\nSPACE or E returns."));
        AudioManager.Instance?.Play(GameSound.ChoiceClick,.2f);
    }
}
