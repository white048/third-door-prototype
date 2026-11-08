using static NarrativeText;

public static class StoryCaseText
{
    public static bool Active=>GameStateManager.Instance!=null&&GameStateManager.Instance.Run.StoryDeck;
    public static string Person(int voice)=>voice==0?L("方岚","Fang Lan"):L("何川","He Chuan");
    public static string Speaker(int voice)=>(voice==0?"01 / ":"02 / ")+Person(voice);
    public static string Note(RelationshipRun r)
    {
        switch(r.CurrentStory)
        {
            case StoryBeat.DatedNotice:return L("方岚把回执夹在原件后，日期留在右上角。","Fang keeps your receipt behind the dated original.");
            case StoryBeat.DeskReview:return L("何川清出了工位，方岚去借第二把椅子。","Chuan clears the desk. Fang borrows a second chair.");
            case StoryBeat.ContactSheet:return L("清单已经交回，前台却还拿着旧联系人表。","The list is handed back. Reception still has the old contact sheet.");
            case StoryBeat.PencilCorrection:return L("原话补回来了，纸角还留着那句铅笔保证。","The actual words are back. A pencilled promise remains in the corner.");
            case StoryBeat.DirectInvite:return L("方岚接过后续，这通电话她自己打。","Fang takes the follow-up. This is her call to make.");
            case StoryBeat.HeldMinute:return L("何川把笔搁下，为最后两句话留了工夫。","Chuan sets the pen down and keeps a minute clear.");
            case StoryBeat.PostedPlan:return L("带日期的新版贴在门边，何川先问最后地点。","The dated notice is posted. Chuan asks for the final place first.");
            case StoryBeat.CorrectionCall:return L("这次不加保证，最后一项仍要问本人。","No added promise this time. Ask each person about their part.");
            case StoryBeat.CarbonCopies:return L("两张纸都写着最终版，先对角上的日期。","Both copies say final. Check the dates in their corners.");
            case StoryBeat.LastMinute:return L("电梯快到，两人手里还各留着一支笔。","The lift is coming. Both still have a pen in hand.");
            default:return L("方岚等着送印，何川还在写第一段。","Fang waits for the printer. Chuan is still on the first paragraph.");
        }
    }
    public static string Title(StoryBeat beat)
    {
        switch(beat)
        {
            case StoryBeat.FirstPlan:return L("三点送印","The three o'clock pickup");
            case StoryBeat.DatedNotice:return L("夹在回执后的原件","The dated original");
            case StoryBeat.DeskReview:return L("多出来的两把椅子","Two spare chairs");
            case StoryBeat.ContactSheet:return L("名单上还有你的名字","Your name on the old list");
            case StoryBeat.PencilCorrection:return L("角落里的铅笔保证","The pencilled promise");
            case StoryBeat.PostedPlan:return L("贴在门边的新版","The notice by the door");
            case StoryBeat.HeldMinute:return L("留给最后两句话","A minute kept clear");
            case StoryBeat.DirectInvite:return L("这通电话由她来打","Her call to make");
            case StoryBeat.CorrectionCall:return L("这次当面核对","Checking it in person");
            case StoryBeat.LastMinute:return L("电梯来之前","Before the lift arrives");
            case StoryBeat.CarbonCopies:return L("两张最终版","Two final copies");
            default:return L("下一张还没送到","The next page hasn't arrived");
        }
    }
    public static string Incoming(int stamp,int voice,bool desk,int turn=0)
    {
        if(turn>1)return ReplyTurnText.Incoming(stamp,voice,desk,turn);
        var beat=(StoryBeat)stamp;
        if(beat==StoryBeat.FirstPlan)return voice==0
            ?L("“周五三点送印，草稿要在那之前到。白天评审，让何川报个时间。\n咖啡我还能热，送印的人可不等我。”","The printer collects at three on Friday. I need the draft before then. Ask Chuan for a daytime review.\nI can reheat the coffee. I can't reheat the pickup slot.")
            :L("“一点上传，两点半可以看稿，只谈这一版。\n等你回来，我先把第一段写完。”","I'll upload at one. We can review at 2:30, about this draft.\nI'll finish the first paragraph while you're gone.");
        if(beat==StoryBeat.DatedNotice)return voice==0
            ?L("“你上趟带回的回执，我夹在这张后头了。右上角有日期，B 室，两点半。\n这份原件给你，我不再抄第三张。”","I clipped your receipt behind this one. Date at the top, room B, 2:30.\nTake the dated original. I'm not making a third copy.")
            :L("“她把带日期的原件给你了？我这张也写 B 室。\n回信标个新版，我把抽屉里旧的翻过去。”","She gave you the dated original? Mine says room B too.\nMark the reply as the new edition. I'll turn the old slip over.");
        if(beat==StoryBeat.DeskReview)return voice==0
            ?L("“B 室临时借给设备组了。你上趟留出的那点工夫，正好换个办法：两点半在何川工位看稿。\n先告诉我椅子怎么放，交稿时间我记着。”","The equipment team needs room B. Let's use that breathing room you made: review at Chuan's desk at 2:30.\nTell me the seating arrangement first. I remember the deadline.")
            :L("“第一段写完了，桌边也清出来了。两把椅子，刚好。\n两点半来工位，只看草稿，别顺手开成另一场会。”","The first paragraph's done. I've cleared the desk. Two chairs fit.\nCome here at 2:30 for the draft. Let's not turn it into another meeting.");
        if(beat==StoryBeat.ContactSheet)return voice==0
            ?L("“清单你已经交回了，我接着办。可前台还拿着旧登记，联系人写的还是你。\n新版改成方岚，B 室，两点半。把这个名字带到。”","You handed the list back. I've taken it on. Reception still has the old register with your name on it.\nThe new one says Fang Lan, room B, 2:30. Carry that name across.")
            :L("“我刚接到前台电话，差点又把人指向你。新版我收着，联系人改回方岚。\n我上传草稿，她发邀请；经手人那栏可以划掉了。”","Reception nearly sent another caller to you. I've got the new copy: Fang Lan is the contact.\nI upload the draft; she sends the invite. We can cross out the courier field.");
        if(beat==StoryBeat.PencilCorrection)return voice==0
            ?L("“你后来把原话补回来了。这张角上却还写着‘你保证’，铅笔字。\n先划掉那句，再带 B 室两点半的新版。”","You brought the actual words back. This corner still says 'you guarantee it', in pencil.\nCross that out before carrying the new room B notice for 2:30.")
            :L("“那句保证划掉了吗？我只确认一点交稿、两点半评审。\n新版写清楚。以后有变动，让方岚直接问我。”","Is that promise crossed out? I'm confirming the draft at one and the review at 2:30.\nLabel the new copy. Have Fang ask me directly about later changes.");
        if(beat==StoryBeat.CarbonCopies)return voice==0
            ?L("“通知改 B 室了，两点半没变。抽屉里偏有两张都写‘最终版’。\n先对一下日期，别替旧纸再跑一趟。”","It's room B now, still 2:30. Two slips in the drawer both say 'final'.\nCheck the date before taking the old one on another trip.")
            :L("“我也收到 B 室那张了。回信注明新版。\n旧纸先别扔，背面还能算几行字数。”","I've got the room B copy too. Mark the reply as the new edition.\nKeep the old one. There's room on the back for a word count.");
        if(voice==0)
        {
            if(beat==StoryBeat.DirectInvite)return L("“上趟交回的清单，我已经签收了。邀请我自己发，回信也回我这里。\n我把电话放下，听你把这两项说完。”","I've signed for the list you handed back. I'll send the invite; replies come to me.\nI'll put the phone down for these two items.");
            if(beat==StoryBeat.PostedPlan)return L("“带日期的新版已经贴在门边了。邀请我发，何川上传。\n这张以后留在这儿，省得每改一行都叫你抄。”","The dated notice is beside the door. I send the invite; Chuan uploads.\nIt can stay here. You needn't copy it every time a line changes.");
            if(beat==StoryBeat.CorrectionCall)return L("“这次不在角上加保证了。邀请我发，草稿让何川自己确认。\n你先把现在能定的两项带到。”","No extra promise in the margin this time. I send the invite; Chuan confirms the draft himself.\nCarry the two things we can settle now.");
            return desk?L("“两把椅子借好了，我带打印稿过去。邀请仍由我发。\n电梯快到，先说一件。”","The chairs are borrowed. I'll bring the printout to the desk and send the invite.\nThe lift's nearly here. One thing first."):L("“B 室留好了。我发邀请，何川上传。\n电梯快到，先说一件。”","Room B is held. I send the invite; Chuan uploads.\nThe lift's nearly here. One thing first.");
        }
        if(beat==StoryBeat.HeldMinute)return L("“你上次没把两句挤成一句，我把这会儿也空出来了。\n两项都说吧。我一点上传，后面变动直接给我回信。”","You gave the two pieces their own turn last time. I've kept this minute clear too.\nTell me both. I upload at one; send later changes straight to me.");
        if(beat==StoryBeat.DirectInvite)return L("“方岚的回信地址写上了。这回前台终于不会先找你。\n一点上传，两点半能到；有变动我自己回她。”","Fang's reply address is on the sheet. Reception won't call you first this time.\nI upload at one and can attend at 2:30. I'll answer her myself about changes.");
        if(beat==StoryBeat.PostedPlan)return L("“新版我看到了，先报最后定的地点，再说谁发邀请。\n我一点上传，两点半能到。”","I've seen the notice. Give me the final location first, then who sends the invite.\nI upload at one and can attend at 2:30.");
        if(beat==StoryBeat.CorrectionCall)return L("“铅笔那句已经改了，这回按各自写的确认。\n我一点上传，两点半能到。还有变动，我自己回她。”","The pencilled line is corrected. Let's each confirm what we wrote.\nI upload at one and can attend at 2:30. I'll answer her about any changes.");
        if(desk)return L("“椅子还摆着，打印稿带过来就行。我把这会儿空出来了。\n两项都说吧。一点上传，两点半在这儿看稿。”","The chairs are still here. Bring the printout. I've kept this minute clear.\nTell me both items: upload at one, review here at 2:30.");
        return L("“笔还没收。先说能不能到，后面变更让方岚直接发。\n我一点上传，两点半能到。”","I've still got my pen. Start with whether they can make it. Fang can send later changes directly.\nI upload at one and can attend at 2:30.");
    }
    public static string Fragment(int stamp,bool desk,int source,DispatchFragment part,DispatchTool tool,int turn=0)
    {
        if(turn>0)return ReplyTurnText.Fragment(stamp,desk,source,part,tool,turn);
        var beat=(StoryBeat)stamp;if(part==DispatchFragment.None)return "";
        if(part==DispatchFragment.Need)return L("私下原因没有写进这份安排。","Private reasons aren't on this plan.");
        if(part==DispatchFragment.Guess)return tool==DispatchTool.Reframe?L("这句还没核对：能否先按这份安排试一次？","This isn't confirmed: could we try this arrangement once?"):source==0?L("方岚保证，这次以后不再更改任何安排。","Fang guarantees there will be no more changes after this."):L("何川保证，以后的变动都会配合。","Chuan guarantees he'll fit every later change.");
        bool fact=part==DispatchFragment.Fact;
        if(beat==StoryBeat.FirstPlan)return fact?(source==0?L("方岚周五三点送印，草稿须在那之前到。","Fang sends the draft to print at 3 pm on Friday; it must arrive before then."):L("何川周五一点能上传草稿。","Chuan can upload the draft at 1 pm on Friday.")):(source==0?L("请何川报一个白天能参加的评审时间。","Ask Chuan for a daytime review he can attend."):L("何川提议两点半评审，只谈这一版草稿。","Chuan proposes a 2:30 review, about this draft only."));
        if(beat>=StoryBeat.CarbonCopies&&beat<=StoryBeat.PencilCorrection)
        {
            if(desk)return fact?(source==0?L("B 室临时借走，评审改在何川工位。","Room B is unavailable; the review moves to Chuan's desk."):L("何川清出了工位，能放两把椅子。","Chuan cleared enough desk space for two chairs.")):(source==0?L("请确认两点半的工位评审，方岚带打印稿。","Confirm a 2:30 desk review; Fang brings the printout."):L("何川同意两点半在工位看稿，只谈草稿。","Chuan agrees to a 2:30 desk review, about the draft only."));
            if(beat==StoryBeat.ContactSheet)return fact?(source==0?L("B 室新版登记改为方岚，旧联系人栏作废。","The new room B register names Fang Lan; the old contact entry is void."):L("何川收到写方岚为联系人的 B 室新版。","Chuan received the room B copy naming Fang as contact.")):(source==0?L("请确认两点半评审，并把联系人改为方岚。","Confirm the 2:30 review and change the contact to Fang Lan."):L("何川上传草稿，邀请和回信由方岚接手。","Chuan uploads the draft; Fang handles the invite and replies."));
            return fact?(source==0?L("带日期的新版用 B 室，旧 A 室通知作废。","The dated notice says room B; the old room A slip is void."):L("何川手里的新版也写 B 会议室。","Chuan's new copy also says room B.")):(source==0?L("请按新版确认两点半评审，不附加保证。","Confirm the 2:30 review from the new notice, without an added guarantee."):L("何川请你在回信上注明这是新版。","Chuan asks you to label the reply as the new edition."));
        }
        return fact?(source==0?(desk?L("两点半工位评审的椅子和打印稿已备好。","The chairs and printout are ready for the 2:30 desk review."):L("B 会议室已预留到两点半。","Room B is reserved for 2:30.")):L("何川一点上传，两点半能参加。","Chuan uploads at one and can attend at 2:30.")):(source==0?L("方岚发正式邀请，何川负责上传草稿。","Fang sends the invitation; Chuan uploads the draft."):L("后续变更请方岚直接发，何川自己回信确认。","Fang sends later changes directly; Chuan replies for himself."));
    }
    public static string Packet(int stamp,bool desk,int source,DispatchFragment first,DispatchFragment second,DispatchTool tool,bool question,int turn=0)
    {
        if(first==DispatchFragment.None)
        {
            if(tool==DispatchTool.Handoff)return question?L("这份清单已经送到，我把后续交回。\n刚才留待确认的安排，你自己的那一项，现在可以确认吗？","The list has arrived. I'm handing the follow-up back.\nAbout the plan we left open: can you confirm your own part now?"):L("清单已经送到。请把后续联系人改回本人，我这部分交完了。","The list has arrived. Put its owner back in the contact field. My part is handed over.");
            if(tool==DispatchTool.Check)return L("我把角上的日期和刚才听到的版本对一下。","Let me match the date in the corner to the edition I heard.");
            if(tool==DispatchTool.Receipt)return L("这是刚才实际收到的回执，我带回来给你。","Here's the actual receipt. I've brought it back for you.");
            return L("这趟你最急着听哪一项？我先说那句。","Which item do you need first this trip? I'll start there.");
        }
        string prefix=tool==DispatchTool.TakeOver?L("我先把这两项整理进清单：\n","I'll put these items on a list:\n"):tool==DispatchTool.Quote?L("按记录里的原话：\n","As recorded:\n"):tool==DispatchTool.Pause?L("等一下，我分开说：\n","Give me a moment. I'll separate the pieces:\n"):tool==DispatchTool.Receipt?L("接着刚才的实际回执：\n","Following that actual receipt:\n"):tool==DispatchTool.Boundary?L("这趟先带这几句：\n","These are the words I'm carrying this trip:\n"):"";
        if(turn==4)prefix=tool==DispatchTool.Quote?L("按纸背写下的原话：\n","As written on the back:\n"):tool==DispatchTool.Receipt?L("接着回执，纸背的答复是：\n","Reply on the back, with the receipt:\n"):tool==DispatchTool.TakeOver?L("我把纸背的答复列成清单：\n","I'll list the reply written on the back:\n"):L("纸背的答复：\n","The reply on the back:\n");
        return prefix+Fragment(stamp,desk,source,first,tool,turn)+(second==DispatchFragment.None?"":"\n"+Fragment(stamp,desk,source,second,tool,turn));
    }
    public static string Actor(RelationshipRun r,int source)
    {
        int target=1-source;var beat=r.CurrentStory;
        if(r.Phase==1&&beat==StoryBeat.ContactSheet&&target==1)return L("何川：“先念联系人。前台刚才又找错人了。”","Chuan: Start with the contact name. Reception just called the wrong person again.");
        if(r.Phase==1&&beat==StoryBeat.DeskReview&&target==0)return L("方岚：“先说怎么安排工位。交稿时间我记着。”","Fang: Start with the desk arrangement. I remember the deadline.");
        if(r.Phase==1)return beat==StoryBeat.DatedNotice?L("“原件右上角有日期。别把回执和旧纸夹反了。”","The original has a date at the top. Keep the receipt with the right slip."):L("“这次是哪一版？日期、地点，先核对。”","Which edition is this? Check the date and place first.");
        if(r.Phase==2)return r.HearingRoom(target,r.MessageFrom(source))==2?(target==0?L("方岚放下电话：“先报他能不能到，两项我都听。”","Fang puts down the phone: Whether he can attend first. I'll hear both items."):L("何川把笔搁在旁边：“先报安排，这会儿两项都说。”","Chuan sets his pen aside: Start with the arrangement. I've time for both.")):target==0?L("“先报他能不能到，安排等下一句。”","Whether he can attend first. The arrangement can follow."):r.PriorityAt(target)==DispatchFragment.Fact?L("“先报最后定的地点，再谈下一步。”","Give me the final place first, then the next step."):L("“电梯快到，先报安排，只能先听一件。”","The lift's nearly here. Start with the arrangement. One thing first.");
        return target==0?L("方岚：“先报能不能交。你说，我找找那支红笔。”","Fang: Start with whether it can be delivered. I'll find my red pen."):L("何川没抬笔：“先说评审怎么排，我听着。”","Chuan keeps writing: Start with the review arrangement. I'm listening.");
    }
    public static string Choice(int phase,int voice,int option,int turn=0)
    {
        if(turn>0)return ReplyTurnText.Choice(phase,voice,option,turn);
        if(phase==1&&option==0)return voice==0?L("新版我替你盯着，后面有改动也先找我。","I'll watch the new edition for you. Send later changes to me too."):L("后面改稿也先由我接，再带给方岚。","Send the later edits to me first. I'll carry them to Fang.");
        if(phase==1&&voice==0&&option==2)return L("后面他再改，我替你盯着。","I'll watch for any further changes on his side.");
        if(phase==2)return voice==0?(option==0?L("最后这份也先记在我名下。","Put this last copy under my name too."):option==1?L("邀请由你发，确认一下你自己的那一项。","You'll send the invite. Will you confirm your part?"):L("我先停在这儿，你们接着办。","I'll stop here. You can carry on.")):(option==0?L("后面的变动也先由我接。","I'll take the later changes too."):option==1?L("你再讲个原因，我去替你解释。","Give me another reason; I'll explain it for you."):L("上传和出席这两项，你自己确认。","Will you confirm the upload and attendance yourself?"));
        return voice==0?(option==0?L("两项我带过去，等他的回话。","I'll carry both items and bring his reply."):option==1?L("日期和名字先对一遍，我不另加一句。","Let's check the date and names. I'll add no extra promise."):L("这一趟我先不接，纸留在这儿。","I'll leave this trip here with the paper.")):(option==0?L("我带时间和评审范围，先不问别的。","I'll carry the time and review scope."):option==1?L("为什么不能晚上开？我得带个理由。","Why not meet in the evening? I need a reason to carry."):L("我只核对草稿、时间和当前版本。","I'll check the draft, time and current edition."));
    }
    public static string Feedback(ConversationRecord e)
    {
        if(e.TooExhaustedToListen)return Person(e.Voice)+L("把纸放在桌角：“先坐一会儿，这页我留着。”"," leaves the page at the corner of the desk: Sit down first. I'll keep it here.");
        if(e.Turn==4&&e.Option==0&&e.Phase<2)return e.Phase==0?Person(e.Voice)+L("把写好的纸翻过来：“就带背面这两项。”"," turns the written page over: Carry the two items on the back."):Person(e.Voice)+L("在回信旁留了你的名字：“那下次也先给你。”"," leaves your name beside the reply: I'll send the next one to you first, then.");
        if(e.Phase==1&&e.Voice==0&&e.Option==2)return L("“那你多盯一眼。”方岚把铅笔递到你手边。","Keep an eye on it, then. Fang moves the pencil towards your hand.");
        if(e.Phase==2&&(e.Voice==0?e.Option==1:e.Option==2))return e.VoiceConsentsAfter?(e.Voice==0?L("“好，邀请我发。你不用再替我补一行。”","All right. I send the invite. You needn't add a line for me."):L("“一点上传，两点半到。我这格可以。”","Upload at one, there at 2:30. My box is fine.")):L("“另一边的话还没到。这一格先别替我勾。”","The other side's words haven't arrived. Leave my box unticked for now.");
        if(e.Voice==1&&e.Option==1)return L("何川抬了一下笔：“我报的是能参加的时间。你带那句就行。”","Chuan lifts his pen: I've given you a time I can attend. Carry that.");
        if((e.Voice==0&&e.Option==1)||(e.Voice==1&&e.Option==2))return e.Voice==0?L("方岚把纸转过来，让你看清日期。","Fang turns the page so you can read the date."):L("何川把版本号圈住，继续写刚才那一段。","Chuan circles the edition and goes back to his paragraph.");
        return e.Option==0?(e.Voice==0?L("方岚松开压着纸角的杯子：“带这张。”","Fang lifts the cup off the corner: Take this one."):L("何川撕下一截纸条，写上两点半。","Chuan tears off a strip and writes 2:30 on it.")):L("“好，纸先放着。”桌上给你留了一小块空位。","All right. Leave the paper here. A small patch of desk stays clear.");
    }
    public static string Reaction(CorrespondenceEvent e)
    {
        int target=1-e.Source;string person=Person(target);var beat=(StoryBeat)e.Story;
        if(e.CheckMissing)return beat==StoryBeat.ContactSheet?L("“先念新版联系人。旧表上还写着你，我不能照那张回信。”","Read the new contact first. The old form names you; I can't reply to that one."):L("“先停一下，角上是哪天的日期？这张得对上再读。”","Hold on. What's the date in the corner? Match the edition before reading on.");
        if(e.Combo==DispatchCombo.Handoff)return (target==0?L("方岚接过清单：“后面找我，我直接给何川发。”","Fang takes the list: Send the follow-up to me. I'll write to Chuan."):L("何川把联系人划回方岚：“前台再问，我照这个名字回。”","Chuan changes the contact to Fang: That's the name I'll give reception."))+(e.ConsentRenewed?L("\n“刚才那一项，我现在确认。”","\nAnd yes, I confirm my part now."):"");
        if(e.First==DispatchFragment.None&&e.Tool==DispatchTool.Check)return L("你把日期对上，在纸角画了一小道横线。","You match the date and make a short mark in the corner.");
        if(e.First==DispatchFragment.None&&e.Tool==DispatchTool.Receipt)return person+L("把回执夹回那份安排，没有往别人的格子里打勾。"," clips the receipt to the plan, leaving the other person's box alone.");
        if(e.PriorityMiss)return (e.Story==(int)StoryBeat.DeskReview&&target==0)?L("方岚按住纸：“先说工位怎么摆。交稿时间我已经记下了。”","Fang holds the paper still: Start with the desk arrangement. I have the deadline."):(e.Story==(int)StoryBeat.ContactSheet&&target==1)?L("“先说联系人，别再把前台指回你那里。”","The contact name first. Don't send reception back to you again."):e.Story==(int)StoryBeat.PostedPlan&&target==1?L("“地点先说，新版我手里也有。”","The place first. I've got the new notice too."):target==0?L("“先说能不能交，安排等下一句。”","Whether it can be delivered first. The arrangement can follow."):L("“先报评审怎么排，后面那句我再听。”","The review arrangement first. I'll hear the other piece after that.");
        if(e.Guarded)return person+L("没有接纸：“哪句是本人说的？你自己加的先搁一边。”"," leaves the paper: Which words came from them? Put your additions aside.");
        if(e.Completed)
        {
            if(e.Tool==DispatchTool.TakeOver)return person+L("指了指清单的联系人栏：“后面找谁，也写上。”\n这份代办还须交回。"," points to the list's contact field: Write who handles the follow-up too.\nThis task still needs handing back.");
            if(e.Combo==DispatchCombo.PacedReframe)return target==1?L("何川把笔放下，拉开桌边那把椅子：“分开说就听得清。”","Chuan puts down the pen and pulls out a chair: I can follow when you separate the pieces."):L("方岚把两张纸摊开：“别挤在一句里，这样我能逐项记。”","Fang lays out both pages: I can note the items when they're not packed into one sentence.");
            if(e.Tool==DispatchTool.Quote)return target==0?L("方岚用夹子夹住原话：“日期留在上面，这份我留底。”","Fang clips the quoted words: Leave the date showing. I'll keep this copy."):L("何川圈住你读的那行：“原话我夹上，回信就按这一版。”","Chuan circles the line you read: I'll keep the quote with this edition for the reply.");
            if(e.Tool==DispatchTool.Receipt)return target==0?L("方岚把回执放在通知后面：“收到。我改下一版时会看这张。”","Fang puts the receipt behind the notice: Got it. I'll check this when I change the next edition."):L("何川把回执夹进草稿：“她收到的那一项，我记着了。”","Chuan clips the receipt to the draft: I've noted which item reached her.");
            if(e.Tool==DispatchTool.Boundary)return person+L("收起旁边那张纸：“好，这趟先记这两项。”"," puts the other page away: All right. These two items for this trip.");
            return e.AtDesk?L("“两点半，工位，打印稿。两把椅子够了。”","2:30, the desk, the printout. Two chairs will do."):beat==StoryBeat.ContactSheet?L("“B 室，联系人方岚。前台那张旧表我去换。”","Room B, contact Fang Lan. I'll replace reception's old form."):L("“收到，这两项记下了。”对方把纸往自己这边挪了挪。","Got it. Both items. They move the paper to their own side of the desk.");
        }
        if(e.Provisional)return L("对方在角上写下“你保证”，用的是铅笔。\n原话那两项还没有送齐。","They write 'you guarantee it' in pencil in the corner.\nThe two actual items haven't both arrived.");
        if(e.QuestionedGuess)return L("“还没核对的先留问号。确定那项接着说。”","Leave a question mark by the unconfirmed part. Tell me what's settled.");
        return e.Interrupted?L("“这句记下了，另一句等下一趟。”笔尖停在空着的那一格。","I've noted this one. The other piece next trip. The pen stops at the empty box."):L("对方翻了翻纸角，等你把下一句选出来。","They turn the corner of the page and wait for your next piece.");
    }
    public static string Exchange(CorrespondenceEvent e)
    {
        if(e.Packet)return Reaction(e);
        if(e.Action==MessageAction.CheckFacts)return Person(e.Source)+L("把日期和联系人指给你看：“带这一版。”"," points out the date and contact: Take this edition.");
        if(e.Action==MessageAction.HandOffTask)return e.Source==0?L("何川把联系人划回方岚：“前台再问，我照这个名字回。”","Chuan changes the contact to Fang: That's the name I'll give reception."):L("方岚接过清单：“后面找我，我直接给何川发。”","Fang takes the list: Send the follow-up to me. I'll write to Chuan.");
        if(e.Action==MessageAction.Reconfirm)return e.Source==0?L("方岚：“邀请我发，有改动我直接找何川。”","Fang: I send the invite. I'll contact Chuan directly about changes."):L("何川：“一点上传，两点半到。新的回信我自己回。”","Chuan: Upload at one, there at 2:30. I'll answer the next message myself.");
        return L("这张纸留在本人手里。","The page stays with its owner.");
    }
    public static string Ending(RelationshipRun r)
    {
        if(r.ResponsiveDeck&&r.Ending==RelationshipEnding.SharedTable&&r.WrittenReplies>=2)return ReplyTurnText.Ending(r);
        if(r.Ending==RelationshipEnding.SharedTable)
        {
            if(r.CurrentStory==StoryBeat.DirectInvite)return r.StoryAtDesk?L("方岚自己打来电话，何川回了上传链接，把第二把椅子往外让了让。\n工位评审仍是两点半，回信这次没有再绕到你这里。","Fang makes the call herself. Chuan replies with the upload link and pulls out the second chair.\nThe desk review stays at 2:30. This reply doesn't come through you."):L("方岚拨通了电话，何川把上传链接回给她。前台的联系人表换了名字。\n你把那只夹子放回桌边，这次没有下一页等着你填。","Fang makes the call. Chuan replies with the upload link. Reception gets a new contact name.\nYou put the clip back on the desk. No next page waits for you to fill it in.");
            if(r.StoryAtDesk)return L("方岚带着打印稿过来，何川把第二把椅子往外让了让。会议室那张旧纸垫在杯底。\n一点的上传、两点半的看稿，各有本人回信。桌上空出来的位置还在。","Fang arrives with the printout. Chuan pulls out the second chair. The old room notice goes under a cup.\nOne reply for the upload, another for the 2:30 desk review. The cleared space stays clear.");
            if(r.CurrentStory==StoryBeat.PostedPlan)return L("带日期的新版贴在门边。方岚在邀请后签名，何川在上传那格回了“收到”。\n你手里的回执夹进文件夹。再有改动，他们会在原件上另写日期。","The dated notice stays beside the door. Fang signs the invite; Chuan replies beside the upload.\nYour receipts go into the folder. The next change will get a new date on the original.");
            if(r.CurrentStory==StoryBeat.CorrectionCall||r.StoryAt(1)==StoryBeat.PencilCorrection)return L("何川擦掉了角上的“你保证”，方岚把两份本人确认夹在一起。纸上留了点铅笔印。\n下一版通知从方岚发给何川，回信没有再绕到你这里。","Chuan erases 'you guarantee it'. Fang clips the two actual confirmations together. A little pencil mark remains.\nThe next notice goes from Fang to Chuan. The reply doesn't come through you.");
            if(r.CurrentStory==StoryBeat.HeldMinute)return L("何川等到两句话都说完，才把笔收进盒里。方岚的邀请正好发来。\n两点半的空档留住了，后面的变更由他们各自回信。","Chuan hears both pieces before putting his pen away. Fang's invite arrives.\nThe 2:30 slot holds. They answer later changes for themselves.");
            return L("方岚把邀请发出去，何川回了上传时间。旧 A 室单翻到了背面。\n你合上空信封，桌上还留着两个人各自确认的那一格。","Fang sends the invite. Chuan replies with the upload time. The old room A slip is turned over.\nYou close the empty envelope. Each person's confirmation stays in its own box.");
        }
        if(r.Ending==RelationshipEnding.FalsePeace)return L("方岚把下一张表又递给你，何川等着你说最后怎么排。\n联系人那栏仍是你的名字。杯里的咖啡早就凉了。","Fang hands you the next form. Chuan waits for you to settle the arrangement.\nYour name is still in the contact field. The coffee has gone cold.");
        if(r.Ending==RelationshipEnding.Exhaustion)return L("你在长椅坐下，信封搭在膝头。何川把笔搁住，方岚留了一张还没收齐的单子。\n这趟先停在这里。","You sit on the bench with the envelope on your knee. Chuan rests his pen. Fang leaves the unfinished slip on the desk.\nThis trip stops here.");
        if(r.Ending==RelationshipEnding.Alliance)return L("方岚把你叫回门前，另一边的回信还在口袋里。\n你答应过替一边盯着，下一次电话先打给了你。","Fang calls you back to the door. The other reply is still in your pocket.\nYou promised to watch one side of the arrangement. The next call comes to you first.");
        if(r.Ending==RelationshipEnding.Loop)return L("两张纸都写着“再确认一下”。方岚找红笔，何川还没收起自己的笔。\n你又站在两扇门之间。","Both pages say 'check once more'. Fang looks for her red pen. Chuan still has his out.\nYou're between the two doors again.");
        return r.Messages.Count==0?L("你没有接过那只信封。方岚把纸压回杯底，何川继续写第一段。","You leave the envelope where it is. Fang puts the page back under her cup. Chuan keeps working on the first paragraph."):L("你把还没带完的纸留在桌边。方岚拿起电话，何川的工位还亮着灯。\n你从第三扇门离开。","You leave the unfinished papers at the desk. Fang picks up the phone; the light is still on at Chuan's desk.\nYou leave through the third door.");
    }
}
