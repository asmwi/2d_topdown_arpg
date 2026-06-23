using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class PickUp : MonoBehaviour
{
    public enum PickUpType
    {
        Coin,
        Healintpotion
    }
    [Header("道具类型")]
    [SerializeField]private PickUpType pickUpType;
    [SerializeField]private int value;
    private player player;
    [Header("上抛动画")]
    [SerializeField]private float throwHeight=1f;//上抛高度
    [SerializeField]private float throwDur=1f;//上抛持续时间
    [Header("拾取")]
    [SerializeField]private float pickUpDistance=3f;//拾取范围
    bool canPickUp = false;
    [SerializeField]private float movespeed=5f;//道具自动拾取移动速度
    private void Awake()
    {
        player = FindObjectOfType<player>();
    }
    private void Start()
    {
        ThrowItem();
    }
    private void Update()
    {
        if (canPickUp && Vector2.Distance(player.transform.position, transform.position) < pickUpDistance)
        {
            Vector2 dir=(player.transform.position-transform.position).normalized;
            transform.Translate(dir*Time.deltaTime*movespeed);
        }
    }
    private void ThrowItem()
    {
        transform.DOJump(transform.position, throwHeight, 1, throwDur).
            OnComplete(() =>
            {
                canPickUp = true;
            });
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        Debug.Log("PickUp Triggered");
        if (canPickUp&&collision.gameObject.GetComponent<player>())
        {
            CollectPickType();
        }
    }
    private void CollectPickType()
    {
        switch (pickUpType)
        {
            case PickUpType.Coin:
                HandleCoinPickUp();
                break;
            case PickUpType.Healintpotion:
                HandleHealinPotPickUp();
                break;
            
        }
        Destroy(gameObject);
    }
    private void HandleCoinPickUp()
    {
        //增加玩家金币数量
        GameManager.Instance.changeCoinCount(value);
        GameManager.Instance.ShowText("+"+ value, transform.position, Color.yellow);
    }
    private void HandleHealinPotPickUp()
    {
        //拾取药瓶后恢复玩家生命值
        player.RestoreHealth(value);
        GameManager.Instance.ShowText("+" + value, transform.position, Color.green);

    }
}
