using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ArrangementChoice : MonoBehaviour
{
    public ArrangementDescriptionSO arrangementDescriptionSO;
    public int chosenArrangementIndex;
    public Text arrangementDescriptionText;
    
    private void OnEnable()
    {
        EventHandler.SelectArrangementEvent += OnSelectArrangementEvent;
    }
    private void OnDisable()
    {
        EventHandler.SelectArrangementEvent -= OnSelectArrangementEvent;
    }
    private void OnSelectArrangementEvent(int newIndex)
    {
        chosenArrangementIndex = newIndex;
        UpdateArrangementDescription();
    }
    private void UpdateArrangementDescription()
    {
        arrangementDescriptionText.text =
            "当前选中：" + arrangementDescriptionSO.data[chosenArrangementIndex].arrangementName;
    }
}
