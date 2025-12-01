using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FinalEndButtonFunction : PlotButtonFunction
{
    [SerializeField]public List<string> texts = new List<string>();
    [SerializeField] public List<string> acceptTexts = new List<string>();
    [SerializeField] public List<string> rejectTexts = new List<string>();
    public Text wordsUnder;
    public Sprite acceptSprite;
    public Sprite rejectSprite;
    public GameObject coverButton;
    public GameObject acceptButton;
    public GameObject rejectButton;
    public SpriteRenderer backgroundSpriteRenderer;
    public String nowSceneName;
    private bool isChanged = false;
        
    public override void OnClicked()
    {
        if (timesOfClick < texts.Count)
        {
            wordsUnder.text = texts[timesOfClick];
        }
        timesOfClick++;
        if (timesOfClick >= texts.Count)
        {
            if (!isChanged)
            {
                timesOfClick = 0;
                coverButton.gameObject.SetActive(false);
                acceptButton.SetActive(true);
                rejectButton.SetActive(true);
            }
            else
            {
                TransitionManager.instance.StartTransition(nowSceneName, "Menu", false, false);
            }
        }
    }
    public void AcceptClicked()
    {
        acceptButton.SetActive(false);
        rejectButton.SetActive(false);
        texts = new List<string>(acceptTexts);
        wordsUnder.text = texts[0];
        timesOfClick++;
        StartCoroutine(FadeSprite(acceptSprite));
        coverButton.SetActive(true);
        isChanged = true;
    }
    public void RejectClicked()
    {
        acceptButton.SetActive(false);
        rejectButton.SetActive(false);
        texts = new List<string>(rejectTexts);
        wordsUnder.text = texts[0];
        timesOfClick++;
        StartCoroutine(FadeSprite(rejectSprite));
        coverButton.SetActive(true);
        OnClicked();
        isChanged = true;
    }
    private IEnumerator FadeSprite(Sprite targetSprite)
    {
        wordsUnder.color=new Color(wordsUnder.color.r, wordsUnder.color.g, wordsUnder.color.b, 0f);
        float duration = 1f;
        float elapsedTime = 0f;
        Color startColor = backgroundSpriteRenderer.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);
        while (elapsedTime < duration)
        {
            backgroundSpriteRenderer.color = Color.Lerp(startColor, endColor, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        backgroundSpriteRenderer.sprite = targetSprite;
        startColor = new Color(startColor.r, startColor.g, startColor.b, 0f);
        endColor = new Color(startColor.r, startColor.g, startColor.b, 1f);
        elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            backgroundSpriteRenderer.color = Color.Lerp(startColor, endColor, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        backgroundSpriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, 1f);
        wordsUnder.color=new Color(wordsUnder.color.r, wordsUnder.color.g, wordsUnder.color.b, 1f);
    }
}
