using UnityEngine;

[CreateAssetMenu(fileName = "InventoryItemSO", menuName = "Scriptable Objects/InventoryItemSO")]
public class InventoryItemSO : ScriptableObject {
    public string itemName;
    public GameObject imagePrefab;
    public GameObject objectPrefab;
    public float weight;
    public float stackSize;
    public int width;
    public int height;
}
