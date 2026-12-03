using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Bullet : Projectile 
{
    protected override void OnHit(Collider other)
    {
        ApplyDamage(other);

        ReturnSelf();
    }
}

