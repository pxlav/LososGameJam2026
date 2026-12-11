using UnityEngine;
using UnityEngine.InputSystem;

public class VehicleCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 8f;
    public float height = 1.5f;      
    public float sensitivity = 0.15f;
    public float returnDelay = 0.1f;  
    public float returnSpeed = 1f;

    float yaw;
    float pitch = 15f;
    float idleTime;

    void Start()
    {
        if (target != null) yaw = target.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (target == null) return;
        Mouse mouse = Mouse.current;
        idleTime += Time.deltaTime;
        if (mouse != null)
        {
            if (mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue();
                yaw += delta.x * sensitivity;
                pitch = Mathf.Clamp(pitch - delta.y * sensitivity, -5f, 70f);
                idleTime = 0f;
            }

            float scroll = mouse.scroll.ReadValue().y;
            if (scroll != 0f)
                distance = Mathf.Clamp(distance - Mathf.Sign(scroll), 4f, 15f);
        }
        if (idleTime > returnDelay)
            yaw = Mathf.LerpAngle(yaw, target.eulerAngles.y, returnSpeed * Time.deltaTime);

        Vector3 focus = target.position + Vector3.up * height;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        transform.position = focus - rotation * Vector3.forward * distance;
        transform.rotation = rotation;
    }
}