using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    private string filePath;

    private void Start()
    {
        filePath = Application.persistentDataPath+"/gameData.json";
    }
    private void OnEnable()
    {
        EventHandler.ContinueGameEvent += LoadData;
        EventHandler.LeftMainSceneEvent += SaveData;
    }
    private void OnDisable()
    {
        EventHandler.ContinueGameEvent -= LoadData;
        EventHandler.LeftMainSceneEvent -= SaveData;
    }
    public void SaveData()
    {
        Data data = new Data();
        data.indexOfMarineLife = GameDataManager.instance.indexOfMarineLife;
        data.figureSize = GameDataManager.instance.figureSize;
        data.temperatureTendency = GameDataManager.instance.temperatureTendency;
        data.complexityTendency = GameDataManager.instance.complexityTendency;
        data.huntTendency = GameDataManager.instance.huntTendency;
        data.money = GameDataManager.instance.money;
        data.date = GameDataManager.instance.date;
        data.involveStateIndex = GameDataManager.instance.involveStateIndex;
        data.timesOfReport = GameDataManager.instance.timesOfReport;
        data.timesOfWork = GameDataManager.instance.timesOfWork;
        data.timesOfEnd = GameDataManager.instance.timesOfEnd;
        data.isDay = GameDataManager.instance.isDay;
        data.isReported = GameDataManager.instance.isReported;
        string jsonData = JsonUtility.ToJson(data);
        File.WriteAllText(filePath, jsonData);
    }
    public void LoadData()
    {
        if (File.Exists(filePath))
        {
            string jsonData = File.ReadAllText(filePath);
            Data data = JsonUtility.FromJson<Data>(jsonData);
            GameDataManager.instance.indexOfMarineLife = data.indexOfMarineLife;
            GameDataManager.instance.figureSize = data.figureSize;
            GameDataManager.instance.temperatureTendency = data.temperatureTendency;
            GameDataManager.instance.complexityTendency = data.complexityTendency;
            GameDataManager.instance.huntTendency = data.huntTendency;
            GameDataManager.instance.money = data.money;
            GameDataManager.instance.date = data.date;
            GameDataManager.instance.involveStateIndex = data.involveStateIndex;
            GameDataManager.instance.timesOfReport = data.timesOfReport;
            GameDataManager.instance.timesOfWork = data.timesOfWork;
            GameDataManager.instance.timesOfEnd = data.timesOfEnd;
            GameDataManager.instance.isDay = data.isDay;
            GameDataManager.instance.isReported = data.isReported;
        }
        else
        {
            EventHandler.CallStartNewGameEvent();
        }
    }
}
