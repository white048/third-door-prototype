using static NarrativeText;

public enum OfficeAsideKind { None,Order,Edition,Question,Half,Joined,Original,Paired,Assigned,Returned,Promise,Corrected,Reply,EarlyReply,OwnAnswer }

public static class OfficeAsideText
{
    public static OfficeAsideKind Kind(DeskReaction flags,OfficePaperTrace trace)
    {
        var e=trace.Last;
        if((flags&DeskReaction.OwnAnswer)!=0)return OfficeAsideKind.OwnAnswer;
        if((flags&DeskReaction.ReturnedTask)!=0&&trace.Returned)return OfficeAsideKind.Returned;
        if((flags&DeskReaction.Correction)!=0&&trace.Corrected&&!trace.Pencil)return OfficeAsideKind.Corrected;
        if((flags&DeskReaction.Question)!=0&&OfficeRecipientText.PushesBack(e))return e.CheckMissing?OfficeAsideKind.Edition:e.PriorityMiss?OfficeAsideKind.Order:OfficeAsideKind.Question;
        if((flags&DeskReaction.Pencil)!=0&&trace.Pencil)return OfficeAsideKind.Promise;
        if((flags&(DeskReaction.Fact|DeskReaction.Proposal))!=0)
            return trace.Assigned?OfficeAsideKind.Assigned:trace.Bits!=3?OfficeAsideKind.Half:trace.Split?OfficeAsideKind.Joined:trace.Quoted?OfficeAsideKind.Original:OfficeAsideKind.Paired;
        if((flags&DeskReaction.EarlyReply)!=0)return OfficeAsideKind.EarlyReply;
        return (flags&DeskReaction.Reply)!=0?OfficeAsideKind.Reply:OfficeAsideKind.None;
    }
    public static string Words(OfficeAsideKind kind,int voice)
    {
        bool fang=voice==0;
        switch(kind)
        {
            case OfficeAsideKind.Order:return fang?L("等一下，笔还停在上一行。别先翻页。","Wait. My pen is still on the previous line. Don't turn the page yet."):L("先说我问的那项，我这边键盘还没停。","Start with the item I asked about. I'm still at the keyboard here.");
            case OfficeAsideKind.Edition:return fang?L("页角的版本先对一下。我不想拿着两份安排去送印。","Check the version in the corner. I don't want two different plans at pickup."):L("先看页角。旧版别压在新版上面。","Check the corner first. Don't put the old version on top of the new one.");
            case OfficeAsideKind.Question:return fang?L("这句先别替他签。我把笔放在这儿。","Leave his signature off that line. I'll leave the pen here."):L("这句是谁补的？我先把纸推回来一点。","Who added that line? Let me slide the paper back a little.");
            case OfficeAsideKind.Half:return fang?L("好，这一项先夹住。另一格还空着。","All right, I'll clip this item here. The other box is still empty."):L("这一句记下了。另一句先别替我填。","I've written this one down. Leave the other line blank for now.");
            case OfficeAsideKind.Joined:return fang?L("补的这张到了。两张各夹一个角，别再弄反。","Here's the supplement. A clip on each corner, so the sheets stay in order."):L("刚才那张我没丢。补页拿来，我把两张夹在一起。","I kept the first sheet. Give me the supplement; I'll clip the two together.");
            case OfficeAsideKind.Original:return fang?L("原话留我这份。我把两张沿这条边夹齐。","I'll keep the original wording. Both sheets go along this edge."):L("就留这张，别另抄了。我把它压在键盘边。","Leave this copy. No need to rewrite it. I'll keep it beside the keyboard.");
            case OfficeAsideKind.Paired:return fang?L("两项放在这一份里。取件时我带这份。","I'll keep both items on this copy and take it to pickup."):L("两项都在这张上。我先放草稿旁边。","Both items are on this copy. I'll put it beside the draft.");
            case OfficeAsideKind.Assigned:return fang?L("清单我收着。下次有改动，名字栏还是找你？","I'll keep the list. If it changes, is your name still the one to call?"):L("前台再问，我还报你的名字。夹子先别拿走。","If reception asks again, I'll still give your name. Leave the clip for now.");
            case OfficeAsideKind.Returned:return fang?L("夹子还我就行。下一次改动，我写在自己这份上。","Give me the clip. I'll put the next change on my own copy."):L("这份放我这边。后面的改动我来记。","Leave this copy with me. I'll keep track of the later edits.");
            case OfficeAsideKind.Promise:return fang?L("那我先用铅笔。旁边写你的名字。","Pencil, then. I'll put your name beside it."):L("我先用铅笔填。别急着把橡皮收走。","I'll pencil it in. Keep the eraser out for now.");
            case OfficeAsideKind.Corrected:return fang?L("那句保证划掉，旧纸我留着。收到的两项放这边。","Cross out the guarantee. I'll keep the old sheet; the received items go here."):L("不用撕，划掉就行。新收到的那张放旁边。","Don't tear it up; cross it out. Put the newly received copy beside it.");
            case OfficeAsideKind.Reply:return fang?L("纸背给我。我就在这份上回，不再多抄一张。","Give me the back. I'll reply on this copy instead of making another."):L("翻过来吧。我的答复写在同一张背面。","Turn it over. My reply goes on the back of the same sheet.");
            default:return "";
        }
    }
}
