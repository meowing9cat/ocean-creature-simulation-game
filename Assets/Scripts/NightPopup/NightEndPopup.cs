using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class NightEndPopup : MonoBehaviour
{
    public List<Sprite> nightEndSprites;
    public List<String> nightEndTexts;
    private void Awake()
    {
        int index = Random.Range(0, nightEndSprites.Count);
        EventHandler.CallShowPopupDialogueEvent(nightEndTexts[index], nightEndSprites[index]);
        GameDataManager.instance.money += PersistentManager.instance.tempMoneyChange;
        GameDataManager.instance.figureSize += PersistentManager.instance.tempFigureSizeChange;
        GameDataManager.instance.temperatureTendency += PersistentManager.instance.tempTemperatureTendencyChange;
        PersistentManager.instance.tempMoneyChange = 0;
        PersistentManager.instance.tempFigureSizeChange = 0;
        PersistentManager.instance.tempTemperatureTendencyChange = 0;
        EventHandler.CallDateChangedEvent();
        EventHandler.CallDataChangedEvent();
        GameDataManager.instance.OnInvolve();
    }
}
