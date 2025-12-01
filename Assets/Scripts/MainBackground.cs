using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MainBackground : MonoBehaviour
{
    public Sprite dayBackground;
    public Sprite nightBackground;
    private SpriteRenderer spriteRenderer;
    private bool isDay;

    private void Awake()
    {
        spriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = nightBackground;
        isDay = false;
    }
    private void OnEnable()
    {
        EventHandler.ChangeDayAndNightEvent += OnChangeDayAndNightEvent;
    }
    private void OnDisable()
    {
        EventHandler.ChangeDayAndNightEvent -= OnChangeDayAndNightEvent;
    }
    private void OnChangeDayAndNightEvent()
    {
        isDay = !isDay;
        if (isDay)
        {
            spriteRenderer.sprite = dayBackground;
        }
        else
        {
            spriteRenderer.sprite = nightBackground;
        }
    }
}
