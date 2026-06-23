using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/ItemData")]
public class ItemData : ScriptableObject
{
    [Header("基础信息")]
    [Tooltip("物品唯一ID")]
    public string itemID;
    
    [Tooltip("物品显示名称")]
    public string itemName;
    
    [Tooltip("物品图标")]
    public Sprite itemIcon;
    
    [Tooltip("物品详细描述")]
    [TextArea(3, 6)]
    public string description;
    
    [Header("商店信息")]
    [Tooltip("商店售价")]
    public int price;
    
    [Header("物品类型")]
    public ItemType itemType;
    
    [Header("使用效果")]
    public ItemEffect itemEffect;
    
    private void OnValidate()
    {
        if (string.IsNullOrEmpty(itemID))
        {
            itemID = name;
        }
    }
}

public enum ItemType
{
    Consumable,  // 消耗品（使用后消失或减少数量）
    Equipment,   // 装备（暂时不可用）
    Quest,       // 任务物品（暂时不可用）
}
