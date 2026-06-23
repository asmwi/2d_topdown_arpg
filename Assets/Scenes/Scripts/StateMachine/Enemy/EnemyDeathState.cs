using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// µĞÈËËÀÍö×´Ì¬
/// </summary>
public class EnemyDeathState : IState
{
    private Enemy enemy;
    public EnemyDeathState(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        enemy.animator.Play("Death");
        enemy.rb.velocity = Vector2.zero;//ËÀÍöÊ±½ûÖ¹ÒÆ¶¯
        enemy.EnemyColider.enabled= false;//½ûÓÃµĞÈËÅö×²Ìå
    }
    public void OnUpdate()
    {

    }
    public void OnFixedUpdate()
    {

    }

    public void OnExit()
    {
        
    }
    
}
