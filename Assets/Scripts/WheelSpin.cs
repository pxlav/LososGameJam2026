using UnityEngine;
using UnityEngine.InputSystem;

public class WheelSpin : MonoBehaviour
{
    [Header("Kolejnoœæ: przód L, przód P, ty³ L, ty³ P")]
    public Transform[] wheels = new Transform[4];
    public float wheelRadius = 0.35f;
    public float maxSteer = 30f;
    public float steerSpeed = 120f;

    Rigidbody rb;
    Quaternion[] offsets = new Quaternion[4];
    float spin;
    float steerAngle;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        for (int i = 0; i < 4; i++)
            if (wheels[i] != null)
                offsets[i] = Quaternion.Inverse(transform.rotation) * wheels[i].rotation;
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;

        float steer = 0f;
        if (kb != null && kb.dKey.isPressed) steer = -1f;
        if (kb != null && kb.aKey.isPressed) steer = 1f;
        steerAngle = Mathf.MoveTowards(steerAngle, steer * maxSteer, steerSpeed * Time.deltaTime);

        float speed = Vector3.Dot(rb.GetPointVelocity(rb.worldCenterOfMass), transform.forward);
        spin = (spin + speed / wheelRadius * Mathf.Rad2Deg * Time.deltaTime) % 360f;

        for (int i = 0; i < 4; i++)
        {
            if (wheels[i] == null) continue;

            float yaw = i < 2 ? steerAngle : 0f;
            wheels[i].rotation = transform.rotation
                               * Quaternion.Euler(0f, yaw, 0f)
                               * Quaternion.Euler(-spin, 0f, 0f)
                               * offsets[i];
        }
    }
}