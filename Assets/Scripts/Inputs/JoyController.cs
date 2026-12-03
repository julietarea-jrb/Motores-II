using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class JoyController : InputController, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Configuración del Joystick")]
    [SerializeField] private float maxMagnitude = 100f;
    [Range(0f, 0.5f)]
    [SerializeField] private float deadzone = 0.15f;
    [SerializeField] private float activeScale = 1.1f;

    private RectTransform rectTransform;
    private RectTransform parentRect;
    private Vector2 originAnchoredPos;
    private Vector3 initialScale;
    private Vector3 dir;
    private int activePointerId = -1;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        parentRect = rectTransform.parent as RectTransform;
        originAnchoredPos = rectTransform.anchoredPosition;
        initialScale = rectTransform.localScale;
    }

    public override Vector3 GetMoveDir()
    {
        return dir;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (activePointerId != -1)
            return;

        activePointerId = eventData.pointerId;
        rectTransform.localScale = initialScale * activeScale;
        UpdateJoystick(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId)
            return;

        UpdateJoystick(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId)
            return;

        ResetJoystick();
    }

    private void OnDisable()
    {
        ResetJoystick();
    }

    private void UpdateJoystick(PointerEventData eventData)
    {
        if (parentRect == null)
            return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint))
        {
            Vector2 offset = localPoint - originAnchoredPos;
            Vector2 clamped = Vector2.ClampMagnitude(offset, maxMagnitude);

            rectTransform.anchoredPosition = originAnchoredPos + clamped;

            Vector2 normalized = clamped / maxMagnitude;
            float magnitude = normalized.magnitude;

            if (magnitude < deadzone)
            {
                dir = Vector3.zero;
            }
            else
            {
                float remappedMag = (magnitude - deadzone) / (1f - deadzone);
                Vector2 smoothDir = normalized.normalized * remappedMag;
                dir = new Vector3(smoothDir.x, 0f, smoothDir.y);
            }
        }
    }

    private void ResetJoystick()
    {
        activePointerId = -1;
        rectTransform.anchoredPosition = originAnchoredPos;
        rectTransform.localScale = initialScale;
        dir = Vector3.zero;
    }
}