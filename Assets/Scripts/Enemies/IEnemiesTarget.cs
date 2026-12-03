using System.Collections.Generic;
using UnityEngine;

public interface IEnemiesTarget
{
    List<EnemyBase> enemiesInRange(Transform origin);
}