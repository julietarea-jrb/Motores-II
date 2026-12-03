using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SimulatedAdController : MonoBehaviour
{
    [Header("Panel de UI del Anuncio")]
    [SerializeField] private GameObject _adPanel;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _statusText;
    [SerializeField] private Button _skipButton;

    [Header("Configuración del Ad")]
    [SerializeField] private float _adDurationSeconds = 5f;
    [SerializeField] private int _fullRewardCoins = 100;
    [SerializeField] private int _skippedRewardCoins = 25;

    private Coroutine _adRoutine;
    private bool _isPlayingAd;

    private void Start()
    {
        if (_adPanel != null)
            _adPanel.SetActive(false);

        if (_skipButton != null)
        {
            _skipButton.onClick.RemoveAllListeners();
            _skipButton.onClick.AddListener(SkipAd);
        }
    }

    public void WatchRewardedAd()
    {
        if (_isPlayingAd)
            return;

        if (_adRoutine != null)
            StopCoroutine(_adRoutine);

        _adRoutine = StartCoroutine(PlayAdRoutine());
    }

    private IEnumerator PlayAdRoutine()
    {
        _isPlayingAd = true;

        if (_adPanel != null)
            _adPanel.SetActive(true);

        if (_statusText != null)
            _statusText.text = $"Mira el anuncio completo para ganar +{_fullRewardCoins} monedas (o saltea por +{_skippedRewardCoins})";

     

        float elapsed = 0f;

        while (elapsed < _adDurationSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            float remaining = Mathf.Max(0f, _adDurationSeconds - elapsed);

            if (_timerText != null)
                _timerText.text = $"Anuncio terminando en: {Mathf.CeilToInt(remaining)}s";


            yield return null;
        }

        FinishAd(completedFullAd: true);
    }

    public void SkipAd()
    {
        if (!_isPlayingAd)
            return;

        if (_adRoutine != null)
            StopCoroutine(_adRoutine);

        FinishAd(completedFullAd: false);
    }

    private void FinishAd(bool completedFullAd)
    {
        _isPlayingAd = false;

        int reward = completedFullAd ? _fullRewardCoins : _skippedRewardCoins;

        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.AddCoins(reward);
        }

        Debug.Log(completedFullAd
            ? $"[ADS] Anuncio visto completo (Completed). Recompensa otorgada: +{reward} monedas."
            : $"[ADS] Anuncio salteado (Skipped). Recompensa parcial otorgada: +{reward} monedas.");

        if (_adPanel != null)
            _adPanel.SetActive(false);
    }
}