using static NarrativeText;

public static partial class OfficeContextualAsideText
{
    public static string Words(OfficeAsideContext c)
    {
        if(c==null)return "";bool f=c.Voice==0;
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
