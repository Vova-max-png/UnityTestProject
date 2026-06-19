using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ScrollBar : ScrollRect {
    public override void OnBeginDrag(PointerEventData eventData) {}
    public override void OnDrag(PointerEventData eventData) {}
    public override void OnEndDrag(PointerEventData eventData) {}

    public override void OnScroll(PointerEventData data) {
        base.OnScroll(data);
    }
}
