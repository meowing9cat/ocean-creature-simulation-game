using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Biology : Interactable
{
    public BiologyInformationSO biologyInformationSO;
    public float lastingTime = 2f;
    private SpriteRenderer biologyImage;

    private void Awake()
    {
        biologyImage = this.gameObject.GetComponent<SpriteRenderer>();
        OnInvolveEvent();
    }
    private void OnEnable()
    {
        EventHandler.InvolveEvent += OnInvolveEvent;
    }
    private void OnDisable()
    {
        EventHandler.InvolveEvent -= OnInvolveEvent;
    }
    private void OnInvolveEvent()
    {
        biologyImage.sprite = biologyInformationSO.biologyInformations[GameDataManager.instance.indexOfMarineLife]
            .commonSprite;
    }
    public override void Interact()//我问了AI，她说这样不会影响主线程
    {
        // 先将图片设置为点击后的图片
        biologyImage.sprite = biologyInformationSO.biologyInformations[GameDataManager.instance.indexOfMarineLife].clickedSprite;
        // 调用 Invoke 方法，在 lastingTime 秒后执行 ResetSprite 方法
        Invoke("ResetSprite", lastingTime);
    }
    private void ResetSprite()
    {
        // 将图片恢复为普通状态的图片
        biologyImage.sprite = biologyInformationSO.biologyInformations[GameDataManager.instance.indexOfMarineLife].commonSprite;
    }
}
