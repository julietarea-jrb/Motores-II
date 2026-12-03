using UnityEngine;

[System.Serializable]
public class PlayerInputs
{
    [Header("UI Controllers (Mobile)")]
    [SerializeField] private JoyController _joyController;
    [SerializeField] private HUDButton _shootButtonController;
    [SerializeField] private HUDButton _bombButtonController;
    [SerializeField] private HUDButton _barrierButtonController;

    public Vector3 MovementInput
    {
        get
        {
            if (_joyController == null)
                return Vector3.zero;

            Vector3 joyDir = _joyController.GetMoveDir();

            if (joyDir.z == 0f && joyDir.y != 0f)
            {
                return new Vector3(joyDir.x, 0f, joyDir.y);
            }

            return joyDir;
        }
    }

    public bool isShootTriggered =>
        _shootButtonController != null && _shootButtonController.IsPressed();

    public bool isBombTriggered =>
        _bombButtonController != null && _bombButtonController.IsPressed();

    public bool IsBarrierTriggered =>
        _barrierButtonController != null && _barrierButtonController.IsPressed();

    public void ResetShootTrigger()
    {
        if (_shootButtonController != null)
        {
            _shootButtonController.ResetPressed();
        }
    }
}