using UnityEngine;

public class Inventory : MonoBehaviour {
    public int rows = 8;
    public int cols = 7;

    public CameraScript cameraScript;

    public GameObject longUsage;
    public GameObject slotPrefab;

    // private InventorySlot[] slots;
    private CanvasGroup canvasGroup;
    
    private InventoryItemSO heldItem;

    void Start() {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        // slots = GetComponentsInChildren<InventorySlot>();

        InitLongUsage();
    }

    void Update() {
        HandleStatus();
    }

    private void InitLongUsage() {
        for(int r = 0; r < rows; r++) {
            for(int c = 0; c < cols; c++) {
                GameObject slot = Instantiate(slotPrefab, longUsage.transform);

                InventorySlot iSlot = slot.GetComponent<InventorySlot>();
                iSlot.posCol = c;
                iSlot.posRow = r;
            }
        }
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
