using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class EnemyPatrolState : IState
{
    private Enemy enemy;
    private Vector2 direction;
    private float stopTime=0f;
    private float stopThreshold = 3f;
    public EnemyPatrolState(Enemy enemy)
    {
        this.enemy = enemy;
    }
    public void OnEnter()
    {
        generatePatrolPoint();//随机生成巡逻点
        enemy.animator.Play("Walk");
    }

    public void OnUpdate()
    {
        //判断是否受伤
        if (enemy.isHurt)
        {
            enemy.TransitionState(EnemyStateType.Hurt);
        }
        //在巡逻时发现玩家，切换为追击状态
        enemy.GetPlayerTransfrom();//获取玩家位置
        if(enemy.player!=null)//玩家在敌人追击范围
        {
            enemy.TransitionState(EnemyStateType.Chase);
        }
        if(enemy.roadpoints==null||enemy.roadpoints.Count<=0)
        {
            generatePatrolPoint();
        }
        else
        {
            if (Vector2.Distance(enemy.transform.position, enemy.roadpoints[enemy.currentindex]) <= 0.1f)//敌人到达巡逻点
            {
                enemy.currentindex++;
                if (enemy.currentindex >= enemy.roadpoints.Count)//敌人到达最后一个巡逻点
                {
                    enemy.TransitionState(EnemyStateType.Idle);
                }
                else
                {
                    direction = (enemy.roadpoints[enemy.currentindex]-enemy.transform.position).normalized;
                    enemy.MovementInput = direction;
                }
            }
            else//敌人与敌人在寻路时碰撞
            {
                if (enemy.rb.velocity.magnitude < enemy.currentspeed && enemy.currentindex < enemy.roadpoints.Count)//敌人速度小于默认速度且敌人未到终点
                {
                    if (enemy.rb.velocity.magnitude<=enemy.currentspeed-0.1f)
                    {
                        if (enemy.rb.velocity.magnitude <= 0.1f)
                        {
                            direction = (enemy.roadpoints[enemy.currentindex] - enemy.transform.position).normalized;
                            enemy.MovementInput = direction;
                        }
                        stopTime += Time.deltaTime;
                    }
                   
                }
            }
            if (stopTime >= stopThreshold)
            {
                enemy.TransitionState(EnemyStateType.Idle);
                stopTime = 0f;
            }
        }
    }

    public void OnFixedUpdate()
    {
        enemy.move();
    }

    
    public void OnExit()
    {

    }
    //获得随机目标巡逻点
    public void generatePatrolPoint()
    {
       
        while (true)
        {
            int i = Random.Range(0, enemy.patrolPoints.Length);
            if (enemy.targetPointIndex != i)
            {
                enemy.targetPointIndex = i;
                break;
            }

        }
        //将巡逻点给自动生成路径方法
        enemy.generateroad(enemy.patrolPoints[enemy.targetPointIndex].position);
    }
    
    
}
