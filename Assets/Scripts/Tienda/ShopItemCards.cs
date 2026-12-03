using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemCardUI : MonoBehaviour
{
    [SerializeField] private Image _iconImage;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private TMP_Text _priceText;
    [SerializeField] private Button _buyButton;
    [SerializeField] private TMP_Text _buyButtonText;

    private ShopItemData _itemData;
    private Action<ShopItemData> _onBuyClicked;

    public void Setup(ShopItemData data, Action<ShopItemData> onBuyClicked)
    {
        _itemData = data;
        _onBuyClicked = onBuyClicked;

        if (_iconImage != null && data.Icon != null)
            _iconImage.sprite = data.Icon;

        if (_nameText != null)
            _nameText.text = data.ItemName;

        if (_descriptionText != null)
            _descriptionText.text = data.Description;

        _buyButton.onClick.RemoveAllListeners();
        _buyButton.onClick.AddListener(() => _onBuyClicked?.Invoke(_itemData));

        RefreshState();
    }

    public void RefreshState()
    {
        if (_itemData == null || GameProgressManager.Instance == null)
            return;

        bool isOwned = GameProgressManager.Instance.HasUpgrade(_itemData.UpgradeId);
        bool canAfford = GameProgressManager.Instance.Coins >= _itemData.Price;

        if (isOwned)
        {
            _priceText.text = "COMPRADO";
            _buyButtonText.text = "Adquirido";
            _buyButton.interactable = false;
        }
        else
        {
            _priceText.text = $"{_itemData.Price} Monedas";
            _buyButtonText.text = "Comprar";
            _buyButton.interactable = canAfford;
        }
    }
}