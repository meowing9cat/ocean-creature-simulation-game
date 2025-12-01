using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventHandler
{
    public static event Action StartNewGameEvent;
    public static void CallStartNewGameEvent()
    {
        StartNewGameEvent?.Invoke();
    }
    
    public static event Action ArrivedAtMainSceneEvent;
    public static void CallArrivedAtMainSceneEvent()
    {
        ArrivedAtMainSceneEvent?.Invoke();
    }
    
    public static event Action LeftMainSceneEvent;
    public static void CallLeaveMainSceneEvent()
    {
        LeftMainSceneEvent?.Invoke();
    }
    
    public static event Action<int> SelectArrangementEvent;
    public static void CallSelectArrangementEvent(int arrangementIndex)
    {
        SelectArrangementEvent?.Invoke(arrangementIndex);
    }
    
    public static event Action BeforeUnloadPopupEvent;
    public static void CallBeforeUnloadPopupEvent()
    {
        BeforeUnloadPopupEvent?.Invoke();
    }
    
    public static event Action DataChangedEvent;
    public static void CallDataChangedEvent()
    {
        DataChangedEvent?.Invoke();
    }

    public static event Action<string,Sprite> ShowPopupDialogueEvent;
    public static void CallShowPopupDialogueEvent(string newDialogue,Sprite newSprite)
    {
        ShowPopupDialogueEvent?.Invoke(newDialogue, newSprite);
    }
    
    public static event Action HidePopupAddsEvent;
    public static void CallHidePopupAddsEvent()
    {
        HidePopupAddsEvent?.Invoke();
    }

    public static event Action AddReportTimeEvent;
    public static void CallAddReportTimeEvent()
    {
        AddReportTimeEvent?.Invoke();
    }

    public static event Action AddWorkTimeEvent;
    public static void CallAddWorkTimeEvent()
    {
        AddWorkTimeEvent?.Invoke();
    }
    
    public static event Action DateChangedEvent;
    public static void CallDateChangedEvent()
    {
        DateChangedEvent?.Invoke();
    }

    public static event Action InvolveEvent;
    public static void CallInvolveEvent()
    {
        InvolveEvent?.Invoke();
    }

    public static event Action ChangeDayAndNightEvent;
    public static void CallChangeDayAndNightEvent()
    {
        ChangeDayAndNightEvent?.Invoke();
    }
    
    public static event Action ContinueGameEvent;
    public static void CallContinueGameEvent()
    {
        ContinueGameEvent?.Invoke();
    }
}
