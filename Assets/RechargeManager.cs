using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class RechargeManager : MonoBehaviour
{
  
    public GameObject rechargePanel;
    public InputField amounttxt;
    public Text balanceValue;

    public Counter counter;
    private void Start()
    {
        amounttxt.contentType = InputField.ContentType.IntegerNumber;
    }

    public void OpenPopup()
    {
        SoundManager.instance.PlayClickSound();
        amounttxt.text = "";
        Debug.Log("binding " + PlayerPrefs.GetInt(GameAPIs.phoneBinding_Done));
        
      
            rechargePanel.SetActive(true);
        
    }

    #region Recharge
    public void RechargeAmount()
    {
        if (String.IsNullOrEmpty(amounttxt.text))
        {
            ToastManager.instance.ShowError("Please enter recharge amount", false);
            return;
        }

        int rechargeAmount = int.Parse(amounttxt.text);
        if (rechargeAmount <= 0)
        {
            ToastManager.instance.ShowError("Recharge amount must be greater than zero", false);
            return;
        }  
 
        //if (int.Parse(amounttxt.text) <= int.Parse(counter.winText.text))
        //{
        //    ToastManager.instance.ShowError("Recharge amount must be greater than wallet balance", false);
        //    return;
        //}

        WWWForm form = new WWWForm();
        form.AddField("phone", GameAPIs.GetUserPhone());
        form.AddField("amount", rechargeAmount);

        StartCoroutine(RechargeToServer(GameAPIs.funTargetRechargeRequestApi, form));
    }

    IEnumerator RechargeToServer(string apiURL, WWWForm form)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + request.error);
                ToastManager.instance.ShowError("Connection Error! Please try again.", false);
            }
            else
            {
                Debug.Log("Recharge response: " + request.downloadHandler.text);
                string jsonData = request.downloadHandler.text;
                UserData data = JsonUtility.FromJson<UserData>(jsonData);

                if (data.status == "success")
                {
                    ToastManager.instance.ShowError("Request sent successfully", true);
                  //  UpdateBalanceDisplay(rechargeAmount: int.Parse(amounttxt.text));
                }
                else
                {
                    ToastManager.instance.ShowError(data.message, false);
                }

                rechargePanel.SetActive(false);
                amounttxt.text = "";
            }

            request.Dispose();
        }
    }
    #endregion
    [System.Serializable]
    public class UserData
    {
        public string status;
        public string message;
    }
}