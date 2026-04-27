using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// ×´Ì¬»ùÀà
/// </summary>
public abstract class BasePlayerState
{
    protected PlayerBoard pb;
    protected StateManager sm;

    public BasePlayerState(PlayerBoard pb, StateManager sm)
    {
        this.pb = pb;
        this.sm = sm;
    }

    public abstract void Enter();
    public abstract void Exit();

    public abstract void Move(InputAction.CallbackContext context);

    public abstract void Jump(InputAction.CallbackContext context   );
    public abstract void Attack(InputAction.CallbackContext context);

    public abstract void Update();
    public abstract void OutMove(InputAction.CallbackContext context);

    public abstract void Rotate(InputAction.CallbackContext context);
}
