using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;



public class ButtonClick : MonoBehaviour, IPointerDownHandler,IPointerUpHandler,IPointerClickHandler
{
    public Text text;

    public void OnPointerClick(PointerEventData eventData)
    {
        text.text = "Click";
    }

    public void OnPointerDown(PointerEventData eventData)
    {
    }

    public void OnPointerUp(PointerEventData eventData)
    {
       // text.text = "On Click";

    }
}
