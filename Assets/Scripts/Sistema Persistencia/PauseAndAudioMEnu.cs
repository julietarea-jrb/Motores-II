using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseAndAudioMEnu : MonoBehaviour
{
    [Header("Modo de Uso")]
    [Tooltip("Activar si este panel está en el Menú Principal (solo audio, sin pausa ni popup de salida)")]
    [SerializeField] private bool _isMainMenuOptions = false;

    [Header("Paneles")]
    [SerializeField] private GameObject _pausePanel;

    [Header("Botones")]
    [SerializeField] private Button _returnToMenuButton;

    [Header("Audio UI")]
    [SerializeField] private Slider _volumeSlider;
    [SerializeField] private Toggle _muteToggle;

    [Header("Escenas")]
    [SerializeField] private string _mainMenuSceneName = "MainMenu";

    private float _volumeBeforeMute = 1f;
    private bool _isPaused;

    private void Start()
    {
        if (!_isMainMenuOptions)
        {
            if (_pausePanel != null)
                _pausePanel.SetActive(false);

            if (_returnToMenuButton != null)
            {
                _returnToMenuButton.onClick.RemoveListener(SolicitarVolverAlMenu);
                _returnToMenuButton.onClick.AddListener(SolicitarVolverAlMenu);
            }
        }

        float savedVolume = GameProgressManager.Instance != null
            ? GameProgressManager.Instance.MasterVolume
            : PlayerPrefs.GetFloat("MasterVolume", 1f);

        _volumeBeforeMute = savedVolume > 0.01f ? savedVolume : 1f;

        if (_volumeSlider != null)
        {
            _volumeSlider.SetValueWithoutNotify(savedVolume);
            _volumeSlider.onValueChanged.AddListener(OnVolumeSliderChanged);
        }

        if (_muteToggle != null)
        {
            _muteToggle.SetIsOnWithoutNotify(savedVolume <= 0.001f);
            _muteToggle.onValueChanged.AddListener(OnMuteToggleChanged);
        }
    }

    private void OnDestroy()
    {
        if (_returnToMenuButton != null)
            _returnToMenuButton.onClick.RemoveListener(SolicitarVolverAlMenu);

        if (_volumeSlider != null)
            _volumeSlider.onValueChanged.RemoveListener(OnVolumeSliderChanged);

        if (_muteToggle != null)
            _muteToggle.onValueChanged.RemoveListener(OnMuteToggleChanged);
    }

    public void TogglePause()
    {
        if (_isPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame()
    {
        _isPaused = true;
        Time.timeScale = 0f;
        if (_pausePanel != null) _pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        _isPaused = false;
        Time.timeScale = 1f;
        if (_pausePanel != null) _pausePanel.SetActive(false);
    }

    public void SolicitarVolverAlMenu()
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

            popup.ShowConfirmation(
                "Volver al Menú Principal",
                "¿Seguro que quieres abandonar la partida actual? Perderás el progreso de este nivel.",
                onConfirm: ReturnToMainMenu,
                onCancel: null,
                confirmLabel: "Salir al menú",
                cancelLabel: "Seguir jugando"
            );
        }
        else
        {
            ReturnToMainMenu();
        }
    }

    public void ReturnToMainMenu()
    {
        _isPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(_mainMenuSceneName);
    }

    private void OnVolumeSliderChanged(float value)
    {
        if (value > 0.01f) _volumeBeforeMute = value;
        ApplyVolume(value);
        if (_muteToggle != null) _muteToggle.SetIsOnWithoutNotify(value <= 0.001f);
    }

    private void OnMuteToggleChanged(bool isMuted)
    {
        float targetVolume = isMuted ? 0f : _volumeBeforeMute;
        ApplyVolume(targetVolume);
        if (_volumeSlider != null) _volumeSlider.SetValueWithoutNotify(targetVolume);
    }

    private void ApplyVolume(float volume)
    {
        if (GameProgressManager.Instance != null)
            GameProgressManager.Instance.SetVolume(volume);
        else
        {
            AudioListener.volume = volume;
            PlayerPrefs.SetFloat("MasterVolume", volume);
            PlayerPrefs.Save();
        }
    }
}