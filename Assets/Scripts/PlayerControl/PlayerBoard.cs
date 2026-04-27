using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 玩家控制相关数据
/// </summary>
public class PlayerBoard : SingletonMono<PlayerBoard>
{
    public float zxSpeed = 2;
    public float ySpeed = 0;
    public Vector2 zxDirection;
    public float yAcceleration = -10;
    public CharacterController cc;
    public float mouseSensitivity = 150;
    public Animator animator;
    public bool isJumping;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }
}
