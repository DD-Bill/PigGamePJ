using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {

    public static GameManager inst;

    #region 基礎數值屬性宣告
    bool canTrigger;
    public byte P1Score = 0;
    public byte P2Score = 0;
    public byte ThisTurnScore = 0;
    public bool blWhosTurn = false;
    public Color colorIsTurn = new Color(0, 255f, 255f);
    #endregion

    #region UI屬性宣告
    public Image[] imgDices;
    public Button btnHold;
    public Button btnRoll;
    public Text txtP1Score;
    public Text txtP2Score;
    public Text txtThisturnScore;
    public GameObject PanelGameover;
    public Text txtP1Win;
    public Text txtP2Win;
    public Button btnRetry;
    public Text txtSwitching;
    public Text txtCurrentPlayer;
    #endregion

    public AudioSource _AudioSource;
    public AudioClip[] SFX_Button;
    
    void Start () {

        Init();

        btnRoll.onClick.AddListener(delegate ()
        {
            if(canTrigger)
                btnRollEvent();
        });

        btnHold.onClick.AddListener(delegate ()
        {
            if(canTrigger)
                btnHoldEvent();
        });

    }
	
	void Update () {

	}

    void Init()
    {
        inst = this;

        canTrigger = true;
        txtP1Score.GetComponentInParent<Image>().color = colorIsTurn;
    }

    void isWin()
    {
        if (P1Score >= 100)
        {
            PanelGameover.SetActive(true);
            txtP1Win.gameObject.SetActive(true);

            btnRetry.onClick.AddListener(delegate ()
            {
                SceneManager.LoadScene(0);
            });
        }
        else if(P2Score >= 100)
        {
            PanelGameover.SetActive(true);
            txtP2Win.gameObject.SetActive(true);

            btnRetry.onClick.AddListener(delegate ()
            {
                SceneManager.LoadScene(0);
            });
        }
    }

    void btnHoldEvent()
    {
        _AudioSource.clip = SFX_Button[(int)enum_SFX_Botton.Click];
        _AudioSource.Play();

        if(blWhosTurn == false)
        {
            P1Score += ThisTurnScore;
            SwitchTurn();
        }
        else if(blWhosTurn == true)
        {
            P2Score += ThisTurnScore;
            SwitchTurn();
        }

        isWin();

    }

    void btnRollEvent()
    {
        _AudioSource.clip = SFX_Button[(int)enum_SFX_Botton.Click];
        _AudioSource.Play();

        byte dice = (byte)Random.Range(1, 7);

        DiceAnimeScript.inst.Dice_Anime(dice-1);

        if (dice == 1)
        {
            if (blWhosTurn == false)
            {
                SwitchTurn();
            }
            else if (blWhosTurn == true)
            {
                SwitchTurn();
            }
        }

        else
        {
            ThisTurnScore += dice;
            txtThisturnScore.text = ThisTurnScore.ToString();
        }

    }

    void SwitchTurn()
    {
        StartCoroutine(coSwitchPlayer());
    }

    IEnumerator coSwitchPlayer()
    {
        canTrigger = false;

        txtSwitching.gameObject.SetActive(true);

        if (blWhosTurn == false) //P1控制
        {
            txtCurrentPlayer.text = "當前玩家 : P2";

            ThisTurnScore = 0;
            txtP1Score.text = P1Score.ToString();
            txtThisturnScore.text = ThisTurnScore.ToString();
            blWhosTurn = true;
            txtP2Score.GetComponentInParent<Image>().color = colorIsTurn;
            txtP1Score.GetComponentInParent<Image>().color = new Color(255f, 255f, 255f);
        }

        else if (blWhosTurn == true) //P2控制
        {
            txtCurrentPlayer.text = "當前玩家 : P1";

            ThisTurnScore = 0;
            txtP2Score.text = P2Score.ToString();
            txtThisturnScore.text = ThisTurnScore.ToString();
            blWhosTurn = false;
            txtP1Score.GetComponentInParent<Image>().color = colorIsTurn;
            txtP2Score.GetComponentInParent<Image>().color = new Color(255f, 255f, 255f);
        }

        yield return new WaitForSeconds(1f);

        txtSwitching.gameObject.SetActive(false);

        canTrigger = true;
    }
    
}
