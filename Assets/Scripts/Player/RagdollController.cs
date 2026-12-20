using UnityEngine;
using UnityEngine.InputSystem;

public class RagdollController : MonoBehaviour
{
    [SerializeField] Transform hipsTransform;
    Rigidbody[] ragdollRigidbody;
    Collider[] ragdollCollider;
    PlayerController playerController;
    PlayerCamera playerCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = GetComponent<PlayerController>();
        ragdollRigidbody = hipsTransform.GetComponentsInChildren<Rigidbody>();
        ragdollCollider = hipsTransform.GetComponentsInChildren<Collider>();
        playerCamera = GetComponentInChildren<PlayerCamera>();
    }
    public void SetRagdoll(PlayerStates playerCurrentState)
    {
        bool isRagdollActive = (playerCurrentState == PlayerStates.Ragdoll);
        FollowHip();
        playerController.GetAnimator().enabled = !isRagdollActive;
        playerController.GetComponent<CharacterController>().enabled = !isRagdollActive;
        for (int i = 0; i < ragdollRigidbody.Length; i++)
        {
            ragdollRigidbody[i].isKinematic = !isRagdollActive;
            ragdollRigidbody[i].useGravity = isRagdollActive;

        }
        for (int i = 0; i < ragdollCollider.Length; i++)
        {
            ragdollCollider[i].enabled = isRagdollActive;
        }
    }
    public void GetUp(InputAction.CallbackContext onGettingUp)
    {
        if (onGettingUp.performed)
        {
            bool facedUp = DetectUP();
            playerController.currentPlayerState = PlayerStates.Idle;
            SetRagdoll(PlayerStates.Idle);
            var animator = playerController.GetAnimator();
            if (facedUp)
            {
                animator.SetTrigger("GetUp_FaceUp");
            }
            else
            {
                animator.SetTrigger("GetUp_FaceDown");
            }
            playerCamera.ResetCamera();
        }
    }
    void FollowHip()
    {
        Vector3 modelPosition = transform.position;
        transform.position = hipsTransform.position;

        hipsTransform.position = modelPosition;
        Debug.Log(DetectUP());
    }
    bool DetectUP()
    {
        return Vector3.Dot(hipsTransform.forward, Vector3.up) > 0.3;

    }
}
