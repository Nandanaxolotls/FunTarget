using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WG_MyBetsHistory : MonoBehaviour
{
    public WinGoGameManager winGoGameManager;

    public Transform content;
    public GameObject betPrefab;
    public int itemsPerPage = 6;
    private int currentPage = 0;
    private int TotalPages => Mathf.CeilToInt((float)dateitem.Count / itemsPerPage); // Total pages calculation
    public Text pageText;
    List<DataItem> dateitem=new List<DataItem>();

    private void OnEnable()
    {
        GetMyBetsHistory();
        WinGoGameManager.OnChangeRoud += GetMyBetsHistory;
    }
    private void OnDisable()
    {
        WinGoGameManager.OnChangeRoud -= GetMyBetsHistory;

    }

    public void GetMyBetsHistory()
    {
        DistryPage();
        currentPage = 0;
        ServerRequestHelper serverRequest = new ServerRequestHelper();
        serverRequest.OnRequestComplete += ServerResponseForMyBetHistory;
        Debug.Log("Call API My Bet");

        WWWForm form = new WWWForm();
        form.AddField("userid",GameAPIs.GetUserID());
        form.AddField("game_id",(winGoGameManager.selectedRoundIndex+1));
        serverRequest.SendRequestToServer(form, GameAPIs.tc_LotryMyBetsHistoryApi, this, null);
    }

    // Method to handle the server response
    private void ServerResponseForMyBetHistory(string response, GameObject arg2)
    {

        if (response.StartsWith("Error:"))
        {
            return;
        }
        Debug.Log("Call API Round Result call");

        string jsonData = response;
        RootObject data = JsonUtility.FromJson<RootObject>(jsonData);
        if (data.status == "success")
        {
            Debug.Log($" Satus Result {data.status}");
            dateitem?.Clear();
            dateitem = data.data;
            DisplayPage();
        }
        else
        {
            dateitem?.Clear();
            DisplayPage();
        }

    }

    void DistryPage()
    {
        
        // Clear existing items
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }
    }
    void DisplayPage()
    {
        DistryPage();

        // Calculate the range of items to display
        int start = currentPage * itemsPerPage;
        int end = Mathf.Min(start + itemsPerPage, dateitem.Count);

        // Instantiate and set data for each item in the range
        for (int i = start; i < end; i++)
        {
            DataItem item = dateitem[i];
            GameObject newItem = Instantiate(betPrefab, content);
            newItem.gameObject.SetActive(true);

            newItem.GetComponent<WGBetHolder>().FillData(item.period_id, item.date, item.amount,item.status,item.betting_on);
        }

        // Update UI to show the current page and total pages
        if (pageText != null)
        {
            pageText.text = $"Page {currentPage + 1} / {TotalPages}";
        }
    }
    public void NextPage()
    {
        if ((currentPage + 1) * itemsPerPage < dateitem.Count)
        {
            currentPage++;
            DisplayPage();
        }
    }

    public void PreviousPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            DisplayPage();
        }
    }
    [Serializable]
    public class DataItem
    {
        public string id;
        public string userid;
        public string game_id;
        public string period_id;
        public string amount;
        public string betting_on;
        public string status;
        public string wl_amount;
        public string date;
    }

    [Serializable]
    public class RootObject
    {
        public string status;
        public string message;
        public List<DataItem> data;
    }
}
