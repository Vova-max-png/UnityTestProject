using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Inventory : MonoBehaviour {
    public int rows = 8;
    public int cols = 7;

    public CameraScript cameraScript;

    public GameObject longUsage;
    public GameObject slotPrefab;

    private List<InventorySlot> slots = new List<InventorySlot>();
    private CanvasGroup canvasGroup;
    
    private InventoryItem heldItem;

    void Start() {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;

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
                slots.Add(iSlot);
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

    public void StartHolding(InventoryItem item) {
        Debug.Log($"Started holding {item}");
        heldItem = item;
    }

    public Vector2 StopHolding(Vector2 mousePos) {
        Debug.Log($"Stopped holding {heldItem} in point {mousePos}");

        Vector2 checkPos = mousePos + Vector2.down;
        InventorySlot nearestSlot = null;

        foreach(InventorySlot slot in slots) {
            if(nearestSlot == null) {
                nearestSlot = slot;
                continue;
            }

            if((checkPos - slot.GetPosition()).sqrMagnitude < (checkPos - nearestSlot.GetPosition()).sqrMagnitude)
                nearestSlot = slot;
        }

        Debug.Log($"Nearest: {nearestSlot.posCol}:{nearestSlot.posRow}");

        heldItem = null;

        return nearestSlot.GetPosition();
    }
}
