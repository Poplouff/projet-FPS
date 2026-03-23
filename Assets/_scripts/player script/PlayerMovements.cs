using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private LayerMask wallDetectionMask;
    [SerializeField] private float rayDistance;
    [SerializeField] private float waitTimeDoubleJump;


    [SerializeField] private float slideDamping = 4f;
    [SerializeField] private float airDamping = 4f;
    [SerializeField] private float defaultDamping = 0.1f;
    [SerializeField] private float slideDuration = 0.8f;
    [SerializeField] private float dashInAirDuration = 0.2f;

    [Header("Déplacement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float slideForce = 8f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float wallJumpForce = 5f;
    [SerializeField] private float dashInAirForce = 15f;

    [Header("Sounds")]
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip levitateClip;
    //[SerializeField] private AudioClip jumpClip;
    //[SerializeField] private AudioClip jumpClip;
    //[SerializeField] private AudioClip jumpClip;
    //[SerializeField] private AudioClip jumpClip;

    private Rigidbody rb;
    private Vector2 moveInput;
    private LevelManager LoadLevel;

    //state machine necessary ?
    private bool isGrounded = false;
    private bool isJumpPressed = false;
    private bool isWallJumpPressed = false;
    private bool isSlidePressed = false;
    private bool isDashInAirPressed = false;
    private bool isSliding = false;
    private bool isLevitating = false;
    private bool isDashInAir = false;

    private bool isLevitatingSoundPlayed = false;

    private PlayerInputActions inputActions;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();

        inputActions.Player.Move.performed += OnMove;
        inputActions.Player.Move.canceled += OnMoveCanceled;

        inputActions.Player.Jump.performed += OnJump;
        inputActions.Player.Jump.canceled += OnJumpCanceled;

        inputActions.Player.Slide.performed += OnSlide;
        inputActions.Player.Slide.canceled += OnSlideCanceled;

        inputActions.Player.Levitate.performed += OnLevitate;
        inputActions.Player.Levitate.canceled += OnLevitateCanceled;

        inputActions.Player.DashInAir.performed += OnDashInAir;
        inputActions.Player.DashInAir.canceled += OnDashInAirCanceled;
    }

    private void OnDisable()
    {
        inputActions.Player.Move.performed -= OnMove;
        inputActions.Player.Move.canceled -= OnMoveCanceled;

        inputActions.Player.Jump.performed -= OnJump;
        inputActions.Player.Jump.canceled -= OnJumpCanceled;

        inputActions.Player.Slide.performed -= OnSlide;
        inputActions.Player.Slide.canceled -= OnSlideCanceled;

        inputActions.Player.Levitate.performed -= OnLevitate;
        inputActions.Player.Levitate.canceled -= OnLevitateCanceled;

        inputActions.Player.DashInAir.performed -= OnDashInAir;
        inputActions.Player.DashInAir.canceled -= OnDashInAirCanceled;

        inputActions.Player.Disable();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }
    
    private void FixedUpdate()
    {
        UpdateMoving();
        UpdateJumping();
        UpdateSliding();
        UpdateLevitating();
        UpdateDashingInAir();
    }

    #region UpdateMethods
    private void UpdateDashingInAir()
    {
        if (isDashInAirPressed && isDashInAir == false && isGrounded == false)
        {
            StartDashInAir();
            isDashInAir = true;
        }
    }
    private void UpdateSliding()
    {
        if (isSlidePressed && isGrounded && isSliding == false)
            StartSlide();
    }

    private void UpdateMoving()
    {
        Vector3 move = (transform.forward * moveInput.y) + (transform.right * moveInput.x);
        rb.MovePosition(rb.position + move * moveSpeed * Time.deltaTime);
    }

    private void UpdateJumping()
    {
        if (isJumpPressed)
        {
            if (isGrounded)
            {
                PlayManager.Instance.PlaySound(jumpClip, transform, 1.0f);
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                isJumpPressed = false;
            }
            else
            {
                CastRayWallJump();
            }
        }
    }

    private void UpdateLevitating()
    {
        if (isGrounded == false && isLevitating)
        {
            Levitate();
        }

        if (isLevitating == false)
        {
            StopLevitate();
        }
    }

    #endregion
    #region Actions
    private void StopLevitate()
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.freezeRotation = true;
        isLevitatingSoundPlayed = false;
    }

    private void Levitate()
    {
        if (isLevitatingSoundPlayed == false)
        {
            PlayManager.Instance.PlaySound(levitateClip, transform, 1.0f);
            isLevitatingSoundPlayed = true;
        }
        rb.constraints = RigidbodyConstraints.FreezePositionY;
    }

    private void StartSlide()
    {
        isSliding = true;

        float horizontal = Keyboard.current.aKey.isPressed ? -1f :
                          Keyboard.current.dKey.isPressed ? 1f : 0f;
        float vertical = Keyboard.current.wKey.isPressed ? 1f :
                         Keyboard.current.sKey.isPressed ? -1f : 0f;

        Vector3 moveInput = new Vector3(horizontal, 0f, vertical);
        if (moveInput.sqrMagnitude == 0f)
            moveInput = Vector3.forward;

        Vector3 dashDir = Quaternion.Euler(0f, Camera.main.transform.eulerAngles.y, 0f) * moveInput;
        dashDir.Normalize();

        rb.AddForce(dashDir * dashInAirForce, ForceMode.Impulse);
        rb.linearDamping = slideDamping;

        ChangeAlphaSpeedImage.Instance.UpdateFlashhUI();

        Invoke(nameof(EndSlide), slideDuration);
    }

    private void EndSlide()
    {
        rb.linearDamping = defaultDamping;
        isSliding = false;
    }

    private void StartDashInAir()
    {
        float horizontal = Keyboard.current.aKey.isPressed ? -1f :
                           Keyboard.current.dKey.isPressed ? 1f : 0f;
        float vertical = Keyboard.current.wKey.isPressed ? 1f :
                         Keyboard.current.sKey.isPressed ? -1f : 0f;

        Vector3 moveInput = new Vector3(horizontal, 0f, vertical);
        if (moveInput.sqrMagnitude == 0f)
            moveInput = Vector3.forward;

        Vector3 dashDir = Quaternion.Euler(0f, Camera.main.transform.eulerAngles.y, 0f) * moveInput;
        dashDir.Normalize();

        rb.AddForce(dashDir * dashInAirForce, ForceMode.Impulse);
        rb.linearDamping = airDamping;

        ChangeAlphaSpeedImage.Instance.UpdateFlashhUI();

        Invoke(nameof(EndDashInAir), dashInAirDuration);
    }

    private void EndDashInAir()
    {
        rb.linearDamping = defaultDamping;
    }

    #endregion
    private void CastRayWallJump()
    {
        if (isWallJumpPressed == true) return;

        RaycastHit hit;

        //refacto reminder here
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, rayDistance, wallDetectionMask))
        {
            Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.linearVelocity = horizontalVelocity;

            Vector3 jumpDir = (Vector3.up * 0.75f + hit.normal * 0.5f).normalized;
            rb.AddForce(jumpDir * wallJumpForce, ForceMode.Impulse);
            StartCoroutine(WaitWallJump(waitTimeDoubleJump));
            PlayManager.Instance.PlaySound(jumpClip, transform, 1.0f);
        }
        else if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.right), out hit, rayDistance, wallDetectionMask))
        {
            Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.linearVelocity = horizontalVelocity;

            Vector3 jumpDir = (Vector3.up * 0.75f + hit.normal * 0.5f).normalized;
            rb.AddForce(jumpDir * wallJumpForce, ForceMode.Impulse);
            StartCoroutine(WaitWallJump(waitTimeDoubleJump));
            PlayManager.Instance.PlaySound(jumpClip, transform, 1.0f);
        }
        else if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.left), out hit, rayDistance, wallDetectionMask))
        {
            Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.linearVelocity = horizontalVelocity;

            Vector3 jumpDir = (Vector3.up * 0.75f + hit.normal * 0.5f).normalized;
            rb.AddForce(jumpDir * wallJumpForce, ForceMode.Impulse);
            StartCoroutine(WaitWallJump(waitTimeDoubleJump));
            PlayManager.Instance.PlaySound(jumpClip, transform, 1.0f);
        }
    }

    IEnumerator WaitWallJump(float time)
    {
        isWallJumpPressed = true;

        yield return new WaitForSeconds(time);

        isWallJumpPressed = false;
    }

    #region Collisions
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            isDashInAir = false;

        }
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            isDashInAir = false;
        }

        if (collision.gameObject.CompareTag("stairs")) rb.useGravity = false;
    }
    
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("stairs")) rb.useGravity = false;
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = false;
        if (collision.gameObject.CompareTag("stairs")) rb.useGravity = true;
    }

    

#endregion

#region InputCallback
private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        moveInput = Vector2.zero;
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
            isJumpPressed = true;
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        isJumpPressed = false;
    }

    private void OnSlide(InputAction.CallbackContext context)
    {
        isSlidePressed = true;
    }

    private void OnSlideCanceled(InputAction.CallbackContext context)
    {
        isSlidePressed = false;
    }

    private void OnLevitate(InputAction.CallbackContext context)
    {
        isLevitating = true;
    }

    private void OnLevitateCanceled(InputAction.CallbackContext context)
    {
        isLevitating = false;
    }

    private void OnDashInAir(InputAction.CallbackContext context)
    {
        isDashInAirPressed = true;
    }

    private void OnDashInAirCanceled(InputAction.CallbackContext context)
    {
        isDashInAirPressed = false;
    }
    #endregion
}