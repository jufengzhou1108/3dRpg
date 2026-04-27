using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Íæ¼Ò¿ØÖÆ½Å±¾
/// </summary>
public class PlayerController : MonoBehaviour
{
    private PlayerInput playerInput;
    private StateManager stateMgr;
    
    private void Awake()
    {
        playerInput = new();
        stateMgr = new(GetComponent<CharacterController>(),GetComponent<PlayerBoard>());
    }

    private void OnEnable()
    {
        playerInput.Player.Enable();
        playerInput.Player.Move.performed += Move;
        playerInput.Player.Jump.performed += Jump;
        playerInput.Player.Attack.performed += Attack; 
        playerInput.Player.Move.canceled += OutMove;
        playerInput.Player.Rotate.performed += Rotate;

    }

    private void Update()
    {
        stateMgr.Update();
    }

    private void OnDisable()
    {
        playerInput.Player.Disable();
        playerInput.Player.Move.performed -= Move;
        playerInput.Player.Jump.performed -= Jump;
        playerInput.Player.Attack.performed -= Attack;
        playerInput.Player.Move.canceled -= OutMove;
        playerInput.Player.Rotate.performed -= Rotate;
    }

    private void OutMove(InputAction.CallbackContext context)
    {
        stateMgr.OutMove(context);
    }

    private void Move(InputAction.CallbackContext context)
    {
        stateMgr.Move(context);

    }
    private void Jump(InputAction.CallbackContext context)
    {
        stateMgr.Jump(context);
    }
    private void Attack(InputAction.CallbackContext context)
    {
        stateMgr.Attack(context);
    }

    private void Rotate(InputAction.CallbackContext context)
    {
        stateMgr.Rotate(context);
    }
}
