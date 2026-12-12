using UnityEngine;

public class BeforeRaceAnimation : MonoBehaviour
{
    public float animaticTimer;
    public GameObject animaticObj;
    public GameObject playerCamera;
    public AIDriver[] race;
    public VehicleMechanic vehicleMechanic;
    public GameObject cutSceneCounting;
    private void Start()
    {
        animaticTimer = 18;
        cutSceneCounting.SetActive(false);
    }

    private void Update()
    {
        animaticTimer -= Time.deltaTime;
        if (animaticTimer > 0)
        {
            animaticObj.SetActive(true);
            playerCamera.SetActive(false);
            race[0].enabled = false;
            race[1].enabled = false;
            race[2].enabled = false;
            race[3].enabled = false;
            race[4].enabled = false;
            race[5].enabled = false;
            race[6].enabled = false;
            race[7].enabled = false;
            vehicleMechanic.acceleration = 0;
            cutSceneCounting.SetActive(true);
        }
        if (animaticTimer <= 0)
        {
            animaticObj.SetActive(false);
            playerCamera.SetActive(true);
            race[0].enabled = true;
            race[1].enabled = true;
            race[2].enabled = true;
            race[3].enabled = true;
            race[4].enabled = true;
            race[5].enabled = true;
            race[6].enabled = true;
            race[7].enabled = true;
            vehicleMechanic.acceleration = 12;
            cutSceneCounting.SetActive(false);
        }    
    }
}
