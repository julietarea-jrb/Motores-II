using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIGameController : MonoBehaviour
{
    [Header("Paneles de UI")]
    [SerializeField] private GameObject winCanvas;
    [SerializeField] private GameObject loseCanvas;

    [Header("Botones de Victoria")]
    [SerializeField] private Button nextLevelButton;

    [Header("Escenas")]
    [SerializeField] private string menuSceneName = "MainMenu";

    [Header("Recompensas por Defecto")]
    [SerializeField] private int coinsReward = 100;
    [SerializeField] private int nextLevelToUnlock = 2;

    private bool _rewardGranted = false;

    private int CurrentCoinsReward
    {
        get
        {
            if (LevelSelection.SelectedLevel != null && LevelSelection.SelectedLevel.CoinsReward > 0)
                return LevelSelection.SelectedLevel.CoinsReward;

            return RemoteConfigManager.Instance != null
                ? RemoteConfigManager.Instance.LevelWinCoins
                : coinsReward;
        }
    }

    private void Awake()
    {
        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.RemoveListener(SiguienteNivel);
            nextLevelButton.onClick.AddListener(SiguienteNivel);
        }
    }

    private void OnEnable()
    {
        EventManager.Subscribe<GameWonEvent>(OnGameWon);
        EventManager.Subscribe<PlayerDiedEvent>(OnPlayerDied);
        EventManager.Subscribe<TreeDiedEvent>(OnTreeDied);
    }

    private void OnDisable()
    {
        EventManager.Unsubscribe<GameWonEvent>(OnGameWon);
        EventManager.Unsubscribe<PlayerDiedEvent>(OnPlayerDied);
        EventManager.Unsubscribe<TreeDiedEvent>(OnTreeDied);
    }

    private void OnGameWon(GameWonEvent eventData)
    {
        Time.timeScale = 0f;
        int reward = CurrentCoinsReward;

        if (ConfirmationPopupUI.Instance != null && !_rewardGranted)
        {
            ConfirmationPopupUI.Instance.ShowRewardNotice(
                "¡Nivel Completado!",
                $"Has ganado {reward} monedas. Confirma para recoger tu recompensa.",
                () => GrantRewardAndShowWinPanel(reward),
                "Obtener recompensa"
            );
        }
        else
        {
            GrantRewardAndShowWinPanel(reward);
        }
    }

    private void GrantRewardAndShowWinPanel(int reward)
    {
        LevelData currentLevel = LevelSelection.SelectedLevel;
        LevelData nextLevel = currentLevel != null ? currentLevel.NextLevel : null;

        if (!_rewardGranted && GameProgressManager.Instance != null)
        {
            _rewardGranted = true;
            GameProgressManager.Instance.AddCoins(reward);

            int levelToUnlock = nextLevel != null
                ? nextLevel.LevelNumber
                : (currentLevel != null ? currentLevel.LevelNumber + 1 : nextLevelToUnlock);

            GameProgressManager.Instance.UnlockLevel(levelToUnlock);
            GameProgressManager.Instance.Save();
        }

        if (nextLevelButton != null)
            nextLevelButton.gameObject.SetActive(nextLevel != null);

        if (winCanvas != null)
            winCanvas.SetActive(true);
    }

    private void OnPlayerDied(PlayerDiedEvent eventData)
    {
        TriggerGameOver();
    }

    private void OnTreeDied(TreeDiedEvent eventData)
    {
        TriggerGameOver();
    }

    private void TriggerGameOver()
    {
        if (loseCanvas != null)
            loseCanvas.SetActive(true);

        Time.timeScale = 0f;
    }

    public void SiguienteNivel()
    {
        LevelData currentLevel = LevelSelection.SelectedLevel;
        if (currentLevel == null || currentLevel.NextLevel == null)
            return;

        if (GameProgressManager.Instance != null)
        {
            int cost = GameProgressManager.Instance.EnergyCostPerLevel;
            if (!GameProgressManager.Instance.TrySpendEnergy(cost))
                return;
        }

        LevelSelection.SelectedLevel = currentLevel.NextLevel;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void VolverAJugar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SolicitarVolverAlMenu()
    {
        if (ConfirmationPopupUI.Instance != null)
        {
            float previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;

            ConfirmationPopupUI.Instance.ShowConfirmation(
                "Volver al Menú Principal",
                "¿Seguro que quieres abandonar la partida actual? Perderás el progreso de este nivel.",
                onConfirm: () =>
                {
                    Time.timeScale = 1f;
                    SceneManager.LoadScene(menuSceneName);
                },
                onCancel: () =>
                {
                    Time.timeScale = previousTimeScale;
                },
                confirmLabel: "Salir al menú",
                cancelLabel: "Seguir jugando"
            );
        }
        else
        {
            VolverAlMenu();
        }
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}