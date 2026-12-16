using UnityEngine;
using Unity.Services.LevelPlay;
using UnityEngine.UI;

public class AdMediation : MonoBehaviour
{
    public static AdMediation Instance { get; private set; }

    [Header("Credenciales LevelPlay")]
    [SerializeField] private string appKey = "2aa2ac2d5";
    [SerializeField] private string adUnitId = "gsn6ildbsd3c1711";

    [Header("UI y Recompensa")]
    [SerializeField] private Button adButton;
    [SerializeField] private int rewardCoins = 100;

    private LevelPlayRewardedAd _rewardedAd;
    private bool _pendingReward;
    private bool _rewardGrantedThisAd;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (adButton != null)
        {
            adButton.interactable = false;
            adButton.onClick.RemoveListener(WatchRewardedAd);
            adButton.onClick.AddListener(WatchRewardedAd);
        }

        LevelPlay.OnInitSuccess += OnInitSuccess;
        LevelPlay.OnInitFailed += OnInitFailed;

#if UNITY_EDITOR
        LevelPlay.Init("editor");
#elif UNITY_ANDROID
        LevelPlay.Init(appKey);
#else
        LevelPlay.Init(appKey);
#endif
    }

    private void Update()
    {
        if (_pendingReward)
        {
            _pendingReward = false;
            GrantReward();
        }
    }

    private void GrantReward()
    {
        if (_rewardGrantedThisAd)
            return;

        _rewardGrantedThisAd = true;

        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.AddCoins(rewardCoins);
            Debug.Log($"[ADS] Recompensa acreditada: +{rewardCoins} monedas.");
        }
        else
        {
            Debug.LogWarning("[ADS] GameProgressManager.Instance es null en esta escena.");
        }
    }

    private void OnDestroy()
    {
        LevelPlay.OnInitSuccess -= OnInitSuccess;
        LevelPlay.OnInitFailed -= OnInitFailed;

        if (_rewardedAd != null)
        {
            _rewardedAd.OnAdLoaded -= OnAdLoaded;
            _rewardedAd.OnAdLoadFailed -= OnAdLoadFailed;
            _rewardedAd.OnAdClosed -= OnAdClosed;
            _rewardedAd.OnAdRewarded -= OnAdRewarded;
        }
    }

    public void WatchRewardedAd()
    {
        if (_rewardedAd == null || !_rewardedAd.IsAdReady())
        {
            Debug.Log("[ADS] El anuncio todavía no está listo.");
            return;
        }

        _rewardGrantedThisAd = false;

        if (adButton != null)
            adButton.interactable = false;

        _rewardedAd.ShowAd();
    }

    private void OnInitSuccess(LevelPlayConfiguration configuration)
    {
        Debug.Log("[ADS] LevelPlay inicializado correctamente.");
        LoadRewardedAd();
    }

    private void OnInitFailed(LevelPlayInitError error)
    {
        Debug.LogWarning($"[ADS] Falló la inicialización de LevelPlay: {error}");
    }

    private void LoadRewardedAd()
    {
        if (_rewardedAd != null)
        {
            _rewardedAd.OnAdLoaded -= OnAdLoaded;
            _rewardedAd.OnAdLoadFailed -= OnAdLoadFailed;
            _rewardedAd.OnAdClosed -= OnAdClosed;
            _rewardedAd.OnAdRewarded -= OnAdRewarded;
        }

#if UNITY_EDITOR
        _rewardedAd = new LevelPlayRewardedAd("editor_rewarded");
#elif UNITY_ANDROID
        _rewardedAd = new LevelPlayRewardedAd(adUnitId);
#else
        _rewardedAd = new LevelPlayRewardedAd(adUnitId);
#endif

        _rewardedAd.OnAdLoaded += OnAdLoaded;
        _rewardedAd.OnAdLoadFailed += OnAdLoadFailed;
        _rewardedAd.OnAdClosed += OnAdClosed;
        _rewardedAd.OnAdRewarded += OnAdRewarded;

        _rewardedAd.LoadAd();
    }

    private void OnAdLoaded(LevelPlayAdInfo adInfo)
    {
        Debug.Log("[ADS] Anuncio recompensado cargado y listo.");
        if (adButton != null)
            adButton.interactable = true;
    }

    private void OnAdLoadFailed(LevelPlayAdError error)
    {
        Debug.LogWarning($"[ADS] Error al cargar el anuncio: {error}");
        if (adButton != null)
            adButton.interactable = false;
    }

    private void OnAdRewarded(LevelPlayAdInfo info, LevelPlayReward reward)
    {
        _pendingReward = true;
    }

    private void OnAdClosed(LevelPlayAdInfo info)
    {
#if UNITY_EDITOR
        _pendingReward = true;
#endif
        LoadRewardedAd();
    }
}