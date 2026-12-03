using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public struct WaveData
{
    public int TotalEnemiesToSpawn;
    public float SpawnInterval;
    public List<EnemySpawnData> EnemyWeights;
}
