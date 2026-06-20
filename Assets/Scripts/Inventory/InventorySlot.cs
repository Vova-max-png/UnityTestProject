using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour {
  public int posRow = 0;
  public int posCol = 0;

  private Inventory inventory;

  void Start() {
    inventory = GetComponentInParent<Inventory>();
  }

  
}
