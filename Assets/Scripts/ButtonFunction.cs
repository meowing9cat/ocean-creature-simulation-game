using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonFunction : MonoBehaviour
{
    public void StartNewGame()
    {
        TransitionManager.instance.StartTransition("Menu", "StartPlot", false, false);
        EventHandler.CallStartNewGameEvent();
    }
    public void ContinueGame()
    {
        TransitionManager.instance.StartTransition("Menu", "Main", false, false);
        EventHandler.CallContinueGameEvent();
    }
    public void ExitGame()
    {
        Application.Quit();
    }
}
