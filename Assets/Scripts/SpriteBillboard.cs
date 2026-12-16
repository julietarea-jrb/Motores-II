using UnityEngine;


public class SpriteBillboard : MonoBehaviour
{
    [SerializeField] private bool lockVerticalRotation = true;
    private Transform _camTransform;

    private void Start()
    {
        if (Camera.main != null)
            _camTransform = Camera.main.transform;
    }

    private void LateUpdate()
    {
        if (_camTransform == null)
        {
            if (Camera.main != null) _camTransform = Camera.main.transform;
            return;
        }

        if (lockVerticalRotation)
        {
            Vector3 targetPos = new Vector3(_camTransform.position.x, transform.position.y, _camTransform.position.z);
            transform.LookAt(targetPos);
            transform.Rotate(0f, 180f, 0f);
        }
        else
        {
            transform.forward = _camTransform.forward;
        }
    }
}