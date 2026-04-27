using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 玩家在地面的状态
/// </summary>
public class PlayerStateOnGround : BasePlayerState
{
    public PlayerStateOnGround(PlayerBoard pb, StateManager sm) : base(pb, sm)
    {
    }

    public override void Attack(InputAction.CallbackContext context)
    {
        
    }

    public override void Enter()
    {
        pb.ySpeed = 0;
        pb.isJumping = false;
        pb.animator.SetBool("isJump", false);
    }

    public override void Exit()
    {
        
    }

    public override void Jump(InputAction.CallbackContext context)
    {
        pb.ySpeed += 10;
        sm.SwitchState<PlayerStateJump>();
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
        Quaternion aimQua = Quaternion.AngleAxis(pb.mouseSensitivity * delta.x * deltaTime, Vector3.up);

        pb.transform.rotation *= aimQua;
    }

    public override void Update()
    {
        //处理位移
        Vector3 moveVector = new Vector3(pb.zxDirection.x, 0, pb.zxDirection.y) * pb.zxSpeed * Time.deltaTime;
        moveVector = pb.transform.TransformDirection(moveVector);

        pb.cc.Move(moveVector);

        //处理动画
        pb.animator.SetFloat("ySpeed", pb.zxDirection.y);
        pb.animator.SetFloat("xSpeed", pb.zxDirection.x);

        if (Tools.isAir(pb.transform))
        {
            sm.SwitchState<PlayerStateJump>();
        }
    }
}
