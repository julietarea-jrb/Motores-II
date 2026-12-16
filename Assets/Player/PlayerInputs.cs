using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class PlayerInputs
{
    [Header("UI Controllers (Mobile)")]
    [SerializeField] private JoyController _joyController;
    [SerializeField] private HUDButton _shootButtonController;
    [SerializeField] private HUDButton _bombButtonController;
    [SerializeField] private HUDButton _barrierButtonController;

    [Header("New Input System Controls (PC Testing)")]
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _shootAction;
    [SerializeField] private InputActionReference _bombAction;
    [SerializeField] private InputActionReference _barrierAction;

    public void EnableActions()
    {
        if (_moveAction != null && _moveAction.action != null && !_moveAction.action.enabled)
            _moveAction.action.Enable();

        if (_shootAction != null && _shootAction.action != null && !_shootAction.action.enabled)
            _shootAction.action.Enable();

        if (_bombAction != null && _bombAction.action != null && !_bombAction.action.enabled)
            _bombAction.action.Enable();

        if (_barrierAction != null && _barrierAction.action != null && !_barrierAction.action.enabled)
            _barrierAction.action.Enable();
    }

    public Vector3 MovementInput
    {
        get
        {
            if (Keyboard.current != null)
            {
                float x = 0f;
                float z = 0f;

                if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) z += 1f;
                if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) z -= 1f;
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;

                if (x != 0f || z != 0f)
                {
                    Debug.Log($"[TECLADO] x={x}, z={z}");
                    return new Vector3(x, 0f, z).normalized;
                }
            }
            else
            {
                Debug.LogWarning("[TECLADO] Keyboard.current es NULL");
            }

            if (_moveAction != null && _moveAction.action != null)
            {
                if (!_moveAction.action.enabled)
                    _moveAction.action.Enable();

                Vector2 moveValue = _moveAction.action.ReadValue<Vector2>();

                if (moveValue.sqrMagnitude > 0.01f)
                    return new Vector3(moveValue.x, 0f, moveValue.y).normalized;
            }

            if (_joyController != null)
            {
                Vector3 joyDir = _joyController.GetMoveDir();

                if (joyDir.z == 0f && joyDir.y != 0f)
                    return new Vector3(joyDir.x, 0f, joyDir.y);

                return joyDir;
            }

            return Vector3.zero;
        }
    }

    public bool isShootTriggered
    {
        get
        {
            bool pcShoot = false;

            if (_shootAction != null && _shootAction.action != null)
            {
                if (!_shootAction.action.enabled)
                    _shootAction.action.Enable();

                pcShoot = _shootAction.action.IsPressed();
            }

            if (!pcShoot)
            {
                bool spacePressed = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
                bool mousePressed = Mouse.current != null && Mouse.current.leftButton.isPressed;
                pcShoot = spacePressed || mousePressed;
            }

            bool mobileShoot = _shootButtonController != null && _shootButtonController.IsPressed();

            return pcShoot || mobileShoot;
        }
    }

    public bool isBombTriggered
    {
        get
        {
            bool pcBomb = false;

            if (_bombAction != null && _bombAction.action != null)
            {
                if (!_bombAction.action.enabled)
                    _bombAction.action.Enable();

                pcBomb = _bombAction.action.WasPressedThisFrame();
            }

            if (!pcBomb)
            {
                bool ePressed = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
                bool mouseRightPressed = Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
                pcBomb = ePressed || mouseRightPressed;
            }

            bool mobileBomb = _bombButtonController != null && _bombButtonController.IsPressed();

            return pcBomb || mobileBomb;
        }
    }

    public bool IsBarrierTriggered
    {
        get
        {
            bool pcBarrier = false;

            if (_barrierAction != null && _barrierAction.action != null)
            {
                if (!_barrierAction.action.enabled)
                    _barrierAction.action.Enable();

                pcBarrier = _barrierAction.action.WasPressedThisFrame();
            }

            if (!pcBarrier && Keyboard.current != null)
            {
                pcBarrier = Keyboard.current.bKey.wasPressedThisFrame;
            }

            bool mobileBarrier = _barrierButtonController != null && _barrierButtonController.IsPressed();

            return pcBarrier || mobileBarrier;
        }
    }

    public void ResetShootTrigger()
    {
        if (_shootButtonController != null)
        {
            _shootButtonController.ResetPressed();
        }
    }
}