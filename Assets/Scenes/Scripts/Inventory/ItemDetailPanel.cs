using UnityEngine;
using UnityEngine.UI;


public class ItemDetailPanel : MonoBehaviour
{
    [Header("UI组件")]
    
    public Text itemTitleText;
    public Text itemDescriptionText;
    public Button useButton;
    
    [Header("其他引用")]
    public GameObject targetPlayer;

    private InventoryItem currentItem;

    protected  void Start()
    {
        if (useButton != null)
        {
            useButton.onClick.AddListener(OnUseButtonClick);
        }
        
    }

    public void ShowItemDetail(InventoryItem inventoryItem)
    {
        if (inventoryItem == null) return;
        currentItem = inventoryItem;
      
        if (itemTitleText != null)
        {
            itemTitleText.text = inventoryItem.itemData.itemName;
        }

        if (itemDescriptionText != null)
        {
            itemDescriptionText.text = inventoryItem.itemData.description;
        }
    }

    private void OnUseButtonClick()
    {
        if (currentItem != null && currentItem.itemData.itemEffect != null)
        {
            if (targetPlayer == null)
            {
                targetPlayer = GameObject.FindGameObjectWithTag("Player");
            }

            currentItem.itemData.itemEffect.Use(targetPlayer);
            InventoryManager.Instance.RemoveItem(currentItem.itemData, 1);
            
            
        }
    }

   
}
