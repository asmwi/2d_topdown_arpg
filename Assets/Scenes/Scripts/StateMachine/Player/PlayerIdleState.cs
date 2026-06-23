using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : IState
{
    player Player;
    public PlayerIdleState(player player)
    {
        this.Player = player;
    }
    public void OnEnter()
    {
        Player.anim.Play("p-idle");
    }
    public void OnUpdate()
    {
        Player.anim.SetFloat("speed", Player.rb.velocity.magnitude);
        
        if (Player.ishurt)
        {
            Player.TransitionState(PlayerStateType.Hurt);
        }
        if (Player.dir != Vector2.zero)
        {
            Player.TransitionState(PlayerStateType.Move);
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

    }

    public void OnExit()
    {

    }



}
