using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// µÐÈË¹¥»÷×´Ì¬
/// </summary>
public class EnemyAttackState :IState
{
    private Enemy enemy;
    private AnimatorStateInfo info;
    public EnemyAttackState(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        if (enemy.isattack)
        {
            enemy.animator.Play("Attack");//²¥·Å¹¥»÷¶¯»­
            enemy.isattack= false;
            enemy.attackcold();
        }
        
    }

    public void OnUpdate()
    {
        //µÐÈËÊÜÉËÇÐ»»ÊÜÉË×´Ì¬
        if (enemy.isHurt)
        {
            enemy.TransitionState(EnemyStateType.Hurt);
        }
        enemy.rb.velocity = Vector2.zero;//¹¥»÷½ûÖ¹ÒÆ¶¯
        //µÐÈË·­×ª
        float x=enemy.player.position.x-enemy.transform.position.x;
        if (x > 0)
        {
            enemy.sr.flipX= true;
        }
        else
        {
            enemy.sr.flipX= false;
        }
        info=enemy.animator.GetCurrentAnimatorStateInfo(0);
        if (info.normalizedTime >= 1f)
        {
            enemy.TransitionState(EnemyStateType.Idle);
        }
    }

    public void OnFixedUpdate()
    {
        
    }

   
    public void OnExit()
    {
        
    }

}
