using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {
    public InventoryItemSO itemSO;

    private GameObject instantiatedImage;
    private RectTransform instantiatedRectTransform;
    private Canvas mainCanvas;

    void Start() {
        mainCanvas = GetComponentInParent<Canvas>();
    }

    private void UpdateImagePosition(Vector2 mousePos) {
        if(instantiatedRectTransform == null) return;
        
        instantiatedRectTransform.position = mousePos;
    }

    public void OnBeginDrag(PointerEventData eventData) {
        Debug.Log("Started dragging. Destorying the object");
        instantiatedImage = Instantiate(itemSO.imagePrefab, mainCanvas.transform);

        instantiatedRectTransform = instantiatedImage.GetComponent<RectTransform>();

        UpdateImagePosition(eventData.position);
    }

    public void OnDrag(PointerEventData eventData) {
        Debug.Log($"Dragging the object. Delta: {eventData.delta}");
        UpdateImagePosition(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData) {
        Debug.Log("Stopped dragging");
    }
}
