using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideStartPopup : MonoBehaviour
{
    public void HidePopup()
    {
        this.gameObject.SetActive(false);
    }
}
