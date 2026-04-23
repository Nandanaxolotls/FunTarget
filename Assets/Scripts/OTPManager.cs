using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class OTPManager : MonoBehaviour
{
    public static bool startTimer = false;
    float remaingTime = 60f;
    public static Action<string, string> OnOTPReceved;


    public void GetOtp(string phoneNumber)
    {
        WWWForm form = new WWWForm();
        form.AddField("phone", phoneNumber);
        StartCoroutine(GetOTPFromServer(GameAPIs.getOtpAPi, form));
    }
    IEnumerator GetOTPFromServer(string apiURL, WWWForm form)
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
                RespnseData data = JsonUtility.FromJson<RespnseData>(jsonData);

                Debug.Log($"my OTP is {data.OTP}");
                OnOTPReceved?.Invoke(data.OTP, data.phone);
            }
            request.Dispose();
        }
    }


    void Update()
    {
        if (startTimer)
        {
            remaingTime -= Time.deltaTime;
            timerTxt.text = remaingTime.ToString("N0");
            timerTxt2.text = remaingTime.ToString("N0");
            timerTxt3.text = remaingTime.ToString("N0");
            if (remaingTime <= 0)
            {
                startTimer = false;
                remaingTime = 60f;
            }
        }

    }
    public Text timerTxt;
    public Text timerTxt2;
    public Text timerTxt3;


    [System.Serializable]
    public class RespnseData
    {
        public string status;
        public string message;
        public string OTP;
        public string phone;
    }
}


