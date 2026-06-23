using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
/// <summary>
/// 敌人待机状态
/// </summary>
 

public class EnemyIdleState : IState
{
    private Enemy enemy;
    private float timer = 0f;
    //构造函数
    public EnemyIdleState(Enemy enemy)
    {
        this.enemy = enemy;
    }
    public void OnEnter()
    {
        enemy.animator.Play("Idle");
        enemy.rb.velocity = Vector2.zero;
    }
    public void OnUpdate()
    {
        //敌人受伤切换受伤状态
        if(enemy.isHurt)
        {
            enemy.TransitionState(EnemyStateType.Hurt);
        }
        enemy.GetPlayerTransfrom();//获取玩家位置
        if (enemy.player != null)
        {
            if (enemy.distance > enemy.attackdistance)//玩家与敌人距离大于攻击距离
            {
                enemy.TransitionState(EnemyStateType.Chase);
            }
            else if (enemy.distance <= enemy.attackdistance) //进入攻击状态
            {
                enemy.TransitionState(EnemyStateType.Attack);
            }
        }
        else//玩家为空，切换为巡逻
        {
            if (timer <= enemy.IdleDur)
            {
                timer += Time.deltaTime;
            }
            else
            {
                timer = 0f;
                enemy.TransitionState(EnemyStateType.Patrol);
            }
        }

    }
    public void OnFixedUpdate()
    {

    }
    public void OnExit()
    {
        
    }
    
   
}
