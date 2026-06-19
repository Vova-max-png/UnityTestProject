using UnityEngine;

public class CameraSync : MonoBehaviour {
    [SerializeField] private Transform player;

    public float offsetY = 2f;

    void Update() {
        Vector3 playerPos = player.position;
        Vector3 selfRot = transform.eulerAngles;
        transform.position = new Vector3(playerPos.x, playerPos.y + offsetY, playerPos.z);
        player.rotation = Quaternion.Euler(0f, selfRot.y, 0f);
    }    
}
