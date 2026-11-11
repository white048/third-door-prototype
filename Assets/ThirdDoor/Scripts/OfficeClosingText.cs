using static NarrativeText;

// Closing a trip is different from receiving a page or answering for its owner.
public static class OfficeClosingText
{
    public static bool Signed(RelationshipRun r,int voice)=>r.Ended&&r.Phase==2&&(voice==0?r.RedConsents:r.BlueConsents);
    public static bool PenAway(RelationshipRun r)=>r.Ended&&(r.Ending==RelationshipEnding.SharedTable||r.Ending==RelationshipEnding.Exhaustion);
    public static bool PhoneOut(RelationshipRun r)=>r.CurrentStory==StoryBeat.DirectInvite||r.Ended&&(r.Ending==RelationshipEnding.Alliance||r.Ending==RelationshipEnding.FalsePeace||r.Messages.Count>0&&(r.Ending==RelationshipEnding.Boundary||r.Ending==RelationshipEnding.Distance));
    public static string Heading(RelationshipRun r,int voice)
    {
        var incoming=r.MessageFrom(1-voice);
        if(incoming!=null&&incoming.Assumed)return "PENCIL / UNSIGNED";
        if(incoming!=null&&incoming.TaskActive)return "FOLLOW-UP / YOUR NAME";
        if(Signed(r,voice))return voice==0?"INVITE / SIGNED":"UPLOAD / SIGNED";
        if(incoming==null||incoming.PublicProgress==0)return "NO INCOMING COPY";
        return incoming.PublicProgress==3?"RECEIVED / NOT SIGNED":"ONE ITEM / LEFT HERE";
    }
    public static string Action(RelationshipRun r,int voice)
    {
        switch(r.Ending)
        {
            case RelationshipEnding.SharedTable:return voice==0?L("方岚留下邀请的本人确认，下一次变更由她直接发。","Fang leaves her own confirmation for the invite. She sends the next change directly."):L("何川收好笔，上传和出席各有他的本人确认。","Chuan puts his pen away. His upload and attendance have his own confirmation.");
            case RelationshipEnding.Exhaustion:return voice==0?L("方岚把这趟的纸留在桌边，等你休息。","Fang leaves this trip's papers at the desk while you rest."):L("何川把笔搁在盒沿，这趟先停在这里。","Chuan rests his pen by the case. This trip stops here.");
            case RelationshipEnding.FalsePeace:return voice==0?L("方岚又留下一张表。下一次改动仍先找你。","Fang leaves another form. The next change still comes to you first."):L("何川等你带回最后的安排，笔还没有收。","Chuan waits for the final arrangement from you. His pen is still out.");
            case RelationshipEnding.Loop:return voice==0?L("方岚把红笔留在桌边，回条写着再确认一次。","Fang leaves her red pen beside a note to check once more."):L("何川没有收笔，下一趟回话还要从这里带。","Chuan keeps his pen out. The next reply still needs carrying from here.");
            case RelationshipEnding.Alliance:return voice==0?L("方岚把电话留给下一次，先找的仍是你。","Fang keeps the phone ready. The next call still comes to you first."):L("何川收到的页数没有改变，余下的格子留在原处。","Chuan keeps the pages that arrived. The remaining boxes stay as they were.");
            default:return voice==0?(r.Messages.Count==0?L("方岚把没交出去的纸压回杯底。","Fang puts the uncollected page back under her cup."):L("方岚拿起电话，这趟留下的纸收在桌边。","Fang picks up the phone. This trip's papers stay at the desk.")):L("何川继续手头的稿子，收件留在屏幕边。","Chuan continues his draft. The incoming pages stay beside the screen.");
        }
    }
    public static string OwnPart(RelationshipRun r,int voice)=>Signed(r,voice)?L("本人那格 / 已实际确认","OWN BOX / ACTUALLY CONFIRMED"):L("本人那格 / 未确认，留空","OWN BOX / UNCONFIRMED, LEFT BLANK");
    public static string Footer(RelationshipRun r,int voice)
    {return r.Ending==RelationshipEnding.Loop||r.Ending==RelationshipEnding.FalsePeace||r.Ending==RelationshipEnding.Alliance?"NEXT COPY / VIA COURIER":Signed(r,voice)?"MY PART / SIGNED":"MY PART / LEFT BLANK";}
    public static string FollowUp(RelationshipRun r,int voice)
    {
        var m=r.MessageFrom(1-voice);
        if(m!=null&&m.TaskActive)return L("当前清单 / 后续仍挂你名下。","CURRENT LIST / Follow-up is still under your name.");
        if(m!=null&&m.TaskHandedOff)return L("当前清单 / 已交回本人。","CURRENT LIST / Actually handed back.");
        if(r.Ending==RelationshipEnding.Loop||r.Ending==RelationshipEnding.FalsePeace||r.Ending==RelationshipEnding.Alliance)return L("下一趟 / 回话仍先绕到你这里。","NEXT TRIP / The reply still comes through you.");
        return L("当前清单 / 没有代办清单。","CURRENT LIST / No assigned list.");
    }
}
