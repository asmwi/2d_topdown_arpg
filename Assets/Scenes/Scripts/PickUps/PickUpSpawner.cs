using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpSpawner : MonoBehaviour
{
    public  PropPrefab[] PropPrefabs;//掉落物品预制体数组
    /// <summary>
    /// 掉落物品生成
    /// </summary>
    public void dropItems()
    {
        foreach(var PropPrefab in PropPrefabs)
        {
            if (Random.Range(0f, 100f) <= PropPrefab.dropRate)
            {
                Instantiate(PropPrefab.prefab, transform.position, Quaternion.identity);
            }
        }
        
    }
}
[System.Serializable]
public class PropPrefab
{
    public GameObject prefab;//道具预制体
    [Range(0f,100f)]public float dropRate;//掉落概率
}
