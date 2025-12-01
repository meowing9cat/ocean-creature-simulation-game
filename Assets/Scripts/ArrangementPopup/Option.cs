using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Option : MonoBehaviour
{
    public int optionIndex;

    public void OptionClicked()
    {
        EventHandler.CallSelectArrangementEvent(optionIndex);
    }
}
