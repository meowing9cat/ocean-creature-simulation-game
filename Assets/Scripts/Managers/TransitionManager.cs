using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager instance;
    public CanvasGroup fadeCanvasGroup;
    public GeneralPopUpSO generalPopUpSO;
    public float transitionDuration = 0.5f;
    private bool isFading;
    public bool isTransitioning;

    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        StartTransition(string.Empty,"Menu",false,false);
    }
    public void StartTransition(string fromSceneName, string toSceneName, bool isFromPopup, bool isToPopup)
    {
        if (!isFading)
        {
            StartCoroutine(StartTransitionCoroutine(fromSceneName, toSceneName, isFromPopup, isToPopup));
            return;
        }
        if(GameDataManager.instance.isEnd)
        {
            StartCoroutine(WaitToStartTransition(fromSceneName, toSceneName, isFromPopup, isToPopup));
        }
    }
    private IEnumerator WaitToStartTransition(string fromSceneName, string toSceneName, bool isFromPopup, bool isToPopup)
    {
        while (isTransitioning) yield return null;
        yield return StartTransitionCoroutine(fromSceneName, toSceneName, isFromPopup, isToPopup);
    }
    private IEnumerator StartTransitionCoroutine(string fromSceneName, string toSceneName, bool isFromPopup, bool isToPopup)
    {
        isTransitioning = true;
        //如果传入参数是string.Empty 说明不需要对它操作
        if (!isFromPopup && !isToPopup)//在加载和卸载浮窗场景时不调用Fade方法
        {
            if (fromSceneName == "Main")
            {
                EventHandler.CallLeaveMainSceneEvent();
            }
            yield return Fade(1f);
        }
        else if (isFromPopup)
        {
            CanvasGroup popupCanvasGroup= GameObject.FindGameObjectWithTag("Popup")?.GetComponent<CanvasGroup>();
            yield return ChangeAlphaGradually(popupCanvasGroup, 0f);
            if (!isToPopup)
            {
                yield return Fade(1f);
            }
        }
        if (fromSceneName != string.Empty)
        {
            yield return SceneManager.UnloadSceneAsync(fromSceneName);
        }
        
        if (toSceneName != string.Empty)
        {
            yield return SceneManager.LoadSceneAsync(toSceneName, LoadSceneMode.Additive);
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(toSceneName));//active的总是最新加载的场景
            //由于逻辑不好处理，如果是empty也就是popupManager卸载最后一个弹窗，将在它自己的代码里面设置
            if (toSceneName == "Main")
            {
                EventHandler.CallArrivedAtMainSceneEvent();
                SceneManager.SetActiveScene(SceneManager.GetSceneByName("Main"));
            }
        }
        if (!isFromPopup && !isToPopup)
        {
            yield return Fade(0f);
        }
        else if (isFromPopup && !isToPopup)
        {
            yield return Fade(0f);
        }
        else if (isToPopup)//加载的浮窗一开始看不见，需要提高不透明度
        {
            CanvasGroup popupCanvasGroup = GameObject.FindGameObjectWithTag("Popup").GetComponent<CanvasGroup>();
            yield return ChangeAlphaGradually(popupCanvasGroup, 1f);
        }
        isTransitioning = false;
    }

    private IEnumerator Fade(float targetAlpha)
    {
        fadeCanvasGroup.alpha = 1 - targetAlpha;
        isFading = true;
        fadeCanvasGroup.blocksRaycasts = true;//在场景转换时不能点击，用画布遮盖
        float speed = Mathf.Abs(targetAlpha - fadeCanvasGroup.alpha) / transitionDuration;
        while (!Mathf.Approximately(targetAlpha, fadeCanvasGroup.alpha))
        {
            fadeCanvasGroup.alpha = Mathf.MoveTowards(fadeCanvasGroup.alpha, targetAlpha, speed * Time.deltaTime);
            yield return null;
        }
        isFading = false;
        fadeCanvasGroup.blocksRaycasts = false;
    }
    //这两个方法很像，应该可以合并，但是懒得做了 ↑ ↓
    private IEnumerator ChangeAlphaGradually(CanvasGroup popupCanvasGroup, float targetAlpha)
    {
        if (popupCanvasGroup != null)
        {
            popupCanvasGroup.alpha = 1 - targetAlpha;
            isFading = true; //和Fade方法不会同时发生，意义相近，可以使用这个变量
            popupCanvasGroup.blocksRaycasts = false; //正在变化的浮窗不能点击
            float speed = Mathf.Abs(targetAlpha - popupCanvasGroup.alpha) / transitionDuration;
            while (!Mathf.Approximately(targetAlpha, popupCanvasGroup.alpha))
            {
                popupCanvasGroup.alpha = Mathf.MoveTowards(popupCanvasGroup.alpha, targetAlpha, speed * Time.deltaTime);
                yield return null;
            }
            isFading = false;
            popupCanvasGroup.blocksRaycasts = true;
        }
    }
}
