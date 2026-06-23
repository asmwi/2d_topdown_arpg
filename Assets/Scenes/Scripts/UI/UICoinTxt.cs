using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICoinTxt : MonoBehaviour
{
    private static Text coinCountTxt;
    private void Awake()
    {
        coinCountTxt = GetComponent<Text>();
    }
    public static void UpdateCoinCount(int count)
    {
        coinCountTxt.text=count.ToString();
    }
}
