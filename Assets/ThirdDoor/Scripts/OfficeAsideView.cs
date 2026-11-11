using UnityEngine;
using static NarrativeText;

// A short line accompanies the actual desk gesture, without taking input or advancing time.
public sealed class OfficeAsideView : MonoBehaviour
{
    private OfficeScenography room;private CanvasGroup group;private ExhibitionText speaker,words;
    private PlayerController player;private DialogueUI dialogue;
    private RelationshipRun owner;private int phase,eventCount,voice=-1;
    private OfficeAsideKind kind;private float elapsed;
    public OfficeAsideContext Context {get;private set;}
    public bool Visible=>group!=null&&group.alpha>.01f;
    public int ShownCount {get;private set;}
    public int Voice=>voice;
    public OfficeAsideKind Kind=>kind;
    public float Elapsed=>elapsed;
    public string Words=>words.text;
    public bool WantsVisible=>kind!=OfficeAsideKind.None&&room!=null&&GameStateManager.Instance!=null
        &&ReferenceEquals(owner,GameStateManager.Instance.Run)&&phase==owner.Phase&&!owner.Ended&&room.CanReadDeskAside(voice);
    public void Configure(OfficeScenography office,CanvasGroup panel,ExhibitionText who,ExhibitionText text)
    {
        room=office;group=panel;speaker=who;words=text;player=FindObjectOfType<PlayerController>();dialogue=FindObjectOfType<DialogueUI>();
        owner=GameStateManager.Instance.Run;phase=owner.Phase;group.alpha=0;group.interactable=group.blocksRaycasts=false;
    }
    public void Show(RelationshipRun r,int person,OfficeAsideKind line)
    {
        if(!ReferenceEquals(owner,r))ShownCount=0;
        owner=r;phase=r.Phase;eventCount=r.Correspondence.Count;voice=person;kind=line;elapsed=0;ShownCount++;
        Context=OfficeAsideContext.Capture(r,person,line);
        SetWords();group.alpha=0;
    }
    public void Clear(){kind=OfficeAsideKind.None;Context=null;voice=-1;elapsed=0;if(group!=null)group.alpha=0;}
    private void SetWords(){speaker.text=(voice+1).ToString("00")+" / "+StoryCaseText.Person(voice);words.text=OfficeContextualAsideText.Words(Context);}
    private void Update()
    {
        if(group==null||GameStateManager.Instance==null)return;var r=GameStateManager.Instance.Run;
        if(!ReferenceEquals(owner,r)||phase!=r.Phase||r.Ended||!room.Visible)
        {if(!ReferenceEquals(owner,r))ShownCount=0;owner=r;phase=r.Phase;Clear();return;}
        if(kind==OfficeAsideKind.None)return;
        for(int i=eventCount;i<r.Correspondence.Count;i++)
            if(r.Correspondence[i].Source==1-voice&&OfficePaperTrace.IsRecipientEvent(r.Correspondence[i])){Clear();return;}
        eventCount=r.Correspondence.Count;
        bool world=player.ControlsEnabled&&!IntroSequence.IsActive&&!ExhibitionHUD.Paused&&!NarrativeNotebook.Open&&!dialogue.IsDialogueOpen;
        if(world)elapsed+=Time.deltaTime;
        if(elapsed>=5.5f){Clear();return;}
        SetWords();
        // Menus and pause hide the line and freeze its reading time. Looking away lets it expire.
        group.alpha=world&&WantsVisible?Mathf.Clamp01(elapsed/.15f)*Mathf.Clamp01((5.5f-elapsed)/.4f):0;
    }
}
