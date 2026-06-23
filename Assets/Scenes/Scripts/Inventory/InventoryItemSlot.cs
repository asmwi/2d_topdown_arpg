using UnityEngine;
using UnityEngine.UI;


public class InventoryItemSlot : MonoBehaviour
{
    [Header("UI组件")]
    public Image itemIcon;
    public Text itemNameText;
    public Text quantityText;
    public Button slotButton;

    [Header("其他引用")]
    public ItemDetailPanel itemDetailPanel;

    private InventoryItem currentItem;

    private void Start()
    {
        if (slotButton != null)
        {
            slotButton.onClick.AddListener(OnSlotClick);
        }
    }

    public void Setup(InventoryItem inventoryItem,ItemDetailPanel itemDetailPanel)
    {
        currentItem = inventoryItem;
        
        if (itemIcon != null)
        {
            itemIcon.sprite = inventoryItem.itemData.itemIcon;
            itemIcon.enabled = inventoryItem.itemData.itemIcon != null;
        }
        
        if (itemNameText != null)
        {
            itemNameText.text = inventoryItem.itemData.itemName;
        }
        
        if (quantityText != null)
        {
            quantityText.text = $"x{inventoryItem.quantity}";
        }
       
            Debug.Log("itempanel");
            this.itemDetailPanel = itemDetailPanel;
    }

    private void OnSlotClick()
    {
        if (currentItem != null && itemDetailPanel != null)
        {
            itemDetailPanel.ShowItemDetail(currentItem);
        }
    }

    public InventoryItem GetCurrentItem()
    {
        return currentItem;
    }
}
