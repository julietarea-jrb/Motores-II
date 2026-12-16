using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TutorialOverlayUI : MonoBehaviour, IPointerClickHandler
{
    [Header("Referencias UI")]
    [SerializeField] private GameObject _overlayRoot;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _bodyText;
    [SerializeField] private TMP_Text _tapToContinueText;

    [Header("Botones Finales del Tutorial")]
    [SerializeField] private GameObject _completionButtonsContainer;
    [SerializeField] private Button _playLevel1Button;
    [SerializeField] private Button _saveAndMenuButton;

    [Header("Tiempos de Transición")]
    [SerializeField] private float _fadeInDuration = 0.6f;
    [SerializeField] private float _fadeOutDuration = 0.4f;
    [SerializeField] private float _minReadDelay = 0.35f;

    private Action _onDismissed;
    private Coroutine _fadeCoroutine;
    private float _openedUnscaledTime;
    private bool _isOpen;
    private bool _isTransitioning;
    private bool _canDismissByTap;

    private void Awake()
    {
        if (_overlayRoot != null)
        {
            if (_canvasGroup == null)
                _canvasGroup = _overlayRoot.GetComponent<CanvasGroup>();

            if (_canvasGroup == null)
                _canvasGroup = _overlayRoot.AddComponent<CanvasGroup>();

            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
            _overlayRoot.SetActive(false);
        }

        if (_completionButtonsContainer != null)
            _completionButtonsContainer.SetActive(false);
    }

    public void Show(string title, string body, Action onDismissed = null)
    {
        _onDismissed = onDismissed;
        _isOpen = true;
        _canDismissByTap = true;

        if (_titleText != null) _titleText.text = title;
        if (_bodyText != null) _bodyText.text = body;

        if (_tapToContinueText != null)
        {
            _tapToContinueText.gameObject.SetActive(true);
            _tapToContinueText.text = "Toca la pantalla para continuar";
        }

        if (_completionButtonsContainer != null)
            _completionButtonsContainer.SetActive(false);

        OpenPanel();
    }

    public void ShowCompletion(string title, string body, Action onPlayLevel1, Action onSaveAndMenu)
    {
        _onDismissed = null;
        _isOpen = true;
        _canDismissByTap = false;

        if (_titleText != null) _titleText.text = title;
        if (_bodyText != null) _bodyText.text = body;

        if (_tapToContinueText != null)
            _tapToContinueText.gameObject.SetActive(false);

        if (_completionButtonsContainer != null)
            _completionButtonsContainer.SetActive(true);

        if (_playLevel1Button != null)
        {
            _playLevel1Button.onClick.RemoveAllListeners();
            _playLevel1Button.onClick.AddListener(() => onPlayLevel1?.Invoke());
        }

        if (_saveAndMenuButton != null)
        {
            _saveAndMenuButton.onClick.RemoveAllListeners();
            _saveAndMenuButton.onClick.AddListener(() => onSaveAndMenu?.Invoke());
        }

        OpenPanel();
    }

    private void OpenPanel()
    {
        if (_overlayRoot != null)
            _overlayRoot.SetActive(true);

        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = true;
        }

        Time.timeScale = 0f;

        if (_fadeCoroutine != null)
            StopCoroutine(_fadeCoroutine);

        _fadeCoroutine = StartCoroutine(FadeInRoutine());
    }

    private IEnumerator FadeInRoutine()
    {
        _isTransitioning = true;

        if (_canvasGroup != null && _fadeInDuration > 0f)
        {
            float elapsed = 0f;

            while (elapsed < _fadeInDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / _fadeInDuration);
                _canvasGroup.alpha = Mathf.SmoothStep(0f, 1f, t);
                yield return null;
            }

            _canvasGroup.alpha = 1f;
        }
        else if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 1f;
        }

        _isTransitioning = false;
        _openedUnscaledTime = Time.unscaledTime;
        _fadeCoroutine = null;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!_isOpen || _isTransitioning || !_canDismissByTap) return;

        if (Time.unscaledTime - _openedUnscaledTime < _minReadDelay)
            return;

        if (_fadeCoroutine != null)
            StopCoroutine(_fadeCoroutine);

        _fadeCoroutine = StartCoroutine(FadeOutAndCloseRoutine());
    }

    private IEnumerator FadeOutAndCloseRoutine()
    {
        _isTransitioning = true;
        _isOpen = false;

        if (_canvasGroup != null)
            _canvasGroup.blocksRaycasts = false;

        if (_canvasGroup != null && _fadeOutDuration > 0f)
        {
            float startAlpha = _canvasGroup.alpha;
            float elapsed = 0f;

            while (elapsed < _fadeOutDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / _fadeOutDuration);
                _canvasGroup.alpha = Mathf.SmoothStep(startAlpha, 0f, t);
                yield return null;
            }

            _canvasGroup.alpha = 0f;
        }

        if (_overlayRoot != null)
            _overlayRoot.SetActive(false);

        Time.timeScale = 1f;
        _isTransitioning = false;
        _fadeCoroutine = null;

        Action callback = _onDismissed;
        _onDismissed = null;
        callback?.Invoke();
    }
}