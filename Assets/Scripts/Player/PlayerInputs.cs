using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class PlayerInputs
{
    [Header("Grupos de UI por Modo de Control")]
    [SerializeField] private GameObject _classicControlsGroup;
    [SerializeField] private ButtonsControlInput _buttonsControlInput;

    [Header("UI Controllers - Modo Clásico (Mobile)")]
    [SerializeField] private JoyController _joyController;
    [SerializeField] private HUDButton _shootButtonController;
    [SerializeField] private HUDButton _bombButtonController;
    [SerializeField] private HUDButton _barrierButtonController;

    [Header("Modo Swipe")]
    [SerializeField] private float _swipeMoveDuration = 0.25f;

    [Header("New Input System Controls (PC Testing)")]
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _shootAction;
    [SerializeField] private InputActionReference _bombAction;
    [SerializeField] private InputActionReference _barrierAction;

    private Vector3 _swipeMoveDirection;
    private float _swipeMoveTimer;
    private bool _swipeShootPending;
    private bool _isInitialized;

    public void InitializeControlModes()
    {
        if (_isInitialized) return;
        _isInitialized = true;

        ApplyControlModeUI(ControlSettingsManager.CurrentMode);
        ControlSettingsManager.OnControlModeChanged += ApplyControlModeUI;

        if (SwipeManager.Instance != null)
            SwipeManager.Instance.OnSwipe += HandleSwipe;
    }

    public void CleanupControlModes()
    {
        if (!_isInitialized) return;
        _isInitialized = false;

        ControlSettingsManager.OnControlModeChanged -= ApplyControlModeUI;

        if (SwipeManager.Instance != null)
            SwipeManager.Instance.OnSwipe -= HandleSwipe;
    }

    public void ApplyControlModeUI(ControlMode mode)
    {
        if (_classicControlsGroup != null)
            _classicControlsGroup.SetActive(mode == ControlMode.Classic);

        if (_buttonsControlInput != null)
            _buttonsControlInput.gameObject.SetActive(mode == ControlMode.Buttons);

        _swipeMoveDirection = Vector3.zero;
        _swipeMoveTimer = 0f;
        _swipeShootPending = false;
    }

    private void HandleSwipe(SwipeData data)
    {
        if (ControlSettingsManager.CurrentMode != ControlMode.Swipe)
            return;

        _swipeMoveDirection = new Vector3(data.swipeDir.x, 0f, data.swipeDir.y).normalized;
        _swipeMoveTimer = _swipeMoveDuration;
        _swipeShootPending = true;
    }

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
            if (!_isInitialized)
                InitializeControlModes();

            // Soporte teclado en PC para pruebas rápidas en cualquier modo
            Vector3 keyboardDir = GetKeyboardMovement();
            if (keyboardDir != Vector3.zero)
                return keyboardDir;

            switch (ControlSettingsManager.CurrentMode)
            {
                case ControlMode.Buttons:
                    if (_buttonsControlInput != null)
                    {
                        Vector2 btnMove = _buttonsControlInput.MoveInput;
                        return new Vector3(btnMove.x, 0f, btnMove.y);
                    }
                    return Vector3.zero;

                case ControlMode.Swipe:
                    if (_swipeMoveTimer > 0f)
                    {
                        _swipeMoveTimer -= Time.deltaTime;
                        return _swipeMoveDirection;
                    }
                    return Vector3.zero;

                case ControlMode.Classic:
                default:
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
    }

    private Vector3 GetKeyboardMovement()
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
                return new Vector3(x, 0f, z).normalized;
        }

        if (_moveAction != null && _moveAction.action != null)
        {
            if (!_moveAction.action.enabled)
                _moveAction.action.Enable();

            Vector2 moveValue = _moveAction.action.ReadValue<Vector2>();
            if (moveValue.sqrMagnitude > 0.01f)
                return new Vector3(moveValue.x, 0f, moveValue.y).normalized;
        }

        return Vector3.zero;
    }

    public bool isShootTriggered
    {
        get
        {
            if (!_isInitialized)
                InitializeControlModes();

            bool pcShoot = false;

            if (_shootAction != null && _shootAction.action != null)
            {
                if (!_shootAction.action.enabled)
                    _shootAction.action.Enable();

                pcShoot = _shootAction.action.IsPressed();
            }

            if (!pcShoot && ControlSettingsManager.CurrentMode != ControlMode.Swipe)
            {
                bool spacePressed = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
                bool mousePressed = Mouse.current != null && Mouse.current.leftButton.isPressed;
                pcShoot = spacePressed || mousePressed;
            }

            bool modeShoot = false;
            switch (ControlSettingsManager.CurrentMode)
            {
                case ControlMode.Buttons:
                    modeShoot = _buttonsControlInput != null && _buttonsControlInput.IsShooting;
                    break;

                case ControlMode.Swipe:
                    if (_swipeShootPending)
                    {
                        _swipeShootPending = false;
                        modeShoot = true;
                    }
                    break;

                case ControlMode.Classic:
                default:
                    modeShoot = _shootButtonController != null && _shootButtonController.IsPressed();
                    break;
            }

            return pcShoot || modeShoot;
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