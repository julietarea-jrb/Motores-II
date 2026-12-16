using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwipeManager : MonoBehaviour
{
    public static SwipeManager Instance { get; private set; }
    public event Action<SwipeData> OnSwipe;

    [SerializeField] private float sensibility = 25f;
    [SerializeField] private float swipeCooldown = 0.25f;

    private Vector2 initialPosition;
    private bool swiping;
    private float timer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            var touch = Touchscreen.current.primaryTouch;
            Vector2 touchPos = touch.position.ReadValue();

            if (touch.press.wasPressedThisFrame)
            {
                initialPosition = touchPos;
                swiping = false;
                timer = 0f;
            }
            else
            {
                ProcessDrag(touchPos);
            }
            return;
        }

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
        {
            ResetSwipeState();
            return;
        }

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Mouse.current != null)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                initialPosition = mousePos;
                swiping = false;
                timer = 0f;
            }
            else if (Mouse.current.leftButton.isPressed)
            {
                ProcessDrag(mousePos);
            }
            else if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                ResetSwipeState();
            }
        }
#endif
    }

    private void ProcessDrag(Vector2 currentPosition)
    {
        if (swiping)
        {
            timer += Time.deltaTime;
            if (timer >= swipeCooldown)
            {
                initialPosition = currentPosition;
                swiping = false;
                timer = 0f;
            }
            return;
        }

        Vector2 touchMovedVector = currentPosition - initialPosition;
        if (touchMovedVector.magnitude >= sensibility)
        {
            OnSwipe?.Invoke(new SwipeData(touchMovedVector.normalized, touchMovedVector.magnitude));
            swiping = true;
            initialPosition = currentPosition;
        }
    }

    private void ResetSwipeState()
    {
        timer = 0f;
        swiping = false;
    }
}