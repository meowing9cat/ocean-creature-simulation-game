using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager instance;
    public GeneralPopUpSO generalPopUpSO;
    public BiologyInformationSO biologyInformationSO;
    [Header("持久数据")] 
    public List<int> involveDays = new List<int>();
    public int targetTimesOfEnd;
    [Header("实时数据")]
    public int indexOfMarineLife;
    public int figureSize;
    public int temperatureTendency;
    public int complexityTendency;
    public int huntTendency;
    public int money;
    public int date;
    public int involveStateIndex;
    public int timesOfReport;
    public int timesOfWork;
    public int timesOfEnd;
    public bool isReported;
    public bool isDay;
    public bool isEnd;
    public bool isFinalEnd;
    private void Awake()
    {
        instance = this;
    }
    private void OnEnable()
    {
        EventHandler.StartNewGameEvent += PrepareDataForNewGame;
        EventHandler.AddReportTimeEvent += OnAddReportTimeEvent;
        EventHandler.AddWorkTimeEvent += OnAddWorkTimeEvent;
        EventHandler.DateChangedEvent += OnDateChangedEvent;
    }
    private void OnDisable()
    {
        EventHandler.StartNewGameEvent -= PrepareDataForNewGame;
        EventHandler.AddReportTimeEvent -= OnAddReportTimeEvent;
        EventHandler.AddWorkTimeEvent -= OnAddWorkTimeEvent;
        EventHandler.DateChangedEvent -= OnDateChangedEvent;
    }
    public void PrepareDataForNewGame()
    {
        indexOfMarineLife = 0;
        involveStateIndex = 0;
        figureSize = 15;
        temperatureTendency = 30;
        complexityTendency = 20;
        huntTendency = 50;
        money = 40;
        date = 0;
        timesOfReport = 0;
        timesOfWork = 0;
        isReported = false;
        isDay = false;
        isEnd = false;
    }
    public void OnInvolve()
    {
        if (date >= involveDays[involveStateIndex])
        {
            indexOfMarineLife = FindNextIndex();
            involveStateIndex++;
            if (involveStateIndex == involveDays.Count)//最后一次变化
            {
                isEnd = true;
                timesOfEnd++;
                PopupManager.instance.popups.Clear();//这里应该有一个白天弹窗，为了防止新开始游戏时造成影响，删除它
                if (timesOfEnd >= targetTimesOfEnd)
                {
                    timesOfEnd = 0;
                    isFinalEnd = true;
                }
            }
        }
    }
    public int FindNextIndex()
    {
        List<int> involvePossibilities = new List<int>(biologyInformationSO.biologyInformations[indexOfMarineLife].involvePossibilities);
        int nextIndex = involvePossibilities[involvePossibilities.Count - 1];
        for (int i = 0; i < involvePossibilities.Count - 1; i++) 
        {
            BiologyInformation biInfo = biologyInformationSO.biologyInformations[involvePossibilities[i]];
            if (figureSize <= biInfo.maxFigureSize && figureSize >= biInfo.minFigureSize &&
                temperatureTendency <= biInfo.maxTemperatureTendency &&
                temperatureTendency >= biInfo.minTemperatureTendency &&
                complexityTendency <= biInfo.maxComplexityTendency &&
                complexityTendency >= biInfo.minComplexityTendency &&
                huntTendency <= biInfo.maxHuntTendency && huntTendency >= biInfo.minHuntTendency)
            {
                int successCheck = Random.Range(0, 101);
                if (successCheck >= biInfo.involeFallPercentage)
                {
                    nextIndex = involvePossibilities[i];
                    break;
                }
            }
        }
        return nextIndex;
    }
    private void OnAddReportTimeEvent()
    {
        timesOfReport++;
        if (timesOfReport == 3)
        {
            if (!isReported)
            {
                PopupManager.instance.AddPopup(generalPopUpSO.reportFinishPopup);
                isReported = true;
            }
            else
            {
                PopupManager.instance.AddPopup(generalPopUpSO.reportRedoPopup);
            }
            timesOfReport = 0;
        }
    }
    private void OnAddWorkTimeEvent()
    {
        timesOfWork++;
        if (timesOfWork == 2)
        {
            PopupManager.instance.AddPopup(generalPopUpSO.workFinishPopup);
            timesOfWork = 0;
        }
    }
    private void OnDateChangedEvent()
    {
        //由于GameDataManager是持久的，订阅事件先于数值显示，所以更新数值也会
        if (figureSize <= 0)
        {
            figureSize = 0;
            isEnd = true;
        }
        else if (figureSize >= 100)
        {
            figureSize = 100;
        }
        if (temperatureTendency <= 0)
        {
            temperatureTendency = 0;
        }
        else if (temperatureTendency >= 100)
        {
            temperatureTendency = 100;
        }
        if (complexityTendency <= 0)
        {
            complexityTendency = 0;
        }
        else if (complexityTendency >= 100)
        {
            complexityTendency = 100;
        }
        if (huntTendency <= 0)
        {
            huntTendency = 0;
        }
        else if (huntTendency >= 100)
        {
            huntTendency = 100;
        }
        if (money < 0)
        {
            isEnd = true;
        }
    }
}
