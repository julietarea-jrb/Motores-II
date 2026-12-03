using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct WaveUpdatedEvent
{
    public int CurrentWaveIndex { get; }
    public int TotalWaves { get; }
    public int TotalEnemiesInWave { get; }
    public int EnemiesRemainingToKill { get; }

    public WaveUpdatedEvent(int currentWaveIndex, int totalWaves, int totalEnemiesInWave, int enemiesRemainingToKill)
    {
        CurrentWaveIndex = currentWaveIndex;
        TotalWaves = totalWaves;
        TotalEnemiesInWave = totalEnemiesInWave;
        EnemiesRemainingToKill = enemiesRemainingToKill;
    }
}

public class WaveManager : MonoBehaviour
{
    [SerializeField] private List<WaveData> _waves;
    [SerializeField] private EnemySpawner _spawner;

    private LevelData _currentLevelData;
    private int _currentWaveIndex = 0;
    private int _enemiesRemainingToSpawn;
    private Coroutine _spawnCoroutine;
    private HashSet<EnemyBase> _activeWaveEnemies = new HashSet<EnemyBase>();

    private void Awake()
    {
        _currentLevelData = LevelSelection.SelectedLevel;

        if (_currentLevelData != null &&
            _currentLevelData.Waves != null &&
            _currentLevelData.Waves.Count > 0)
        {
            _waves = _currentLevelData.Waves;
        }
    }

    private void OnEnable()
    {
        EventManager.Subscribe<EnemyKilledEvent>(OnEnemyKilled);
    }

    private void OnDisable()
    {
        EventManager.Unsubscribe<EnemyKilledEvent>(OnEnemyKilled);
    }

    private void Start()
    {
        StartNextWave();
    }

    public void StartNextWave()
    {
        if (_currentWaveIndex >= _waves.Count)
        {
            Debug.Log("¡Todas las hordas han sido completadas!");
            EventManager.Trigger(new GameWonEvent());
            return;
        }

        WaveData currentWave = _waves[_currentWaveIndex];
        _enemiesRemainingToSpawn = currentWave.TotalEnemiesToSpawn;
        _activeWaveEnemies.Clear();

        _spawner.SetEnemyTypes(currentWave.EnemyWeights);

        if (_spawnCoroutine != null) StopCoroutine(_spawnCoroutine);
        _spawnCoroutine = StartCoroutine(SpawnWaveRoutine(currentWave));

        NotifyWaveUpdate();
    }

    private IEnumerator SpawnWaveRoutine(WaveData waveData)
    {
        while (_enemiesRemainingToSpawn > 0)
        {
            EnemyBase spawnedEnemy = _spawner.SpawnRandomEnemy();

            if (spawnedEnemy != null)
            {
                _enemiesRemainingToSpawn--;
                _activeWaveEnemies.Add(spawnedEnemy);

                Debug.Log(
                    $"SPAWN OK | Por aparecer: {_enemiesRemainingToSpawn} | " +
                    $"Vivos: {_activeWaveEnemies.Count}"
                );

                NotifyWaveUpdate();
            }
            else
            {
                Debug.LogWarning("SPAWN FALLIDO. Se volverá a intentar.");
            }

            yield return new WaitForSeconds(waveData.SpawnInterval);
        }

        Debug.Log("TODOS LOS ENEMIGOS DE LA HORDA FUERON GENERADOS.");
    }

    private void OnEnemyKilled(EnemyKilledEvent eventData)
    {
        _activeWaveEnemies.Remove(eventData.Enemy);

        _activeWaveEnemies.RemoveWhere(e => e == null || e.IsDead || !e.gameObject.activeInHierarchy);

        Debug.Log(
            $"ENEMY KILLED | Por aparecer: {_enemiesRemainingToSpawn} | " +
            $"Vivos: {_activeWaveEnemies.Count}"
        );

        NotifyWaveUpdate();

        if (_enemiesRemainingToSpawn <= 0 && _activeWaveEnemies.Count == 0)
        {
            Debug.Log("HORDA COMPLETADA");

            _currentWaveIndex++;
            StartNextWave();
        }
    }

    private void NotifyWaveUpdate()
    {
        if (_waves == null || _waves.Count == 0 || _currentWaveIndex >= _waves.Count)
            return;

        int enemiesRemainingToKill = _enemiesRemainingToSpawn + _activeWaveEnemies.Count;
        int totalEnemiesInWave = _waves[_currentWaveIndex].TotalEnemiesToSpawn;

        EventManager.Trigger(new WaveUpdatedEvent(
            _currentWaveIndex + 1,
            _waves.Count,
            totalEnemiesInWave,
            enemiesRemainingToKill
        ));
    }
}