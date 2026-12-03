using UnityEngine;

using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.RemoteConfig;
using UnityEngine;

public class RemoteConfigManager : MonoBehaviour
{
    public static RemoteConfigManager Instance { get; private set; }

    public struct userAttributes { }
    public struct appAttributes { }

    [Header("Valores por defecto (Fallback offline)")]
    [SerializeField] private int _levelWinCoins = 100;
    [SerializeField] private bool _doubleCoinsEvent = false;
    [SerializeField] private int _energyCostPerLevel = 1;
    [SerializeField] private float _energyRechargeSeconds = 60f;
    [SerializeField] private string _welcomeBannerText = "¡Defiende el árbol!";

    public int LevelWinCoins => _doubleCoinsEvent ? _levelWinCoins * 2 : _levelWinCoins;
    public bool DoubleCoinsEvent => _doubleCoinsEvent;
    public int EnergyCostPerLevel => _energyCostPerLevel;
    public float EnergyRechargeSeconds => _energyRechargeSeconds;
    public string WelcomeBannerText => _welcomeBannerText;

    public event Action OnConfigFetched;

    private async void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        await InitializeRemoteConfigAsync();
    }

    private async Task InitializeRemoteConfigAsync()
    {
        try
        {
            if (UnityServices.State == ServicesInitializationState.Uninitialized)
            {
                await UnityServices.InitializeAsync();
            }

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }

            RemoteConfigService.Instance.FetchCompleted += ApplyRemoteSettings;
            await RemoteConfigService.Instance.FetchConfigsAsync(new userAttributes(), new appAttributes());
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[REMOTE CONFIG] No se pudo conectar a Unity Cloud, usando valores locales. Error: {e.Message}");
        }
    }

    private void OnDestroy()
    {
        if (RemoteConfigService.Instance != null)
        {
            RemoteConfigService.Instance.FetchCompleted -= ApplyRemoteSettings;
        }
    }

    private void ApplyRemoteSettings(ConfigResponse response)
    {
        if (response.requestOrigin == ConfigOrigin.Remote)
        {
            _levelWinCoins = RemoteConfigService.Instance.appConfig.GetInt("level_win_coins", _levelWinCoins);
            _doubleCoinsEvent = RemoteConfigService.Instance.appConfig.GetBool("double_coins_event", _doubleCoinsEvent);
            _energyCostPerLevel = RemoteConfigService.Instance.appConfig.GetInt("energy_cost_per_level", _energyCostPerLevel);
            _energyRechargeSeconds = RemoteConfigService.Instance.appConfig.GetFloat("energy_recharge_seconds", _energyRechargeSeconds);
            _welcomeBannerText = RemoteConfigService.Instance.appConfig.GetString("welcome_banner_text", _welcomeBannerText);

            Debug.Log($"[REMOTE CONFIG] Variables cargadas desde la nube | WinCoins: {LevelWinCoins} | DoubleEvent: {_doubleCoinsEvent} | EnergyCost: {_energyCostPerLevel} | Recharge: {_energyRechargeSeconds}s | Banner: '{_welcomeBannerText}'");
            OnConfigFetched?.Invoke();
        }
        else
        {
            Debug.Log("[REMOTE CONFIG] Usando configuración cacheada/por defecto.");
        }
    }
}