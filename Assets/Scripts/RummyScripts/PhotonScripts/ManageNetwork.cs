using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManageNetwork : MonoBehaviour
{
    public GameObject CANVUS;
    public GameObject LOADING;

    private void OnEnable()
    {
        if (GameManager.homeFromRummy|| GameManager.homeFromWinGo)
        {
            CANVUS.SetActive(true);
            LOADING.SetActive(false);
            GameManager.homeFromRummy = false;
            GameManager.homeFromWinGo = false;
            return;
        }
    }



    // override

}
