using System;
using UnityEngine;

[Serializable]
public struct EnemyPoolMapping
{
    public GameObject EnemyPrefab;
    public ObjectPool<EnemyBase> Pool;
}
