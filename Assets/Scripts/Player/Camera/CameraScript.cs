using UnityEngine;

public class CameraScript : MonoBehaviour {
    public float sens = 2f;
    public float clampAngle = 90f;

    private float xRotation;
    private float yRotation;
    private float sensModifier;

    void Start() {
        HideCursor();
    }

    void Update() {
        float mouseX = Input.GetAxis("Mouse X") * sens * sensModifier * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sens * sensModifier * Time.deltaTime;

        xRotation -= mouseY;
        yRotation += mouseX;
        xRotation = Mathf.Clamp(xRotation, -clampAngle, clampAngle);

        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }

    public void ShowCursor() {
        sensModifier = 0f;
        Cursor.lockState = CursorLockMode.None;
    }

    public void HideCursor() {
        sensModifier = 1f;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
