using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 敌人追击状态
/// </summary>
public class EnemyChaseState : IState
{
    private Enemy enemy;
    public EnemyChaseState(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        enemy.animator.Play("Walk");//播放走路动画
    }

    public void OnUpdate()
    {
        //敌人受伤切换受伤状态
        if (enemy.isHurt)
        {
            enemy.TransitionState(EnemyStateType.Hurt);
        }
        enemy.GetPlayerTransfrom();//获取玩家位置
        enemy.autopath();//路径的逻辑判断

        if (enemy.player != null)
        {
            if (enemy.roadpoints == null || enemy.roadpoints.Count <= 0) return;//路径为空
            //是否进入攻击范围内
            if (enemy.distance <= enemy.attackdistance)//进入切换攻击状态
            {
                enemy.TransitionState(EnemyStateType.Attack);
            }
            else//继续追击
            {
                Vector2 direction = (enemy.roadpoints[enemy.currentindex] - enemy.transform.position).normalized;
                enemy.MovementInput = direction;
            }
        }
        else
        {
            //追击范围外切换待机状态
            enemy.TransitionState(EnemyStateType.Idle);
        }
    }

    public void OnFixedUpdate()
    {
        enemy.move();
    }

    public void OnExit()
    {

    }
}
    
   
