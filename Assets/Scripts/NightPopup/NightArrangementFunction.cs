using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NightArrangementFunction : MonoBehaviour
{
    public GeneralPopUpSO generalPopUpSO;
    public ToggleGroup toggleGroup;
    public string nightResultPopup;
    public Text containerSize;

    private void Awake()
    {
        if (containerSize != null)
        {
            int figureSize = GameDataManager.instance.figureSize;
            if (figureSize <= 30)
            {
                containerSize.text = "培养箱：小型 资金1";
                PersistentManager.instance.tempMoneyChange += -1;
            }
            else if (figureSize <= 70)
            {
                containerSize.text = "培养箱：中型 资金2";
                PersistentManager.instance.tempMoneyChange += -2;
            }
            else
            {
                containerSize.text = "培养箱：大型 资金3";
                PersistentManager.instance.tempMoneyChange += -3;
            }
        }
    }
    private void OnEnable()
    {
        EventHandler.BeforeUnloadPopupEvent += OnNightStartEvent;
    }
    private void OnDisable()
    {
        EventHandler.BeforeUnloadPopupEvent -= OnNightStartEvent;
    }
    private GameObject GetSelectedToggle()
    {
        if(this.containerSize == null)
        {
            foreach (Toggle toggle in toggleGroup.ActiveToggles())
            {
                return toggle.gameObject;
            }
        }
        return null;
    }
    private void OnNightStartEvent()
    {
        if (PopupManager.instance.popups.Count == 0)
        {
            PopupManager.instance.AddPopup(generalPopUpSO.nightResultPopup);
        }
        if (containerSize == null)
        {
            ToggleFunction toggleFunction = GetSelectedToggle().GetComponent<ToggleFunction>();
            PersistentManager.instance.tempFigureSizeChange += toggleFunction.figureSizeChange;
            PersistentManager.instance.tempTemperatureTendencyChange += toggleFunction.temperatureTendencyChange;
            PersistentManager.instance.tempMoneyChange += toggleFunction.moneyChange;
        }
    }
}
