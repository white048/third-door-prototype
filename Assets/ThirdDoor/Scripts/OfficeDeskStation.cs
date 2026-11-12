using UnityEngine;
using static NarrativeText;

public sealed class OfficeDeskStation : Interactable
{
    private int voice;
    private bool focused;
    private static int focusCount;
    public static bool Focused=>focusCount>0;
    public void Configure(int person){voice=person;}
    public override string PromptText=>L("[ E ]  读","[ E ]  READ ")+StoryCaseText.Person(voice)+L("桌上的纸","'S DESK PAPERS");
    public override bool CanInteract(PlayerController p)=>GameStateManager.Instance!=null&&GameStateManager.Instance.Run.StoryDeck&&CaseInfo.Active==CaseId.Office&&p!=null&&p.ControlsEnabled&&!IntroSequence.IsActive&&!ExhibitionHUD.Paused&&!NarrativeNotebook.Open;
    public override void SetFocused(bool value){base.SetFocused(value);if(focused==value)return;focused=value;focusCount+=value?1:-1;focusCount=Mathf.Max(0,focusCount);}
    private void OnDisable(){if(focused){focused=false;focusCount=Mathf.Max(0,focusCount-1);}}
    public override void Interact(PlayerController p)
    {
        if(!CanInteract(p))return;var stage=FindObjectOfType<OfficeScenography>();
        var run=GameStateManager.Instance.Run;var reply=OfficeReplyRecord.Capture(run,voice);
        var answer=OfficeOwnAnswerRecord.Capture(run,voice);if(answer!=null&&!answer.HasAnswer)answer=null;
        FindObjectOfType<DialogueUI>().ShowDeskReading(()=>StoryCaseText.Speaker(voice)+L(" / 桌面"," / DESK"),()=>stage.Describe(voice),()=>stage.Inventory(voice),
            reply==null?(System.Func<string>)null:()=>reply.Words,reply==null?(System.Func<string>)null:()=>reply.Notes(run),
            answer==null?(System.Func<string>)null:()=>answer.Words,answer==null?(System.Func<string>)null:()=>answer.Notes);
        AudioManager.Instance?.Play(GameSound.ChoiceClick,.2f);
    }
}
