using UnityEngine;
using UnityEngine.InputSystem;
public enum PlayerStates
{
    Idle, Walking, Running, PreJump, Jump, LedgeGrab, GrabObject, Ragdoll
}
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    public PlayerStates currentPlayerState;
    PlayerStates lastPlayerState = PlayerStates.Idle;
    [SerializeField] float maxSpeedWalking = 4;
    [SerializeField] float maxSpeedRunning = 8;
    [SerializeField] float maxJumpingForce = 50;
    [SerializeField] float initialJumpForce = 20;
    Vector3 moveDirection;
    Vector3 jumpDirection = Vector3.zero;
    float maxSpeed;
    float currentSpeed = 0;
    float currentJumpingForce;

    CharacterController characterController;
    Animator playerAnimator;
    Camera mainCamera;
    float timeFloating;
    RagdollController ragdollController;
    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        playerAnimator = GetComponentInChildren<Animator>();
        ragdollController = GetComponent<RagdollController>();
        currentPlayerState = PlayerStates.Idle;
        mainCamera = Camera.main;
        jumpDirection = Vector3.zero;
    }
    public void OnMove(InputAction.CallbackContext onMove)
    {
        if (onMove.performed)
        {
            if (currentPlayerState == PlayerStates.Ragdoll)
            {
                return;
            }
            if (currentPlayerState == PlayerStates.Idle || currentPlayerState == PlayerStates.GrabObject)
            {
                currentPlayerState = PlayerStates.Walking;
            }
            moveDirection = onMove.ReadValue<Vector2>();
            if (currentPlayerState == PlayerStates.LedgeGrab)
            {

                moveDirection = new Vector3(moveDirection.x, 0, 0).normalized;
            }
            else
            {
                moveDirection = new Vector3(moveDirection.x, 0, moveDirection.y).normalized;
            }
            if (maxSpeed != maxSpeedRunning)
                maxSpeed = maxSpeedWalking;
        }
        else if (onMove.canceled)
        {
            moveDirection = Vector3.zero;
            if (currentPlayerState == PlayerStates.Ragdoll)
            {
                return;
            }
            if (currentPlayerState == PlayerStates.Walking || currentPlayerState == PlayerStates.Running)
            {
                currentPlayerState = PlayerStates.Idle;
            }
        }

    }
    public void OnRunning(InputAction.CallbackContext onRunning)
    {
        if (onRunning.performed)
        {
            if (currentPlayerState == PlayerStates.LedgeGrab || currentPlayerState == PlayerStates.GrabObject
                || currentPlayerState == PlayerStates.Ragdoll) return;
            if (currentPlayerState == PlayerStates.Walking)
            {
                currentPlayerState = PlayerStates.Running;
            }
            maxSpeed = maxSpeedRunning;
        }
        else if (onRunning.canceled)
        {
            if (currentPlayerState == PlayerStates.LedgeGrab || currentPlayerState == PlayerStates.Jump 
                || currentPlayerState == PlayerStates.PreJump || currentPlayerState == PlayerStates.Ragdoll)
            {
                return;
            }
            currentPlayerState = PlayerStates.Walking;
            maxSpeed = maxSpeedWalking;
        }
    }
    public void OnJump(InputAction.CallbackContext onJump)
    {
        if (onJump.performed)
        {
            if (!characterController.isGrounded || currentPlayerState == PlayerStates.LedgeGrab 
                || currentPlayerState == PlayerStates.GrabObject || currentPlayerState == PlayerStates.Ragdoll)
            {
                playerAnimator.SetBool("IsGround", false);
                return;
            }
            lastPlayerState = currentPlayerState;
            currentJumpingForce = initialJumpForce;
            currentPlayerState = PlayerStates.PreJump;
            playerAnimator.SetTrigger("Jump");
            playerAnimator.SetBool("IsHoldingJump", true);
        }
        else if (onJump.canceled)
        {
            if (currentPlayerState == PlayerStates.LedgeGrab || currentPlayerState != PlayerStates.PreJump
                || currentPlayerState == PlayerStates.Ragdoll)
            {
                return;
            }
            currentPlayerState = PlayerStates.Jump;
            playerAnimator.ResetTrigger("Jump");
            playerAnimator.SetBool("IsHoldingJump", false);
            playerAnimator.SetBool("IsGround", false);
            jumpDirection.y = Mathf.Sqrt(currentJumpingForce * -2 * -9.8f);
        }
    }
    void JumpLoop()
    {
        if (currentPlayerState == PlayerStates.PreJump && currentJumpingForce <= maxJumpingForce)
        {
            currentJumpingForce += 2 * Time.deltaTime;
        }
        else if (currentPlayerState == PlayerStates.Jump)
        {
            if (characterController.isGrounded)
            {
                currentPlayerState = lastPlayerState;
                playerAnimator.SetBool("IsGround", true);
                jumpDirection.y = 0;
                currentJumpingForce = 0;
                currentSpeed = 0;
                playerAnimator.SetFloat("Speed", 0);
            }
        }
    }
    void MovementLoop()
    {
        if (currentPlayerState == PlayerStates.Ragdoll || !characterController.enabled)
        {
            return;
        }
        if (currentPlayerState == PlayerStates.Idle && moveDirection.sqrMagnitude > 0.01f)
        {
            currentPlayerState = PlayerStates.Walking;
            maxSpeed = maxSpeedWalking;
        }
        if (currentPlayerState == PlayerStates.Walking || currentPlayerState == PlayerStates.Running || currentPlayerState == PlayerStates.Jump)
        {
            if (currentSpeed <= maxSpeed)
            {
                currentSpeed += 2 * Time.deltaTime;
            }
            else if (currentSpeed > maxSpeed)
            {
                currentSpeed -= 4 * Time.deltaTime;
            }
        }
        else if (currentPlayerState == PlayerStates.Idle || currentPlayerState == PlayerStates.PreJump)
        {
            if (currentSpeed > 0)
            {
                currentSpeed -= 4 * Time.deltaTime;
            }
            else
            {
                currentSpeed = 0;
            }
        }
        if (currentPlayerState == PlayerStates.LedgeGrab)
        {
            // Solo movimiento lateral, sin acelerar/frenar con currentSpeed
            float ledgeSpeed = Mathf.Abs(moveDirection.x) * maxSpeedWalking;
            characterController.Move(
                (mainCamera.transform.TransformDirection(moveDirection) * ledgeSpeed + jumpDirection)
                * Time.deltaTime);
            playerAnimator.SetFloat("Speed", 0);
            playerAnimator.SetFloat("LedgeSpeed", moveDirection.x * ledgeSpeed);
            return;
        }
        characterController.Move((mainCamera.transform.TransformDirection(moveDirection) * currentSpeed + jumpDirection) * Time.deltaTime);
        playerAnimator.SetFloat("Speed", currentSpeed);
    }
    void GravityLoop()
    {
        if (timeFloating > 1 && currentPlayerState != PlayerStates.Ragdoll)
        {
            timeFloating = 0; 
            currentPlayerState = PlayerStates.Ragdoll;
            ragdollController.SetRagdoll(PlayerStates.Ragdoll);
        }
        if (currentPlayerState == PlayerStates.LedgeGrab || currentPlayerState == PlayerStates.Ragdoll)
        {
            jumpDirection = Vector3.zero;
            return;
        }
        if (jumpDirection.y < -10)
        {
            jumpDirection.y = -10;
        }
        jumpDirection.y -= 9.8f * Time.deltaTime;
        if (jumpDirection.y < 0 && !characterController.isGrounded)
        {
            timeFloating += Time.deltaTime;
            playerAnimator.SetFloat("JumpVelocity", jumpDirection.y);
            playerAnimator.SetBool("IsGround", false);
        }
        else if (characterController.isGrounded)
        {
            timeFloating = 0;
            playerAnimator.SetFloat("JumpVelocity", 0);
            playerAnimator.SetBool("IsGround", true);
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        MovementLoop();
        JumpLoop();
        GravityLoop();
        //print(currentPlayerState);
    }
    public void ResetSpeed()
    {
        currentSpeed = 0;
        jumpDirection = Vector3.zero;
        playerAnimator.SetFloat("Speed", 0);
    }
    private void OnDrawGizmos()
    {
        Debug.DrawRay(transform.position, -Vector3.up, Color.red);
    }
    public Animator GetAnimator()
    {
        return playerAnimator;
    }
}
