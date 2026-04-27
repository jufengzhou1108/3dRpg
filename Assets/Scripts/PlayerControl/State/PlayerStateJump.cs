using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Íæ¼Ò¿ÕÖÐ×´Ì¬
/// </summary>
public class PlayerStateJump : BasePlayerState
{
    public PlayerStateJump(PlayerBoard pb, StateManager sm) : base(pb, sm)
    {
    }

    public override void Attack(InputAction.CallbackContext context)
    {
        
    }

    public override void Enter()
    {
        pb.isJumping = true;
        pb.animator.SetBool("isJump", true);
    }

    public override void Exit()
    {

    }

    public override void Jump(InputAction.CallbackContext context)
    {
        
    }

    public override void Move(InputAction.CallbackContext context)
    {
        Vector2 zxDir = context.ReadValue<Vector2>();

        pb.zxDirection = zxDir;
    }

    public override void OutMove(InputAction.CallbackContext context)
    {
        pb.zxDirection = default;
    }

    public override void Rotate(InputAction.CallbackContext context)
    {
        float deltaTime = Time.deltaTime;

        Vector2 delta = context.ReadValue<Vector2>();
        Quaternion aimQua = Quaternion.AngleAxis(pb.mouseSensitivity * delta.x * deltaTime,Vector3.up);

        pb.transform.rotation *= aimQua;
    }

    public override void Update()
    {
        float deltaTime = Time.deltaTime;
        Vector3 moveVector;
        moveVector.x = pb.zxDirection.x*pb.zxSpeed * deltaTime;
        moveVector.z = pb.zxDirection.y*pb.zxSpeed * deltaTime;

        pb.ySpeed += pb.yAcceleration* deltaTime;
        moveVector.y = pb.ySpeed * deltaTime;

        moveVector = pb.transform.TransformDirection(moveVector);

        pb.cc.Move(moveVector);

        if (pb.cc.isGrounded)
        {
            sm.SwitchState<PlayerStateOnGround>();
        }
    }
}
