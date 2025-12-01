using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PersistentManager : MonoBehaviour
{
    public static PersistentManager instance;
    public int tempFigureSizeChange;
    public int tempTemperatureTendencyChange;
    public int tempMoneyChange;

    private void Awake()
    {
        instance = this;
    }
}
