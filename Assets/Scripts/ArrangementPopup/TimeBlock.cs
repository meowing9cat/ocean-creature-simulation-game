using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimeBlock : MonoBehaviour
{
    public ArrangementChoice arrangementChoice;
    public ArrangementDescriptionSO arrangementDescriptionSO;
    public Image image;
    public Text text;
    public int index = -1;

    public void ChangeArrangement()
    {
        index = arrangementChoice.chosenArrangementIndex;
        image.sprite = arrangementDescriptionSO.data[index].arrangementImage;
        text.text = arrangementDescriptionSO.data[index].arrangementInstruction;
    }
}
