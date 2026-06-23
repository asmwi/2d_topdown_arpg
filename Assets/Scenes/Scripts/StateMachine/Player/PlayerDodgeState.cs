using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDodgeState : IState
{
    player Player;
    private float doge_timer;
    public PlayerDodgeState(player player)
    {
        this.Player = player;
    }
    public void OnEnter()
    {

    }
    public void OnUpdate()
    {
        Player.anim.SetBool("isdoge", Player.isdoge);
        if (Player.isdoge == false)
        {
            Player.TransitionState(PlayerStateType.Idle);
        }
    }
    public void OnFixedUpdate()
    {
        Player.move();
        doge();
    }
    public void OnExit()
    {

    }
    //·­¹ö
    void doge()
    {
        if (!Player.iscold)
        {
            if (doge_timer <= Player.doge_dur)
            {
                Player.rb.AddForce(Player.dir * Player.doge_force, ForceMode2D.Impulse);

                doge_timer += Time.fixedDeltaTime;
            }
            else
            {
                Player.isdoge = false;
                Player.iscold = true;
                Player.dogecold();
                doge_timer = 0f;
                //Debug.Log("¿ªÊ¼");
            }
        }
    }
}
