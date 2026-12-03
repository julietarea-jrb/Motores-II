using System;
using UnityEngine;

public abstract class Projectile : MonoBehaviour, IFactoryProduct
{
    [SerializeField] private float _speed;
    [SerializeField] private float _lifeTime = 3f;
    [SerializeField] protected int _damage;

    [Header("Mejoras")]
    [SerializeField] private string _damageUpgradeId = "bullet_damage";
    [SerializeField] private float _damageMultiplier = 1.5f; // +50% de daño

    private int _currentDamage;
    private Action<IFactoryProduct> returnToPool;

    private Vector3 direction;
    private float time;
    private bool isMoving;

    [SerializeField] private Rigidbody _rb;
    [SerializeField] private Collider _collider;

    public void SetDirection(Vector3 dir)
    {
        direction = dir.normalized;

        if (direction != Vector3.zero)
        {
            transform.rotation =
                Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f);
        }
    }

    public void OnCreated()
    {
        time = 0f;
        isMoving = true;

        // Calculamos el daño una vez al salir del pool
        _currentDamage = _damage;
        if (GameProgressManager.Instance != null &&
            GameProgressManager.Instance.HasUpgrade(_damageUpgradeId))
        {
            _currentDamage = Mathf.RoundToInt(_damage * _damageMultiplier);
        }

        if (direction == Vector3.zero)
        {
            direction = transform.forward;
        }

        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody>();
        }

        if (_collider == null)
        {
            _collider = GetComponent<Collider>();
        }

        _rb.isKinematic = true;
        _rb.detectCollisions = true;

        _collider.enabled = true;
        _collider.isTrigger = true;
    }

    public void SetReturnToPool(Action<IFactoryProduct> returnAction)
    {
        returnToPool = returnAction;
    }

    private void Update()
    {
        if (!isMoving)
            return;

        transform.position += direction * _speed * Time.deltaTime;

        time += Time.deltaTime;

        if (time >= _lifeTime)
        {
            ReturnSelf();
        }
    }

    protected void StopMovement()
    {
        isMoving = false;
    }

    protected void ApplyDamage(Collider other)
    {
        IDamageable damageable = other.GetComponentInParent<IDamageable>();

        if (damageable != null)
        {
            Debug.Log($"Projectile: {_currentDamage} de daño contra {other.name}");
            damageable.TakeDamage(_currentDamage);
        }
    }

    protected void ReturnSelf()
    {
        if (returnToPool != null)
            returnToPool(this);
        else
            Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        OnHit(other);
    }

    protected virtual void OnHit(Collider other)
    {
        ReturnSelf();
    }

    protected void DisableCollider()
    {
        _collider.enabled = false;
    }
}