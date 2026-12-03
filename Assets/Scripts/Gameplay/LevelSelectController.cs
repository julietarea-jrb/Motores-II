using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectController : MonoBehaviour
{
    [Header("Escenas")]
    [SerializeField] private string _gameplaySceneName = "GameplayScene";
    [SerializeField] private string _mainMenuSceneName = "MainMenu";

    [Header("Niveles y Botones (en el mismo orden)")]
    [SerializeField] private List<LevelData> _levels;
    [SerializeField] private List<Button> _levelButtons;

    [Header("HUD Energía (Opcional)")]
    [SerializeField] private TMP_Text _energyText;
    [SerializeField] private TMP_Text _noEnergyWarningText;

    private void Start()
    {
        Time.timeScale = 1f;

        if (_noEnergyWarningText != null)
            _noEnergyWarningText.gameObject.SetActive(false);

        int unlockedLevel = GameProgressManager.Instance != null
            ? GameProgressManager.Instance.HighestUnlockedLevel
            : PlayerPrefs.GetInt("HighestUnlockedLevel", 1);

        for (int i = 0; i < _levelButtons.Count; i++)
        {
            if (i >= _levels.Count)
            {
                _levelButtons[i].gameObject.SetActive(false);
                continue;
            }

            LevelData level = _levels[i];
            Button btn = _levelButtons[i];

            btn.interactable = level.LevelNumber <= unlockedLevel;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => LoadLevel(level));
        }

        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.OnEnergyChanged += RefreshEnergyUI;
            RefreshEnergyUI(GameProgressManager.Instance.CurrentEnergy, GameProgressManager.Instance.MaxEnergy);
        }
    }

    private void OnDestroy()
    {
        if (GameProgressManager.Instance != null)
            GameProgressManager.Instance.OnEnergyChanged -= RefreshEnergyUI;
    }

    private void Update()
    {
        if (GameProgressManager.Instance != null)
        {
            RefreshEnergyUI(GameProgressManager.Instance.CurrentEnergy, GameProgressManager.Instance.MaxEnergy);
        }
    }

    private void RefreshEnergyUI(int current, int max)
    {
        if (_energyText == null || GameProgressManager.Instance == null)
            return;

        if (current >= max)
        {
            _energyText.text = $"Energía: {current}/{max}";
        }
        else
        {
            var t = GameProgressManager.Instance.GetTimeUntilNextEnergy();
            _energyText.text = $"Energía: {current}/{max} ({t.Minutes:00}:{t.Seconds:00})";
        }
    }

    public void LoadLevel(LevelData level)
    {
        if (GameProgressManager.Instance != null)
        {
            int cost = GameProgressManager.Instance.EnergyCostPerLevel;
            if (!GameProgressManager.Instance.TrySpendEnergy(cost))
            {
                if (_noEnergyWarningText != null)
                {
                    _noEnergyWarningText.gameObject.SetActive(true);
                    _noEnergyWarningText.text = "¡Sin energía suficiente! Espera la recarga.";
                }
                return;
            }
        }

        LevelSelection.SelectedLevel = level;
        SceneManager.LoadScene(_gameplaySceneName);
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene(_mainMenuSceneName);
    }
}