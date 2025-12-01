using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeEndDiscription : MonoBehaviour
{
    public BiologyInformationSO biologyInformationSO;
    public SpriteRenderer backgroundSpriteRenderer;
    public Text description;

    private void Awake()
    {
        backgroundSpriteRenderer.sprite = biologyInformationSO.biologyInformations[GameDataManager.instance.indexOfMarineLife]
            .endSprite;
        description.text = biologyInformationSO.biologyInformations[GameDataManager.instance.indexOfMarineLife]
            .endWords;
    }
}
