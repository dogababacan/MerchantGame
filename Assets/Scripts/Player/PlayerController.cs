using UnityEngine;
using UnityEngine.InputSystem;

namespace MedievalMerchant.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float jumpHeight = 1.5f;
        [SerializeField] private float gravity = -9.81f;

        [Header("Look")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float mouseSensitivity = 0.5f;
        [SerializeField] private float maxLookAngle = 80f;

        private CharacterController controller;
        private Vector2 moveInput;
        private Vector2 lookInput;
        private Vector3 velocity;
        private float xRotation = 0f;

        private PlayerInput playerInput;
        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction jumpAction;

        private bool lookInputEnabled = true;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            playerInput = GetComponent<PlayerInput>();

            if (cameraTransform == null)
                cameraTransform = Camera.main?.transform;
        }

        private void Start()
        {
            // Disable all action maps first (fixes the warning)
            foreach (var map in playerInput.actions.actionMaps)
            {
                map.Disable();
            }

            // Enable only the Player action map
            playerInput.actions.FindActionMap("Player").Enable();
        }

        private void OnEnable()
        {
            moveAction = playerInput.actions["Move"];
            lookAction = playerInput.actions["Look"];
            jumpAction = playerInput.actions["Jump"];

            jumpAction.performed += OnJump;
        }

        private void OnDisable()
        {
            jumpAction.performed -= OnJump;
        }

        private void Update()
        {
            HandleMovement();
            HandleLook();
        }

        private void HandleMovement()
        {
            moveInput = moveAction.ReadValue<Vector2>();

            Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
            controller.Move(move * moveSpeed * Time.deltaTime);

            ApplyGravity();
        }

        private void HandleLook()
        {
            if (cameraTransform == null || !lookInputEnabled) return;

            lookInput = lookAction.ReadValue<Vector2>();

            float mouseX = lookInput.x * mouseSensitivity;
            float mouseY = lookInput.y * mouseSensitivity;

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

            cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            transform.Rotate(Vector3.up * mouseX);
        }

        public void SetLookInputEnabled(bool enabled)
        {
            lookInputEnabled = enabled;
        }

        private void ApplyGravity()
        {
            if (controller.isGrounded && velocity.y < 0)
            {
                velocity.y = -2f; // Small downward force to keep grounded
            }

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (controller.isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }
    }
}