using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [Header("Referencias de la Pantalla de Carga")]
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Slider progressBar;
    [SerializeField] private TextMeshProUGUI progressText;

    [Header("Configuración")]
    [SerializeField] private float minimumLoadTime = 0.6f;

    private bool _isLoading;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (loadingPanel != null)
            loadingPanel.SetActive(false);
    }

    public void LoadScene(string sceneName)
    {
        if (_isLoading || string.IsNullOrEmpty(sceneName))
            return;

        StartCoroutine(LoadSceneAsyncRoutine(sceneName, -1));
    }

    public void LoadScene(int sceneBuildIndex)
    {
        if (_isLoading || sceneBuildIndex < 0)
            return;

        StartCoroutine(LoadSceneAsyncRoutine(null, sceneBuildIndex));
    }

    private IEnumerator LoadSceneAsyncRoutine(string sceneName, int sceneBuildIndex)
    {
        _isLoading = true;
        Time.timeScale = 1f;

        if (loadingPanel != null)
        {
            loadingPanel.SetActive(true);
            Canvas loadingCanvas = loadingPanel.GetComponentInParent<Canvas>();
            if (loadingCanvas != null)
                loadingCanvas.sortingOrder = 300;
        }

        UpdateProgressUI(0f);

        AsyncOperation operation = !string.IsNullOrEmpty(sceneName)
            ? SceneManager.LoadSceneAsync(sceneName)
            : SceneManager.LoadSceneAsync(sceneBuildIndex);

        if (operation == null)
        {
            _isLoading = false;
            if (loadingPanel != null) loadingPanel.SetActive(false);
            yield break;
        }

        operation.allowSceneActivation = false;
        float elapsed = 0f;

        while (!operation.isDone)
        {
            elapsed += Time.unscaledDeltaTime;

            float rawProgress = Mathf.Clamp01(operation.progress / 0.9f);
            float timeProgress = minimumLoadTime > 0f ? Mathf.Clamp01(elapsed / minimumLoadTime) : 1f;
            float displayProgress = Mathf.Min(rawProgress, timeProgress);

            UpdateProgressUI(displayProgress);

            if (operation.progress >= 0.9f && elapsed >= minimumLoadTime)
            {
                UpdateProgressUI(1f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }

        if (loadingPanel != null)
            loadingPanel.SetActive(false);

        _isLoading = false;
    }

    private void UpdateProgressUI(float normalizedProgress)
    {
        if (progressBar != null)
            progressBar.value = normalizedProgress;

        if (progressText != null)
            progressText.text = $"{Mathf.RoundToInt(normalizedProgress * 100f)}%";
    }
}