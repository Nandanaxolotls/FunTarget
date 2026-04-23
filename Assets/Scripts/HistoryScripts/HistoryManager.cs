using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class HistoryManager : MonoBehaviour
{
    public Transform content;
    public GameObject prefab;
    [SerializeField] Text txtOrderId;

    private void OnEnable()
    {
        ShowDepositeHistory(null);
    }
    void CleanReconds()
    {
        for (int i = 0; i < content.transform.childCount; i++)
        {
            Destroy(content.transform.GetChild(i).gameObject);
        }
    }
    public void ShowDepositeHistory(Toggle toggle)
    {
        if (toggle != null && !toggle.isOn) return;

        txtOrderId.text = "Order ID";

        CleanReconds();
        ServerRequestHelper requestHandler = new ServerRequestHelper();

        requestHandler.OnRequestComplete += HandleServerResponse;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());

        requestHandler.SendRequestToServer(form, GameAPIs.depositeHistoryAPi, this, null);
    }
    public void ShowWithDrawHistory(Toggle toggle)
    {
        if (toggle != null && !toggle.isOn) return;

        txtOrderId.text = "Order ID";

        CleanReconds();

        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());

        StartCoroutine(PostServerRequest(GameAPIs.widDrawHistoryAPi, form));
    }

    public void ShowOtherHistory(Toggle toggle)
    {
        if (toggle != null && !toggle.isOn) return;

        txtOrderId.text = "Type";

        CleanReconds();

        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());

        StartCoroutine(IEOtherHistory(GameAPIs.otherHistoryAPi, form));
    }
    private void HandleServerResponse(string response, GameObject gameObject)
    {
        // Do something with the response here
        Debug.Log("Received response Deposite: " + response);
        if (response.StartsWith("Error:"))
            return;

        string jsonData = response;
        HistoryData data = JsonUtility.FromJson<HistoryData>(jsonData);
        CleanReconds();
        if (data.status == "success")
        {
            int i = 0;
            foreach (Data chipData in data.data)
            {
                i++;
                // Instantiate the prefab
                GameObject methodBtn = Instantiate(prefab, content);
                methodBtn.GetComponent<HistoryObject>().Setvalues(i.ToString(), chipData.amount, chipData.tid, chipData.date
                    , chipData.status);


            }
        }
    }


    private IEnumerator IEOtherHistory(string apiURL, WWWForm form)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + request.error);
            }
            else
            {
                string jsonData = request.downloadHandler.text;
                Debug.Log("Received response Other: " + jsonData);
                OtherHistory data = JsonUtility.FromJson<OtherHistory>(jsonData);

                CleanReconds();
                if (data.status == "success")
                {
                    for (int i = 0; i < data.data.Count; i++)
                    {
                        GameObject methodBtn = Instantiate(prefab, content);
                        methodBtn.GetComponent<HistoryObject>().Setvalues((i + 1).ToString(), data.data[i].amount, data.data[i].type, data.data[i].date, data.data[i].status);
                    }
                }
            }
        }
    }

    private IEnumerator PostServerRequest(string apiURL, WWWForm form)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + request.error);
            }
            else
            {
                string jsonData = request.downloadHandler.text;
                Debug.Log("Received response Withdraw: " + jsonData);

                withdrawData data = JsonUtility.FromJson<withdrawData>(jsonData);
                CleanReconds();
                if (data.status == "success")
                {
                    int i = 0;
                    foreach (DataDr chipData in data.data)
                    {
                        i++;
                        // Instantiate the prefab
                        GameObject methodBtn = Instantiate(prefab, content);
                        methodBtn.GetComponent<HistoryObject>().Setvalues(i.ToString(), chipData.amount, chipData.id, chipData.date, chipData.staus);


                    }
                }
            }
        }
    }


    [System.Serializable]
    public class HistoryData
    {
        public string status;
        public string message;
        public List<Data> data;

    }
    [System.Serializable]
    public class Data
    {
        public string amount;
        public string date;
        public string tid;
        public string status;
    }
    [System.Serializable]
    public class withdrawData
    {
        public string status;
        public string message;
        public List<DataDr> data;

    }

    [System.Serializable]
    public class DataDr
    {
        public string amount;
        public string date;
        public string id;
        public string staus;
    }

    [System.Serializable]
    public class OtherHistory
    {
        public string status;
        public List<OtherHistoryData> data;
    }

    [System.Serializable]
    public class OtherHistoryData
    {
        public string amount;
        public string type;
        public string date;
        public string status;
    }
}