using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTargetDetector : MonoBehaviour, IEnemiesTarget
{
    [SerializeField] private float _allySearchRadius;
    [SerializeField] private List<EnemyBase> _allyList;

    public List<EnemyBase> AllyList => _allyList;
    public float AllySearchRadius => _allySearchRadius;

    public List<EnemyBase> enemiesInRange(Transform origin)
    {
        List<EnemyBase> targetsInRange = new List<EnemyBase>();

        if (origin == null)
        {
            Debug.LogError("[DETECTOR] El origen recibido es NULL");
            return targetsInRange;
        }

        if (_allyList == null)
        {
            Debug.LogError("[DETECTOR] AllyList es NULL");
            return targetsInRange;
        }

        Debug.Log($"[DETECTOR] Total registrados: {_allyList.Count}");
        Debug.Log($"[DETECTOR] Radio configurado: {_allySearchRadius}");

        foreach (EnemyBase enemy in _allyList)
        {
            if (enemy == null)
            {
                Debug.Log("[DETECTOR] Referencia NULL");
                continue;
            }

            float distance = Vector3.Distance(
                origin.position,
                enemy.transform.position
            );

            Debug.Log(
                $"[DETECTOR] {enemy.name} | " +
                $"Activo: {enemy.gameObject.activeInHierarchy} | " +
                $"Distancia: {distance:F2} | " +
                $"Dentro del radio: {distance <= _allySearchRadius}"
            );

            if (!enemy.gameObject.activeInHierarchy)
                continue;

            if (enemy.transform == origin)
                continue;

            if (distance <= _allySearchRadius)
                targetsInRange.Add(enemy);
        }

        Debug.Log($"[DETECTOR] Total dentro del rango: {targetsInRange.Count}");

        return targetsInRange;
    }

    public void RegisterEnemy(EnemyBase enemy)
    {
        if (enemy == null)
            return;

        if (_allyList == null)
            _allyList = new List<EnemyBase>();

        if (!_allyList.Contains(enemy))
        {
            _allyList.Add(enemy);

            Debug.Log(
                $"[DETECTOR] Enemigo registrado: {enemy.name} | " +
                $"Total registrados: {_allyList.Count}"
            );
        }
    }
}