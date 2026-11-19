using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Looking : MonoBehaviour
{
    [Header("Settings")]
    public float mouseSensitivity = 200f;

    [Header("Vertical Limits (Pitch)")]
    [SerializeField] private float minPitch = -45f;
    [SerializeField] private float maxPitch = 45f;

    public float xRotation = 0f; // Up/Down
    public float yRotation = 0f; // Up/Down
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Calculate pitch (up/down) and yaw (left/right)
        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}
