using System.Runtime.Serialization.Formatters;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
public enum PlayerStates
{
    Idle, Walking, Running, PreJump, Jump
}
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    PlayerStates currentPlayerState;
    PlayerStates lastPlayerState = PlayerStates.Idle;
    [SerializeField] float maxSpeedWalking = 4;
    [SerializeField] float maxSpeedRunning = 8;
    [SerializeField] float maxJumpingForce = 50;
    [SerializeField] float initialJumpForce = 20;
    [SerializeField] LayerMask groundMask;
    Vector3 moveDirection;
    Vector3 jumpDirection = Vector3.zero;
    float maxSpeed;
    float currentSpeed = 0;
    float currentJumpingForce;

    CharacterController characterController;
    Animator playerAnimator;
    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        playerAnimator = GetComponentInChildren<Animator>();
        currentPlayerState = PlayerStates.Idle;
    }
    public void OnMove(InputAction.CallbackContext onMove)
    {
        if (onMove.performed)
        {
            if (currentPlayerState == PlayerStates.Idle || currentPlayerState == PlayerStates.Running)
            {
                currentPlayerState = PlayerStates.Walking;
            }
            moveDirection = onMove.ReadValue<Vector2>();
            moveDirection = new Vector3(moveDirection.x, 0, moveDirection.y).normalized;
            maxSpeed = maxSpeedWalking;
        }
        else if (onMove.canceled)
        {
            if (currentPlayerState == PlayerStates.Walking || currentPlayerState == PlayerStates.Running)
            {
                moveDirection = Vector3.zero;
                currentPlayerState = PlayerStates.Idle;
            }
        }

    }
    public void OnRunning(InputAction.CallbackContext onRunning)
    {
        if (onRunning.performed)
        {
            if (currentPlayerState == PlayerStates.Walking)
            {
                currentPlayerState = PlayerStates.Running;
            }
            maxSpeed = maxSpeedRunning;
        }
        else if (onRunning.canceled)
        {
            currentPlayerState = PlayerStates.Walking;
            maxSpeed = maxSpeedWalking;
        }
    }
    public void OnJump(InputAction.CallbackContext onJump)
    {
        if (onJump.performed)
        {
            lastPlayerState = currentPlayerState;
            currentJumpingForce = initialJumpForce;
            currentPlayerState = PlayerStates.PreJump;
            playerAnimator.SetTrigger("Jump");
            playerAnimator.SetBool("IsHoldingJump", true);
        }
        else if (onJump.canceled)
        {
            currentPlayerState = PlayerStates.Jump;
            playerAnimator.ResetTrigger("Jump");
            playerAnimator.SetBool("IsHoldingJump", false);
            playerAnimator.SetBool("IsGround", false);
            Debug.Log("Fuerza de salto: " + currentJumpingForce);
            jumpDirection.y = Mathf.Sqrt(currentJumpingForce * -2 * -9.8f);
            Debug.Log(jumpDirection);
        }
    }
    void JumpLoop()
    {
        if (currentPlayerState == PlayerStates.PreJump && currentJumpingForce <= maxJumpingForce)
        {
            currentJumpingForce += 2 * Time.deltaTime;
            Debug.Log("Cargando salto: " + currentJumpingForce);
        }
        else if (currentPlayerState == PlayerStates.Jump)
        {
            if (characterController.isGrounded)
            {
                currentPlayerState = lastPlayerState;
                playerAnimator.SetBool("IsGround", true);
                jumpDirection.y = 0;
                currentJumpingForce = 0;
            }
        }

    }
    void MovementLoop()
    {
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
        characterController.Move((moveDirection * currentSpeed + jumpDirection) * Time.deltaTime);
        playerAnimator.SetFloat("Speed", currentSpeed);
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        MovementLoop();
        JumpLoop();
        jumpDirection.y -= 9.8f * Time.deltaTime;
        if (jumpDirection.y < -10)
        {
            jumpDirection.y = -10;
        }
        if (jumpDirection.y < 0 && !characterController.isGrounded)
        {
            playerAnimator.SetFloat("JumpVelocity", jumpDirection.y);
            playerAnimator.SetBool("IsGround", false);
        }
        else if(characterController.isGrounded)
        {
            playerAnimator.SetFloat("JumpVelocity", 0);
            playerAnimator.SetBool("IsGround", true);
        }
        print(currentPlayerState);
    }
    private void OnDrawGizmos()
    {
        Debug.DrawRay(transform.position, -Vector3.up, Color.red);
    }
}
