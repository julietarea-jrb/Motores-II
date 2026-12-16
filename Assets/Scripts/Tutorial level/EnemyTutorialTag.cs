using System;
using UnityEngine;

public enum EnemyType
{
    Pluto,
    Valjean,
    Healer
}

public class EnemyTutorialTag : MonoBehaviour
{
    public static event Action<EnemyType, EnemyTutorialTag> OnEnemySpawned;
    public static event Action<EnemyType> OnEnemyKilled;

    [SerializeField] private EnemyType _enemyType;
    public EnemyType Type => _enemyType;

    private bool _reportedSpawn;
    private bool _reportedDeath;

    private void OnEnable()
    {
        _reportedSpawn = false;
        _reportedDeath = false;
    }

    public void NotifySpawn()
    {
        if (_reportedSpawn) return;
        if (OnEnemySpawned == null) return;

        _reportedSpawn = true;
        OnEnemySpawned.Invoke(_enemyType, this);
    }

    public void NotifyDeath()
    {
        if (_reportedDeath) return;
        _reportedDeath = true;
        OnEnemyKilled?.Invoke(_enemyType);
    }
}