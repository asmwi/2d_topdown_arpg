using UnityEngine;
using UnityEngine.UI;


public class ShopItemSlot : MonoBehaviour
{
    [Header("UI×é¼þ")]
    public Image itemIcon;
    public Text itemNameText;
    public Text priceText;
    public Button buyButton;

    private ItemData currentItem;

    private void Start()
    {
        buyButton.onClick.AddListener(OnBuyButtonClick);
    }

    public void Setup(ItemData itemData)
    {
        currentItem = itemData;
        
        if (itemIcon != null)
        {
            itemIcon.sprite = itemData.itemIcon;
            itemIcon.enabled = itemData.itemIcon != null;
        }
        
        if (itemNameText != null)
        {
            itemNameText.text = itemData.itemName;
        }
        
        if (priceText != null)
        {
            priceText.text = $" {itemData.price}";
        }
    }

    private void OnBuyButtonClick()
    {
        if (currentItem != null)
        {
            ShopManager.Instance.TryPurchase(currentItem);
        }
    }
}
