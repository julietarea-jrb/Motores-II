using UnityEngine;
using UnityEngine.InputSystem.XR;

public class InputBase : MonoBehaviour
{
    [SerializeField] InputController controller;
    [SerializeField] float speed = 5;

    void Update()
    {
        transform.position += controller.GetMoveDir() * speed * Time.deltaTime;
    }
}
