using TMPro;
using UnityEngine;

public class HealerHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text _stateText;

    private HealerEnemy _circe;

    public void SetCirce(HealerEnemy circe)
    {
        _circe = circe;
        UpdateHUD();
    }

    private void Update()
    {
        UpdateHUD();
    }

    private void UpdateHUD()
    {
        if (_stateText == null)
            return;

        if (_circe == null)
        {
            _stateText.text = "Circe: No disponible";
            return;
        }

        _stateText.text = $"Circe: {_circe.CurrentStateText}";
    }
}