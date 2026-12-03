using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Arrow : Projectile
{
    [SerializeField] private float _stuckTime = 2f;
    protected override void OnHit(Collider other)
    {
        ApplyDamage(other);

        StopMovement();

        DisableCollider();

        transform.SetParent(other.transform, true);

        Invoke(nameof(ReturnArrowToPool), _stuckTime);
    }

    private void ReturnArrowToPool()
    {
        transform.SetParent(null);
        ReturnSelf();
    }
}
