using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BiologyInformationSO", menuName = "DataSO/BiologyInformationSO")]
public class BiologyInformationSO : ScriptableObject
{
    public List<BiologyInformation> biologyInformations = new List<BiologyInformation>();
}
[Serializable]
public class BiologyInformation
{
    public int maxFigureSize;
    public int minFigureSize;
    public int maxTemperatureTendency;
    public int minTemperatureTendency;
    public int maxComplexityTendency;
    public int minComplexityTendency;
    public int maxHuntTendency;
    public int minHuntTendency;
    public int involeFallPercentage;
    public Sprite commonSprite;
    public Sprite clickedSprite;
    public List<int> involvePossibilities = new List<int>();
    public string endWords;
    public Sprite endSprite;
}
