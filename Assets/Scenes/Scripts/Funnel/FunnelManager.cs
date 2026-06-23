using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
[RequireComponent(typeof(player))]
public class FunnelManager : MonoBehaviour
{
    private List<GameObject> funnelList = new List<GameObject>();
    private player playerScript;
    [Header("浮游炮设置")]
    public GameObject funnelPrefab;
    public int funnelMaxCount = 3;//同时召唤的最大浮游炮数量
    public float summonMPCost = 10f;//召唤浮游炮的蓝量消耗
    public float funnelAttackDamage = 10f;//浮游炮的攻击伤害
    public LayerMask enemyLayer;//浮游炮的敌人层
    private void Awake()
    {
        playerScript = GetComponent<player>();
    }
    public void summonFunnel()
    {
        if (!playerScript.TryUseMp(summonMPCost))
        {
            return;
        }
        if (funnelList.Count >= funnelMaxCount)
        {
            return;
        }
        
        float angleRange = 90f;
        float minAngle = -angleRange / 2f;
        float angle = minAngle + (funnelList.Count * (angleRange / funnelMaxCount));
        Vector3 relativeOffset = new Vector3(0, 0.5f, 0) + new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), Mathf.Cos(angle * Mathf.Deg2Rad), 0) * 2f;
        Vector3 spawnPos = playerScript.transform.position + relativeOffset;
        
        GameObject funnel = Instantiate(funnelPrefab, spawnPos, Quaternion.identity);
        funnelList.Add(funnel);
        
        Funnel funnelScript = funnel.GetComponent<Funnel>();
        if (funnelScript != null)
        {
            funnelScript.SetUp(this, funnelAttackDamage, enemyLayer, relativeOffset);
        }
    }
    public List<GameObject> GetFunnelList()
    {
        return funnelList;
    }
}
