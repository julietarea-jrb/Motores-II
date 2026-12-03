using System;
using UnityEngine;

public class GameProgressManager : MonoBehaviour
{
    public static GameProgressManager Instance { get; private set; }

    public event Action<int> OnCoinsChanged;
    public event Action<string> OnUpgradePurchased;
    public event Action<int, int> OnEnergyChanged;

    [Header("Debug / Estado Actual")]
    [SerializeField] private int _coins;
    [SerializeField] private int _highestUnlockedLevel = 1;
    [SerializeField] private float _masterVolume = 1f;

    [Header("Configuración de Energía / Stamina")]
    [SerializeField] private int _maxEnergy = 5;
    [SerializeField] private int _energyCostPerLevel = 1;
    [SerializeField] private float _energyRechargeSeconds = 60f;
    [SerializeField] private int _currentEnergy;

    private DateTime _nextEnergyTimeUtc;

    private const string COINS_KEY = "PlayerCoins";
    private const string UNLOCKED_LEVEL_KEY = "HighestUnlockedLevel";
    private const string VOLUME_KEY = "MasterVolume";
    private const string UPGRADE_PREFIX = "Upgrade_";
    private const string ENERGY_KEY = "PlayerEnergy";
    private const string NEXT_ENERGY_TIME_KEY = "NextEnergyTimeUtc";

    public int Coins => _coins;
    public int HighestUnlockedLevel => _highestUnlockedLevel;
    public float MasterVolume => _masterVolume;
    public int CurrentEnergy => _currentEnergy;
    public int MaxEnergy => _maxEnergy;

    public int EnergyCostPerLevel => RemoteConfigManager.Instance != null
        ? RemoteConfigManager.Instance.EnergyCostPerLevel
        : _energyCostPerLevel;

    private float RechargeSeconds => RemoteConfigManager.Instance != null
        ? RemoteConfigManager.Instance.EnergyRechargeSeconds
        : _energyRechargeSeconds;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    private void Update()
    {
        UpdateEnergyRecharge();
    }

    private void UpdateEnergyRecharge()
    {
        if (_currentEnergy >= _maxEnergy)
            return;

        DateTime now = DateTime.UtcNow;
        if (now >= _nextEnergyTimeUtc)
        {
            while (_currentEnergy < _maxEnergy && now >= _nextEnergyTimeUtc)
            {
                _currentEnergy++;
                _nextEnergyTimeUtc = _nextEnergyTimeUtc.AddSeconds(RechargeSeconds);
            }

            if (_currentEnergy >= _maxEnergy)
            {
                _nextEnergyTimeUtc = DateTime.MinValue;
            }

            Save();
            OnEnergyChanged?.Invoke(_currentEnergy, _maxEnergy);
        }
    }

    public bool TrySpendEnergy(int amount)
    {
        UpdateEnergyRecharge();

        if (amount <= 0 || _currentEnergy < amount)
        {
            Debug.LogWarning($"[ENERGY] Energía insuficiente. Tienes: {_currentEnergy}/{_maxEnergy} | Necesitas: {amount}");
            return false;
        }

        bool wasFull = _currentEnergy >= _maxEnergy;
        _currentEnergy -= amount;

        if (wasFull && _currentEnergy < _maxEnergy)
        {
            _nextEnergyTimeUtc = DateTime.UtcNow.AddSeconds(RechargeSeconds);
        }

        Save();
        OnEnergyChanged?.Invoke(_currentEnergy, _maxEnergy);
        Debug.Log($"[ENERGY] Energía gastada: -{amount} | Restante: {_currentEnergy}/{_maxEnergy}");
        return true;
    }

    public void AddEnergy(int amount)
    {
        if (amount <= 0) return;

        _currentEnergy = Mathf.Min(_maxEnergy, _currentEnergy + amount);
        if (_currentEnergy >= _maxEnergy)
        {
            _nextEnergyTimeUtc = DateTime.MinValue;
        }

        Save();
        OnEnergyChanged?.Invoke(_currentEnergy, _maxEnergy);
    }

    public TimeSpan GetTimeUntilNextEnergy()
    {
        if (_currentEnergy >= _maxEnergy)
            return TimeSpan.Zero;

        TimeSpan remaining = _nextEnergyTimeUtc - DateTime.UtcNow;
        return remaining.TotalSeconds > 0 ? remaining : TimeSpan.Zero;
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;

        _coins += amount;
        Save();
        OnCoinsChanged?.Invoke(_coins);
    }

