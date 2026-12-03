using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MenuController : MonoBehaviour
{
    [Header("Escenas")]
    [SerializeField] private string _levelSelectSceneName = "LevelSelect";

    [Header("HUD Monedas, Energía y Remote Config")]
    [SerializeField] private TMP_Text _coinsText;
    [SerializeField] private TMP_Text _energyText;
    [SerializeField] private TMP_Text _bannerText;

    [Header("Submenús (Paneles)")]
    [SerializeField] private GameObject _shopPanel;
    [SerializeField] private GameObject _optionsPanel;

    [Header("Tienda (Scroll View)")]
    [SerializeField] private List<ShopItemData> _shopCatalog;
    [SerializeField] private Transform _shopContentParent;
    [SerializeField] private ShopItemCardUI _shopCardPrefab;

    private readonly List<ShopItemCardUI> _spawnedCards = new List<ShopItemCardUI>();

    private void Start()
    {
        Time.timeScale = 1f;
        CloseAllSubmenus();

        int currentCoins = GameProgressManager.Instance != null
            ? GameProgressManager.Instance.Coins
            : PlayerPrefs.GetInt("PlayerCoins", 0);

        RefreshCoinsUI(currentCoins);
        RefreshEnergyUI();
        RefreshBannerUI();
        BuildShopUI();

        if (GameProgressManager.Instance != null)
            GameProgressManager.Instance.OnCoinsChanged += RefreshCoinsUI;

        if (RemoteConfigManager.Instance != null)
            RemoteConfigManager.Instance.OnConfigFetched += RefreshBannerUI;
    }

    private void Update()
    {
        RefreshEnergyUI();
    }

    private void OnDestroy()
    {
        if (GameProgressManager.Instance != null)
            GameProgressManager.Instance.OnCoinsChanged -= RefreshCoinsUI;

        if (RemoteConfigManager.Instance != null)
            RemoteConfigManager.Instance.OnConfigFetched -= RefreshBannerUI;
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(_levelSelectSceneName);
    }

    public void OpenShop()
    {
        CloseAllSubmenus();
        BuildShopUI();
        if (_shopPanel != null) _shopPanel.SetActive(true);
    }

    public void OpenOptions()
    {
        CloseAllSubmenus();
        if (_optionsPanel != null) _optionsPanel.SetActive(true);
    }

    public void CloseAllSubmenus()
    {
        if (_shopPanel != null) _shopPanel.SetActive(false);
        if (_optionsPanel != null) _optionsPanel.SetActive(false);
    }

    public void ResetSaveData()
    {
        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.DeleteAllData();
            RefreshCoinsUI(GameProgressManager.Instance.Coins);
        }
        else
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            RefreshCoinsUI(0);
        }

        RefreshEnergyUI();
        BuildShopUI();
    }

    private void RefreshBannerUI()
    {
        if (_bannerText != null && RemoteConfigManager.Instance != null)
            _bannerText.text = RemoteConfigManager.Instance.WelcomeBannerText;
    }

    private void RefreshEnergyUI()
    {
        if (_energyText == null || GameProgressManager.Instance == null)
            return;

        int current = GameProgressManager.Instance.CurrentEnergy;
        int max = GameProgressManager.Instance.MaxEnergy;

        if (current >= max)
        {
            _energyText.text = $"Energía: {current}/{max}";
        }
        else
        {
            var t = GameProgressManager.Instance.GetTimeUntilNextEnergy();
            _energyText.text = $"Energía: {current}/{max} (+1 en {t.Minutes:00}:{t.Seconds:00})";
        }
    }

    private void RefreshCoinsUI(int currentCoins)
    {
        if (_coinsText != null)
            _coinsText.text = $"Monedas: {currentCoins}";

        foreach (var card in _spawnedCards)
            card.RefreshState();
    }

    private void BuildShopUI()
    {
        if (_shopContentParent == null || _shopCardPrefab == null)
            return;

        foreach (Transform child in _shopContentParent)
            Destroy(child.gameObject);

        _spawnedCards.Clear();

        int unlockedLevel = GameProgressManager.Instance != null
            ? GameProgressManager.Instance.HighestUnlockedLevel
            : PlayerPrefs.GetInt("HighestUnlockedLevel", 1);

        foreach (ShopItemData item in _shopCatalog)
        {
            if (item.RequiredUnlockedLevel > unlockedLevel)
                continue;

            ShopItemCardUI card = Instantiate(_shopCardPrefab, _shopContentParent);
            card.Setup(item, HandleBuyItem);
            _spawnedCards.Add(card);
        }
    }

    private void HandleBuyItem(ShopItemData item)
    {
        if (GameProgressManager.Instance == null)
            return;

        if (GameProgressManager.Instance.TryBuyUpgrade(item.UpgradeId, item.Price))
        {
            RefreshCoinsUI(GameProgressManager.Instance.Coins);
        }
    }
}