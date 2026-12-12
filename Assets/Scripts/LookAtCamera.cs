using UnityEngine;

/// <summary>
/// Makes the GameObject this script is attached to face the main camera.
/// </summary>
public class LookAtCamera : MonoBehaviour
{
    private enum LookMode
    {
        LookAt,               // Look directly at the camera's position
        LookAtInverted,       // Look directly away from the camera's position (useful for sprites)
        CameraForward,        // Match the camera's forward vector
        CameraForwardInverted // Match the camera's backward vector (useful for sprites)
    }

    [Header("Settings")]
    [Tooltip("Choose how the object aligns itself relative to the camera.")]
    [SerializeField] private LookMode mode = LookMode.LookAtInverted;

    [Tooltip("If true, the object will only rotate around the Y axis, keeping it upright.")]
    [SerializeField] private bool lockYAxis = true;

    [Tooltip("Apply an extra rotation offset (in degrees) to the object's orientation after aligning it to the camera.")]
    [SerializeField] private Vector3 rotationOffset = Vector3.zero;

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    // LateUpdate is used so the camera has already updated its position for the frame
    private void LateUpdate()
    {
        // Fallback in case main camera changes or is not cached yet
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null) return;
        }

        switch (mode)
        {
            case LookMode.LookAt:
                Vector3 targetPos = mainCamera.transform.position;
                if (lockYAxis)
                {
                    targetPos.y = transform.position.y;
                }
                transform.LookAt(targetPos);
                break;

            case LookMode.LookAtInverted:
                Vector3 targetPosInverted = transform.position + (transform.position - mainCamera.transform.position);
                if (lockYAxis)
                {
                    targetPosInverted.y = transform.position.y;
                }
                transform.LookAt(targetPosInverted);
                break;

            case LookMode.CameraForward:
                Vector3 forward = mainCamera.transform.forward;
                if (lockYAxis)
                {
                    forward.y = 0;
                    if (forward.sqrMagnitude > 0.001f)
                    {
                        forward.Normalize();
                    }
                    else
                    {
                        forward = Vector3.forward;
                    }
                }
                transform.forward = forward;
                break;

            case LookMode.CameraForwardInverted:
                Vector3 forwardInverted = -mainCamera.transform.forward;
                if (lockYAxis)
                {
                    forwardInverted.y = 0;
                    if (forwardInverted.sqrMagnitude > 0.001f)
                    {
                        forwardInverted.Normalize();
                    }
                    else
                    {
                        forwardInverted = Vector3.back;
                    }
                }
                transform.forward = forwardInverted;
                break;
        }

        if (rotationOffset != Vector3.zero)
        {
            transform.rotation *= Quaternion.Euler(rotationOffset);
        }
    }
}
