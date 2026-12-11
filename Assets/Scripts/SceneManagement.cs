using UnityEngine;

public class SceneManagement : MonoBehaviour
{
    public GameObject[] scenes;
    public GameObject[] uiElements;
    public GameObject vehicleObj;
    public GameObject staryObj;
    public BuildingElements buildingElements;
    public int sceneOpen;
    private void Start()
    {
        sceneOpen = 2;
        staryObj.SetActive(false);
    }
    private void Update()
    {
        if (sceneOpen == 2)
        {
            scenes[0].SetActive(true);
            scenes[1].SetActive(false);
            uiElements[0].SetActive(false);
            uiElements[1].SetActive(false);
            uiElements[2].SetActive(true);

        }
        if (sceneOpen == 0)
        {
            scenes[0].SetActive(true);
            scenes[1].SetActive(false);
            uiElements[0].SetActive(true);
            uiElements[1].SetActive(false);
            uiElements[2].SetActive(false);
            vehicleObj.GetComponent<Rigidbody>().isKinematic = true;
            vehicleObj.GetComponent<Rigidbody>().useGravity = false;
            vehicleObj.GetComponent<VehicleMechanic>().enabled = false;
            vehicleObj.GetComponent<WheelSpin>().enabled = false;
        }
        if (sceneOpen == 1)
        {
            scenes[0].SetActive(false);
            scenes[1].SetActive(true);
            uiElements[0].SetActive(false);
            uiElements[1].SetActive(true);
            uiElements[2].SetActive(false);
            vehicleObj.GetComponent<Rigidbody>().isKinematic = false;
            vehicleObj.GetComponent<Rigidbody>().useGravity = true;
            vehicleObj.GetComponent<VehicleMechanic>().enabled = true;
            vehicleObj.GetComponent<WheelSpin>().enabled = true;
        }
    }
    public void PlayButton()
    {
        sceneOpen = 0;
    }
    public void ExitButton()
    {
        Application.Quit();
    }
    public void ReadyCar()
    {
        sceneOpen = 1;
        RemoveRigidbody();
        staryObj.SetActive(true);
    }
    public void RemoveRigidbody()
    {
        for(int i = 0; i < buildingElements.elements.Length; i++)
        {
            Destroy(buildingElements.elements[i].GetComponent<Rigidbody>());
            Destroy(buildingElements.elements[i].GetComponent<DragAndDrop>());
            Destroy(buildingElements.elements[i].GetComponent<BoxCollider>());
        }
    }
}
