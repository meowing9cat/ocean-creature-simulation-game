using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PopupManager : MonoBehaviour
{
    public static PopupManager instance;
    public Queue<string> popups = new Queue<string>();
    public GeneralPopUpSO generalPopUpSO;
    public Button nextButton;
    public PopupAdds popupAdds;
    private bool isInvolving;
    private void Awake()
    {
        instance = this;
    }
    private void OnEnable()
    {
        EventHandler.ArrivedAtMainSceneEvent += OnArrivedAtMainSceneEvent;
        EventHandler.LeftMainSceneEvent += OnLeftMainSceneEvent;
    }
    private void OnDisable()
    {
        EventHandler.ArrivedAtMainSceneEvent -= OnArrivedAtMainSceneEvent;
        EventHandler.LeftMainSceneEvent -= OnLeftMainSceneEvent;
    }
    public void NextPopup()
    {
        while (popups.Count == 0)
        {
            if (GameDataManager.instance.isEnd)
            {
                EventHandler.CallHidePopupAddsEvent();
                TransitionManager.instance.StartTransition(SceneManager.GetActiveScene().name, string.Empty, true, false);
                if (GameDataManager.instance.figureSize <= 0)
                {
                    TransitionManager.instance.StartTransition("Main",generalPopUpSO.hungryEndScene,false,false);
                }
                else if (GameDataManager.instance.money <= 0)
                {
                    TransitionManager.instance.StartTransition("Main",generalPopUpSO.debtEndScene,false,false);
                }
                else
                {
                    TransitionManager.instance.StartTransition("Main",generalPopUpSO.normalEndScene,false,false);
                }
                return;
            }
            EventHandler.CallBeforeUnloadPopupEvent();
            if (popups.Count != 0)//如果呼叫事件后有新弹窗加入
            {
                break;
            }
            popupAdds.HideDialogue();
            TransitionManager.instance.StartTransition(SceneManager.GetActiveScene().name, string.Empty, true, false);
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("Main"));
            EventHandler.CallChangeDayAndNightEvent();
            GameDataManager.instance.isDay = !GameDataManager.instance.isDay;
            if (GameDataManager.instance.isDay)
            {
                popups.Enqueue(generalPopUpSO.arrangementPopup);
            }
            else
            {
                popups.Enqueue(generalPopUpSO.nightPopup);
                isInvolving = true;
            }
            //如果没有弹窗了，就不再显示，除非再按一次
            return;
        }
        EventHandler.CallHidePopupAddsEvent();
        string fromSceneName=SceneManager.GetActiveScene().name;
        if (fromSceneName.Equals("Main")) 
        {
            fromSceneName = string.Empty;//弹窗不能删除游戏场景
        }
        string toSceneName = popups.Dequeue();
        TransitionManager.instance.StartTransition(fromSceneName, toSceneName, fromSceneName!=string.Empty, true);
        if (isInvolving)
        {
            //加载晚上的第一个弹窗，此时还没有日期变化。晚上的弹窗全部结束了才变
            GameDataManager.instance.OnInvolve();
            EventHandler.CallInvolveEvent();
            isInvolving = false;
        }
    }
    private void OnArrivedAtMainSceneEvent()
    {
        nextButton.gameObject.SetActive(true);
        if (popups.Count == 0)
        {
            if (GameDataManager.instance.isDay)
            {
                popups.Enqueue(generalPopUpSO.arrangementPopup);
            }
            else
            {
                popups.Enqueue(generalPopUpSO.nightPopup);
            }
        }
    }
    private void OnLeftMainSceneEvent()
    {
        nextButton.gameObject.SetActive(false);
    }
    public void AddPopup(string popupName)
    {
        popups.Enqueue(popupName);
    }
}
/*
泛型 Queue<T> 类
Queue<T> 是一个泛型类，它提供了类型安全的队列实现，T 代表队列中元素的类型。
常用属性和方法
属性：
Count：获取 Queue<T> 中包含的元素数。
方法：
Enqueue(T item)：将对象添加到 Queue<T> 的结尾处。
Dequeue()：移除并返回位于 Queue<T> 开始处的对象。
Peek()：返回位于 Queue<T> 开始处的对象但不将其移除。
Contains(T item)：确定某元素是否在 Queue<T> 中。
Clear()：从 Queue<T> 中移除所有对象。
*/
