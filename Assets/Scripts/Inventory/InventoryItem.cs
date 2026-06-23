using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {
    public InventoryItemSO itemSO;

    public Inventory inventory;

    public Vector2Int gridPos;
    public bool droppedItem = true;

    public GameObject instantiatedImage;
    public RectTransform instantiatedRectTransform;

    private Canvas mainCanvas;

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
        Debug.Log("Started dragging");

        InventoryItem iItem;

        if(!droppedItem) {
            iItem = GetComponent<InventoryItem>();
            inventory.StartHolding(iItem);
            return;
        }

        instantiatedImage = Instantiate(itemSO.imagePrefab, mainCanvas.transform);

        instantiatedRectTransform = instantiatedImage.GetComponent<RectTransform>();

        iItem = instantiatedImage.GetComponent<InventoryItem>();
        iItem.inventory = inventory;
        iItem.instantiatedImage = instantiatedImage;
        iItem.instantiatedRectTransform = instantiatedRectTransform;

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

        inventory.StopHolding(eventData.position);
    }

    public void SetPosition(Vector2 pos, float yOffset) {
        pos.y -= yOffset;
        UpdateImagePosition(pos);
    }

    public Vector2 GetPosition() {
        return GetComponent<RectTransform>().position;
    }
}
