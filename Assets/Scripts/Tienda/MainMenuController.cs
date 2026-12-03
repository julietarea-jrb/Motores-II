using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Escena de Gameplay")]
    [SerializeField] private string _gameplaySceneName = "GameplayScene";

    [Header("HUD Currency")]
    [SerializeField] private TMP_Text _coinsText;

    [Header("Submenús")]
    [SerializeField] private GameObject _levelSelectorPanel;
    [SerializeField] private GameObject _shopPanel;
    [SerializeField] private GameObject _optionsPanel;

    [Header("Selector de Niveles")]
    [SerializeField] private List<LevelData> _availableLevels;
    [SerializeField] private List<Button> _levelButtons;

    [Header("Tienda (Scroll View Content)")]
    [SerializeField] private List<ShopItemData> _shopCatalog;
    [SerializeField] private Transform _shopContentParent;
    [SerializeField] private ShopItemCardUI _shopCardPrefab;

    private readonly List<ShopItemCardUI> _spawnedCards = new List<ShopItemCardUI>();

    private void Start()
    {
        CloseAllSubmenus();
        RefreshCoinsUI(GameProgressManager.Instance != null ? GameProgressManager.Instance.Coins : 0);
        SetupLevelButtons();
        BuildShopUI();

        if (GameProgressManager.Instance != null)
            GameProgressManager.Instance.OnCoinsChanged += RefreshCoinsUI;
    }

    private void OnDestroy()
    {
        if (GameProgressManager.Instance != null)
            GameProgressManager.Instance.OnCoinsChanged -= RefreshCoinsUI;
    }

    private void RefreshCoinsUI(int currentCoins)
    {
        if (_coinsText != null)
            _coinsText.text = $"Monedas: {currentCoins}";

        foreach (var card in _spawnedCards)
            card.RefreshState();
    }


    public void OpenLevelSelector()
    {
        CloseAllSubmenus();
        SetupLevelButtons();
        if (_levelSelectorPanel != null) _levelSelectorPanel.SetActive(true);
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
        if (_levelSelectorPanel != null) _levelSelectorPanel.SetActive(false);
        if (_shopPanel != null) _shopPanel.SetActive(false);
        if (_optionsPanel != null) _optionsPanel.SetActive(false);
    }


    private void SetupLevelButtons()
    {
        int unlockedLevel = GameProgressManager.Instance != null
            ? GameProgressManager.Instance.HighestUnlockedLevel
            : 1;

        for (int i = 0; i < _levelButtons.Count; i++)
        {
            if (i >= _availableLevels.Count)
            {
                _levelButtons[i].gameObject.SetActive(false);
                continue;
            }

            LevelData level = _availableLevels[i];
            Button btn = _levelButtons[i];

            btn.interactable = level.LevelNumber <= unlockedLevel;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => SelectAndPlayLevel(level));
        }
    }

    public void SelectAndPlayLevel(LevelData level)
    {
        LevelSelection.SelectedLevel = level;
        SceneManager.LoadScene(_gameplaySceneName);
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
            : 1;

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