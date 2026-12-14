
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float rotationSpeed = 12f;

    [Header("Jump")]
    public float jumpHeight = 2.5f;
    public float gravity = -20f;

    [Header("Animation")]
    public Animator animator;

    [Header("Camera")]
    public CameraController cameraController;

    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);

        if (cameraController == null)
            cameraController = FindFirstObjectByType<CameraController>();

        if (animator != null)
        {
            animator.applyRootMotion = false;
            animator.SetFloat("Speed", 0f);
            animator.SetBool("IsJumping", false);
        }
        else
        {
            Debug.LogError("Không tìm thấy Animator!");
        }

        if (cameraController == null)
            Debug.LogError("Không tìm thấy CameraController!");
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        Move();
    }

    void Move()
    {
        Keyboard keyboard = Keyboard.current;

        float horizontal = 0f;
        float vertical = 0f;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            horizontal -= 1f;

        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            horizontal += 1f;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            vertical += 1f;

        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            vertical -= 1f;

        Vector3 input = new Vector3(horizontal, 0f, vertical);
        bool isMoving = input.sqrMagnitude > 0.01f;

        input = Vector3.ClampMagnitude(input, 1f);

        Vector3 moveDirection = input;

        if (cameraController != null)
        {
            Vector3 forward = cameraController.GetCameraForward();
            Vector3 right = cameraController.GetCameraRight();

            moveDirection =
                (forward * vertical + right * horizontal).normalized;
        }

        // Giữ nhân vật trên mặt đất
        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        // Xoay nhân vật theo camera ở góc nhìn thứ nhất
        if (cameraController != null &&
            cameraController.IsFirstPerson)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.Euler(0f, cameraController.Yaw, 0f),
                rotationSpeed * Time.deltaTime
            );
        }
        // Góc nhìn thứ ba: xoay theo hướng di chuyển
        else if (isMoving)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Nhảy
        if (controller.isGrounded &&
            keyboard.spaceKey.wasPressedThisFrame)
        {
            velocity.y =
                Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Trọng lực
        velocity.y += gravity * Time.deltaTime;

        Vector3 horizontalMovement =
            isMoving
                ? moveDirection * moveSpeed * Time.deltaTime
                : Vector3.zero;

        Vector3 verticalMovement =
            Vector3.up * velocity.y * Time.deltaTime;

        controller.Move(horizontalMovement + verticalMovement);

        // Animation
        if (animator != null)
        {
            animator.SetFloat("Speed", isMoving ? 1f : 0f);
            animator.SetBool("IsJumping", !controller.isGrounded);
        }
    }
}
