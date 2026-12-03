using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private bool _autoSpawn = false;
    [SerializeField] private float _spawnInterval = 3f;

    [Header("Dependencies")]
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private List<EnemySpawnData> _enemyTypes;
    [SerializeField] private EnemyFactory _enemyFactory;

    private int _totalWeight;
    private Coroutine _spawnCoroutine;

    private void Awake()
    {
        CalculateTotalWeight();
    }

    private void OnEnable()
    {
        EventManager.Subscribe<PlayerDiedEvent>(OnPlayerDied);
    }

    private void OnDisable()
    {
        EventManager.Unsubscribe<PlayerDiedEvent>(OnPlayerDied);
    }

    private void Start()
    {
        if (_autoSpawn)
        {
            StartSpawning();
        }
    }

    public void StartSpawning()
    {
        if (_spawnCoroutine == null)
        {
            _spawnCoroutine = StartCoroutine(SpawnRoutine());
        }
    }

    public void StopSpawning()
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = null;
        }
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_spawnInterval);
            SpawnRandomEnemy();
        }
    }

    public void SetEnemyTypes(List<EnemySpawnData> enemyTypes)
    {
        _enemyTypes = enemyTypes;
        CalculateTotalWeight();
    }

    private void CalculateTotalWeight()
    {
        _totalWeight = 0;
        if (_enemyTypes == null) return;

        foreach (var enemyData in _enemyTypes)
        {
            _totalWeight += enemyData.Weight;
        }
    }

    private GameObject GetWeightedRandomEnemy()
    {
        if (_enemyTypes == null || _enemyTypes.Count == 0 || _totalWeight <= 0)
        {
            Debug.LogWarning("No hay configuraciones de EnemySpawnData válidas.");
            return null;
        }

        int randomValue = Random.Range(0, _totalWeight);
        int currentSum = 0;

        foreach (var enemyData in _enemyTypes)
        {
            currentSum += enemyData.Weight;
            if (randomValue < currentSum)
            {
                return enemyData.EnemyPrefab;
            }
        }

        return _enemyTypes[0].EnemyPrefab;
    }

    public EnemyBase SpawnRandomEnemy()
    {
        if (_spawnPoints == null || _spawnPoints.Length == 0)
        {
            Debug.LogError("No hay SpawnPoints asignados en el EnemySpawner.");
            return null;
        }

        GameObject prefabToSpawn = GetWeightedRandomEnemy();

        if (prefabToSpawn == null)
            return null;

        Transform selectedSpawnPoint =
            _spawnPoints[Random.Range(0, _spawnPoints.Length)];

        EnemyBase spawnedEnemy = _enemyFactory.Create( prefabToSpawn,selectedSpawnPoint.position,selectedSpawnPoint.rotation);

        if (spawnedEnemy == null)
        {
            Debug.LogWarning("La fábrica no pudo instanciar un enemigo.");
            return null;
        }

        return spawnedEnemy;
    }

    private void OnPlayerDied(PlayerDiedEvent evt)
    {
        StopSpawning();
    }
}