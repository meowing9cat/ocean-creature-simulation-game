using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DateManager : MonoBehaviour
{
    public DateManager instance;

    private void Awake()
    {
        instance = this;
    }
    private void OnEnable()
    {
        EventHandler.DateChangedEvent += OnDateChangedEvent;
    }
    private void OnDisable()
    {
        EventHandler.DateChangedEvent -= OnDateChangedEvent;
    }
    private void OnDateChangedEvent()
    {
        GameDataManager.instance.date++;
        EventHandler.CallDataChangedEvent();
    }
}
