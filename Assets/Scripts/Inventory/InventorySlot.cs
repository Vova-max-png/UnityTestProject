using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour {
  public int posRow = 0;
  public int posCol = 0;

  // public Vector2 selfPos;

  public bool occupied;

  private Inventory inventory;
  private InventoryItem currentItem;

  void Start() {
    inventory = GetComponentInParent<Inventory>();

    // selfPos = GetComponent<RectTransform>().position;
    // Debug.Log(selfPos);
  }

  public void StoreItem(InventoryItem item) {
    currentItem = item;
    occupied = true;
  }

  public bool IsOccupied() {
    return currentItem == null ? false : true;
  }

  public Vector2 GetPosition() {
    return GetComponent<RectTransform>().position;
  }
}
