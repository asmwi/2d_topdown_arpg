using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    [Header("UI◊Èº˛")]
    public GameObject shopPanel;
    public Button openShopButton;
    public Button closeShopButton;
    public Transform shopItemContainer;
    public GameObject shopItemPrefab;
    public Text coinDisplayText;

    [Header("…ÃµÍ≈‰÷√")]
    public List<ItemData> shopItems = new List<ItemData>();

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

    protected virtual void Start()
    {
        openShopButton.onClick.AddListener(OpenShop);
        closeShopButton.onClick.AddListener(CloseShop);
        UpdateCoinDisplay();
    }

    private void OnEnable()
    {
        UpdateCoinDisplay();
    }

    public void OpenShop()
    {
        shopPanel.SetActive(true);
        UpdateCoinDisplay();
        LoadShopItems();
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
    }

    private void LoadShopItems()
    {
        foreach (Transform child in shopItemContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (ItemData item in shopItems)
        {
            CreateShopItem(item);
        }
    }

    private void CreateShopItem(ItemData itemData)
    {
        GameObject itemObj = Instantiate(shopItemPrefab, shopItemContainer);
        ShopItemSlot shopItemSlot = itemObj.GetComponent<ShopItemSlot>();
        
        if (shopItemSlot != null)
        {
            shopItemSlot.Setup(itemData);
        }
    }

    public void UpdateCoinDisplay()
    {
        if (coinDisplayText != null && GameManager.Instance != null)
        {
            coinDisplayText.text = $"{GameManager.Instance.coinCount}";
        }
    }

    public bool TryPurchase(ItemData itemData)
    {
        if (GameManager.Instance.coinCount >= itemData.price)
        {
            GameManager.Instance.changeCoinCount(-itemData.price);
            InventoryManager.Instance.AddItem(itemData, 1);
            UpdateCoinDisplay();
            return true;
        }
        else
        {
            return false;
        }
    }
}
