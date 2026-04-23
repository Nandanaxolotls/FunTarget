using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static SpinManager;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ReferWinManager : MonoBehaviour
{
    public Transform content;

    private void Start()
    {
        LoadSpinData();
    }
    public void LoadSpinData()
    {
        WWWForm form = new WWWForm();

        StartCoroutine(WithDrawFromServer(GameAPIs.referAndWinAPi, form));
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
                ReferData data = JsonUtility.FromJson<ReferData>(jsonData);
                for (int i = 0; i < data.data.Count; i++)
                {
                    content.GetChild(i + 1).gameObject.SetActive(true);
                    content.GetChild(i + 1).transform.GetChild(0).GetComponent<Text>().text = data.data[i].amount;
                    content.GetChild(i + 1).transform.GetChild(1).GetComponent<Text>().text = data.data[i].members +" friends" ;
                }
            }

            request.Dispose();
        }
    }

    [System.Serializable]
    public class ReferData
    {
        public string status;
        public List<Data> data;
    }
    [System.Serializable]
    public class Data
    {
        public string members;
        public string amount;

    }
}
