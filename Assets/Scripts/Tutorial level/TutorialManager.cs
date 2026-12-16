using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialManager : MonoBehaviour
{
    [System.Serializable]
    public struct EnemyTutorialEntry
    {
        public EnemyType enemyType;
        public string enemyTitle;
        [TextArea(2, 5)]
        public string enemyDescription;
    }

    [Header("Referencias")]
    [SerializeField] private TutorialOverlayUI _overlayUI;
    [SerializeField] private WaveManager _waveManager;

    [Header("Siguiente Nivel y Escenas")]
    [SerializeField] private LevelData _level1Data;
    [SerializeField] private string _mainMenuSceneName = "MainMenu";

    [Header("Tiempos")]
    [SerializeField] private float _spawnPopupDelay = 2f;

    [Header("Textos del Tutorial")]
    [TextArea(2, 4)]
    [SerializeField]
    private string _shootInstructionText =
        "Controles: Usa el Joystick (o WASD) para moverte y mantén el botón de disparo (o Espacio/Clic) para atacar.";

    [SerializeField] private string _firstKillTitle = "¡Bien hecho!";
    [TextArea(2, 4)]
    [SerializeField]
    private string _firstKillMessage =
        "Has derrotado a tu primer enemigo. ¡Prepárate, ahora vendrán más oleadas a atacar el árbol!";

    [SerializeField] private string _talismanStolenTitle = "¡Cuidado con los Talismanes!";
    [TextArea(2, 5)]
    [SerializeField]
    private string _talismanStolenMessage =
        "Los talismanes protegen y fortalecen tu árbol. Si un enemigo roba uno e intenta escapar, elimínalo antes de que huya para recuperarlo.";

    [SerializeField] private string _tutorialCompleteTitle = "¡Entrenamiento completado!";
    [TextArea(2, 4)]
    [SerializeField]
    private string _tutorialCompleteMessage =
        "Ya estás listo para defender tu árbol solo.";

    [Header("Fichas de Enemigos (Pluto, Valjean, Healer)")]
    [SerializeField] private List<EnemyTutorialEntry> _enemyEntries;

    private readonly HashSet<EnemyType> _explainedEnemies = new HashSet<EnemyType>();
    private readonly Queue<(string title, string body, System.Action onClose)> _messageQueue =
        new Queue<(string, string, System.Action)>();

    private bool _firstEnemySpawned;
    private bool _firstEnemyKilled;
    private bool _talismanStolenExplained;
    private bool _isShowingMessage;

    private void Awake()
    {
        if (LevelSelection.SelectedLevel == null || !LevelSelection.SelectedLevel.IsTutorial)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        EnemyTutorialTag.OnEnemySpawned += HandleEnemySpawned;
        EnemyTutorialTag.OnEnemyKilled += HandleEnemyKilled;
        EventManager.Subscribe<TalismanStolenEvent>(HandleTalismanStolen);
        EventManager.Subscribe<TutorialCompletedEvent>(HandleTutorialCompleted);
    }

    private void OnDisable()
    {
        EnemyTutorialTag.OnEnemySpawned -= HandleEnemySpawned;
        EnemyTutorialTag.OnEnemyKilled -= HandleEnemyKilled;
        EventManager.Unsubscribe<TalismanStolenEvent>(HandleTalismanStolen);
        EventManager.Unsubscribe<TutorialCompletedEvent>(HandleTutorialCompleted);
    }

    private void HandleEnemySpawned(EnemyType type, EnemyTutorialTag enemy)
    {
        if (_explainedEnemies.Contains(type))
            return;

        _explainedEnemies.Add(type);

        if (!_firstEnemySpawned)
        {
            _firstEnemySpawned = true;

            if (_waveManager != null)
                _waveManager.IsPaused = true;
        }

        StartCoroutine(DelayedEnemyPopupRoutine(type));
    }

    private IEnumerator DelayedEnemyPopupRoutine(EnemyType type)
    {
        if (_spawnPopupDelay > 0f)
            yield return new WaitForSeconds(_spawnPopupDelay);

        EnemyTutorialEntry entry = GetEntry(type);
        string title = string.IsNullOrEmpty(entry.enemyTitle) ? $"Nuevo enemigo: {type}" : entry.enemyTitle;
        string fullBody = $"{entry.enemyDescription}\n\n{_shootInstructionText}";

        EnqueueMessage(title, fullBody, null);
    }

    private void HandleEnemyKilled(EnemyType type)
    {
        if (_firstEnemySpawned && !_firstEnemyKilled)
        {
            _firstEnemyKilled = true;

            EnqueueMessage(_firstKillTitle, _firstKillMessage, () =>
            {
                if (_waveManager != null)
                    _waveManager.IsPaused = false;
            });
        }
    }

    private void HandleTalismanStolen(TalismanStolenEvent eventData)
    {
        if (_talismanStolenExplained)
            return;

        _talismanStolenExplained = true;

        EnqueueMessage(_talismanStolenTitle, _talismanStolenMessage, null);
    }

    private void HandleTutorialCompleted(TutorialCompletedEvent eventData)
    {
        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.UnlockLevel(1);
            GameProgressManager.Instance.Save();
        }

        _messageQueue.Clear();
        _isShowingMessage = true;

        _overlayUI.ShowCompletion(
            _tutorialCompleteTitle,
            _tutorialCompleteMessage,
            OnPlayLevel1Clicked,
            OnSaveAndMenuClicked
        );
    }

    private void OnPlayLevel1Clicked()
    {
        if (_level1Data != null)
        {
            if (GameProgressManager.Instance != null)
            {
                int cost = GameProgressManager.Instance.EnergyCostPerLevel;
                GameProgressManager.Instance.TrySpendEnergy(cost);
            }

            LevelSelection.SelectedLevel = _level1Data;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnSaveAndMenuClicked()
    {
        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.Save();
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(_mainMenuSceneName);
    }

    private void EnqueueMessage(string title, string body, System.Action onClose)
    {
        _messageQueue.Enqueue((title, body, onClose));

        if (!_isShowingMessage)
            ShowNextInQueue();
    }

    private void ShowNextInQueue()
    {
        if (_messageQueue.Count == 0)
        {
            _isShowingMessage = false;
            return;
        }

        _isShowingMessage = true;
        var next = _messageQueue.Dequeue();

        _overlayUI.Show(next.title, next.body, () =>
        {
            next.onClose?.Invoke();
            ShowNextInQueue();
        });
    }

    private EnemyTutorialEntry GetEntry(EnemyType type)
    {
        foreach (var entry in _enemyEntries)
        {
            if (entry.enemyType == type)
                return entry;
        }

        return new EnemyTutorialEntry
        {
            enemyType = type,
            enemyTitle = type.ToString(),
            enemyDescription = $"Enemigo tipo {type}."
        };
    }
}