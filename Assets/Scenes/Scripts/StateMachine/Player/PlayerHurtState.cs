using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHurtState : IState
{
    player Player;
    private AnimatorStateInfo info;
    public PlayerHurtState(player player)
    {
        this.Player = player;
    }
    public void OnEnter()
    {
        Player.anim.SetTrigger("hurt");
    }

    public void OnUpdate()
    {
        info = Player.anim.GetCurrentAnimatorStateInfo(0);
        if (info.normalizedTime >= 0.95f)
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
       Player.ishurt=false;
    }

  

    
}
