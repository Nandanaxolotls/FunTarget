using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class WalletManager : MonoBehaviour
{
    public static WalletManager instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
            Destroy(this.gameObject);
    }
    private void OnEnable()
    {

        Debug.unityLogger.logEnabled = true;
        Time.timeScale = 1f;

        LoginManager.loginSuccess += LoadChipsFromServer;
    }
    private void OnDisable()
    {
        LoginManager.loginSuccess -= LoadChipsFromServer;
    }
    public void LoadChipsFromServer()
    {
        WWWForm form = new WWWForm();
        form.AddField("phone", GameAPIs.GetUserPhone());
        StartCoroutine(LoadChipsData(GameAPIs.walatandchipsAPi, form));
    }

    IEnumerator LoadChipsData(string apiURL, WWWForm form)
    {
        Debug.Log("=== WALLET API URL: " + apiURL); // ? ADD THIS
        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            // Set Basic Authentication header
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.Log("Error: " + request.error);
            }
            else
            {
                //  Debug.Log("Request successful!"+GameAPIs.GetUserPhone());
               // Debug.Log(request.downloadHandler.text);
                string jsonData = request.downloadHandler.text;
                Debug.Log("=== WALLET RAW JSON: " + jsonData);

                if (string.IsNullOrEmpty(jsonData) || !jsonData.TrimStart().StartsWith("{"))
                {
                    Debug.LogError("=== WALLET INVALID JSON — skipping parse: " + jsonData);
                    yield break;
                }

                UserData userData = JsonUtility.FromJson<UserData>(jsonData);

                if (userData.status == "success")
                {
                    float floatValue = float.Parse(userData.winning_wallet);
                    float bounsValue = userData.bonus;
                    float freezValue = float.Parse(userData.freeze_wallet);
                    //Debug.Log("user chip " + userData.wallet);
                    GameAPIs.AddUserChips(float.Parse(userData.wallet));
                    GameAPIs.AddUserWinningChips(Convert.ToInt32(floatValue));
                    GameAPIs.AddUserbouns(Convert.ToInt32(bounsValue));
                    GameAPIs.SetUserUPId(userData.upi_id);
                    PlayerPrefs.SetString("Wallet_FT", userData.wallet);
                    GameAPIs.AddUserFreezChips(Convert.ToInt32(freezValue));
                }
                else
                {
                    DefaultData();
                }
            }
            request.Dispose();
        }
    }


    private void DefaultData()
    {
        GameAPIs.AddUserChips(0);
        GameAPIs.AddUserWinningChips(0);
        GameAPIs.AddUserbouns(0);
        GameAPIs.SetUserUPId("");
        GameAPIs.AddUserFreezChips(0);
    }



    [System.Serializable]
    public class UserData
    {
        public string status;
        public string wallet;
        public string chips;
        public string winning_wallet;
        public string freeze_wallet;
        public string upi_id;
        public int bonus;
    }
}
