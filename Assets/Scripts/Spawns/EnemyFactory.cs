using System.Collections.Generic;
using UnityEngine;

public class EnemyFactory : PooledFactory<EnemyBase>
{
    [Header("Pool Mapping")]
    [SerializeField] private List<EnemyPoolMapping> _enemyPoolMappings;

    [Header("Scene Dependencies (Injected into Spawns)")]
    [SerializeField] private PlayerTargetSelector _sceneTargetSelector;
    [SerializeField] private EnemyTargetDetector _sceneEnemyTargetDetector;
    [SerializeField] private Transform _sceneEnergyTree;
    [SerializeField] private TalismanSystem _sceneTalismanSystem;
    [SerializeField] private LastCurseEffectsController _sceneLastCurseEffects;

    [Header("HUD")]
    [SerializeField] private HealerHUD _healerHUD;

    public EnemyBase Create(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null)
        {
            Debug.LogError("EnemyFactory: El prefab enviado para instanciar es null.");
            return null;
        }

        string cleanPrefabName = prefab.name.Replace("(Clone)", "").Trim();

        foreach (var mapping in _enemyPoolMappings)
        {
            if (mapping.EnemyPrefab == null || mapping.Pool == null)
                continue;

            string cleanMappingName = mapping.EnemyPrefab.name.Replace("(Clone)", "").Trim();

            if (mapping.EnemyPrefab == prefab || cleanMappingName.Equals(cleanPrefabName))
            {
                EnemyBase instance = mapping.Pool.Get(position, rotation);

                if (instance == null)
                {
                    Debug.LogWarning(
                        $"El Pool de {cleanPrefabName} devolvió una instancia nula."
                    );

                    return null;
                }

                InjectDependencies(instance);

                instance.SetReturnToPool(p => mapping.Pool.Return((EnemyBase)p));

                instance.OnCreated();

                return instance;
            }
        }

        Debug.LogWarning(
            $"No se encontró un Pool configurado para el prefab: {prefab.name}"
        );

        return null;
    }

    public override IFactoryProduct Create(Vector3 position, Quaternion rotation)
    {
        if (_enemyPoolMappings != null && _enemyPoolMappings.Count > 0)
        {
            return Create(
                _enemyPoolMappings[0].EnemyPrefab,
                position,
                rotation
            );
        }

        return null;
    }

    private void InjectDependencies(EnemyBase enemy)
    {
        if (_sceneEnemyTargetDetector != null)
        {
            _sceneEnemyTargetDetector.RegisterEnemy(enemy);

            Debug.Log(
                $"[FACTORY] Registrado: {enemy.name} | " +
                $"Total en lista: {_sceneEnemyTargetDetector.AllyList.Count}"
            );
        }
        else
        {
            Debug.LogError(
                "[FACTORY] SceneEnemyTargetDetector es NULL"
            );
        }

        if (enemy is ArcherEnemy archer)
        {
            archer.Init(
                _sceneTargetSelector,
                _sceneEnergyTree,
                _sceneLastCurseEffects
            );
        }
        else if (enemy is ShortDistanceEnemy shortDistance)
        {
            shortDistance.Init(
                _sceneTargetSelector,
                _sceneTalismanSystem,
                _sceneEnergyTree
            );
        }
        else if (enemy is HealerEnemy healer)
        {
            healer.Init(
                _sceneEnemyTargetDetector,
                _sceneTalismanSystem,
                _sceneEnergyTree
            );

            if (_healerHUD != null)
            {
                _healerHUD.SetCirce(healer);
            }
            else
            {
                Debug.LogWarning("[FACTORY] HealerHUD no asignado");
            }
        }
    }
}