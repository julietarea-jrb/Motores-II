using UnityEngine;
using UnityEngine.EventSystems;

public class HUDButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private bool isPressed;

    public bool IsPressed()
    {
        return isPressed;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
    }

    public void ResetPressed()
    {
        isPressed = false;
    }
}
