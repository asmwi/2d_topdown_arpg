using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDeathState : IState
{
    player Player;
    public PlayerDeathState(player player)
    {
        this.Player = player;
    }
    public void OnEnter()
    {
        Player.anim.SetBool("isDead", Player.isdie);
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
