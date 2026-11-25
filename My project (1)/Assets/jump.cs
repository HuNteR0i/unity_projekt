using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class P2_PlayerMovement : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference movementControls;
    [SerializeField] private InputActionReference lookControls;
    [SerializeField] private InputActionReference jumpControls;
    [SerializeField] private InputActionReference crouchControls;
    [SerializeField] private InputActionReference sprintControls;

    [Header("References")]
    [SerializeField] private Transform cameraPivot;

    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float sprintMultiplier = 2f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -20f;

    [Header("Look Settings")]
    [SerializeField] private float lookSensitivity = 0.1f;
    [SerializeField] private float minimumCameraAngle = -10f;
    [SerializeField] private float maximumCameraAngle = 60f;

    private CharacterController characterController;
    private float verticalVelocity;
    private float cameraPitch;

    private void Awake()
    {
        // Gets the Character Controller from the player.
        characterController = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        // Enables all input actions.
        movementControls?.action.Enable();
        lookControls?.action.Enable();
        jumpControls?.action.Enable();
        crouchControls?.action.Enable();
        sprintControls?.action.Enable();
    }

    private void OnDisable()
    {
        // Disables all input actions.
        movementControls?.action.Disable();
        lookControls?.action.Disable();
        jumpControls?.action.Disable();
        crouchControls?.action.Disable();
        sprintControls?.action.Disable();
    }

    private void Update()
    {
        // Runs player controls every frame.
        Look();
        Move();
        Crouch();
    }

    private void Look()
    {
        if (lookControls == null)
        {
            return;
        }

        // Reads mouse or right-stick movement.
        Vector2 lookInput = lookControls.action.ReadValue<Vector2>();

        // Turns the player left and right.
        float turnAmount = lookInput.x * lookSensitivity;
        transform.Rotate(0f, turnAmount, 0f);

        // Rotates the camera up and down.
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
        Vector2 input = Vector2.zero;

        if (movementControls != null)
        {
            // Reads the movement input.
            input = movementControls.action.ReadValue<Vector2>();
        }

        // Moves relative to the direction the player is facing.
        Vector3 movement =
            transform.right * input.x +
            transform.forward * input.y;

        // Prevents diagonal movement from being too fast.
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

        // Applies gravity and handles jumping.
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

        // Moves the Character Controller.
        characterController.Move(movement * Time.deltaTime);
    }

    private void Crouch()
    {
        if (crouchControls == null)
        {
            return;
        }

        // Shrinks the player while crouching.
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