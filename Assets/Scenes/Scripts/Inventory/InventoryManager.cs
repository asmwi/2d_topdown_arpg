using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("背包UI组件")]
    public GameObject inventoryPanel;
    public ItemDetailPanel itemDetailPanel;
    public Button openInventoryButton;
    public Button closeInventoryButton;
    public Transform inventoryItemContainer;
    public GameObject inventoryItemPrefab;
    public Text coinDisplayText;

    [Header("背包配置")]
    public List<InventoryItem> inventoryItems = new List<InventoryItem>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void SetInventoryItems(List<InventoryItem> items)
    {
        inventoryItems = items;
    }
    public List<InventoryItem> GetInventoryItems()
    {
        return inventoryItems;
    }
    protected virtual void Start()
    {
        if (openInventoryButton != null)
        {
            openInventoryButton.onClick.AddListener(OpenInventory);
        }
        
        if (closeInventoryButton != null)
        {
            closeInventoryButton.onClick.AddListener(CloseInventory);
        }
    }

    private void OnEnable()
    {
        UpdateCoinDisplay();
    }

    public void OpenInventory()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(true);
            UpdateCoinDisplay();
            LoadInventoryItems();
        }
    }

    public void CloseInventory()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
    }

    public void LoadInventoryItems()
    {
        if (inventoryItemContainer == null) return;

        foreach (Transform child in inventoryItemContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (InventoryItem item in inventoryItems)
        {
            CreateInventoryItem(item);
        }
    }

    private void CreateInventoryItem(InventoryItem inventoryItem)
    {
        if (inventoryItemPrefab == null) return;

        GameObject itemObj = Instantiate(inventoryItemPrefab, inventoryItemContainer);
        InventoryItemSlot itemSlot = itemObj.GetComponent<InventoryItemSlot>();
        
        if (itemSlot != null)
        {
            itemSlot.Setup(inventoryItem,itemDetailPanel);
        }
    }

    public void UpdateCoinDisplay()
    {
        if (coinDisplayText != null && GameManager.Instance != null)
        {
            coinDisplayText.text = $"金币: {GameManager.Instance.coinCount}";
        }
    }

    public void AddItem(ItemData itemData, int quantity = 1)
    {
        InventoryItem existingItem = inventoryItems.Find(item => item.itemData == itemData);
        
        if (existingItem != null)
        {
            existingItem.quantity += quantity;
        }
        else
        {
            inventoryItems.Add(new InventoryItem(itemData, quantity));
        }

        if (inventoryPanel != null && inventoryPanel.activeSelf)
        {
            LoadInventoryItems();
        }
    }

    public void RemoveItem(ItemData itemData, int quantity = 1)
    {
        InventoryItem existingItem = inventoryItems.Find(item => item.itemData == itemData);
        
        if (existingItem != null)
        {
            existingItem.quantity -= quantity;
            if (existingItem.quantity <= 0)
            {
                inventoryItems.Remove(existingItem);
            }

            if (inventoryPanel != null && inventoryPanel.activeSelf)
            {
                LoadInventoryItems();
            }
        }
    }
}
