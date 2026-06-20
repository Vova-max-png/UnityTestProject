using UnityEngine;

public class CameraSync : MonoBehaviour {
    [SerializeField] private Transform player;

    public float offsetY = 2f;

    void LateUpdate() {
        Vector3 playerPos = player.position;
        transform.position = new Vector3(playerPos.x, playerPos.y + offsetY, playerPos.z);
    }    
}
