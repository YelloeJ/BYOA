using UnityEngine;

public class DragRotate : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 5f;

    private bool isDragging;
    private Vector3 lastMousePosition;

    void OnMouseDown()
    {
        isDragging = true;
        lastMousePosition = Input.mousePosition;
    }

    void OnMouseUp()
    {
        isDragging = false;
    }

    void Update()
    {
        if (!isDragging) return;

        Vector3 delta = Input.mousePosition - lastMousePosition;

        transform.Rotate(Vector3.up, -delta.x * rotationSpeed * Time.deltaTime, Space.World);
        transform.Rotate(Vector3.right, delta.y * rotationSpeed * Time.deltaTime, Space.World);

        lastMousePosition = Input.mousePosition;
    }
}