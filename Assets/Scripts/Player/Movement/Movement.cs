using UnityEngine;

public class Movement : MonoBehaviour {
    [SerializeField] public float speed = 2f;

    private Rigidbody rb;

    private float horizontal;
    private float vertical;

    void Start() {
        rb = GetComponent<Rigidbody>();
    }

    void Update() {
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
    }

    void FixedUpdate() {
        float cameraY = Camera.main.transform.eulerAngles.y;
        rb.MoveRotation(Quaternion.Euler(0f, cameraY, 0f));

        Vector3 direction = transform.forward * vertical + transform.right * horizontal;

        if(direction.magnitude > 1) direction.Normalize();

        rb.linearVelocity = new Vector3(direction.x * speed, rb.linearVelocity.y, direction.z * speed);
    }
}
