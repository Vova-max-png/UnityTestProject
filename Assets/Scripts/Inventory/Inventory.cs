using UnityEngine;

public class Inventory : MonoBehaviour {
    public CameraScript cameraScript;

    private InventorySlot[] slots;
    private CanvasGroup canvasGroup;
    
    private InventoryItemSO heldItem;

    void Start() {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        slots = GetComponentsInChildren<InventorySlot>();
    }

    void Update() {
        HandleStatus();
    }

    private void HandleStatus() {
        if(!Input.GetKeyDown(KeyCode.Tab)) return;

        bool isVisible = canvasGroup.alpha == 1f;
        canvasGroup.alpha = isVisible ? 0f : 1f;

        if(isVisible) cameraScript.HideCursor(); else cameraScript.ShowCursor();
    }

    private void HandleHeldItem() {
        
    }

    public void StartHolding(InventoryItemSO itemSO) {
        Debug.Log($"Started holding {itemSO}");
        heldItem = itemSO;
    }

    public void StopHolding() {
        Debug.Log($"Stopped holding {heldItem}");
        heldItem = null;
    }
}
