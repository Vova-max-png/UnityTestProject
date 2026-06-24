using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Inventory : MonoBehaviour {
    public int rows = 8;
    public int cols = 7;

    public CameraScript cameraScript;

    public GameObject longUsage;
    public GameObject slotPrefab;

    [SerializeField] private Transform player;

    private List<InventorySlot> slots = new List<InventorySlot>();
    private CanvasGroup canvasGroup;
    
    private InventoryItem heldItem;
    private Vector2 lastDragPos;

    private Color cellColor;

    void Start() {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;

        InitLongUsage();

        cellColor = slots[0].GetComponent<Image>().color;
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

        foreach(InventorySlot slot in slots) {
            InventoryItem slotItem = slot.CurrentItem();
            if(slotItem == null) continue;

            slotItem.instantiatedImage.GetComponent<Image>().enabled = !isVisible;
        }
    }

    private void HandleHeldItem() {
        
    }

    public void StartHolding(InventoryItem item) {
        Debug.Log($"Started holding {item}");
        heldItem = item;

        Vector2 itemSize = new Vector2(heldItem.itemSO.weight, heldItem.itemSO.height);
        this.MarkOccupied(heldItem.gridPos, itemSize, false);
        lastDragPos = heldItem.GetPosition();
    }

    public void StopHolding(Vector2 mousePos) {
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

        Vector2Int nearestPos = new Vector2Int(nearestSlot.posCol, nearestSlot.posRow);
        float sqrDistance = (checkPos - nearestSlot.GetPosition()).sqrMagnitude;
        if(sqrDistance > Mathf.Pow(40f, 2f)) {
            Debug.Log($"Too far away from the nearest slot. Dropping and destroying the item: {sqrDistance}");
            this.DropItem();
            Destroy(heldItem.instantiatedImage);
            Destroy(heldItem);
            return;
        }
        Vector2 nearestSize = new Vector2(heldItem.itemSO.weight, heldItem.itemSO.height);

        if(this.IsOccupied(nearestPos, nearestSize)) {
            Debug.Log("Already occupied. Returning to the last pos");
            heldItem.SetPosition(lastDragPos, 0f);

            Vector2 itemSize = new Vector2(heldItem.itemSO.weight, heldItem.itemSO.height);
            this.MarkOccupied(heldItem.gridPos, itemSize, true);
            return;
        }

        this.MarkOccupied(nearestPos, nearestSize, true);

        heldItem.SetPosition(nearestSlot.GetPosition(), 19f * (heldItem.itemSO.height - 1));
        heldItem.gridPos = nearestPos;

        heldItem = null;
    }

    private void MarkOccupied(Vector2Int pos, Vector2 size, bool occupied) {
        for(int y = pos.y; y < pos.y + size.y; y++) {
            Vector2Int slotPos = new Vector2Int(pos.x, y);
            InventorySlot slot = this.FindSlot(slotPos);

            if(slot == null) {
                Debug.Log("FindSlot method returned null!!!");
                continue;
            }

            // slot.occupied = occupied;
            if(occupied) slot.StoreItem(heldItem); else slot.Clear();
            slot.GetComponent<Image>().color =  occupied ? new Color(1f, 0f, 0f, 1f) : cellColor;
            Debug.Log($"Marking occupied: {pos.x}:{y}");
        }
    }

    private InventorySlot FindSlot(Vector2Int pos) {
        foreach(InventorySlot slot in slots) {
            if(slot.posCol == pos.x && slot.posRow == pos.y)
                return slot;
        }

        return null;
    }

    private bool IsOccupied(Vector2Int pos, Vector2 size) {
        for(int y = pos.y; y < pos.y + size.y; y++) {
            Vector2Int slotPos = new Vector2Int(pos.x, y);
            InventorySlot slot = this.FindSlot(slotPos);

            if(slot.occupied) return true;
        }
        return false;
    }

    private void DropItem() {
        this.heldItem.droppedItem = true;
        Instantiate(heldItem.itemSO.objectPrefab, player.position + player.forward * 1.5f, Quaternion.identity);
    }

    private InventoryItem[] FindNearestGroundItems() {
        return null;
    }
}
