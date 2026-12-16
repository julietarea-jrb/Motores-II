using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIGameController : MonoBehaviour
{
    [Header("Paneles de UI")]
    [SerializeField] private GameObject winCanvas;
    [SerializeField] private GameObject loseCanvas;

    [Header("Botones y Textos de Victoria")]
    [SerializeField] private Button claimRewardButton;
    [SerializeField] private TextMeshProUGUI claimRewardButtonText;
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button winReturnToMenuButton;
    [SerializeField] private TextMeshProUGUI rewardWarningText;

    [Header("Escenas")]
    [SerializeField] private string menuSceneName = "MainMenu";

    [Header("Recompensas por Defecto")]
    [SerializeField] private int coinsReward = 100;
    [SerializeField] private int nextLevelToUnlock = 2;

    private bool _rewardGranted = false;
    private Coroutine _warningCoroutine;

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
        if (claimRewardButton != null)
        {
            claimRewardButton.onClick.RemoveAllListeners();
            claimRewardButton.onClick.AddListener(SolicitarReclamarRecompensa);
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.RemoveAllListeners();
            nextLevelButton.onClick.AddListener(SiguienteNivel);
        }

        if (winReturnToMenuButton != null)
        {
            winReturnToMenuButton.onClick.RemoveAllListeners();
            winReturnToMenuButton.onClick.AddListener(SolicitarVolverAlMenuDesdeVictoria);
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
        _rewardGranted = false;

        LevelData currentLevel = LevelSelection.SelectedLevel;
        LevelData nextLevel = currentLevel != null ? currentLevel.NextLevel : null;

        if (rewardWarningText != null)
            rewardWarningText.gameObject.SetActive(false);

        if (claimRewardButton != null)
            claimRewardButton.interactable = true;

        if (claimRewardButtonText != null)
            claimRewardButtonText.text = $"Reclamar recompensa (+{coinsReward} monedas)";

        if (nextLevelButton != null)
            nextLevelButton.gameObject.SetActive(nextLevel != null);

        if (winCanvas != null)
            winCanvas.SetActive(true);
    }

    public void SolicitarReclamarRecompensa()
    {
        if (_rewardGranted)
            return;

        int reward = CurrentCoinsReward;
        ConfirmationPopupUI popup = GetOrActivatePopup();

        if (popup != null)
        {
            popup.ShowConfirmation(
                "Reclamar Recompensa",
                $"¿Quieres reclamar tu recompensa de +{coinsReward} monedas por completar el nivel?",
                onConfirm: () => GrantReward(reward),
                onCancel: null,
                confirmLabel: "Reclamar",
                cancelLabel: "Cancelar"
            );
        }
        else
        {
            GrantReward(reward);
        }
    }

    private void GrantReward(int reward)
    {
        if (_rewardGranted)
            return;

        _rewardGranted = true;

        LevelData currentLevel = LevelSelection.SelectedLevel;
        LevelData nextLevel = currentLevel != null ? currentLevel.NextLevel : null;

        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.AddCoins(reward);

            int levelToUnlock = nextLevel != null
                ? nextLevel.LevelNumber
                : (currentLevel != null ? currentLevel.LevelNumber + 1 : nextLevelToUnlock);

            GameProgressManager.Instance.UnlockLevel(levelToUnlock);
            GameProgressManager.Instance.Save();
        }

        if (claimRewardButton != null)
            claimRewardButton.interactable = false;

        if (claimRewardButtonText != null)
            claimRewardButtonText.text = "Recompensa reclamada";

        if (rewardWarningText != null)
            rewardWarningText.gameObject.SetActive(false);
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
        if (!_rewardGranted)
        {
            ShowRewardWarning("Reclama tu recompensa primero!");
            return;
        }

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

    private void ShowRewardWarning(string message)
    {
        if (rewardWarningText == null)
            return;

        rewardWarningText.text = message;
        rewardWarningText.gameObject.SetActive(true);

        if (_warningCoroutine != null)
            StopCoroutine(_warningCoroutine);

        _warningCoroutine = StartCoroutine(HideWarningRoutine(2.5f));
    }

    private IEnumerator HideWarningRoutine(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        if (rewardWarningText != null)
            rewardWarningText.gameObject.SetActive(false);
    }

    public void VolverAJugar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SolicitarVolverAlMenuDesdeVictoria()
    {
        ConfirmationPopupUI popup = GetOrActivatePopup();

        if (popup != null)
        {
            string title = _rewardGranted
                ? "Volver al Menú Principal"
                : "¡Recompensa sin reclamar!";

            string message = _rewardGranted
                ? "¿Seguro que quieres volver al menú principal?"
                : $"¿Seguro que quieres volver al menú principal sin reclamar tu recompensa? Si sales ahora perderás las {coinsReward} monedas ganadas en este nivel.";

            popup.ShowConfirmation(
                title,
                message,
                onConfirm: VolverAlMenu,
                onCancel: null,
                confirmLabel: "Salir al menú",
                cancelLabel: "Volver"
            );
        }
        else
        {
            VolverAlMenu();
        }
    }

    public void SolicitarVolverAlMenu()
    {
        ConfirmationPopupUI popup = GetOrActivatePopup();

        if (popup != null)
        {
            float previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;

            popup.ShowConfirmation(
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

    private ConfirmationPopupUI GetOrActivatePopup()
    {
        ConfirmationPopupUI popup = ConfirmationPopupUI.Instance;
        if (popup == null)
            popup = FindFirstObjectByType<ConfirmationPopupUI>(FindObjectsInactive.Include);

        if (popup != null)
        {
            popup.gameObject.SetActive(true);

            Canvas popupCanvas = popup.GetComponentInChildren<Canvas>(true);
            if (popupCanvas != null)
            {
                popupCanvas.gameObject.SetActive(true);
                popupCanvas.sortingOrder = 200;
            }
        }

        return popup;
    }
}