using static NarrativeText;

public static class ReplyTurnText
{
    public static string Incoming(int stamp,int voice,bool desk,int turn)
    {
        if(turn<2)return StoryCaseText.Incoming(stamp,voice,desk);
        string opening=turn==4?(voice==0?L("“两项我都看到了。翻到背面，我写回你带来的这版。”","I've seen both items. Turn the page over; I'll write back on this edition."):L("“两项都到了。别再另抄一张，我就写在你带来的纸背。”","Both items arrived. Don't make another copy. I'll write on the back of the page you brought."))
            :turn==5?L("“角上这句‘保证’是谁说的？先别替它落款。我把自己能定的写给你。”","Who said 'guarantee' in the corner? Leave that unsigned. I'll write what I can settle myself.")
            :turn==2?L("“事实这句记下了，要商量的那一项还没到。我先说我这边的。”","I've noted the fact. The proposal hasn't arrived. Here's my side for now.")
            :L("“安排这句到了，事实那一项还空着。我先把自己的这份给你。”","I've heard the proposal. The fact is still missing. I'll give you my part first.");
        if(stamp==1&&voice==0&&turn==4)return opening+"\n"+L("三点送印，草稿提前到。评审就按何川报的两点半，只看这一版。","Pickup at three; draft before then. Review at Chuan's proposed 2:30, about this draft only.");
        return opening+"\n"+OwnWords(stamp,voice,desk);
    }
    private static string OwnWords(int stamp,int voice,bool desk)
    {
        var beat=(StoryBeat)stamp;
        if(beat==StoryBeat.FirstPlan)return voice==0?L("周五三点送印，草稿提前到。评审放白天，让何川报个时间。","Friday pickup at three; the draft must arrive before then. Ask Chuan for a daytime review."):L("我一点上传，两点半看稿，只谈这一版。第一段再写两行就完。","I upload at one, review at 2:30, about this draft only. Two lines left in the first paragraph.");
        if(stamp<=6)
        {
            if(desk)return voice==0?L("B 室借走了，两点半改在何川工位。我带打印稿，先把座位对好。","Room B is taken. Review at Chuan's desk at 2:30. I bring the printout; settle the seating first."):L("工位清好了，两把椅子能放。两点半来，只谈这版草稿。","The desk is clear; two chairs fit. Come at 2:30, about this draft only.");
            if(beat==StoryBeat.ContactSheet)return voice==0?L("新版联系人方岚，B 室两点半。旧表换掉，别再让前台找你。","New contact: Fang Lan. Room B at 2:30. Replace reception's old form so they stop calling you."):L("联系人改回方岚，我上传，她发邀请。前台那张旧表我去换。","Fang is the contact. I upload; she sends the invite. I'll replace reception's old form.");
            if(beat==StoryBeat.PencilCorrection)return voice==0?L("角上的保证划掉。新版 B 室，两点半，就按这份回。","Cross out the promise. New copy: room B, 2:30. Reply to this one."):L("我确认一点交稿、两点半评审。新版写清，后面变动我自己回她。","Draft at one, review at 2:30. Label the new copy; I'll answer her about later changes.");
            return voice==0?L("右上角有日期，B 室两点半。旧 A 室那张翻过去。","Date at the top, room B, 2:30. Turn the old room A slip over."):L("我的新版也写 B 室。回信标新版，旧纸先别混进去。","Mine says room B too. Mark the reply as new; keep the old slip out.");
        }
        return voice==0?(desk?L("椅子和打印稿备好了，邀请我发。何川一点上传，两点半在工位看稿。","Chairs and printout ready; I send the invite. Chuan uploads at one; desk review at 2:30."):L("B 室留好了，邀请我发。何川一点上传，后续回信各自来。","Room B is held; I send the invite. Chuan uploads at one. We answer later replies ourselves."))
            :L("我一点上传，两点半能到。方岚直接发变更，我自己回她。","I upload at one and can attend at 2:30. Fang sends changes directly; I'll answer her.");
    }
    public static string Choice(int phase,int voice,int option,int turn)
    {
        if(turn==4&&phase<2&&option==0)return phase==0?L("我把你写在背面的这两项带回去。","I'll carry the two items you wrote on the back."):L("我把回信带回去，后续改动也先找我。","I'll carry the reply back. Send later changes to me too.");
        return StoryCaseText.Choice(phase,voice,option);
    }
    public static string Fragment(int stamp,bool desk,int source,DispatchFragment part,DispatchTool tool,int turn)
    {
        if(stamp==1&&source==0&&turn==4&&part==DispatchFragment.Request)return L("方岚回信：评审按何川报的两点半，只看这一版草稿。","Fang replies: review at Chuan's proposed 2:30, about this draft only.");
        if(stamp==1&&source==1&&turn==2&&part==DispatchFragment.Request)return L("何川回话时还没听到评审要求，先预留两点半，只谈这一版。","Before hearing the review request, Chuan offered 2:30 for this draft only.");
        if(stamp==1&&source==1&&turn==3&&part==DispatchFragment.Fact)return L("何川回话时还没听到送印期限，报的是周五一点上传。","Before hearing the pickup deadline, Chuan offered a Friday upload at one.");
        return StoryCaseText.Fragment(stamp,desk,source,part,tool);
    }
    public static string Actor(RelationshipRun r,MessageEnvelope m)
    {
        string person=StoryCaseText.Person(1-m.Source);
        if(m.Assumed)return person+L("指着铅笔字：“这句保证是谁说的？原话的两项呢？”"," points at the pencil: Who said this guarantee? Where are the two actual items?");
        if(m.PublicProgress==3)return m.TaskActive?person+L("指着清单：“两项收到了，后面找谁，也写上。”"," points to the list: Both items arrived. Write who handles the follow-up too."):r.CanTalk(1-m.Source)?person+L("把纸翻到背面，等你接着听。"," turns the page over, waiting for you to hear the reply."):r.PendingPlanConfirmation(1-m.Source)?person+L("指着刚才空下的那一格。"," points to the box left open earlier."):person+L("收好了这一面。"," files this side of the page.");
        if(m.PublicProgress==1)return person+L("按着第二格：“事实记下了。要商量的那句，接着说。”"," points to the second box: Fact noted. Tell me the proposal next.");
        if(m.PublicProgress==2)return person+L("留着第一格：“安排听到了，事实那句还没到。”"," leaves the first box open: I've heard the proposal. The fact hasn't arrived.");
        return StoryCaseText.Actor(r,m.Source);
    }
    public static string ActionWords(MessageAction action)=>action==MessageAction.Reconfirm
        ?L("刚才带来的两项都到了。你自己的那一项，现在可以确认吗？","Both items have arrived. Can you confirm your own part now?")
        :L("这份清单已经送齐。后续交回，请把联系人改回本人。","This list has arrived in full. I'm handing the follow-up back. Put its owner in the contact field.");
    public static string Ending(RelationshipRun r)
    {
        string place=r.StoryAtDesk?L("借来的第二把椅子摆在何川工位旁。","The borrowed second chair stays beside Chuan's desk."):L("带日期的通知贴在 B 室门边。","The dated notice stays beside room B.");
        string callback=r.CurrentStory==StoryBeat.DirectInvite?L("方岚拿起电话，这通由她自己打。","Fang picks up the phone and makes the call herself."):r.CurrentStory==StoryBeat.CorrectionCall||r.StoryAt(1)==StoryBeat.PencilCorrection?L("角上的保证擦掉了，留着一点铅笔印。","The guarantee is erased, leaving a little pencil mark."):"";
        return L("何川把一点上传写在纸背，方岚在旁边签下自己的邀请。两张纸各有来信和本人答复。\n","Chuan writes the one o'clock upload on the back. Fang signs beside her invitation. Each page holds a message and its owner's reply.\n")+place+(callback.Length>0?L(""," ")+callback:"")+L("这次回信直接交给了对方。"," This reply goes straight to the other person.");
    }
}
