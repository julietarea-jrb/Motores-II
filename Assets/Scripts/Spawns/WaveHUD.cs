using TMPro;
using UnityEngine;

public class WaveHUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _waveText;
    [SerializeField] private TextMeshProUGUI _enemiesText;

    private void OnEnable()
    {
        EventManager.Subscribe<WaveUpdatedEvent>(OnWaveUpdated);
    }

    private void OnDisable()
    {
        EventManager.Unsubscribe<WaveUpdatedEvent>(OnWaveUpdated);
    }

    private void OnWaveUpdated(WaveUpdatedEvent evt)
    {
        if (_waveText != null)
        {
            _waveText.text = $"Horda: {evt.CurrentWaveIndex} / {evt.TotalWaves}";
        }

        if (_enemiesText != null)
        {
            _enemiesText.text = $"Restantes: {evt.EnemiesRemainingToKill} | Total Horda: {evt.TotalEnemiesInWave}";
        }
    }
}