using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToastManager : MonoBehaviour
{
    public static ToastManager instance;
    public GameObject errorMessage;
    public Text errorTxt;
    public Sprite red;
    public Sprite green;

  
    public GameObject  shortmessagePanel;
    public Text shorterrorTxt;

    private void Awake()
    {
        if(instance == null)
        { 
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void ShowError(string msg,bool isSuccess)
    {
        if (isSuccess)
            errorMessage.transform.GetChild(0).gameObject.GetComponent<Image>().sprite = green;
        else
            errorMessage.transform.GetChild(0).gameObject.GetComponent<Image>().sprite = red;

        errorTxt.text = msg;
        errorMessage.SetActive(true);
        Invoke(nameof(HideError), 2f);
    }
    void HideError()
    {
        errorMessage.SetActive(false);
    }

    public void ShowShort(string message)
    {
        shorterrorTxt.text = message; 
        shortmessagePanel.SetActive(true);
        Invoke(nameof(HideShortError), 1.5f);

    }
    void HideShortError()
    {
        shortmessagePanel.SetActive(false);
    }
}
