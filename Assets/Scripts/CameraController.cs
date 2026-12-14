
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Third Person")]
    public float distance = 6f;
    public float height = 2.5f;

    [Header("First Person")]
    public float firstPersonForwardOffset = 0.08f;
    public float firstPersonVerticalOffset = 0f;
    public float firstPersonLookDown = 20f;

    [Header("Mouse Settings")]
    public float mouseSensitivity = 0.2f;

    [Header("Camera Angle")]
    public float minPitch = -10f;
    public float maxPitch = 60f;

    private float yaw;
    private float pitch = 15f;
    private bool isFirstPerson;

    public bool IsFirstPerson => isFirstPerson;
    public float Yaw => yaw;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (target == null)
        {
            Debug.LogError("CameraController chưa được gán Target!");
            enabled = false;
            return;
        }

        yaw = target.eulerAngles.y;
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        // Nhấn Y để đổi góc nhìn
        if (Keyboard.current.yKey.wasPressedThisFrame)
        {
            isFirstPerson = !isFirstPerson;

            if (isFirstPerson)
                pitch = firstPersonLookDown;

            Debug.Log(isFirstPerson ? "First Person" : "Third Person");
        }
    }

    void LateUpdate()
    {
        if (target == null || Mouse.current == null)
            return;

        // CHỈ xoay khi đang giữ chuột trái
        if (Mouse.current.leftButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            yaw += mouseDelta.x * mouseSensitivity;
            pitch -= mouseDelta.y * mouseSensitivity;

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        if (isFirstPerson)
        {
            // Góc nhìn thứ nhất
            Vector3 eyePosition =
                target.position +
                Vector3.up * firstPersonVerticalOffset +
                rotation * Vector3.forward * firstPersonForwardOffset;

            transform.SetPositionAndRotation(
                eyePosition,
                rotation
            );
        }
        else
        {
            // Góc nhìn thứ ba
            Vector3 focusPosition =
                target.position + Vector3.up * height;

            Vector3 offset =
                rotation * new Vector3(0f, 0f, -distance);

            transform.SetPositionAndRotation(
                focusPosition + offset,
                rotation
            );
        }
    }

    public Vector3 GetCameraForward()
    {
        return Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
    }

    public Vector3 GetCameraRight()
    {
        return Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
    }
}
