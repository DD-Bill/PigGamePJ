using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BottonHoverScript : MonoBehaviour, IPointerEnterHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        GameManager.inst._AudioSource.clip = GameManager.inst.SFX_Button[(int)enum_SFX_Botton.Hover];
        GameManager.inst._AudioSource.Play();
    }
}
