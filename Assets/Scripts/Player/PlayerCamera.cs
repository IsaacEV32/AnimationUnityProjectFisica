using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    PlayerController playerController;
    Vector3 cameraDirection;
    public float speedH = 2.0f;

    private float yaw = 0.0f;
    private void Awake()
    {
        playerController = GetComponentInParent<PlayerController>();
    }
    public void OnCameraMove(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            cameraDirection = context.ReadValue<Vector2>();
        }
    }
    private void LateUpdate()
    {
        if (cameraDirection != Vector3.zero)
        {
            yaw = speedH * cameraDirection.x * Time.deltaTime;
            playerController.transform.Rotate(new Vector3(0, yaw, 0), Space.World);
        }
        cameraDirection = Vector3.zero;
    }
}
