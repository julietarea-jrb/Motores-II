using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private protected float _BaseSpeed = 5f;
    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }
    public void Move(Vector3 direction)
    {
        if (_rb != null)
        {
            Vector3 targetVelocity = direction.normalized * _BaseSpeed;
            targetVelocity.y = _rb.linearVelocity.y;

            _rb.linearVelocity = targetVelocity;
        }
    }

    public void LookAt(Vector3 targetPosition)
    {
        Vector3 lookDir = targetPosition - transform.position;
        lookDir.y = 0f;

        if (lookDir != Vector3.zero)
        {
            _rb.MoveRotation(Quaternion.LookRotation(lookDir));
        }
    }
}
