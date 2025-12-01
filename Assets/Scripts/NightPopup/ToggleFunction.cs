using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleFunction : MonoBehaviour
{
    public int maxFigureSizeChange;
    public int minFigureSizeChange;
    public int maxTemperatureTendencyChange;
    public int minTemperatureTendencyChange;
    public int maxMoneyChange;
    public int minMoneyChange;
    public int figureSizeChange;
    public int temperatureTendencyChange;
    public int moneyChange;

    private void Awake()
    {
        ChangeNumbersRandomly();
    }
    public void ChangeNumbersRandomly()
    {
        figureSizeChange = Random.Range(minFigureSizeChange, maxFigureSizeChange + 1);
        temperatureTendencyChange = Random.Range(minTemperatureTendencyChange, maxTemperatureTendencyChange + 1);
        moneyChange = Random.Range(minMoneyChange, maxMoneyChange + 1);
    }
}
