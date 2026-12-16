using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Identificación")]
    public int LevelNumber = 1;
    public string LevelName = "Nivel 1";
    public bool IsTutorial = false;
    public LevelData NextLevel;

    [Header("Oleadas")]
    public List<WaveData> Waves;

    [Header("Dificultad y Recompensa")]
    public float EnemyHealthMultiplier = 1f;
    public int CoinsReward = 50;
}