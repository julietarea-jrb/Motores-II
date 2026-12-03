using UnityEngine;
using UnityEngine.UI;


public class ButtonController : InputController
{
    [SerializeField] Button rightButton;
    [SerializeField] Button leftButton;
    [SerializeField] Button forwardButton;
    [SerializeField] Button backButton;

    Vector3 dir;

    private void Start()
    {
        //rightButton.onClick.AddListener(MoveRight);
        //leftButton.onClick.AddListener(MoveLeft);
        //forwardButton.onClick.AddListener(MoveForward);
        //backButton.onClick.AddListener(MoveBackward);
    }

    public override Vector3 GetMoveDir()
    {
        return dir;
    }

    public void MoveForward()
    {
        dir = Vector3.forward;
    }

    public void MoveBackward()
    {
        dir = Vector3.back;
    }
    public void MoveRight()
    {
        dir = Vector3.right;
    }
    public void MoveLeft()
    {
        dir = Vector3.left;
    }

    public void StopMove()
    {
        dir = Vector3.zero;
    }
}
