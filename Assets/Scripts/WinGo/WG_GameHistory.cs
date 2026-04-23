using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class WG_GameHistory : MonoBehaviour
{
    public WinGoGameManager winGoGameManager;
    public WGGraphDisplay graphDisplay;

    public Transform content;
    public GameObject betPrefab;
    public int itemsPerPage = 6;
    private int currentPage = 0;
    private int TotalPages => Mathf.CeilToInt((float)dateitem.Count / itemsPerPage); // Total pages calculation
    public Text pageText;
    List<DataItem> dateitem = new List<DataItem>();

    private void OnEnable()
    {
        GetMyGameHistory();
        WinGoGameManager.OnChangeRoud += GetMyGameHistory;
    }
    private void OnDisable()
    {
        WinGoGameManager.OnChangeRoud -= GetMyGameHistory;

    }
    public void GetMyGameHistory()
    {
        DistryPage();
        currentPage = 0;
        ServerRequestHelper serverRequest = new ServerRequestHelper();
        serverRequest.OnRequestComplete += ServerResponseGameHistory;
        Debug.Log("Call API My Bet");

        WWWForm form = new WWWForm();
        form.AddField("game_id", (winGoGameManager.selectedRoundIndex + 1));
        serverRequest.SendRequestToServer(form, GameAPIs.tc_LotryResultApi, this, null);
    }

    // Method to handle the server response
    private void ServerResponseGameHistory(string response, GameObject arg2)
    {

        if (response.StartsWith("Error:"))
        {
            return;
        }

        string jsonData = response;
        RootObject data = JsonUtility.FromJson<RootObject>(jsonData);
        Debug.Log("Call API Game History "+ jsonData);

        if (data.status == "success")
        {
            Debug.Log($" Satus Result {data.status}");
            dateitem?.Clear();
            dateitem = data.data;
            DisplayPage();
            UpdateGraph();
        }

    }

    void UpdateGraph()
    {
        List<int> numbers=new List<int>(10);
        numbers.Add(0);
        numbers.Clear();
        
        for (int i = 0; i < 10; i++)
        {
            numbers.Add( int.Parse(dateitem[i].number));
        }
        numbers.Reverse();
       
        graphDisplay.DisplayNumbers(numbers.ToArray());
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

            newItem.GetComponent<WGGameHistoryHolder>().FillData(item.period,item.number, item.type,item.color);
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
        public string period;
        public string color;
        public string type;
        public string amount;
        public string number;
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
