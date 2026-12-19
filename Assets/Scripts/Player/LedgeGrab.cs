using UnityEngine;
using UnityEngine.InputSystem;

public class LedgeGrab : MonoBehaviour
{

    [SerializeField] CharacterController characterController;

    // Layer mask for world geometry. Make sure to ignore the player!
    [SerializeField] LayerMask geometryMask = ~0;
    // How high up above root the hands of the character will be
    [SerializeField] float grabHeight = 1.75f;
    // How far our horizontal rays go
    [SerializeField] float horizontalDistanceCheck = 0.75f;
    // How far our vertical rays go
    [SerializeField] float verticalDistanceCheck = 0.75f;
    // How steep the surface above the ledge can be for it to be considered a ledge
    [SerializeField] float maxSlopeAngle = 20;
    // Distance of the final capsule cast
    [SerializeField] float capsuleCastCheckDistance = 0.75f;
    // Buffer for our nonalloc physics checks
    Collider[] collisionResults = new Collider[20];

    PlayerController playerController;
    PlayerCamera playerCamera;
    Vector3 ledgePoint;
    Vector3 ledgeNormal;
    Vector3 ledgeEdgePoint;
    Vector3 pt, n;

    IKArms iKArmsController;

    /// <summary>
    /// Searches for a ledge in front of this object's transform.
    /// </summary>
    /// <param name="ledgePoint">Point on the ledge we want to grab</param>
    /// <param name="ledgeNormal">The normal of the ledge point</param>
    /// <returns>Returns whether a ledge was found or not</returns>
    bool TryGetLedgeGrabPoint(out Vector3 ledgePoint, out Vector3 ledgeNormal)
    {
        // Set our out variables
        ledgePoint = Vector3.zero;
        ledgeNormal = Vector3.zero;

        // Check if the space over the top of our head is empty
        int hitCount = Physics.OverlapSphereNonAlloc(
            transform.position + new Vector3(0, grabHeight, 0),
            characterController.radius,
            collisionResults,
            geometryMask,
            QueryTriggerInteraction.Ignore
        );

        // If we hit anything at all, abort
        if (hitCount != 0)
        {
            Debug.DrawLine(transform.position + Vector3.up * grabHeight, Vector3.up, Color.red);
            return false;
        }

        int verticalHits = 0;

        // Horizontal rays to check above and over the ledge
        for (int i = -1; i <= 1; i++)
        {
            Vector3 origin = transform.position + new Vector3(0, grabHeight, 0) + transform.right * characterController.radius * i;
            if (Physics.Raycast(origin, transform.forward, horizontalDistanceCheck, geometryMask, QueryTriggerInteraction.Ignore))
            {
                // Exit if it's not clear
                Debug.DrawRay(origin, transform.forward * horizontalDistanceCheck, Color.red);
                return false;
            }
            else
            {
                RaycastHit hit;

                // if no hit, cast down from the ends of our previous rays

                // Move origin to the end of the previous ray
                origin += transform.forward * horizontalDistanceCheck;

                if (Physics.Raycast(origin, Vector3.down, out hit, verticalDistanceCheck, geometryMask, QueryTriggerInteraction.Ignore))
                {
                    // If end hits, check slope.
                    if (Vector3.Angle(hit.normal, Vector3.up) < maxSlopeAngle)
                    {
                        Debug.DrawRay(origin, Vector3.down * verticalDistanceCheck, Color.green);
                        verticalHits++;
                    }
                    else
                    {
                        Debug.DrawRay(origin, Vector3.down * verticalDistanceCheck, Color.red);
                    }
                }
            }
        }

        // We want at least two hits. 
        // This is sort of arbitrary, but one missed hit is usually acceptable.
        if (verticalHits < 2)
        {
            Debug.Log("Hits failed");
            return false;
        }

        // Capsule cast to find the ledge point and normal

        // 1 sphere above the character
        Vector3 capsuleTop = transform.position + (characterController.height - characterController.radius) * Vector3.up;
        // 1 sphere behind the top sphere on the character capsule
        Vector3 capsuleBottom = capsuleTop - Vector3.up * characterController.radius * 2;
        capsuleBottom -= transform.forward * characterController.radius * 2;

        // 45 degrees down from forward
        Vector3 dir = (Vector3.down + transform.forward).normalized;

        RaycastHit capsuleHit;

        if (Physics.CapsuleCast(
            capsuleTop,
            capsuleBottom,
            characterController.radius,
            dir,
            out capsuleHit,
            capsuleCastCheckDistance,
            LayerMask.GetMask("Obstacle", "Ground"),
            QueryTriggerInteraction.Ignore
            ))
        {
            // Success!
            ledgePoint = capsuleHit.point;
            ledgeNormal = capsuleHit.normal;
            Debug.Log("Success!");
            return true;
        }
        else
        {
            Debug.Log("Capsule hit failed");
        }

        // No ledge found
        return false;
    }
    // Example usage
    void DoLedgeCheck()
    {

        if (TryGetLedgeGrabPoint(out pt, out n))
        {
            // Assumes the capsule collider's bottom is at the transform's origin
            ledgePoint = pt;
            ledgeNormal = n;
            // Move the capsule down so that it meets the ledge at ledgeHangGrabHeight
            Vector3 targetPoint = ledgePoint - new Vector3(0, grabHeight, 0);
            // Move the target point away from the ledge so our capsule will be flush up against it
            targetPoint -= transform.forward * characterController.radius;

            iKArmsController.SetLeftArmWeight(true);
            iKArmsController.SetRightArmWeight(true);
            playerController.GetAnimator().SetTrigger("Climb");
            characterController.enabled = false;
            transform.position = targetPoint;
            transform.rotation = Quaternion.LookRotation(new Vector3(-ledgeNormal.x, 0, -ledgeNormal.z));
            characterController.enabled = true;

            playerController.currentPlayerState = PlayerStates.LedgeGrab;
            playerController.ResetSpeed();
            playerCamera.enabled = false;
            

        }
    }
    void DoLedgeClimb()
    {
        if (playerController.currentPlayerState != PlayerStates.LedgeGrab) return;

        playerController.GetAnimator().SetFloat("Speed", 0);
        iKArmsController.SetLeftArmWeight(false);
        iKArmsController.SetRightArmWeight(false);
        playerController.GetAnimator().SetTrigger("ClimbUp");

    }
    public void ClimbUpAnimation()
    {
        if (playerController.currentPlayerState != PlayerStates.LedgeGrab) return;
        Vector3 targetPoint = ledgePoint + ledgeNormal * characterController.radius;
        targetPoint += Vector3.forward + Vector3.up * 0.3f;

        characterController.enabled = false;
        characterController.transform.position = targetPoint;
        transform.position = targetPoint; 
        characterController.enabled = true;

        playerController.currentPlayerState = PlayerStates.Idle;
        playerController.ResetSpeed();
        playerCamera.enabled = true;
    }
    public void OnLedgeGrab(InputAction.CallbackContext onGrab)
    {
        if (onGrab.started)
        {
            DoLedgeCheck();
        }
        
    }
    public void OnLedgeClimb(InputAction.CallbackContext onClimb)
    {
        if (onClimb.started)
        {
            DoLedgeClimb();
        }

    }

    void OnDrawGizmos()
    {
        // Punto del borde (verde)
        if (ledgeEdgePoint != Vector3.zero)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(ledgeEdgePoint, 0.05f);

            // Punto del capsule cast (azul) para comparar
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(ledgePoint, 0.05f);

            // Línea que une ambos
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(ledgePoint, ledgeEdgePoint);
        }
    }
    private void Start()
    {
        playerController = GetComponentInParent<PlayerController>();
        playerCamera = GetComponentInChildren<PlayerCamera>();
        iKArmsController = GetComponentInChildren<IKArms>();
    }
}
