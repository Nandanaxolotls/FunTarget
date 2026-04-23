using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class TornamentManager : MonoBehaviour
{
    public GameObject mainPanel;
    public Transform tornamentsImagesHolder;
    public GameObject tornamentImagePrefab;

    //main Ranks Data
    public Transform tornamentsMainRanksHolder;
    public GameObject tornamentMainDataPrefab;

    //my tornament List data
    public Transform myTornamentListHolder;
    public GameObject myTornamentListDataPrefab;

    public Transform content;
    public GameObject prefab;

    string selectedTornamentId;

    [Header("Main tornament Header Data")]
    public Text GameName;
    public Text GameName2;
    public Text startDate;
    public Text tornamentId;
    public Text prizePool;
    public Text registerPlayers;
    public Text myTickets;
    public Text registerFee;

    public Text startDate2;
    public Text prizePool2;
    public Text minPaleyr;
    public Text maxPaleyr;
    public Text registerFee2;
    public Text registerPlayers2;




    #region Get Current active tornaments
    public void SetCurrtentActiveTornaments()
    {
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += OnRequestComplete_GetCurrentActiveTornaments;
        WWWForm form = new WWWForm();
        serverRequestHelper.SendRequestToServer(form, GameAPIs.turnamentImagesAPi, this, null);

    }
    private void OnRequestComplete_GetCurrentActiveTornaments(string response, GameObject gameObject)
    {
        // Do something with the response here
        if (response.StartsWith("Error:"))
            return;
        Debug.Log("call me");
        string jsonData = response;
        MainTornamentData data = JsonUtility.FromJson<MainTornamentData>(jsonData);
        CleanRecords(tornamentsImagesHolder.gameObject);
        Debug.Log($"Details : {jsonData}  {data.games.Count}");

        if (data.status == "success")
        {

            for (int i = 0; i < data.games.Count; i++)
            {
                // Instantiate a new prefab for each item in the data list
                GameObject methodBtn = Instantiate(tornamentImagePrefab, tornamentsImagesHolder);
                string Id = data.games[i].id;
                methodBtn.GetComponent<Button>().onClick
                    .AddListener(() =>
                    {
                        OpenSelectedTornament(Id);
                    });
            }

        }
       
    }
    public void OpenSelectedTornament(string id)
    {
        selectedTornamentId= id;
        mainPanel.SetActive(true);
        TornamentRanks();
       GetTornamentDetails();
    }

    void GetTornamentDetails()
    {
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += GetTornamentsDetails;
        WWWForm form = new WWWForm();
        serverRequestHelper.SendRequestToServer(form, (GameAPIs.turnamentDetailesAPi+"/"+selectedTornamentId), this, null);
    }
    private void GetTornamentsDetails(string response, GameObject gameObject)
    {
        // Do something with the response here
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        Debug.Log($"Details : {jsonData}");
        TournamentResponse data = JsonUtility.FromJson<TournamentResponse>(jsonData);
        if (data.status == "success") 
        {
            GameName.text = data.tournament_data.game_name;
            GameName2.text = data.tournament_data.game_name;
            startDate.text = data.tournament_data.start_date;
            tornamentId.text = data.tournament_data.id;
            prizePool.text = data.tournament_data.prize_pool;
            registerPlayers.text = data.registered_players.ToString();
            registerFee.text = data.tournament_data.register_fee+" Chips";

            startDate2.text = data.tournament_data.start_date;
            prizePool2.text = data.tournament_data.prize_pool;
            registerPlayers2.text = data.registered_players.ToString();
            registerFee2.text = data.tournament_data.register_fee+" Chips";
            minPaleyr.text = data.tournament_data.min_player;
            maxPaleyr.text = data.tournament_data.max_player;
        }
        MyTornamentDetailsRank();


    Debug.Log($"End Date : {data.tournament_data.end_date}");

    }

    void MyTornamentDetailsRank()
    {
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += GetMyTornamentDetailsRank;
        WWWForm form = new WWWForm();
        serverRequestHelper.SendRequestToServer(form, (GameAPIs.myturnamentrewardDataAPi + "/" + selectedTornamentId), this, null);
    }
    private void GetMyTornamentDetailsRank(string response, GameObject gameObject)
    {
        // Do something with the response here
        if (response.StartsWith("Error:"))
            return;
        //string jsonData = response;
        string jsonString = "{\"status\":\"success\",\"rank_rewards\":{\"1\":\"500\",\"2\":\"400\",\"3\":\"300\",\"4\":\"200\",\"5\":\"100\"}}";

        //RankRewards rankRewards = JsonUtility.FromJson<RankRewards>(jsonString);
        //Debug.Log($"Details : {rankRewards.rank_rewards}");
        //// Check if rankRewards is null
        //if (rankRewards == null)
        //{
        //    Debug.LogWarning("Failed to deserialize RankRewards object.");
        //    return;
        //}

        //// Check if rank_rewards dictionary is null
        //if (rankRewards.rank_rewards == null)
        //{
        //    Debug.LogWarning("rank_rewards dictionary is null.");
        //    return;
        //}

        //// Access the rank rewards
        //foreach (var kvp in rankRewards.rank_rewards)
        //{
        //    Debug.Log("Rank " + kvp.Key + " Reward: " + kvp.Value);
        //}



    }
    #endregion


    #region Show MainTornaments Ranks
    void TornamentRanks()
    {
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += GettornamentsRanks;
        WWWForm form = new WWWForm();
        serverRequestHelper.SendRequestToServer(form, GameAPIs.turnamentRankDataAPi, this, null);
    }

    private void GettornamentsRanks(string response, GameObject gameObject)
    {
        // Do something with the response here
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        MainTornamentData data = JsonUtility.FromJson<MainTornamentData>(jsonData);
        CleanRecords(tornamentsMainRanksHolder.gameObject);

        if (data.status == "success")
        {
            int j = 0;

            for (int i = 0; i < data.data.Count; i++)
            {
                j++;
                // Instantiate a new prefab for each item in the data list
                GameObject methodBtn = Instantiate(tornamentMainDataPrefab, tornamentsMainRanksHolder);
                methodBtn.GetComponent<TornamentData>().SetValues(j.ToString(),data.data[i].name, data.data[i].awards);
               
            }

        }

    }
    #endregion

    #region Register Tornamnet

    public void RegisterTornament()
    {
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete1;
        WWWForm form = new WWWForm();
        form.AddField("userid",GameAPIs.GetUserID().ToString());
        form.AddField("tournament_id",selectedTornamentId);
        serverRequestHelper.SendRequestToServer(form, GameAPIs.turnamentRegisterAPi, this, null);
    }

    private void ServerRequestHelper_OnRequestComplete1(string response, GameObject arg2)
    {
        // Do something with the response here
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        MainTornamentData data = JsonUtility.FromJson<MainTornamentData>(jsonData);

        if (data.status == "success")
        {
            ToastManager.instance.ShowError(data.message, true);
        }
        else
            ToastManager.instance.ShowError(data.message, false);
    }
    #endregion

    #region mytickets
   public void ShowMytickts() {
        
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
       // form.AddField("tournament_id", "1");
        serverRequestHelper.SendRequestToServer(form, GameAPIs.turnamentMyTicketAPi, this, null);

    }

    private void ServerRequestHelper_OnRequestComplete(string response, GameObject gameObject)
    {
        // Do something with the response here
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        MainTornamentData data = JsonUtility.FromJson<MainTornamentData>(jsonData);
        Debug.Log("Tornament: " + response+"   count  "+data.data.Count);

        CleanRecords(content.gameObject);

        if (data.status == "success")
        {
            for (int i = 0; i < data.data.Count; i++)
            {
                // Instantiate a new prefab for each item in the data list
                GameObject methodBtn = Instantiate(prefab, content);

                // Set values for the instantiated prefab
                Data chipData = data.data[i];
                methodBtn.GetComponent<MyTickData>().SetValues(chipData.id, chipData.tournament_type, chipData.ticket_type
                    , chipData.collection_time, chipData.expiry_time, chipData.status, chipData.tournament_id, chipData.userid);
            }

        }
    }
    void CleanRecords(GameObject content)
    {
        for (int i = 0; i < content.transform.childCount; i++)
        {
            Destroy(content.transform.GetChild(i).gameObject);
        }
    }
    #endregion

    #region ShowMy TornamentList
   public void ShowMyTornamentList()
    {
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += GetMyTornamentList;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID().ToString());
        serverRequestHelper.SendRequestToServer(form, GameAPIs.myturnamentListAPi, this, null);
    }

    private void GetMyTornamentList(string response, GameObject gameObject)
    {
        // Do something with the response here
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        MainTornamentData data = JsonUtility.FromJson<MainTornamentData>(jsonData);
        CleanRecords(myTornamentListHolder.gameObject);

        if (data.status == "success")
        {
            for (int i = 0; i < data.data.Count; i++)
            {
                // Instantiate a new prefab for each item in the data list
                GameObject methodBtn = Instantiate(myTornamentListDataPrefab, myTornamentListHolder);
                methodBtn.GetComponent<myTornamentListData>().SetValues(data.data[i].game_name, data.data[i].start_date,
                    data.data[i].tournament_id, data.data[i].ticket_id, data.data[i].rank, data.data[i].status, data.data[i].winning_amount);

            }

        }

    }
    #endregion


    [System.Serializable]
    public class MainTornamentData
    {
        public string status;
        public string message;
        public List<Data> data;
        public List<games> games;
    }
    [System.Serializable]
    public class Data
    {
        public string id;
        public string name;
        public string awards;
        public string game_name;
        public string game_id;
        public string userid;
        public string tournament_id;
        public string tournament_type;
        public string ticket_type;
        public string ticket_id;
        public string expiry_time;
        public string rank;
        public string start_date;
        public string status;
        public string collection_time;
        public string registered_players;
        public string winning_amount;
    }
    [System.Serializable]
    public class games
    {
        public string id;
        public string game_name;
        public string game_id;
    }
    [Serializable]
    public class TournamentData
    {
        public string id;
        public string game_name;
        public string game_id;
        public string register_fee;
        public string prize_pool;
        public string start_date;
        public string end_date;
        public string min_player;
        public string max_player;
        public string rank;
        public string award;
        public string date;
        public string status;
    }

    [Serializable]
    public class TournamentResponse
    {
        public string status;
        public TournamentData tournament_data;
        public int registered_players;
    }

    // Struct representing the rank rewards


    [System.Serializable]
    public class RankRewards
    {
        public string status;
        public Dictionary<string, string> rank_rewards;
    }
}
