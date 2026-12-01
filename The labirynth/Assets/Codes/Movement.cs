using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class P2_PlayerMovement : MonoBehaviour
{
    // Input actions assigned in the Inspector for player movement.
    [Header("Input Actions")]
    [SerializeField] private InputActionReference movementControls;
    [SerializeField] private InputActionReference lookControls;
    [SerializeField] private InputActionReference jumpControls;
    [SerializeField] private InputActionReference crouchControls;
    [SerializeField] private InputActionReference sprintControls;

    // Camera pivot responsible for looking up and down.
    [Header("References")]
    [SerializeField] private Transform cameraPivot;

    // Basic settings for speed, sprinting, jumping, and gravity.
    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float sprintMultiplier = 2f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -20f;

    // Mouse sensitivity and camera rotation limits.
    [Header("Look Settings")]
    [SerializeField] private float lookSensitivity = 0.1f;
    [SerializeField] private float minimumCameraAngle = -10f;
    [SerializeField] private float maximumCameraAngle = 60f;

    // Player physics state and current camera rotation.
    private CharacterController characterController;
    private float verticalVelocity;
    private float cameraPitch;
    private bool cursorUnlocked;

    // Tells other scripts whether the left mouse button was pressed this frame.
    public bool ClickPressedThisFrame => Mouse.current != null &&
        Mouse.current.leftButton.wasPressedThisFrame;

    private void Awake()
    {
        // Gets the component required for collision-based movement.
        characterController = GetComponent<CharacterController>();
    }

    private void Start()
    {
        // Captures the mouse and locks it to the center of the screen.
        LockCursor();
    }

    private void OnEnable()
    {
        // Enables all input actions when the player object is active.
        movementControls?.action.Enable();
        lookControls?.action.Enable();
        jumpControls?.action.Enable();
        crouchControls?.action.Enable();
        sprintControls?.action.Enable();
    }

    private void OnDisable()
    {
        // Disables input actions and releases the cursor.
        movementControls?.action.Disable();
        lookControls?.action.Disable();
        jumpControls?.action.Disable();
        crouchControls?.action.Disable();
        sprintControls?.action.Disable();

        UnlockCursor();
    }

    private void Update()
    {
        // Handles the cursor, camera, movement, and crouching every frame.
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            UnlockCursor();
        }
        else if (cursorUnlocked && ClickPressedThisFrame)
        {
            LockCursor();
        }
        else if (!cursorUnlocked && Cursor.lockState != CursorLockMode.Locked)
        {
            LockCursor();
        }

        Look();
        Move();
        Crouch();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // Locks the cursor again after returning to the game window.
        if (hasFocus && !cursorUnlocked)
        {
            LockCursor();
        }
    }

    private void LockCursor()
    {
        // Hides the cursor and locks it to the center of the game window.
        cursorUnlocked = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UnlockCursor()
    {
        // Shows the cursor and allows it to move across the screen.
        cursorUnlocked = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Look()
    {
        if (lookControls == null)
        {
            return;
        }

        // Reads mouse or right-stick movement.
        Vector2 lookInput = lookControls.action.ReadValue<Vector2>();

        // Rotates the entire player left and right.
        float turnAmount = lookInput.x * lookSensitivity;
        transform.Rotate(0f, turnAmount, 0f);

        // Rotates the camera up and down and limits its range.
        cameraPitch -= lookInput.y * lookSensitivity;
        cameraPitch = Mathf.Clamp(
            cameraPitch,
            minimumCameraAngle,
            maximumCameraAngle
        );

        if (cameraPivot != null)
        {
            cameraPivot.localRotation =
                Quaternion.Euler(cameraPitch, 0f, 0f);
        }
    }

    private void Move()
    {
        // Calculates the movement direction and applies the player speed.
        Vector2 input = Vector2.zero;

        if (movementControls != null)
        {
            // Reads the movement direction from the input action.
            input = movementControls.action.ReadValue<Vector2>();
        }

        // Movement is relative to the direction the player is facing.
        Vector3 movement =
            transform.right * input.x +
            transform.forward * input.y;

        // Normalizes diagonal movement so it is not faster.
        if (movement.magnitude > 1f)
        {
            movement.Normalize();
        }

        // Increases speed while the sprint button is held.
        float currentSpeed = speed;

        if (sprintControls != null &&
            sprintControls.action.IsPressed())
        {
            currentSpeed *= sprintMultiplier;
        }

        movement *= currentSpeed;

        // Handles grounding, jumping, and gravity.
        if (characterController.isGrounded)
        {
            verticalVelocity = -2f;

            if (jumpControls != null &&
                jumpControls.action.WasPressedThisFrame())
            {
                verticalVelocity =
                    Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        movement.y = verticalVelocity;

        // Moves the player controller using the calculated movement.
        characterController.Move(movement * Time.deltaTime);
    }

    private void Crouch()
    {
        // Changes the player's height while crouching.
        if (crouchControls == null)
        {
            return;
        }

        // Shrinks the player while the crouch button is held.
        if (crouchControls.action.IsPressed())
        {
            transform.localScale = new Vector3(1f, 0.5f, 1f);
        }
        else
        {
            transform.localScale = Vector3.one;
        }
    }
}