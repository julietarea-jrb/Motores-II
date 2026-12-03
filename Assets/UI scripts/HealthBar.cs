using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour, IObserve<HealthData>
{
    [SerializeField] private Slider _slider;
    [SerializeField] private TextMeshProUGUI _healthText;

    public void OnNotify(HealthData data)
    {
        float healthPercent = (float)data.CurrentLife / data.MaxLife;

        _slider.value = healthPercent;

        _healthText.text = $"{data.CurrentLife} / {data.MaxLife}";
        Debug.Log($"HealthBarUI recibió actualización: {data.CurrentLife}/{data.MaxLife}");
    }
}