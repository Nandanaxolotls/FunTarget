using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecondsPanelWinGo : MonoBehaviour
{
    public GameObject[] popups;

    private void OnEnable()
    {
        HidePopups();
    }
    void HidePopups()
    {
        for (int i = 0; i < popups.Length; i++)
        {
            popups[i].SetActive(false);
        }
    }
}
