using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public partial class DemoValidation
{
    private IEnumerator FocusDraftTool(DispatchTool tool,bool enter)
    {
        var b=GameObject.Find("Dispatch tool / "+tool).GetComponent<Button>();var rect=b.GetComponent<RectTransform>();
        var p=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center))};
        var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(p,hits);
        Check(hits.Count>0&&hits[0].gameObject.GetComponentInParent<Button>()==b,"card details remain reachable by the actual UI ray even when disabled");
        if(enter)ExecuteEvents.Execute(b.gameObject,p,ExecuteEvents.pointerEnterHandler);else ExecuteEvents.Execute(b.gameObject,p,ExecuteEvents.pointerExitHandler);
        yield return null;
    }
    private IEnumerator RunDraftEditorProbe()
    {
        detailed=true;yield return RestAtBench(0);yield return DeckTalk(0,1,0);yield return DeckOpen(0);
        var c=FindObjectOfType<DispatchComposer>();var r=state.Run;
        string before=JsonUtility.ToJson(r.ExportSave());
        Click("Dispatch fragment / Fact");Click("Dispatch fragment / Request");Click("Dispatch tool / Quote");yield return null;
        Check(c.First==DispatchFragment.Fact&&c.Second==DispatchFragment.Request&&c.Tool==DispatchTool.Quote,"unspoken first draft retains exact words and card");
        int history=c.DraftUndoCount;Click("Dispatch fragment / Guess");yield return null;
        Check(c.First==DispatchFragment.Fact&&c.Second==DispatchFragment.Request&&c.DraftUndoCount==history,"a third fragment cannot silently replace either selected piece");
        Check(GameObject.Find("Composer help").GetComponent<ExhibitionText>().text.Contains(NarrativeText.L("两格已满","Both slots are full")),"full draft explains how to replace a piece");
        Click("Swap dispatch order");yield return null;Check(c.First==DispatchFragment.Request&&c.Second==DispatchFragment.Fact,"swap makes the actual new spoken order visible");
        Click("Undo dispatch draft");yield return null;
        Check(c.First==DispatchFragment.Fact&&c.Second==DispatchFragment.Request&&c.Tool==DispatchTool.Quote,"undo restores order and selected card together");
        Click("Clear dispatch order");yield return null;Check(c.First==DispatchFragment.None&&c.Tool==DispatchTool.Quote,"clear order keeps the chosen card");
        Click("Undo dispatch draft");yield return null;Check(c.Second==DispatchFragment.Request,"undo restores both cleared words");
        Check(!GameObject.Find("Dispatch tool / Boundary").GetComponent<Button>().interactable,"recipient prerequisite really disables the boundary card");
        yield return FocusDraftTool(DispatchTool.Boundary,true);
        Check(GameObject.Find("Composer cost").GetComponent<ExhibitionText>().text.Contains(NarrativeText.L("先了解收信人","Get to know the recipient first"))&&c.Tool==DispatchTool.Quote,"viewing a disabled card explains its real prerequisite and keeps the selected quote");
        yield return Shot("98-disabled-card");CheckTextLayout("disabled card inspection");
        LocalizationManager.ToggleLanguage();yield return null;CheckTextLayout("translated disabled card");LocalizationManager.ToggleLanguage();yield return null;
        yield return FocusDraftTool(DispatchTool.Boundary,false);yield return FocusDraftTool(DispatchTool.Pause,true);
        Check(c.Tool==DispatchTool.Quote&&GameObject.Find("Composer help").GetComponent<ExhibitionText>().text.Contains(DispatchText.ToolName(DispatchTool.Quote)),"viewing pause leaves quote as the actual payable draft");
        yield return FocusDraftTool(DispatchTool.Pause,false);
        Check(JsonUtility.ToJson(r.ExportSave())==before,"all draft edits and inspections leave the entire saved model byte-for-byte unchanged");
        Click("Close dispatch composer");yield return null;Click("Message action / Deliver");yield return null;
        Check(c.First==DispatchFragment.Fact&&c.Second==DispatchFragment.Request&&c.Tool==DispatchTool.Quote&&c.DraftUndoCount==history,"returning to the same envelope preserves its local draft and undo history");
        yield return Shot("98-restored-draft");CheckTextLayout("restored draft");
        FindObjectOfType<NarrativeNotebook>().Close();yield return DeckTalk(1,2,0);yield return DeckOpen(1);
        Check(c.First==DispatchFragment.None&&c.Second==DispatchFragment.None&&c.Tool==DispatchTool.None&&c.DraftUndoCount==0,"another envelope starts with its own empty local buffer");
        before=JsonUtility.ToJson(r.ExportSave());
        Click("Dispatch fragment / Request");Click("Dispatch fragment / Fact");Click("Dispatch tool / Pause");yield return null;
        Click("Dispatch tool / Quote");yield return null;
        FindObjectOfType<NarrativeNotebook>().Close();yield return DeckOpen(0);
        Check(c.First==DispatchFragment.Fact&&c.Second==DispatchFragment.Request&&c.Tool==DispatchTool.Quote,"editing the other envelope preserves the first envelope's draft");
        Click("Swap dispatch order");yield return null;
        var m=r.MessageFrom(0);var preview=r.PreviewPacket(m.Id,c.First,c.Second,c.Tool,1);
        Check(GameObject.Find("Composer help").GetComponent<ExhibitionText>().text.Contains(r.Capacity+" → "+(r.Capacity+preview.CapacityDelta)),"draft shows the known exact breath payment without forecasting what the recipient hears");
        Click("Proof composed packet");yield return null;
        Check(GameObject.Find("Proof exact cost").GetComponent<ExhibitionText>().text==DispatchDraftText.Payment(r,m,c.Tool,preview),"full-word proof repeats the exact known payment");
        yield return Shot("98-draft-proof");CheckTextLayout("draft payment proof");Click("Cancel dispatch proof");yield return null;
        Check(c.First==DispatchFragment.Request&&c.Second==DispatchFragment.Fact&&JsonUtility.ToJson(r.ExportSave())==before,"cancelled proof preserves reordered draft and every game field");
        Click("Proof composed packet");yield return null;Click("Confirm dispatch proof");yield return null;
        Check(r.PublicPlanVerified(0)&&c.DraftUndoCount==0&&!GameObject.Find("Swap dispatch order"),"actual heard speech clears local history and becomes a receipt");
        FindObjectOfType<NarrativeNotebook>().Close();yield return DeckOpen(1);
        Check(c.First==DispatchFragment.Request&&c.Second==DispatchFragment.Fact&&c.Tool==DispatchTool.Quote,"sending one envelope leaves the other unspoken draft intact");
        Check(!GameObject.Find("Dispatch tool / Quote").GetComponent<Button>().interactable&&!GameObject.Find("Proof composed packet").GetComponent<Button>().interactable
            &&GameObject.Find("Composer cost").GetComponent<ExhibitionText>().text.Contains(NarrativeText.L("本场已用","Spent this scene")),"a shared card spent on the other envelope stays selected but cannot be spent again");
        Click("Undo dispatch draft");yield return null;
        Check(c.Tool==DispatchTool.Pause&&GameObject.Find("Proof composed packet").GetComponent<Button>().interactable&&r.DeckStock(DispatchTool.Quote)==0,"draft undo can restore an available card without refunding the spent quote");
        yield return Shot("98-other-draft");CheckTextLayout("independent other draft");
        int count=c.DraftUndoCount;for(int i=0;i<12;i++)Click("Swap dispatch order");yield return null;
        Check(c.DraftUndoCount==8&&count>0,"undo storage stays bounded to eight local changes");
        for(int i=0;i<8;i++)Click("Undo dispatch draft");yield return null;
        Check(c.DraftUndoCount==0&&!GameObject.Find("Undo dispatch draft").GetComponent<Button>().interactable,"undo stops at the bounded history without altering sent events");
        string saved=JsonUtility.ToJson(r.ExportSave());RelationshipRun loaded;
        Check(RelationshipRun.TryRestoreSave(r.ExportSave(),out loaded),"focused lifecycle probe restores the real current save");
        FindObjectOfType<NarrativeNotebook>().Close();state.RestoreRun(loaded);yield return DeckOpen(1);
        Check(c.First==DispatchFragment.None&&c.Second==DispatchFragment.None&&c.Tool==DispatchTool.None&&c.DraftUndoCount==0
            &&JsonUtility.ToJson(loaded.ExportSave())==saved,"a restored run with identical envelope IDs clears local drafts and keeps all heard history");
        yield return FinishClosingProbe();
    }
}
