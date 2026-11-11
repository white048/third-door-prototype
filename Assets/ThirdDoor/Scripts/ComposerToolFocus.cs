using UnityEngine;
using UnityEngine.EventSystems;

// Disabled cards still explain their known prerequisite through pointer events.
public sealed class ComposerToolFocus : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,ISelectHandler,IDeselectHandler
{
    private DispatchComposer composer;
    private DispatchTool tool;
    private bool hovered,selected;
    public void Configure(DispatchComposer view,DispatchTool card){composer=view;tool=card;}
    public void OnPointerEnter(PointerEventData e){hovered=true;composer.InspectTool(tool,true);}
    public void OnPointerExit(PointerEventData e){hovered=false;composer.InspectTool(tool,selected);}
    public void OnSelect(BaseEventData e){selected=true;composer.InspectTool(tool,true);}
    public void OnDeselect(BaseEventData e){selected=false;composer.InspectTool(tool,hovered);}
}
