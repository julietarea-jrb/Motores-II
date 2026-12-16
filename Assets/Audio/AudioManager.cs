
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-1000)]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Configuration")]
    [SerializeField] private AudioLibrary _audioLibrary;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private AudioSource _sfxSource;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float _musicVolume = 0.5f;

    [Range(0f, 1f)]
    [SerializeField] private float _sfxVolume = 1f;

    private void Awake()
    {
        // Evita crear más de un AudioManager.
        if (Instance != null && Instance != this)
        {
            enabled = false;
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // El objeto debe ser raíz para persistir correctamente.
        transform.SetParent(null);

        DontDestroyOnLoad(gameObject);

        ConfigureAudioSources();
    }

    private void OnEnable()
    {
        if (Instance != this)
            return;

        EventManager.Subscribe<PlayerShotEvent>(OnPlayerShot);
        EventManager.Subscribe<EnemyKilledEvent>(OnEnemyKilled);
        EventManager.Subscribe<UIButtonClickedEvent>(OnUIButtonClicked);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        if (Instance != this)
            return;

        PlaySceneMusic(SceneManager.GetActiveScene().name);
    }

    private void OnDisable()
    {
        if (Instance != this)
            return;

        EventManager.Unsubscribe<PlayerShotEvent>(OnPlayerShot);
        EventManager.Unsubscribe<EnemyKilledEvent>(OnEnemyKilled);
        EventManager.Unsubscribe<UIButtonClickedEvent>(OnUIButtonClicked);

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void ConfigureAudioSources()
    {
        if (_musicSource != null)
        {
            _musicSource.playOnAwake = false;
            _musicSource.loop = true;
            _musicSource.volume = _musicVolume;
        }

        if (_sfxSource != null)
        {
            _sfxSource.playOnAwake = false;
            _sfxSource.loop = false;
            _sfxSource.volume = _sfxVolume;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlaySceneMusic(scene.name);
    }

    private void PlaySceneMusic(string sceneName)
    {
        if (_audioLibrary == null || _musicSource == null)
            return;

        foreach (var sceneMusic in _audioLibrary.SceneMusics)
        {
            if (sceneMusic.SceneName != sceneName)
                continue;

            if (sceneMusic.Music == null)
            {
                _musicSource.Stop();
                _musicSource.clip = null;
                return;
            }

            if (_musicSource.clip == sceneMusic.Music &&
                _musicSource.isPlaying)
                return;

            _musicSource.Stop();
            _musicSource.clip = sceneMusic.Music;
            _musicSource.volume = _musicVolume;
            _musicSource.Play();

            return;
        }

        // Si la escena no tiene música configurada, detener la anterior.
        _musicSource.Stop();
        _musicSource.clip = null;
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip == null || _sfxSource == null)
            return;

        _sfxSource.PlayOneShot(clip, _sfxVolume);
    }

    private void OnPlayerShot(PlayerShotEvent eventData)
    {
        if (_audioLibrary == null)
            return;

        PlaySFX(_audioLibrary.PlayerShoot);
    }

    private void OnEnemyKilled(EnemyKilledEvent eventData)
    {
        if (_audioLibrary == null)
            return;

        PlaySFX(_audioLibrary.EnemyDeath);
    }

    private void OnUIButtonClicked(UIButtonClickedEvent eventData)
    {
        if (_audioLibrary == null)
            return;

        PlaySFX(_audioLibrary.UIButtonClick);
    }
}
