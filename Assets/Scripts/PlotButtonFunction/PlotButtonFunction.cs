using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PlotButtonFunction : MonoBehaviour
{
    protected int timesOfClick = 0;
    public abstract void OnClicked();
}
