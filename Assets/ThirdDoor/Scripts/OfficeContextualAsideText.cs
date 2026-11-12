using static NarrativeText;

public static partial class OfficeContextualAsideText
{
    public static string Words(OfficeAsideContext c)
    {
        if(c==null)return "";bool f=c.Voice==0;
        if(c.Kind==OfficeAsideKind.OwnAnswer)
        {
            if(c.OwnAnswer==OfficeOwnAnswerKind.Withdrawn)return f?L("旧确认先划掉，别拿这份继续发。","Cross out the old confirmation. Leave this copy out of the next mailing."):L("这份先划住。旧签字不算我现在的答复。","Cross this one out for now. The old mark isn't my current answer.");
            if(c.OwnAnswer==OfficeOwnAnswerKind.WithHandoff)return f?L("清单归我，这格也由我确认。邀请我自己发。","The list is back with me, and I confirm my part. I'll send the invite myself."):L("清单留下。这一格我刚才答了：一点上传，两点半到。","Leave the list here. My answer is on this page: upload at one, there at 2:30.");
            if(c.OwnAnswer==OfficeOwnAnswerKind.AskedAgain)return f?L("这次问的是我自己这格。邀请我发，先回的那份留着。","This time you asked about my part. I'll send the invite; keep the earlier reply."):L("两项齐了，这次我确认自己的安排。旧回话不改，另留这张。","Both items are here. I confirm my part now. Keep the earlier reply; this gets its own page.");
            if(c.OwnAnswer==OfficeOwnAnswerKind.Restored)return f?L("之前那份确认还留着。新的改动直接找我。","I'll keep my earlier confirmation. Send new changes directly to me."):L("原来答过的那份还算数。后面的回信我自己写。","My earlier answer still stands. I'll write the next reply myself.");
            return f?L("两项都到了。邀请这格我确认，自己的名字我来写。","Both items arrived. I confirm the invite; I'll put my own name here."):L("一点上传、两点半到。我写在自己这张上，别和收件混。","Upload at one, there at 2:30. I'll put it on my own page; keep it separate from the incoming copy.");
        }
        if(c.Kind==OfficeAsideKind.EarlyReply)
        {
            if(c.OwnReply==ReplyTurn.Pencilled)return f?L("保证那句先留着问号。我回自己的两项，不替他落款。","I'll leave a question beside that guarantee. Here are my two items; his signature stays off it.")
                :L("问号留在纸角。我先给自己的答复，保证是谁说的还得问。","The question stays in the corner. I'll give my reply; I still need to know who made that guarantee.");
            if(c.Phase>0)return c.OwnReply==ReplyTurn.Fact
                ?(f?L("我刚才回话时只有事实那句。旧回话留着，安排另夹。","I had only the fact when I replied. I'll keep that reply and clip the proposal separately."):L("刚才回的是我自己这边的。那时只有事实，安排还没来。","That reply was my side of it. I had only the fact then; no proposal yet."))
                :(f?L("刚才只有安排，我先回了自己这份。事实那格当时还空着。","I replied with my part after hearing only the proposal. The fact box was still empty then."):L("刚才回话时事实还空着。我把当时那份留在这边。","The fact box was empty when I replied. I'll keep that earlier copy here."));
            if(c.OwnReply==ReplyTurn.Fact)return f?L("能交的那句到了，评审还没说。我先把自己这份回给你。","I have his delivery item, but no review proposal. I'll give you my part first.")
                :L("期限听到了，评审还没来。我先回这一点和两点半，另一格留着。","I've heard the deadline, but no review proposal. I'll offer one and 2:30, leaving that box open.");
            return f?L("安排先收下，能交的那句还空着。我先回自己这份。","I'll keep the proposal; his delivery item is still missing. Here's my part for now.")
                :L("评审那句先放这儿。送印期限没来，我先回自己能定的。","I'll leave the review proposal here. No pickup deadline yet; I'll reply with what I can settle.");
        }
        bool early=c.OwnReply==ReplyTurn.Fact||c.OwnReply==ReplyTurn.Proposal||c.OwnReply==ReplyTurn.Pencilled;
        if(early&&(c.Kind==OfficeAsideKind.Joined||c.Kind==OfficeAsideKind.Corrected))
            return c.OwnReply==ReplyTurn.Pencilled?(f?L("原话补来了。问过保证的旧页留着，这两项另夹。","The actual words are here. I'll keep the earlier question about the guarantee and clip these separately.")
                    :L("保证那句划掉，刚才的问号不擦。新到的两项夹在后面。","Cross out the guarantee; keep my earlier question. The two actual items go behind it."))
                :f?L("补页收到了。刚才先回的那份不改，这张夹在后面。","Here's the supplement. My earlier reply stays as it was; I'll clip this behind it.")
                    :L("缺的那项到了。我刚才回话时还没听到，这张另夹。","The missing item is here. I hadn't heard it when I replied; I'll clip it separately.");
        if(c.Kind==OfficeAsideKind.Half)
        {
            if(c.Story==StoryBeat.ContactSheet&&c.Voice==1&&c.Bits==2)
                return L("你这份的联系人栏还空着。名字念全了再夹。","The contact field on your copy is still blank. Read the full name before I clip it.");
            if(c.PriorQuoted)return f?L("上趟一起带齐，这回先夹这一项。另一句还留着。","Last trip they came together. I'll clip this item first and leave room for the other.")
                :L("上趟两项一趟到，这次我先留这一句。","Both items arrived together last trip. I'll keep this one here for now.");
            if(c.Phase==0&&c.Bits==1)return f?L("能交的那句记下了。他要商量的那句还没来。","I've noted what he can deliver. The part he wants to arrange hasn't arrived.")
                :L("送印那一项到了。还要我怎么排，接着说。","I have the pickup item. Go on: what am I being asked to arrange?");
            if(c.Phase==0&&c.Bits==2)return f?L("要商量的那句收到了。几点能交，你还没念。","I have the proposal. You haven't read out when he can deliver.")
                :L("评审那行记下了。送印几点，这份上还空着。","I've noted the review line. The pickup time is still blank on this copy.");
            if(c.AtDesk)return f?L("桌边这份先夹一角。另一项到了再合页。","I'll clip one corner of the desk copy. We'll close it when the other item arrives.")
                :L("桌面空出来了，这一项先放着。另一句慢慢带。","There's space on the desk. I'll leave this item here while you bring the other.");
        }
        if(c.Kind==OfficeAsideKind.Original&&c.PriorSplit)
            return f?L("上趟的两张还夹着。这回一起到，另留这一份。","The two arrivals from last trip are still clipped. These came together; I'll keep a new copy.")
                :L("上趟等过补页。这回一趟齐了，我不再另留半张。","I waited for a supplement last trip. Both came together this time; no half copy to keep aside.");
        if(c.Kind==OfficeAsideKind.Joined&&c.PriorQuoted)
            return f?L("上趟是原话一起到，这次分两趟。两个页角各夹住。","Last trip the originals came together. Two trips this time; I'll clip each corner.")
                :L("上趟一趟带齐，这回补了第二张。两趟的纸我分开夹。","Last trip took one delivery; this one needed a supplement. I'll clip the two arrivals separately.");
        if(c.Kind==OfficeAsideKind.Returned)
        {
            if(c.PriorReturned)return f?L("这回也归到我这边。上次的夹子还在，换张新页就行。","Back with me again. I still have the clip from last time; it only needs a new sheet.")
                :L("这次的清单也还我了。我把新改动接在自己这份后面。","This list is back with me too. I'll keep the new edits with my own copy.");
            if(c.Story==StoryBeat.ContactSheet||c.Story==StoryBeat.DirectInvite)
                return f?L("联系人那格归我这边。回信也回我这份，别再绕你一趟。","The contact field is mine. Replies come to my copy; they needn't go through you again.")
                    :L("清单留我这份。联系人是方岚，有改动我自己回她。","I'll keep the list. Fang is the contact; I'll send changes to her myself.");
        }
        bool pair=c.Kind==OfficeAsideKind.Original||c.Kind==OfficeAsideKind.Paired||c.Kind==OfficeAsideKind.Joined;
        if(pair&&c.PriorCorrected)
            return f?L("上趟划去的保证还在旧页上。这份只夹刚收到的两项。","The crossed-out guarantee stays on the old sheet. This copy holds the two items just received.")
                :L("旧保证没撕。这次收到的两项，我另夹在这边。","I kept the crossed-out guarantee. The two items received this time get their own clip.");
        if(pair||c.Kind==OfficeAsideKind.Reply)
        {
            if(c.AtDesk&&c.Phase>0)return c.Kind==OfficeAsideKind.Reply
                ?(f?L("桌边这份翻过来。我回在纸背，椅子那边留空。","Turn over the desk copy. I'll reply on the back; leave the chair side clear.")
                    :L("工位已经空出来了。纸背给我，答复就写在这儿。","The desk is cleared. Give me the back; I'll write my reply here."))
                :(f?L("工位上的两项放齐了。我把杯子挪开，给这份留个角。","Both items are on the desk copy. I'll move the cup and leave a corner clear for it.")
                    :L("两项就在桌边这份上。第二把椅子那边别堆纸。","Both items are on the desk copy. Keep the second chair's side free of paper."));
            if(c.Story==StoryBeat.DatedNotice||c.Story==StoryBeat.PostedPlan)
                return c.Kind==OfficeAsideKind.Reply
                    ?(f?L("日期留在正面，我回在背面。门边那份不用再抄。","Keep the date on the front; I'll reply on the back. No need to copy the notice again.")
                        :L("页角日期留着，纸背给我回话。别又抄出一张最终版。","Keep the date in the corner and give me the back. Let's avoid another final copy."))
                    :(f?L("日期在这个角，两项在同一份里。我带这版去送印。","The date is in this corner and both items are on this copy. I'll take this version to pickup.")
                        :L("这次页角有日期。我留这一版，旧的收在旁边。","This copy has a date in the corner. I'll keep this version and put the old one aside."));
            if(c.Story==StoryBeat.ContactSheet||c.Story==StoryBeat.DirectInvite)
                return f?L("这份联系人写全了。后续回我这里，纸背也留给我。","The contact is written in full on this copy. Send follow-up here; leave me the back too.")
                    :L("两项和联系人都在这份上。我照这份回，不再另抄名字。","Both items and the contact are on this copy. I'll reply from it without recopying the name.");
            if(c.Story==StoryBeat.HeldMinute)
                return f?L("最后这两项夹好，这份就留手边。","The last two items are clipped. I'll keep this copy to hand.")
                    :L("笔已经搁下了，这两项说齐了。我就在这份背面回。","The pen is down and both items are here. I'll reply on the back of this copy.");
            if(c.Story==StoryBeat.CarbonCopies)
                return f?L("又一份最终版。页角先留着，别把上一份压没了。","Another final copy. Keep its corner visible; don't bury the previous version.")
                    :L("两份都叫最终版。这份我单独夹着，先不和旧的混。","Both say final. I'll clip this copy separately so it doesn't get mixed with the old one.");
            if(c.Story==StoryBeat.LastMinute)
                return f?L("电梯快到了。两项放这儿，笔也留在这份旁边。","The lift is coming. Both items stay here; I'll leave the pen beside this copy.")
                    :L("电梯还没到。两项留这儿，我先回纸背这一份。","The lift isn't here yet. Leave both items here; I'll reply on the back.");
        }
        if(c.Kind==OfficeAsideKind.Assigned&&c.AtDesk)
            return f?L("清单先占着桌边这块。后续还找你，我的杯子先不挪。","The list takes this corner for now. Follow-up still goes to you, so I'll leave the cup here.")
                :L("草稿先停一下，我把灯转向清单。前台再问还报你的名字。","I'll pause the draft and turn the lamp to the list. Reception still gets your name.");
        return OfficeAsideText.Words(c.Kind,c.Voice);
    }
}
