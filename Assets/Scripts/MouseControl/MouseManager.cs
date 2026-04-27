using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseManager : SingletonAutoMono<MouseManager>
{
    public void Lock()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
