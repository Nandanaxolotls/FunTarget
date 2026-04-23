using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TopButtonNotice : MonoBehaviour
{
    public Image bg;
    public Sprite[] clickSprites;

    public void ClickButton(int id)
    {
        bg.sprite = clickSprites[id];
    }
}
