using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PopupFunction : MonoBehaviour
{
    public ArrangementDescriptionSO arrangementDescriptionSO;
    public int indexOfPopupType;
    public bool isCharacterized;

    private void Awake()
    {
        GameDataManager.instance = FindObjectOfType<GameDataManager>();
    }
    private void Start()
    {
        ChangeData();
    }
    public void ChangeData()
    {
        int indexOfMarineLife = GameDataManager.instance.indexOfMarineLife;
        int tempAmountOfMoney = -100;
        int tempAmount;
        string newDialogue;
        Sprite newImage;
        //有海洋生物数值变化的一定是日程安排，日程安排根据海洋生物数值变化显示对话
        //加入当前海洋生物的索引值就可以获得相应的对话和图片
        if(arrangementDescriptionSO.data[indexOfPopupType].figureSizeChangeMax!=0
           ||arrangementDescriptionSO.data[indexOfPopupType].figureSizeChangeMin!=0)
        {
            int countOfDialogue = arrangementDescriptionSO.data[indexOfPopupType].figureSizeChangeMax -
                arrangementDescriptionSO.data[indexOfPopupType].figureSizeChangeMin + 1;
            tempAmount = Random.Range(arrangementDescriptionSO.data[indexOfPopupType].figureSizeChangeMin,
                arrangementDescriptionSO.data[indexOfPopupType].figureSizeChangeMax + 1);
            GameDataManager.instance.figureSize += tempAmount;
            newDialogue = arrangementDescriptionSO.data[indexOfPopupType].dialogues[tempAmount
                - arrangementDescriptionSO.data[indexOfPopupType].figureSizeChangeMin + countOfDialogue*indexOfMarineLife];
            newImage = arrangementDescriptionSO.data[indexOfPopupType]
                .arrangementImages[
                    tempAmount - arrangementDescriptionSO.data[indexOfPopupType].figureSizeChangeMin + countOfDialogue*indexOfMarineLife];
        }
        else if(arrangementDescriptionSO.data[indexOfPopupType].complexityTendencyChangeMax!=0
           ||arrangementDescriptionSO.data[indexOfPopupType].complexityTendencyChangeMin!=0)
        {
            int countOfDialogue = arrangementDescriptionSO.data[indexOfPopupType].complexityTendencyChangeMax -
                arrangementDescriptionSO.data[indexOfPopupType].complexityTendencyChangeMin + 1;
            tempAmount = Random.Range(arrangementDescriptionSO.data[indexOfPopupType].complexityTendencyChangeMin,
                arrangementDescriptionSO.data[indexOfPopupType].complexityTendencyChangeMax + 1);
            GameDataManager.instance.complexityTendency += tempAmount;
            newDialogue = arrangementDescriptionSO.data[indexOfPopupType].dialogues[tempAmount
                - arrangementDescriptionSO.data[indexOfPopupType].complexityTendencyChangeMin + countOfDialogue*indexOfMarineLife];
            newImage = arrangementDescriptionSO.data[indexOfPopupType]
                .arrangementImages[
                    tempAmount - arrangementDescriptionSO.data[indexOfPopupType].complexityTendencyChangeMin +
                    countOfDialogue*indexOfMarineLife];
        }
        else if(arrangementDescriptionSO.data[indexOfPopupType].huntTendencyChangeMax!=0
           ||arrangementDescriptionSO.data[indexOfPopupType].huntTendencyChangeMin!=0)
        {
            int countOfDialogue = arrangementDescriptionSO.data[indexOfPopupType].huntTendencyChangeMax -
                arrangementDescriptionSO.data[indexOfPopupType].huntTendencyChangeMin + 1;
            tempAmount = Random.Range(arrangementDescriptionSO.data[indexOfPopupType].huntTendencyChangeMin,
                arrangementDescriptionSO.data[indexOfPopupType].huntTendencyChangeMax + 1);
            GameDataManager.instance.huntTendency += tempAmount;
            newDialogue = arrangementDescriptionSO.data[indexOfPopupType].dialogues[tempAmount
                - arrangementDescriptionSO.data[indexOfPopupType].huntTendencyChangeMin + countOfDialogue*indexOfMarineLife];
            newImage = arrangementDescriptionSO.data[indexOfPopupType]
                .arrangementImages[
                    tempAmount - arrangementDescriptionSO.data[indexOfPopupType].huntTendencyChangeMin + countOfDialogue*indexOfMarineLife];
        }
        else if(arrangementDescriptionSO.data[indexOfPopupType].temperatureTendencyChangeMax!=0
           ||arrangementDescriptionSO.data[indexOfPopupType].temperatureTendencyChangeMin!=0)
        {
            int countOfDialogue = arrangementDescriptionSO.data[indexOfPopupType].temperatureTendencyChangeMax -
                arrangementDescriptionSO.data[indexOfPopupType].temperatureTendencyChangeMin + 1;
            tempAmount = Random.Range(arrangementDescriptionSO.data[indexOfPopupType].temperatureTendencyChangeMin,
                arrangementDescriptionSO.data[indexOfPopupType].temperatureTendencyChangeMax + 1);
            GameDataManager.instance.temperatureTendency += tempAmount;
            newDialogue = arrangementDescriptionSO.data[indexOfPopupType].dialogues[tempAmount
                - arrangementDescriptionSO.data[indexOfPopupType].temperatureTendencyChangeMin + countOfDialogue*indexOfMarineLife];
            newImage = arrangementDescriptionSO.data[indexOfPopupType]
                .arrangementImages[
                    tempAmount - arrangementDescriptionSO.data[indexOfPopupType].temperatureTendencyChangeMin +
                    countOfDialogue*indexOfMarineLife];
        }
        else if (isCharacterized)
        {
            //处理分不同海洋生物的工作描述
            tempAmountOfMoney = Random.Range(arrangementDescriptionSO.data[indexOfPopupType].moneyChangeMin,
                arrangementDescriptionSO.data[indexOfPopupType].moneyChangeMax + 1);
            newDialogue = arrangementDescriptionSO.data[indexOfPopupType].dialogues[indexOfMarineLife];
            newImage = arrangementDescriptionSO.data[indexOfPopupType].arrangementImages[indexOfMarineLife];
        }
        else
        {
            //对话和图像随机（二者配对），不会随着海洋生物形态改变而改变
            tempAmountOfMoney = Random.Range(arrangementDescriptionSO.data[indexOfPopupType].moneyChangeMin,
                arrangementDescriptionSO.data[indexOfPopupType].moneyChangeMax + 1);
            int randomIndex = Random.Range(0, arrangementDescriptionSO.data[indexOfPopupType].dialogues.Count);
            newDialogue = arrangementDescriptionSO.data[indexOfPopupType].dialogues[randomIndex];
            newImage = arrangementDescriptionSO.data[indexOfPopupType].arrangementImages[randomIndex];
        }
        if (tempAmountOfMoney != -100)
        {
            GameDataManager.instance.money += tempAmountOfMoney;
        }
        else
        {
            GameDataManager.instance.money += Random.Range(arrangementDescriptionSO.data[indexOfPopupType].moneyChangeMin,
                arrangementDescriptionSO.data[indexOfPopupType].moneyChangeMax + 1);;
        }
        EventHandler.CallDataChangedEvent();
        EventHandler.CallShowPopupDialogueEvent(newDialogue, newImage);
    }
}
