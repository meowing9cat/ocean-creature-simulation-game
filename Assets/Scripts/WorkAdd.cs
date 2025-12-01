using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorkAdd : MonoBehaviour
{
    private void Awake()
    {
        EventHandler.CallAddWorkTimeEvent();
    }
}
