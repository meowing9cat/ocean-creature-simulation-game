using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeBlockParent : MonoBehaviour
{
    public List<TimeBlock> timeBlocks;

    private void OnEnable()
    {
        EventHandler.BeforeUnloadPopupEvent += DeliverArrangement;
    }
    private void OnDisable()
    {
        EventHandler.BeforeUnloadPopupEvent -= DeliverArrangement;
    }
    private void DeliverArrangement()
    {
         foreach (TimeBlock timeBlock in timeBlocks)
         {
             //TODO:选做内容 保留上一次的安排
             if (timeBlock.index == -1)
             {
                 continue;//没选择就是啥也不干
             }
             PopupManager.instance.AddPopup(timeBlock.arrangementDescriptionSO.data[timeBlock.index].arrangementScene);
             timeBlock.index = -1;//虽然可能没用
         }
    }
}
