using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class DragAndDrop : MonoBehaviour
{
    public Camera cam;
    public GameObject vehicleParent;
    public bool isInVehicleParent;
    public Rigidbody rb;
    public BoxCollider boxCollider;
    public float yRotation;
    public GameObject vehicleObj;
    public GameObject worldParent;
    Transform held;
    float distance;
    Vector3 offset;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        boxCollider = rb.GetComponent<BoxCollider>();
    }
    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());

        if (mouse.leftButton.wasPressedThisFrame
            && Physics.Raycast(ray, out RaycastHit hit)
            && hit.collider.CompareTag("Draggable"))
        {
            held = hit.transform;
            distance = hit.distance;
            offset = held.position - hit.point;

            if (held.TryGetComponent(out Rigidbody rb)) rb.isKinematic = true;
        }

        if (held != null && mouse.leftButton.isPressed)
            held.position = ray.GetPoint(distance) + offset;

        if (held != null && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            if(yRotation == 0)
            {
                yRotation = 90;
                held.gameObject.transform.rotation = Quaternion.Euler(0, yRotation, 0);
            }
            else if (yRotation == 90)
            {
                yRotation = 180;
                held.gameObject.transform.rotation = Quaternion.Euler(0, yRotation, 0);
            }
            else if (yRotation == 180)
            {
                yRotation = 270;
                held.gameObject.transform.rotation = Quaternion.Euler(0, yRotation, 0);
            }
            else if (yRotation == 270)
            {
                yRotation = 360;
                held.gameObject.transform.rotation = Quaternion.Euler(0, yRotation, 0);
            }
            else if (yRotation == 360)
            {
                yRotation = 90;
                held.gameObject.transform.rotation = Quaternion.Euler(0, yRotation, 0);
            }
        }

        if (held != null && mouse.leftButton.wasReleasedThisFrame)
        {
            if (held.TryGetComponent(out Rigidbody rb)) rb.isKinematic = false;
            held = null;
        }
        if (isInVehicleParent == true)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
            this.transform.parent = vehicleObj.transform;
        }
        else
        {
            rb.useGravity = true;
            rb.isKinematic = false;
            this.transform.parent = worldParent.transform;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "VehicleBuilding")
            isInVehicleParent = true;
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "VehicleBuilding")
            isInVehicleParent = false;
    }
}