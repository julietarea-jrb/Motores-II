using UnityEngine;
using UnityEngine.SceneManagement;

public class UIGameController : MonoBehaviour
{
    [Header("Paneles de UI")]
    [SerializeField] private GameObject winCanvas;
    [SerializeField] private GameObject loseCanvas;

    [Header("Escenas")]
    [SerializeField] private string menuSceneName = "MainMenu";

    [Header("Recompensas del Nivel")]
    [SerializeField] private int coinsReward = 100;
    [SerializeField] private int nextLevelToUnlock = 2;

    private bool _rewardGranted = false;

    private int CurrentCoinsReward => RemoteConfigManager.Instance != null
        ? RemoteConfigManager.Instance.LevelWinCoins
        : coinsReward;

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
        if (!_rewardGranted && GameProgressManager.Instance != null)
        {
            _rewardGranted = true;
            GameProgressManager.Instance.AddCoins(CurrentCoinsReward);
            GameProgressManager.Instance.UnlockLevel(nextLevelToUnlock);
        }

        if (winCanvas != null)
            winCanvas.SetActive(true);

        Time.timeScale = 0f;
    }

    private void OnPlayerDied(PlayerDiedEvent eventData)
    {
        Debug.LogError("UIGameController RECIBIÓ PlayerDiedEvent");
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

    public void VolverAJugar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}