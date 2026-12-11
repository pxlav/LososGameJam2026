
using UnityEngine;
using UnityEngine.InputSystem;

public class BuildingHand : MonoBehaviour
{
    [SerializeField] private RectTransform image;
    public GameObject[] handImages;
    [SerializeField] private Canvas canvas;

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (Mouse.current == null) return;
        if (mouse.leftButton.isPressed == true )
        {
            handImages[0].SetActive(false);
            handImages[1].SetActive(true);
        }else
        {
            handImages[0].SetActive(true);
            handImages[1].SetActive(false);
        }
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            mousePosition,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : canvas.worldCamera,
            out Vector2 localPosition
        );


        image.anchoredPosition = localPosition;
    }
}
