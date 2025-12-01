using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exit : Interactable
{
    public override void Interact()
    {
        EventHandler.CallHidePopupAddsEvent();
        EventHandler.CallLeaveMainSceneEvent();
        TransitionManager.instance.StartTransition("Main","Menu",false,false);
    }
}