    public bool TrySpendCoins(int amount)
    {
        if (amount <= 0 || _coins < amount)
            return false;

        _coins -= amount;
        Save();
        OnCoinsChanged?.Invoke(_coins);
        return true;
    }

    public bool HasUpgrade(string upgradeId)
    {
        return PlayerPrefs.GetInt(UPGRADE_PREFIX + upgradeId, 0) == 1;
    }

    public bool TryBuyUpgrade(string upgradeId, int cost)
    {
        if (HasUpgrade(upgradeId))
        {
            Debug.LogWarning($"[SHOP] La mejora '{upgradeId}' ya estaba comprada.");
            return false;
        }

        if (!TrySpendCoins(cost))
        {
            Debug.LogWarning($"[SHOP] Monedas insuficientes para '{upgradeId}'. Tienes: {_coins} | Cuesta: {cost}");
            return false;
        }

        PlayerPrefs.SetInt(UPGRADE_PREFIX + upgradeId, 1);
        PlayerPrefs.Save();

        Debug.Log($"[SHOP] ¡Compra exitosa! Mejora: '{upgradeId}' | Costo: {cost} | Monedas restantes: {_coins}");

        OnUpgradePurchased?.Invoke(upgradeId);
        return true;
    }

    public void UnlockLevel(int levelNumber)
    {
        if (levelNumber > _highestUnlockedLevel)
        {
            _highestUnlockedLevel = levelNumber;
            Save();
        }
    }

    public void SetVolume(float volume)
    {
        _masterVolume = Mathf.Clamp01(volume);
        AudioListener.volume = _masterVolume;
        PlayerPrefs.SetFloat(VOLUME_KEY, _masterVolume);
        PlayerPrefs.Save();
    }

    public void Save()
    {
        PlayerPrefs.SetInt(COINS_KEY, _coins);
        PlayerPrefs.SetInt(UNLOCKED_LEVEL_KEY, _highestUnlockedLevel);
        PlayerPrefs.SetFloat(VOLUME_KEY, _masterVolume);
        PlayerPrefs.SetInt(ENERGY_KEY, _currentEnergy);
        PlayerPrefs.SetString(NEXT_ENERGY_TIME_KEY, _nextEnergyTimeUtc.ToBinary().ToString());
        PlayerPrefs.Save();
        Debug.Log($"[PROGRESS] Guardado | Monedas: {_coins} | Nivel Max: {_highestUnlockedLevel} | Energía: {_currentEnergy}/{_maxEnergy}");
    }

    public void Load()
    {
        _coins = PlayerPrefs.GetInt(COINS_KEY, 0);
        _highestUnlockedLevel = PlayerPrefs.GetInt(UNLOCKED_LEVEL_KEY, 1);
        _masterVolume = PlayerPrefs.GetFloat(VOLUME_KEY, 1f);
        _currentEnergy = PlayerPrefs.GetInt(ENERGY_KEY, _maxEnergy);

        string savedTimeStr = PlayerPrefs.GetString(NEXT_ENERGY_TIME_KEY, string.Empty);
        if (!string.IsNullOrEmpty(savedTimeStr) && long.TryParse(savedTimeStr, out long binaryTime))
        {
            _nextEnergyTimeUtc = DateTime.FromBinary(binaryTime);
        }
        else
        {
            _nextEnergyTimeUtc = _currentEnergy < _maxEnergy
                ? DateTime.UtcNow.AddSeconds(RechargeSeconds)
                : DateTime.MinValue;
        }

        UpdateEnergyRecharge();

        AudioListener.volume = _masterVolume;
        Debug.Log($"[PROGRESS] Cargado | Monedas: {_coins} | Nivel Max: {_highestUnlockedLevel} | Energía: {_currentEnergy}/{_maxEnergy}");
    }

    public void DeleteAllData()
    {
        PlayerPrefs.DeleteAll();
        Load();
        OnCoinsChanged?.Invoke(_coins);
        OnEnergyChanged?.Invoke(_currentEnergy, _maxEnergy);
        Debug.Log("[PROGRESS] Progreso reseteado.");
    }
}