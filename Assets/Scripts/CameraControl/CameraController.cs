using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// Ïà»ú¿ØÖÆÆ÷
/// </summary>
public class CameraController:MonoBehaviour
{
    [SerializeField]
    private Transform aimTrans; 
    private Vector3 offestVector;

    public void LateUpdate()
    {
        if (aimTrans == null)
        {
            return;
        }

        Vector3 aimPoint = aimTrans.position;
        offestVector = aimTrans.TransformDirection(new Vector3(0, 1f, -4));

        transform.position = aimPoint+ offestVector;
        transform.LookAt(aimPoint);
    }
}
