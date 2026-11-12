
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float moveSpeed = 5f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Camera")]
    public float mouseSensitivity = 0.12f;
    public float cameraDistance = 5f;
    public float cameraHeight = 1.6f;
    public float minPitch = -25f;
    public float maxPitch = 65f;

    private CharacterController controller;
    private Transform cameraTransform;
    private float verticalVelocity;
    private float yaw;
    private float pitch = 15f;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        CapsuleCollider oldCollider = GetComponent<CapsuleCollider>();
        if (oldCollider != null)
            oldCollider.enabled = false;

        controller.height = 2f;
        controller.radius = 0.45f;
        controller.center = Vector3.zero;
        controller.stepOffset = 0.3f;
        controller.slopeLimit = 45f;

        transform.position = new Vector3(0f, 1f, -15f);

        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            GameObject cameraObject = new GameObject("Camera Principal");
            cameraObject.tag = "MainCamera";
            mainCamera = cameraObject.AddComponent<Camera>();
        }

        cameraTransform = mainCamera.transform;
        mainCamera.fieldOfView = 65f;

        yaw = transform.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleMouse();
        HandleMovement();
        UpdateCamera();
    }

    private void HandleMouse()
    {
        if (Keyboard.current == null || Mouse.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame &&
            Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        yaw += mouseDelta.x * mouseSensitivity;
        pitch -= mouseDelta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    private void HandleMovement()
    {
        if (Keyboard.current == null)
            return;

        Vector2 input = Vector2.zero;

        if (Keyboard.current.wKey.isPressed) input.y += 1f;
        if (Keyboard.current.sKey.isPressed) input.y -= 1f;
        if (Keyboard.current.dKey.isPressed) input.x += 1f;
        if (Keyboard.current.aKey.isPressed) input.x -= 1f;

        input = Vector2.ClampMagnitude(input, 1f);

        Quaternion direction = Quaternion.Euler(0f, yaw, 0f);

        Vector3 movement =
            direction * new Vector3(input.x, 0f, input.y);

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (Keyboard.current.spaceKey.wasPressedThisFrame &&
            controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;
        movement.y = verticalVelocity;

        controller.Move(movement * moveSpeed * Time.deltaTime);

        if (input.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }
    }

    private void UpdateCamera()
    {
        if (cameraTransform == null)
            return;

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 target = transform.position +
                         Vector3.up * cameraHeight;

        Vector3 offset = rotation * new Vector3(
            0f, 0f, -cameraDistance
        );

        cameraTransform.position = target + offset;
        cameraTransform.rotation = rotation;
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
