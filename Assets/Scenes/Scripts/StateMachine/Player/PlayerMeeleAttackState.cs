using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMeeleAttackState : IState
{
    player Player;
    public PlayerMeeleAttackState(player player)
    {
        this.Player = player;
    }
    public void OnEnter()
    {
        Player.anim.SetBool("isattack", Player.isattack);
    }
    public void OnUpdate()
    {
        if (Player.ishurt)
        {
            Player.TransitionState(PlayerStateType.Hurt);
        }
        if (Player.isattack==false)
        {
            Player.TransitionState(PlayerStateType.Idle);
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
