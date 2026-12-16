using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelLoadingScreen : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressBar;
    [SerializeField] private TMP_Text _progressText;

    [Header("Configuración")]
    [SerializeField] private float _minDisplayDuration = 2f;

    private bool _isLoading;

    private void Awake()
    {
        if (_loadingPanel != null)
            _loadingPanel.SetActive(false);
    }

    public void LoadLevelScene(string sceneName)
    {
        if (_isLoading) return;
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        _isLoading = true;
        Time.timeScale = 1f;

        if (_loadingPanel != null)
            _loadingPanel.SetActive(true);

        if (_progressBar != null)
            _progressBar.value = 0f;

        if (_progressText != null)
            _progressText.text = "0%";

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        float elapsed = 0f;

        while (!operation.isDone)
        {
            elapsed += Time.unscaledDeltaTime;

            float loadProgress = Mathf.Clamp01(operation.progress / 0.9f);
            float timeProgress = _minDisplayDuration > 0f
                ? Mathf.Clamp01(elapsed / _minDisplayDuration)
                : 1f;

            float visualProgress = Mathf.Min(loadProgress, timeProgress);

            if (_progressBar != null)
                _progressBar.value = visualProgress;

            if (_progressText != null)
                _progressText.text = $"{Mathf.RoundToInt(visualProgress * 100f)}%";

            if (operation.progress >= 0.9f && elapsed >= _minDisplayDuration)
            {
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}