using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] Transform ragdollTarget;
    PlayerController playerController;
    Vector3 cameraDirection;

    Vector3 cameraDefaultPosition;
    Quaternion cameraDefaultRotation;
    public float speedH = 2.0f;

    private float yaw = 0.0f;
    private void Awake()
    {
        playerController = GetComponentInParent<PlayerController>();
        cameraDefaultPosition = transform.localPosition;
        cameraDefaultRotation = transform.localRotation;
    }
    public void OnCameraMove(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            cameraDirection = context.ReadValue<Vector2>();
        }
    }
    public void ResetCamera()
    {
        transform.localPosition = cameraDefaultPosition;
        transform.localRotation = cameraDefaultRotation;
    }
    private void LateUpdate()
    {
        if (playerController.currentPlayerState == PlayerStates.Ragdoll)
        {
            transform.LookAt(ragdollTarget);
        }
        else
        {
            if (cameraDirection != Vector3.zero)
            {
                yaw = speedH * cameraDirection.x * Time.deltaTime;
                playerController.transform.Rotate(new Vector3(0, yaw, 0), Space.World);
            }
            cameraDirection = Vector3.zero;

        }
    }
}
