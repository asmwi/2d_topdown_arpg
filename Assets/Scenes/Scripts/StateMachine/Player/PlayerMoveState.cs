using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveState : IState
{
    player Player;
    public PlayerMoveState(player player)
    {
        this.Player = player;
    }

    public void OnEnter()
    {
        
    }
    public void OnUpdate()
    {
        Player.anim.SetFloat("speed", Player.rb.velocity.magnitude);
        if(Player.ishurt)
        {
            Player.TransitionState(PlayerStateType.Hurt);
        }
        //´ý»ú
        if (Player.rb.velocity.magnitude < 0.01f)
        {
            Player.TransitionState(PlayerStateType.Idle);
        }
        if (Player.isdoge)
        {
            Player.TransitionState(PlayerStateType.Dodge);
        }
        if (Player.isattack)
        {
            Player.TransitionState(PlayerStateType.MeeleAttack);
        }
    }
    public void OnFixedUpdate()
    {
        Player.move();
    }
    public void OnExit()
    {
        
    }

   

    
}
