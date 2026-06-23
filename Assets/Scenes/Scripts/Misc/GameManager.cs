using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public int coinCount { get; private set; }//金币数量
    public GameObject UIshowText;
    public float PlayerCurHealth { get; set; }
    public float PlayerCurMP { get; set; }
    public List<InventoryItem> inventoryItems = new List<InventoryItem>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }
    //public void AddCoin(int value)
    //{
    //   coinCount += value;
    //    UICoinTxt.UpdateCoinCount(coinCount);
    //}
    //public void RemoveCoin(int value)
    //{
    //    coinCount -= value;
    //    UICoinTxt.UpdateCoinCount(coinCount);
    //}
    public void changeCoinCount(int coinAmount)
    {
        coinCount += coinAmount;
        if (coinCount < 0)
        {
            coinCount = 0;
        }
        UICoinTxt.UpdateCoinCount(coinCount);
    }
    public void ShowText(string text, Vector2 pos, Color color)
    {
        Vector2 screenPos = Camera.main.WorldToScreenPoint(pos);
        GameObject txt = Instantiate(UIshowText, screenPos, Quaternion.identity);
        txt.transform.SetParent(GameObject.Find("HUD").transform);
        txt.GetComponent<UIShowTxt>().setText(text, color);

    }
    //保存数据
    public void SaveData()
    {
        PlayerCurHealth = player.Instance.currentHealth;
        PlayerCurMP = player.Instance.currentMp;
        inventoryItems = UIManager.Instance.inventoryManager.GetInventoryItems();
    }
    //加载数据
    public void LoadData()
    {
        player.Instance.currentHealth = PlayerCurHealth;
        player.Instance.currentMp = PlayerCurMP;
        UIManager.Instance.inventoryManager.SetInventoryItems(inventoryItems);
        UICoinTxt.UpdateCoinCount(coinCount);
    }
}
