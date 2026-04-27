using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeginsceneManager : MonoBehaviour
{
    private void Start()
    {
        MouseManager.Instance.Lock();
    }
}
