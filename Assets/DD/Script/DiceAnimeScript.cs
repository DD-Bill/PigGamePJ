using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiceAnimeScript : MonoBehaviour {

    public static DiceAnimeScript inst;

    void Awake()
    {
        inst = this;
    }

    RectTransform previousObj;

	public void Dice_Anime(int diceIndex)
    {
        RectTransform _Dice = GameManager.inst.imgDices[diceIndex].gameObject.GetComponent<RectTransform>();

        _Dice.sizeDelta = new Vector2(150f, 150f);

        if(previousObj != null && previousObj != _Dice)
        {
            previousObj.sizeDelta = new Vector2(100f, 100f);
        }
        previousObj = _Dice;
    }
}
