using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {
    public InventoryItemSO itemSO;

    private GameObject instantiatedImage;
    private RectTransform instantiatedRectTransform;
    private Canvas mainCanvas;

    public Inventory inventory;

    private bool droppedItem = true;

    void Awake() {
        inventory = GetComponentInParent<Inventory>();
    }

    void Start() {
        mainCanvas = GetComponentInParent<Canvas>();
    }

    private void UpdateImagePosition(Vector2 mousePos) {
        if(instantiatedRectTransform == null)
            instantiatedRectTransform = GetComponent<RectTransform>();
        
        instantiatedRectTransform.position = mousePos;
    }

    public void OnBeginDrag(PointerEventData eventData) {
        Debug.Log("Started dragging. Destorying the object");

        if(!droppedItem) return;

        instantiatedImage = Instantiate(itemSO.imagePrefab, mainCanvas.transform);

        instantiatedRectTransform = instantiatedImage.GetComponent<RectTransform>();

        InventoryItem iItem = instantiatedImage.GetComponent<InventoryItem>();
        iItem.inventory = inventory;

        iItem.droppedItem = false;

        inventory.StartHolding(iItem);

        UpdateImagePosition(eventData.position);
    }

    public void OnDrag(PointerEventData eventData) {
        Debug.Log($"Dragging the object. Delta: {eventData.position}");
        UpdateImagePosition(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData) {
        Debug.Log("Stopped dragging");

        Vector2 pos = inventory.StopHolding(eventData.position);
        pos.y -= 18.5f;
        UpdateImagePosition(pos);
    }
}
