using UnityEngine;
using static ExhibitionDesign;
using static NarrativeText;

public sealed class DispatchReceiptView : MonoBehaviour
{
    private ExhibitionText heading,owner,items,note,stamp;
    public static DispatchReceiptView Create(Transform parent,Font font)
    {
        var root=Rect(parent,"Received paper",new Vector2(35,225),new Vector2(810,485));
        Block(root,"Receipt carbon edge",new Vector2(9,8),new Vector2(793,464),Ink,-1);
        Block(root,"Receipt warm sheet",Vector2.zero,new Vector2(790,461),new Color(.97f,.955f,.9f));
        Block(root,"Receipt register",new Vector2(0,0),new Vector2(9,461),Red);
        Block(root,"Receipt rule",new Vector2(31,112),new Vector2(722,2),Ink);
        var view=root.gameObject.AddComponent<DispatchReceiptView>();
        view.heading=Type(root,"Receipt headline","",new Vector2(31,20),new Vector2(650,46),28,Ink,font);
        view.owner=Type(root,"Receipt actual recipient","",new Vector2(31,71),new Vector2(690,38),21,Red,font);
        ToolMark.Create(root,DispatchTool.Check,new Vector2(686,19),new Vector2(62,62),Red);
        view.items=Type(root,"Receipt delivered items","",new Vector2(31,139),new Vector2(714,200),23,Ink,font);
        Block(root,"Receipt lower rule",new Vector2(31,350),new Vector2(722,2),Red);
        view.note=Type(root,"Receipt reverse note","",new Vector2(31,371),new Vector2(536,66),20,Muted,font);
        var register=Block(root,"Receipt stamp",new Vector2(603,371),new Vector2(150,64),Ink,4);
        view.stamp=Type(register.transform,"Receipt stamp label","",new Vector2(8,4),new Vector2(134,56),21,Paper,font);
        view.stamp.alignment=TextAnchor.MiddleCenter;
        root.gameObject.SetActive(false);return view;
    }
    public void Present(RelationshipRun r,MessageEnvelope m,bool show)
    {
        gameObject.SetActive(show);if(!show)return;
        heading.text=m.TaskActive?L("收到了。联系人还要改。","Received. Check the contact."):L("两项都已收到。","Both items received.");
        owner.text=StoryCaseText.Person(1-m.Source)+L(" 留下的这一面 / "," keeps this side / ")+"0"+(r.Phase+1);
        items.text=StoryCaseText.Fragment(m.Story,m.AtDesk,m.Source,DispatchFragment.Fact,DispatchTool.None,m.Turn)+"\n\n"+StoryCaseText.Fragment(m.Story,m.AtDesk,m.Source,DispatchFragment.Request,DispatchTool.None,m.Turn);
        note.text=m.TaskActive?L("清单留在这里。后续交给谁，还须写明。","The list stays here. Write who takes the follow-up."):m.Turn==4?L("背面是本人对来信写下的答复。","The reverse holds their reply to what arrived."):L("这份收件记录会留在本场长卷里。","This receipt stays in this scene's paper trail.");
        stamp.text=m.TaskActive?L("待交接","HAND BACK"):L("已收","RECEIVED");
    }
}
