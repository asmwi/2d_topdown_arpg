using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[CreateAssetMenu (fileName ="Player Input")]
public class PlayerInput :ScriptableObject,Inputaction.IGameplayActions
{
    Inputaction inputActions;
    public event UnityAction<Vector2> onmove;//使用委托，触发不同函数
    public event UnityAction StopMove;
    public event UnityAction doge;
    public event UnityAction attack;
    public event UnityAction switchAttackMode;
    public event UnityAction summonFunnel;
    private void OnEnable()
    {
        inputActions = new Inputaction();
        //设置playerinput为回调函数的接受者
        inputActions.gameplay.SetCallbacks(this);
    }
    public void enablegameplay()
    {
        switchactionmap(inputActions.gameplay);
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        //switch (context.phase)

        //{
            
        //    case InputActionPhase.Started://按下
        //        Debug.Log("start");
        //        break;
        //    case InputActionPhase.Performed://一直按
        //        break;
        //    case InputActionPhase.Canceled://松开
        //        break;
        //}
        if(context.performed)
        {
            onmove?.Invoke(context.ReadValue<Vector2>());
        }
        if (context.canceled)
        {
            StopMove?.Invoke();
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
       if(context.started)
        {
            attack?.Invoke();
        }
    }

    public void OnDoge(InputAction.CallbackContext context)
    {
        if(context.started)
        {
            //Debug.Log("doge");
            doge?.Invoke();
        }
    }
    void switchactionmap(InputActionMap map)
    {
        inputActions.Disable();
        map.Enable();
    }
    public void OnSwitchAttackMode(InputAction.CallbackContext context)
    {
        if(context.started)
        {
            Debug.Log("切换攻击模式");
            switchAttackMode?.Invoke();
        }
    }
   
    //角色死亡禁用所有动作表
    public void DisableAllAction()
    {
        inputActions.Disable();
    }

    public void OnSummon(InputAction.CallbackContext context)
    {
        if(context.started)
        {
           summonFunnel?.Invoke();
        }
    }
}
