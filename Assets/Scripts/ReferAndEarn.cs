using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ReferAndEarn : MonoBehaviour
{
    public GameObject[] popups;
    public Text total;
    public Text yesterday;
    public Text current;

    public GameObject refreePrefab;
    public Transform refContent; 
    
    public GameObject rankPrefab;
    public Transform rankContent;  
    
    public GameObject allRecPrefab;
    public Transform allRecContent; 
    public GameObject specificPrefab;
    public Transform specificContent;
    public void OpenPopup(int id)
    {
        for (int i = 0; i < popups.Length; i++) 
        {
            popups[i].SetActive(i==id);
        }
    }
    private void Start()
    {
        popups[0].SetActive(true);
        BounsRequest();
    }
    public void BounsRequest()
    {
        ServerRequestHelper serverRequest=new ServerRequestHelper();
        serverRequest.OnRequestComplete += ServerResponseForFirstBoun;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        serverRequest.SendRequestToServer(form,GameAPIs.firstBounsAPi,this,null);
    }

    private void ServerResponseForFirstBoun(string response, GameObject arg2)
    {
        Debug.Log("Received response REFER: " + response);
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        Data data = JsonUtility.FromJson<Data>(jsonData);
        if (data.status == "success")
        {
            total.text = data.total;
            current.text = data.current;
            yesterday.text = data.yesterday;

        }
    }
    void CleanReconds(Transform contnt)
    {
        for (int i = 0; i < contnt.transform.childCount; i++)
        {
            Destroy(contnt.transform.GetChild(i).gameObject);
        }
    }
    public void RefreeRequest(Toggle toggle)
    {
        if (!toggle.isOn)
            return;
        CleanReconds(refContent);
        ServerRequestHelper serverRequest=new ServerRequestHelper();
        serverRequest.OnRequestComplete += ServerResponseForReffree;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        serverRequest.SendRequestToServer(form,GameAPIs.referEarnRefreeAPi,this,null);
    }

    private void ServerResponseForReffree(string response, GameObject arg2)
    {
        Debug.Log("Received response REFER: " + response);
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        ReferEarn data = JsonUtility.FromJson<ReferEarn>(jsonData);
        for (int i = 0;i<data.data.Count;i++)
        {
            GameObject methodBtn = Instantiate(refreePrefab, refContent);
            methodBtn.GetComponent<GenericDataHolder>().SetValues((int.Parse(data.data[i].userid)+30000).ToString(), data.data[i].name, data.data[i].todays_bonus, data.data[i].todays_bonus);
            methodBtn.GetComponent<GenericDataHolder>().todayB.text = data.data[i].todays_bonus;
            methodBtn.GetComponent<GenericDataHolder>().totalB.text = data.data[i].total_bonus;
            // methodBtn.GetComponent<GenericDataHolder>().SetIt( data.data[i].todays_bonus, data.data[i].todays_bonus);
        }
    } 
    public void RankRequest(Toggle toggle)
    {
        if (!toggle.isOn)
            return;
        CleanReconds(rankContent);
        ServerRequestHelper serverRequest=new ServerRequestHelper();
        serverRequest.OnRequestComplete += ServerResponseForRank;
        WWWForm form = new WWWForm();
        serverRequest.SendRequestToServer(form,GameAPIs.referEarnRankAPi,this,null);
    }

    private void ServerResponseForRank(string response, GameObject arg2)
    {
        Debug.Log("Received response REFER: " + response);
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        ReferEarn data = JsonUtility.FromJson<ReferEarn>(jsonData);
        for (int i = 0;i<data.data.Count;i++)
        {
            GameObject methodBtn = Instantiate(rankPrefab, rankContent);
            methodBtn.GetComponent<GenericDataHolder>().SetRankValues(data.data[i].rank, data.data[i].gameid, data.data[i].prize);
        }
    } 
    public void AllRecordRequest(Toggle toggle)
    {
        if (!toggle.isOn)
            return;
        CleanReconds(allRecContent);
        ServerRequestHelper serverRequest=new ServerRequestHelper();
        serverRequest.OnRequestComplete += ServerResponseForAllRecord;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        serverRequest.SendRequestToServer(form,GameAPIs.bounRecordAllAPi,this,null);
    }

    private void ServerResponseForAllRecord(string response, GameObject arg2)
    {
        Debug.Log("Received response REFER: " + response);
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        ReferEarn data = JsonUtility.FromJson<ReferEarn>(jsonData);
        for (int i = 0;i<data.data.Count;i++)
        {
            GameObject methodBtn = Instantiate(allRecPrefab, allRecContent);
            methodBtn.GetComponent<GenericDataHolder>().SetValuesForAllRecords((int.Parse(data.data[i].from_user)+30000).ToString(), data.data[i].date, data.data[i].amount, data.data[i].type);
        }
    }
    public void SpecificRecordRequest(Toggle toggle)
    {
        if (!toggle.isOn)
            return;
        CleanReconds(specificContent);
        ServerRequestHelper serverRequest=new ServerRequestHelper();
        serverRequest.OnRequestComplete += ServerResponseForSpecificRecord;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        form.AddField("duration", "last_7_days");
        
        serverRequest.SendRequestToServer(form,GameAPIs.sepecificRecordBounsAPi,this,null);
    }

    private void ServerResponseForSpecificRecord(string response, GameObject arg2)
    {
        Debug.Log("Received response REFER: " + response);
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        ReferEarn data = JsonUtility.FromJson<ReferEarn>(jsonData);
        for (int i = 0;i<data.data.Count;i++)
        {
            GameObject methodBtn = Instantiate(specificPrefab, specificContent);
            methodBtn.GetComponent<GenericDataHolder>().SetValueForWeeklyorMonthly((int.Parse(data.data[i].id)+30000).ToString(), data.data[i].amount, data.data[i].date);
        }
    } 
    public void SpecificRecordRequestForLastMonth(Toggle toggle)
    {
        if (!toggle.isOn)
            return;
        CleanReconds(specificContent);
        ServerRequestHelper serverRequest=new ServerRequestHelper();
        serverRequest.OnRequestComplete += ServerResponseForSpecificRecordForlastMonth;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        form.AddField("duration", "last_month");
        
        serverRequest.SendRequestToServer(form,GameAPIs.sepecificRecordBounsAPi,this,null);
    }

    private void ServerResponseForSpecificRecordForlastMonth(string response, GameObject arg2)
    {
        Debug.Log("Received response REFER: " + response);
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        ReferEarn data = JsonUtility.FromJson<ReferEarn>(jsonData);
        for (int i = 0;i<data.data.Count;i++)
        {
            GameObject methodBtn = Instantiate(specificPrefab, specificContent);
            methodBtn.GetComponent<GenericDataHolder>().SetValueForWeeklyorMonthly(data.data[i].id, data.data[i].amount, data.data[i].date);
        }
    }

    public void ClaimBouns()
    {
        ServerRequestHelper serverRequest = new ServerRequestHelper();
        serverRequest.OnRequestComplete += RequestFormCalimBouns;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        serverRequest.SendRequestToServer(form, GameAPIs.referEarnClaimBounsAPi, this, null);
    }
    private void RequestFormCalimBouns(string response, GameObject arg2)
    {
        Debug.Log("Received response REFER: " + response);
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        ReferEarn data = JsonUtility.FromJson<ReferEarn>(jsonData);
        if(data.status=="success")
        ToastManager.instance.ShowError(data.message,true);
        else
            ToastManager.instance.ShowError(data.message, false);

    }
    [System.Serializable]
    public class ReferEarn
    {
        public string status;
        public string message;
        public List<Data> data;
    }

    [System.Serializable]
    public class Data
    {
        public string status;
        public string userid;
        public string id;
        public string name;
        public string total_bonus;
        public string todays_bonus;
        public string total;
        public string rank;
        public string gameid;
        public string prize;
        public string current;
        public string yesterday;
        public string type;
        public string from_user;
        public string date;
        public string amount;
    }
}
