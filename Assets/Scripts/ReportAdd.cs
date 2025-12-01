using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReportAdd : MonoBehaviour
{
    private void Awake()
    {
        EventHandler.CallAddReportTimeEvent();
    }
}
