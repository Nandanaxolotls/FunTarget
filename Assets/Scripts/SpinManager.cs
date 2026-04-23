using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ShopManager;
using UnityEngine.Networking;
using UnityEngine.UI;
using System.Threading.Tasks;

public class SpinManager : MonoBehaviour
{
    public FortuneWheelManager fortuneWheelManager;
    // All sectors objects

    private void Start()
    {
        LoadSpinData();
    }

    public void LoadSpinData()
    {
        WWWForm form = new WWWForm();
        StartCoroutine(WithDrawFromServer(GameAPIs.getSpinValuesAPi, form));
    }

    // IEnumerator WithDrawFromServer(string apiURL, WWWForm form)
    // {
    //     using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
    //     {
    //         // Set Basic Authentication header
    //         Debug.Log("Before");
    //         yield return request.SendWebRequest();
    //         Debug.Log("After");

    //         if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
    //         {
    //             Debug.LogError("====================================== Error: " + request.error);
    //         }
    //         else
    //         {
    //             Debug.Log("======================================== Request successful!" + request.downloadHandler.text);
    //             // string jsonData = request.downloadHandler.text;
    //             // SpinData data = JsonUtility.FromJson<SpinData>(jsonData);
    //             // for (int i = 0; i < data.data.Count; i++)
    //             // {
    //             //     fortuneWheelManager.Sectors[i].RewardValue = int.Parse(data.data[i].amount);
    //             //     // fortuneWheelManager.Sectors[i].RewardCallback += fortuneWheelManager.RewardCoins(int.Parse(data.data[i].amount));
    //             // }
    //             // fortuneWheelManager.SetSpinRewards();
    //         }

    //         request.Dispose();
    //     }
    // }

    IEnumerator WithDrawFromServer(string apiURL, WWWForm form)
    {
        UnityWebRequest request = UnityWebRequest.Post(apiURL, form);

        try
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + request.error);
            }
            else
            {
                Debug.Log("Request successful!" + request.downloadHandler.text);
                string jsonData = request.downloadHandler.text;
                SpinData data = JsonUtility.FromJson<SpinData>(jsonData);
                for (int i = 0; i < data.data.Count; i++)
                {
                    fortuneWheelManager.Sectors[i].RewardValue = int.Parse(data.data[i].amount);
                    // fortuneWheelManager.Sectors[i].RewardCallback += fortuneWheelManager.RewardCoins(int.Parse(data.data[i].amount));
                }
                fortuneWheelManager.SetSpinRewards();
            }
        }
        finally
        {
            request.Dispose();
        }
    }

    public void SpinWin()
    {
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        form.AddField("amount", fortuneWheelManager.currentAwardCoins.ToString("F2"));
        StartCoroutine(CallSpinWinToServer(GameAPIs.spinWinAPi, form));
    }
    IEnumerator CallSpinWinToServer(string apiURL, WWWForm form)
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
                Debug.Log("Request successful coins Added!" + request.downloadHandler.text);
            }
        }
    }



    [System.Serializable]
    public class SpinData
    {
        public string status;
        public string message;
        public List<Data> data;
    }
    [System.Serializable]
    public class Data
    {
        public string id;
        public string amount;

    }
}
