using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

public class PopupAdds : MonoBehaviour
{
    public CanvasGroup dialogueCanvasGroup;
    public Text dialogueText;
    public Image image;
    public float fadeDuration = 0.1f;

    private void OnEnable()
    {
        EventHandler.ShowPopupDialogueEvent += ChangeDialogueText;
        EventHandler.ShowPopupDialogueEvent += ShowDialogue;
        EventHandler.ShowPopupDialogueEvent += ChangeImage;
        EventHandler.HidePopupAddsEvent += HideDialogue;
    }
    private void OnDisable()
    {
        EventHandler.ShowPopupDialogueEvent -= ChangeDialogueText;
        EventHandler.ShowPopupDialogueEvent -= ShowDialogue;
        EventHandler.ShowPopupDialogueEvent -= ChangeImage;
        EventHandler.HidePopupAddsEvent -= HideDialogue;
    }
    private void ChangeImage(string arg0, Sprite newImage)
    {
        image.sprite = newImage; 
        image.SetNativeSize();
        if (newImage == null)
        {
            image.color = new Color(image.color.r, image.color.g, image.color.b, 0f);
        }
        else
        {
            image.color = new Color(image.color.r, image.color.g, image.color.b, 1f);
        }
    }
    private void ChangeDialogueText(string newText,Sprite arg0)
    {
        if (newText != null)
        {
            dialogueText.text = newText;
        }
    }
    private void ShowDialogue(string arg0, Sprite arg1)
    {
        StartCoroutine(FadeDialogue(1));
    }
    public void HideDialogue()
    {
        StartCoroutine(FadeDialogue(0));
    }
    private IEnumerator FadeDialogue(float targetAlpha)
    {
        float startAlpha = dialogueCanvasGroup.alpha;
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);
            dialogueCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            yield return null;
        }
        dialogueCanvasGroup.alpha = targetAlpha;
    }
}
