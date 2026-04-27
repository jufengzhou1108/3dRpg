using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 状态管理器
/// </summary>
public class StateManager
{
    private PlayerBoard pb;
    private Type currentState;
    private Dictionary<Type, BasePlayerState> stateDic = new();

    public StateManager(CharacterController cc, PlayerBoard pb)
    {
        this.pb = pb;
        stateDic.Add(typeof(PlayerStateJump), new PlayerStateJump(pb,this));
        stateDic.Add(typeof(PlayerStateOnGround), new PlayerStateOnGround(pb,this));
        currentState = typeof(PlayerStateOnGround);

        Tools.Log("当前状态为地面");
    }

    public void Attack(InputAction.CallbackContext context)
    {
        stateDic[currentState].Attack(context);
    }

    public  void Jump(InputAction.CallbackContext context)
    {
        stateDic[currentState].Jump(context);
    }

    public  void Move(InputAction.CallbackContext context)
    {
        stateDic[currentState].Move(context);
    }

    public  void Update()
    {
        stateDic[currentState].Update();
    }

    public void OutMove(InputAction.CallbackContext context)
    {
        stateDic[currentState].OutMove(context);
    }

    public void Rotate(InputAction.CallbackContext context)
    {
        stateDic[currentState].Rotate(context);
    }

    public void SwitchState<T>()
    {
        //不能切换到同一状态
        if (typeof(T) == currentState)
        {
            return;
        }

        //退出当前状态，进入新状态
        stateDic[currentState].Exit();
        stateDic[typeof(T)].Enter();
        currentState = typeof(T);
        Tools.Log($"当前状态为{typeof(T)}");
    }
}
