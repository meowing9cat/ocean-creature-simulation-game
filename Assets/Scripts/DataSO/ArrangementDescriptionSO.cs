using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "ArrangementDescriptionSO", menuName = "DataSO/ArrangementDescriptionSO")]
public class ArrangementDescriptionSO : ScriptableObject
{
    public List<ArrangementDescriptionData> data = new List<ArrangementDescriptionData>();
}
[System.Serializable]
public class ArrangementDescriptionData
{
    public string arrangementName;
    public string arrangementInstruction;
    public Sprite arrangementImage;
    public int figureSizeChangeMin;
    public int figureSizeChangeMax;
    public int temperatureTendencyChangeMin;
    public int temperatureTendencyChangeMax;
    public int complexityTendencyChangeMin;
    public int complexityTendencyChangeMax;
    public int huntTendencyChangeMin;
    public int huntTendencyChangeMax;
    public int moneyChangeMin;
    public int moneyChangeMax;
    public string arrangementScene;
    public List<string> dialogues = new List<string>();
    public List<Sprite> arrangementImages = new List<Sprite>();
}
