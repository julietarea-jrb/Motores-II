using UnityEngine;

[CreateAssetMenu(fileName = "ShopItemData", menuName = "Game/Shop Item Data")]
public class ShopItemData : ScriptableObject
{
    public string UpgradeId;
    public string ItemName;
    [TextArea] public string Description;
    public Sprite Icon;
    public int Price = 50;

    [Header("Progresión")]
    public int RequiredUnlockedLevel = 1;
}