using UnityEngine;

public class ButtonsControlInput : MonoBehaviour
{
    [Header("Botones de Dirección")]
    [SerializeField] private HoldUIButton _upButton;
    [SerializeField] private HoldUIButton _downButton;
    [SerializeField] private HoldUIButton _leftButton;
    [SerializeField] private HoldUIButton _rightButton;

    [Header("Botón de Acción")]
    [SerializeField] private HoldUIButton _shootButton;

    public Vector2 MoveInput
    {
        get
        {
            float x = 0f;
            float y = 0f;

            if (_rightButton != null && _rightButton.IsPressed) x += 1f;
            if (_leftButton != null && _leftButton.IsPressed) x -= 1f;
            if (_upButton != null && _upButton.IsPressed) y += 1f;
            if (_downButton != null && _downButton.IsPressed) y -= 1f;

            return new Vector2(x, y).normalized;
        }
    }

    public bool IsShooting => _shootButton != null && _shootButton.IsPressed;
}