using UnityEngine;

public class RoadDetector : MonoBehaviour
{
    public bool isTouchingRoad;

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Road")
        {
            isTouchingRoad = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Road")
        {
            isTouchingRoad = false;
        }
    }
}
