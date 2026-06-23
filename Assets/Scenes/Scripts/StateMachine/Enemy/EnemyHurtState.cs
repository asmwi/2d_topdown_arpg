using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// µ–»À ‹…À◊¥Ã¨
/// </summary>
public class EnemyHurtState : IState
{
    private Enemy enemy;
    private Vector2 direction;
    private float timer;
    public EnemyHurtState(Enemy enemy)
    {
        this.enemy = enemy;
    }

    
    public void OnEnter()
    {
        enemy.animator.Play("Hurt");
    }
    public void OnUpdate()
    {
        if(enemy.isKnockBack)
        {
            if(enemy.player!=null)
            {
                direction=(enemy.transform.position - enemy.player.position).normalized;
            }
            else
            {
                Transform player = GameObject.FindWithTag("Player").transform;
                direction = (enemy.transform.position- player.position).normalized;
            }
        }
    }
    public void OnFixedUpdate()
    {
        if(timer<=enemy.KnockBackDur)
        {
            enemy.rb.AddForce(direction * enemy.KnockBackForce, ForceMode2D.Impulse);
            timer += Time.fixedDeltaTime;
        }
        else
        {
            timer= 0;
            enemy.isHurt= false;
            enemy.TransitionState(EnemyStateType.Idle);
        }
    }
    public void OnExit()
    {
        enemy.isHurt= false;
    }
   
   
}
