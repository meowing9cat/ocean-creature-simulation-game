using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Radio : Interactable
{
    public RadioTextSO radioTextSO;
    public int fallPercentage = 50;
    public bool isShowing = false;

    public override void Interact()
    {
        if (!isShowing)
        {
            string radioText;
            bool isChecked = false;
            while (true)
            {
                int random1 = Random.Range(0, 100);
                if (!isChecked && random1 < fallPercentage)
                {
                    radioText = radioTextSO.radioTexts[0].text;
                    break;
                }
                isChecked = true;
                int random2 = Random.Range(0, radioTextSO.radioTexts.Count);
                if (GameDataManager.instance.date >= radioTextSO.radioTexts[random2].dateMin
                    && GameDataManager.instance.date <= radioTextSO.radioTexts[random2].dateMax)
                {
                    radioText = radioTextSO.radioTexts[random2].text;
                    break;
                }
            }
            isShowing = true;
            EventHandler.CallShowPopupDialogueEvent(radioText, null);
        }
        else
        {
            isShowing = false;
            EventHandler.CallHidePopupAddsEvent();
        }
    }
}
