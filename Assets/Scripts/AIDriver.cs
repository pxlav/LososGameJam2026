
using UnityEngine;

public class AIDriver : MonoBehaviour
{
    public Transform[] waypoints;
    public float waypointDistance = 8f;

    public float speed = 25f;
    public float turnSpeed = 5f;
    public float acceleration = 10f;

    private int currentWaypoint = 0;
    private float currentSpeed = 0f;
    private bool finished = false;

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "CrashBeer")
        {
            Destroy(other.gameObject);
        }
        if (other.tag == "Beer")
        {
            Destroy(other.gameObject);
        }
    }
    void Update()
    {
        if (finished || waypoints.Length == 0)
            return;

        FollowRoute();
    }
    void FollowRoute()
    {
        Transform target = waypoints[currentWaypoint];

        Vector3 direction = target.position - transform.position;
        direction.y = 0;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );

        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            speed,
            acceleration * Time.deltaTime
        );

        transform.Translate(
            Vector3.forward * currentSpeed * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.position,
            target.position) < waypointDistance)
        {
            currentWaypoint++;

            if (currentWaypoint >= waypoints.Length)
            {
                finished = true;
            }
        }
    }
}
