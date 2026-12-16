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

    [Header("Opciones de Control")]
    [SerializeField] private TMP_Text _currentControlText;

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
        RefreshControlModeUI();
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
        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene(_levelSelectSceneName);
        else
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
        RefreshControlModeUI();
        if (_optionsPanel != null) _optionsPanel.SetActive(true);
    }

    public void CloseAllSubmenus()
    {
        if (_shopPanel != null) _shopPanel.SetActive(false);
        if (_optionsPanel != null) _optionsPanel.SetActive(false);
    }

    public void SelectClassicControl() => SetControlMode(ControlMode.Classic);
    public void SelectSwipeControl() => SetControlMode(ControlMode.Swipe);
    public void SelectButtonsControl() => SetControlMode(ControlMode.Buttons);

    private void SetControlMode(ControlMode mode)
    {
        ControlSettingsManager.CurrentMode = mode;
        RefreshControlModeUI();
    }

    private void RefreshControlModeUI()
    {
        if (_currentControlText == null)
            return;

        switch (ControlSettingsManager.CurrentMode)
        {
            case ControlMode.Classic:
                _currentControlText.text = "Control activo: Clásico";
                break;
            case ControlMode.Swipe:
                _currentControlText.text = "Control activo: Swipe (Deslizar)";
                break;
            case ControlMode.Buttons:
                _currentControlText.text = "Control activo: Botones en pantalla";
                break;
        }
    }

    public void SolicitarResetSaveData()
    {
        ConfirmationPopupUI popup = GetOrActivatePopup();

        if (popup != null)
        {
            popup.ShowConfirmation(
                "Borrar Datos de Juego",
                "¿Estás seguro? Se eliminarán todas tus monedas, mejoras y niveles desbloqueados. Esta acción no se puede deshacer.",
                onConfirm: ResetSaveData,
                onCancel: null,
                confirmLabel: "Borrar todo",
                cancelLabel: "Cancelar"
            );
        }
        else
        {
            ResetSaveData();
        }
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
        RefreshControlModeUI();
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
        if (GameProgressManager.Instance == null || item == null)
            return;

        ConfirmationPopupUI popup = GetOrActivatePopup();

        if (popup != null)
        {
            string displayName = string.IsNullOrEmpty(item.ItemName) ? item.UpgradeId : item.ItemName;

            popup.ShowConfirmation(
                "Confirmar Compra",
                $"¿Quieres comprar {displayName} por {item.Price} monedas?",
                onConfirm: () => ExecuteBuyItem(item),
                onCancel: null,
                confirmLabel: "Comprar",
                cancelLabel: "Cancelar"
            );
        }
        else
        {
            ExecuteBuyItem(item);
        }
    }

    private void ExecuteBuyItem(ShopItemData item)
    {
        if (GameProgressManager.Instance != null &&
            GameProgressManager.Instance.TryBuyUpgrade(item.UpgradeId, item.Price))
        {
            RefreshCoinsUI(GameProgressManager.Instance.Coins);
        }
    }

    private ConfirmationPopupUI GetOrActivatePopup()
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
        }

        return popup;
    }
}