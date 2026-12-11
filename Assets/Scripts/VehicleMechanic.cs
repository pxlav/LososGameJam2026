using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class VehicleMechanic : MonoBehaviour
{
    public float acceleration = 12f;
    public float brakeForce = 25f;
    public float maxSpeed;
    public float turnSpeed = 100f;
    public float grip = 5f;
    public bool isBuff;
    public bool isDeBuff;
    public float buffTimer;
    public float deBuffTimer;
    public float speedMultipler;
    public float speedDeplerer;
    public RoadDetector roadDetector;
    Rigidbody rb;

    void Start()
    {
        buffTimer = 5.0f;
        deBuffTimer = 5.0f;
        isBuff = false;
        isDeBuff = false;
        maxSpeed = 30f;
        rb = GetComponent<Rigidbody>();
        //rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        var material = GetComponent<Collider>().material;
        material.staticFriction = 0f;
        material.dynamicFriction = 0f;
#if UNITY_6000_0_OR_NEWER
        material.frictionCombine = PhysicsMaterialCombine.Minimum;
#else
        material.frictionCombine = PhysicMaterialCombine.Minimum;
#endif
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Beer")
        {
            Buff();
            Destroy(other.gameObject);
        }
        if (other.tag == "CrashBeer")
        {
            DeBuff();
            Destroy(other.gameObject);
        }
    }
    public void Buff()
    {
        isBuff = true;
    }
    public void DeBuff()
    {
        isDeBuff = true;
    }
    void FixedUpdate()
    {
        if (isBuff == true)
        {
            speedMultipler = 2;
            buffTimer -= Time.deltaTime;
            if (buffTimer <= 0)
            {
                buffTimer = 5.0f;
                isBuff = false;
            }
        }
        else
        {
            speedMultipler = 1;
        }
        if (isDeBuff == true)
        {
            speedDeplerer = 0.2f;
            deBuffTimer -= Time.deltaTime;
            if (deBuffTimer <= 0)
            {
                deBuffTimer = 5.0f;
                isDeBuff = false;
            }
        }
        else
        {
            speedDeplerer = 1;
        }
        if (roadDetector.isTouchingRoad == true)
        {
            maxSpeed = 30 * speedMultipler * speedDeplerer;
        }
        else
        {
            maxSpeed = 3 * speedMultipler * speedDeplerer;
        }
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        float gas = 0f;
        if (kb.wKey.isPressed) gas = 1f;
        if (kb.sKey.isPressed) gas = -1f;

        float steer = 0f;
        if (kb.aKey.isPressed) steer = -1f;
        if (kb.dKey.isPressed) steer = 1f;

        Vector3 velocity = rb.GetPointVelocity(rb.worldCenterOfMass);
        float speed = Vector3.Dot(velocity, transform.forward);
        float sideSpeed = Vector3.Dot(velocity, transform.right);

        float force;
        if (gas == 0f)
            force = -speed * 0.5f;
        else if (gas * speed < -0.5f)
            force = gas * brakeForce;
        else
            force = gas * acceleration * Mathf.Clamp01(1f - Mathf.Abs(speed) / maxSpeed);

        rb.AddForce(transform.forward * force, ForceMode.Acceleration);

        float currentGrip = kb.spaceKey.isPressed ? 1f : grip;
        rb.AddForce(-transform.right * sideSpeed * currentGrip, ForceMode.Acceleration);

        float turn = steer * turnSpeed * Mathf.Clamp(speed / 8f, -1f, 1f);
        rb.angularVelocity = new Vector3(0f, turn * Mathf.Deg2Rad, 0f);
    }
}