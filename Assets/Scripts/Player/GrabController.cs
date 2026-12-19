using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GrabController : MonoBehaviour
{
    [SerializeField] Transform handPoint;
    [SerializeField] float grabDistance = 2f;
    [SerializeField] float grabRadius = 0.1f;
    [SerializeField] LayerMask grabbableMask;   // Layer "Grabbable"

    GrabbableObject currentObject;
    PlayerController playerController;
    IKArms ikArmsController;

    Vector3 storedHandPos;
    Vector3 storedHandDir;
    public bool isGrabbing = false;
    private void Start()
    {
        playerController = GetComponentInParent<PlayerController>();
        ikArmsController = GetComponentInChildren<IKArms>();
    }
    public void OnGrab(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            if (currentObject != null)
            {
                Drop();
            }
            else
            {
                TryGrab();
            }
        }
    }

    void TryGrab()
    {
        if (currentObject != null) return;

        isGrabbing = true;
        storedHandPos = handPoint.position;
        storedHandDir = handPoint.right;
        int layerIndex = playerController.GetAnimator().GetLayerIndex("PickUpLayer");
        playerController.GetAnimator().SetLayerWeight(layerIndex, 1);
        playerController.GetAnimator().SetTrigger("PickUp");

    }
    public void Grab()
    {
        if (Physics.SphereCast(storedHandPos, grabRadius, storedHandDir, out RaycastHit hit, grabDistance, grabbableMask))
        {
            var grabbable = hit.collider.GetComponent<GrabbableObject>();
            if (grabbable != null)
            {
                Debug.Log("Agarre");
                currentObject = grabbable;
                ikArmsController.SetTargetPoint(currentObject.transform);
                ikArmsController.SetRightArmWeight(true);
                currentObject.OnGrab();
                currentObject.transform.SetParent(handPoint);
                currentObject.transform.localPosition = Vector3.zero;
                currentObject.transform.localRotation = Quaternion.identity;
                playerController.currentPlayerState = PlayerStates.GrabObject;
            }
        }
        else
        {
            playerController.GetAnimator().SetTrigger("NothingPicked");
            playerController.currentPlayerState = PlayerStates.Idle;
        }
    }
    void Drop()
    {
        if (currentObject == null) return;
        playerController.GetAnimator().SetTrigger("Drop");
    }
    public void DropObject()
    {
        isGrabbing = false;
        currentObject.OnDrop();
        ikArmsController.SetRightArmWeight(false);
        Debug.Log("Solte");
        playerController.currentPlayerState = PlayerStates.Idle;
        currentObject = null;
        StartCoroutine(FadeOutPickUpLayer(5));
    }
    IEnumerator FadeOutPickUpLayer(float time)
    {
        yield return new WaitForSeconds(time);
        int layerIndex = playerController.GetAnimator().GetLayerIndex("PickUpLayer");
        playerController.GetAnimator().SetLayerWeight(layerIndex, 0);
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(handPoint.position, grabRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(handPoint.position, handPoint.right * grabDistance);
    }
}