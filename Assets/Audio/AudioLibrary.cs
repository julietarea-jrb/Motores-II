
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "AudioLibrary",
    menuName = "Game/Audio Library"
)]
public class AudioLibrary : ScriptableObject
{
    [Serializable]
    public class SceneMusic
    {
        public string SceneName;
        public AudioClip Music;
    }

    public List<SceneMusic> SceneMusics = new List<SceneMusic>();

    [Header("Player Sounds")]
    public AudioClip PlayerShoot;

    public AudioClip UIButtonClick;

    [Header("Enemy Sounds")]
    public AudioClip EnemyDeath;
    public AudioClip EnemyDamageToTree;
    public AudioClip EnemyCurse;
}
