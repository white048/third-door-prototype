using UnityEngine;
using static NarrativeText;

public sealed class WorkplanStation : Interactable
{
    public static bool Focused { get; private set; }
    private bool focused;
    public override string PromptText=>L("[ E ]  读当前工作计划","[ E ]  READ THE CURRENT WORK PLAN");
    public override bool CanInteract(PlayerController player)=>CaseInfo.Active==CaseId.Office&&player!=null&&player.ControlsEnabled&&!IntroSequence.IsActive&&!ExhibitionHUD.Paused&&!NarrativeNotebook.Open;
    public override void SetFocused(bool value){base.SetFocused(value);focused=value;Focused=value;}
    private void OnDisable(){if(focused){focused=false;Focused=false;}}
    public override void Interact(PlayerController player)
    {
        if(!CanInteract(player))return;
        FindObjectOfType<DialogueUI>().ShowLocalizedReflection(()=>L("工作计划 / ","WORK PLAN / ")+CaseDeckText.Phase(GameStateManager.Instance.Run.Phase),Read);
        AudioManager.Instance?.Play(GameSound.ChoiceClick,.2f);
    }
    private string Read()
    {
        var r=GameStateManager.Instance.Run;
        if(!r.DeckRules)return L("周五交草稿，评审放在白天。\n事由栏留白，公开安排仍可确认。","Friday draft. A daytime review.\nThe reason stays blank; the work plan can still be confirmed.");
        string plan=r.Phase==0?L("周五一点交稿，两点半评审。","FRIDAY / DRAFT AT 1 / REVIEW AT 2:30."):r.Phase==1?L("B 会议室，两点半。旧 A 室单已作废。","ROOM B / 2:30. THE OLD ROOM A SLIP IS VOID."):L("同事上传草稿，负责人发邀请。","COLLEAGUE UPLOADS. MANAGER SENDS THE INVITE.");
        if(r.StoryDeck)plan=r.Phase==0?L("周五一点上传，两点半评审，三点送印。","Friday: upload at 1, review at 2:30, print pickup at 3."):r.StoryAtDesk?L("两点半在何川工位。两把椅子，方岚带打印稿。","2:30 at Chuan's desk. Two chairs; Fang brings the printout."):r.CurrentStory==StoryBeat.ContactSheet?L("B 室两点半。新版联系人：方岚，旧登记作废。","Room B at 2:30. New contact: Fang Lan. Old entry void."):r.CurrentStory==StoryBeat.PencilCorrection?L("B 室两点半。划去附加保证，按本人原话确认。","Room B at 2:30. Cross out the added promise; confirm their actual words."):r.Phase==1?L("带日期的新版：B 室两点半，旧 A 室单作废。","Dated copy: room B at 2:30. Old room A slip void."):L("何川上传，方岚发邀请。后续回信直接交给本人。","Chuan uploads; Fang sends the invite. Later replies go to each person.");
        return plan+"\n01 "+(r.PublicPlanVerified(0)?L("已送齐","DELIVERED"):L("未送齐","PENDING"))+" / 02 "+(r.PublicPlanVerified(1)?L("已送齐","DELIVERED"):L("未送齐","PENDING"))+L(" / 待交接 "," / TASKS ")+r.CurrentTaskCount+"\n"+L("事由：__________","REASON: __________");
    }
}
