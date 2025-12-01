using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RadioTextSO", menuName = "DataSO/RadioTextSO")]
public class RadioTextSO : ScriptableObject
{
    public List<RadioText> radioTexts = new List<RadioText>();
}
[Serializable]
public class RadioText
{
    public int dateMin;
    public int dateMax;
    public string text;
}
