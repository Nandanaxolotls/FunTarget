using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class WithDrawManager : MonoBehaviour
{
    public GameObject phoneBindPanel;
    public GameObject withDrawPanel;
    public Text withdrawableValue;

    public InputField amounttxt;
    private void Start()
    {
        amounttxt.contentType = InputField.ContentType.IntegerNumber;
    }
    public void OpenPopup()
    {
        SoundManager.instance.PlayClickSound();
        amounttxt.text = "";
        Debug.Log("binging " + PlayerPrefs.GetInt(GameAPIs.phoneBinding_Done));
        if (PlayerPrefs.GetInt(GameAPIs.phoneBinding_Done) == 0)
        {
            phoneBindPanel.SetActive(true);
        }
        else if (PlayerPrefs.GetInt(GameAPIs.phoneBinding_Done) == 1)
        {
            withDrawPanel.SetActive(true);
        }
    }


    #region WithDraw 
    public void WithDrawAmount()
    {
        if (String.IsNullOrEmpty(amounttxt.text))
            return;
        WWWForm form = new WWWForm();
        form.AddField("phone", GameAPIs.GetUserPhone());
        form.AddField("amount", amounttxt.text);
        if(float.Parse(amounttxt.text) > float.Parse(withdrawableValue.text))
        {
            ToastManager.instance.ShowError("Withdraw value exceeds wallet value", false);
            return;
        }
        StartCoroutine(WithDrawFromServer(GameAPIs.withDrawAPi, form));
    }
    IEnumerator WithDrawFromServer(string apiURL, WWWForm form)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            // Set Basic Authentication header
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + request.error);
            }
            else
            {
                Debug.Log("Request successful!" + request.downloadHandler.text);
                string jsonData = request.downloadHandler.text;
                UserData data = JsonUtility.FromJson<UserData>(jsonData);

                if (data.status == "success")
                    ToastManager.instance.ShowError(data.message, true);
                else
                    ToastManager.instance.ShowError(data.message, false);
                withDrawPanel.SetActive(false);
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
