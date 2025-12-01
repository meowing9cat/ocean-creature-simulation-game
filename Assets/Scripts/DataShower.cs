using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DataShower : MonoBehaviour
{
    public Text figureSizeText;
    public Text temperatureTendencyText;
    public Text complexityTendencyText;
    public Text huntTendencyText;
    public Text moneyText;
    private int figureSize;
    private int temperatureTendency;
    private int complexityTendency;
    private int huntTendency;
    private int money;

    private void Start()
    {
        OnDataChangedEvent();
    }
    private void OnEnable()
    {
        EventHandler.DataChangedEvent += OnDataChangedEvent;
    }
    private void OnDisable()
    {
        EventHandler.DataChangedEvent -= OnDataChangedEvent;
    }
    private void OnDataChangedEvent()
    {
        figureSize = GameDataManager.instance.figureSize;
        temperatureTendency = GameDataManager.instance.temperatureTendency;
        complexityTendency = GameDataManager.instance.complexityTendency;
        huntTendency = GameDataManager.instance.huntTendency;
        money =GameDataManager.instance.money;

        figureSizeText.text = "体型：" + figureSize;
        temperatureTendencyText.text = "温度偏好：" + temperatureTendency;
        complexityTendencyText.text="神经复杂度："+ complexityTendency;
        huntTendencyText.text="激进倾向："+ huntTendency;
        moneyText.text="资金："+ money;
    }
}
