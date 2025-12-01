using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CommonPlotButtonFunction : PlotButtonFunction
{
    public GeneralPopUpSO generalPopUpSO;
    public string nowSceneName;
    public string toSceneName;
    public Image buttonImage;
    public GameObject textObject;
    public float fadeDuration = 0.5f;
    public bool isStart;
    public bool isFinalEnd;

    private void Start()
    {
        if (!isStart)
        {
            isFinalEnd=GameDataManager.instance.isFinalEnd;
            GameDataManager.instance.PrepareDataForNewGame();
            EventHandler.CallLeaveMainSceneEvent();
        }
    }
    public override void OnClicked()
    {
        if (timesOfClick == 0)
        {
            StartCoroutine(FadeOutImage());
            textObject.SetActive(false);
        }
        else
        {
            if (!isFinalEnd)
            {
                TransitionManager.instance.StartTransition(nowSceneName,toSceneName,false,false);
            }
            else
            {
                GameDataManager.instance.isFinalEnd = false;
                TransitionManager.instance.StartTransition(nowSceneName,generalPopUpSO.finalEndScene,false,false);
            }
        }
        timesOfClick++;
    }
    private IEnumerator FadeOutImage()//感谢ai，她完成这些局部的但是我不熟悉的功能总是特别好！
    {
        float elapsedTime = 0f;
        Color startColor = buttonImage.color;
        Color targetColor = new Color(startColor.r, startColor.g, startColor.b, 0);
        while (elapsedTime < fadeDuration)
        {
            buttonImage.color = Color.Lerp(startColor, targetColor, elapsedTime / fadeDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        buttonImage.color = targetColor;
    }
}
