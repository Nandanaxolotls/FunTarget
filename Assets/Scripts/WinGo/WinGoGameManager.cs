using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinGoGameManager : MonoBehaviour
{
    public WG_MyBetsHistory wG_MyBetsHistory;
    public WG_GameHistory wG_GameHistory;
    public Text minutesTens, minutesOnes;
    public Text secondsTens, secondsOnes;
    public Text fiveSecondsTxtfiled; // Optional: assign this in the Inspector if you want to display messages in the UI.

    public Text roundTxt;
    public Text roundperiodIdTxt;
    private int remainingSeconds;
    private bool isCountingDown = false;

    [Header("ResultPopup")]
    public GameObject resultPopup;
    public Text headerTxt;
    public Text colorTxt;
    public Text numberTxt;
    public Text bigSmallTxt;
    public Text winLossTxt;
    public Text amountTxt;
    public Text periodIdTxt;
    public Text rounndTypeTxt;

    [Header("BettingSuccessPopup")]
    public GameObject betSuccessPopup;
    [Header("FiveSuccessPopup")]
    public GameObject fiveSecondsPopup;

    [HideInInspector]
    public int selectedRoundIndex = 0; // Tracks the selected round

    // Add this line to define the timer
    private float timer = 0f; // Initialize timer to track the time passed

    int roundWinType = 0; // 0 now result, 1 for Win , 2 for Loss

    string currentperiodId;
    string periodIdUseForRoundResults;
    int selectedRoundIndexForResults;
    bool roundIsRestart;

    public static event Action OnChangeRoud;
    void OnEnable()
    {
        
        GetRoundData(0);
        roundWinType= 0;
        periodIdUseForRoundResults = "";
        selectedRoundIndexForResults = 0;
        roundIsRestart = false;
    }


    #region Get Round Data
    // Method to fetch round data from the server
    int n_CurrentRound = -1;
    public void GetRoundData(int roundIndex)
    {
        Debug.Log("round data call");
        //OnChangeRoud?.Invoke();
        
       // selectedRoundIndex = roundIndex;
        n_CurrentRound= roundIndex;
        ServerRequestHelper serverRequest = new ServerRequestHelper();
        serverRequest.OnRequestComplete += ServerResponseForRoundsData;

        WWWForm form = new WWWForm();
        serverRequest.SendRequestToServer(form, GameAPIs.tc_LotryRoundApi, this, null);
    }

    // Method to handle the server response
    private void ServerResponseForRoundsData(string response, GameObject arg2)
    {

        if (response.StartsWith("Error:"))
            return;
        Debug.Log("Call API Round Data");
        string jsonData = response;
        Rounds data = JsonUtility.FromJson<Rounds>(jsonData);
        if (data.status == "success")
        {
            selectedRoundIndex = n_CurrentRound;
            // Start the countdown for the selected round
            OnChangeRoud?.Invoke();
            currentperiodId = data.data[selectedRoundIndex].period_id;

            //if (!roundIsRestart)
            //{
            //    periodIdUseForRoundResults = data.data[selectedRoundIndex].period_id;
            //    selectedRoundIndexForResults = selectedRoundIndex;
            //    selectedRoundIndexForResults++;
            //    roundIsRestart = true;
            //}

            //if (selectedRoundIndexForResults != selectedRoundIndex)
            //{
            //    periodIdUseForRoundResults = data.data[selectedRoundIndex].period_id;
            //    selectedRoundIndexForResults = selectedRoundIndex;
            //    selectedRoundIndexForResults++;
            //}

            remainingSeconds = data.data[selectedRoundIndex].remaining_seconds;
            Debug.Log($"Starting {data.data[selectedRoundIndex].name} with {remainingSeconds} seconds remaining.");

            // Start the countdown
            isCountingDown = true;

            roundTxt.text = data.data[selectedRoundIndex].minutes + " Minute";
            roundperiodIdTxt.text = data.data[selectedRoundIndex].period_id;
        }
    }

    #endregion

    #region Get Roound Result

    // Method to fetch round Result from the server
    public void GetRoundResult()
    {
        int round = selectedRoundIndex;
        round++;
        ServerRequestHelper serverRequest = new ServerRequestHelper();
        serverRequest.OnRequestComplete += ServerResponseForRoundsResult;
        Debug.Log("Call API Round Result" );

        WWWForm form = new WWWForm();
        form.AddField("game_id", round);
        serverRequest.SendRequestToServer(form, GameAPIs.tc_LotryResultApi, this, null);
    }

    // Method to handle the server response
    private void ServerResponseForRoundsResult(string response, GameObject arg2)
    {

        if (response.StartsWith("Error:"))
        {
            ResetRoundTempData();

            return;
        }
        Debug.Log("Call API Round Result call");

        string jsonData = response;
        Rounds data = JsonUtility.FromJson<Rounds>(jsonData);
        if (data.status == "success")
        {


        }
        else
        {
            ResetRoundTempData();

        }

    }


    #endregion


    #region Check Win/Loss
    public void CheckWinOrLoss()
    {
       // Debug.Log($"Bet Round {selectedRoundIndexForResults} current Round {selectedRoundIndex + 1}");
        Debug.Log($"Bet Round {(selectedRoundIndex+1)} current Round {(selectedRoundIndex + 1)}");
        //if (selectedRoundIndexForResults != (selectedRoundIndex + 1))
        //{
        //    Debug.Log("User Switch The Round");
        //    return;
        //}
        ServerRequestHelper serverRequest = new ServerRequestHelper();
        serverRequest.OnRequestComplete += ServerResponseForWinLoss;
        Debug.Log("Call API Round Result WinLoss");

        WWWForm form = new WWWForm();
        form.AddField("userid",GameAPIs.GetUserID());
        form.AddField("game_id",(selectedRoundIndex+1));
       // form.AddField("game_id",selectedRoundIndexForResults);
       // form.AddField("period_id", "20242110101");
        form.AddField("period_id", currentperiodId);
        //form.AddField("period_id", periodIdUseForRoundResults);

        //Debug.Log($"P ID =  { periodIdUseForRoundResults} userID {GameAPIs.GetUserID()} and Game ID {selectedRoundIndexForResults}");
        Debug.Log($"P ID =  { currentperiodId} userID {GameAPIs.GetUserID()} and Game ID {(selectedRoundIndex+1)}");
        serverRequest.SendRequestToServer(form, GameAPIs.tc_LotryCheckWinLossApi, this, null);
    }

    // Method to handle the server response
    private void ServerResponseForWinLoss(string response, GameObject arg2)
    {

        if (response.StartsWith("Error:"))
        {
            ResetRoundTempData();
            return;
        }
        Debug.Log("Call API Round Result call WinLoss");

        string jsonData = response;
        Debug.Log(jsonData + "json data    \n ");

        Rounds data = JsonUtility.FromJson<Rounds>(jsonData);
        if (data.status == "success")
        {
            Debug.Log($" round Status {data.round_status}");
            if (data.round_status == "Win")
            {
                //roundWinType = 1;
                headerTxt.text = "Congratulation";
                winLossTxt.text = "WIN";
                periodIdTxt.text = data.period_id;
                amountTxt.text = data.amount;
                numberTxt.text = data.win_number;
                colorTxt.text = data.win_color;
                bigSmallTxt.text = data.big_small;
            }
            else if(data.round_status == "Loss")
            {
                //roundWinType = 2;
                headerTxt.text = "Try Again";
                winLossTxt.text = "LOSS";
                periodIdTxt.text = data.period_id;
                amountTxt.text = data.amount;
                numberTxt.text = data.win_number;
                colorTxt.text = data.win_color;
                bigSmallTxt.text = data.big_small;
                //  colorTxt.text = data.data[selectedRoundIndexForResults].color;

                resultPopup.gameObject.SetActive(true);

            }
            else
            {
                //roundWinType = 0;

            }

            //GetRoundResult();

        }
        else
        {
            ResetRoundTempData();
        }

    }

    private void ResetRoundTempData()
    {
        //roundWinType = 0;
        //periodIdUseForRoundResults = currentperiodId;
        //selectedRoundIndexForResults = selectedRoundIndex;
        //selectedRoundIndexForResults++;
    }

    #endregion


    #region Betting 
    public void PlaceBet(int amount,int betNum,string type=null)
    {

        PlaceBetInGame(amount,betNum,type);
    }


    public void PlaceBetInGame(int amount,int betnum ,string val)
    {
        int round = selectedRoundIndex;
        round++;
        ServerRequestHelper serverRequest = new ServerRequestHelper();
        serverRequest.OnRequestComplete += ServerResponseForPlaceBet;
        Debug.Log("Call API PLace Bet Int");
        Debug.Log(GameAPIs.GetUserID());
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        form.AddField("game_id", round);
        if(betnum>=10)
        form.AddField("betting_on", val);
        else
        form.AddField("betting_on", betnum);
        //form.AddField("period_id", periodIdUseForRoundResults);
        form.AddField("period_id", currentperiodId);
        form.AddField("amount", amount);

        serverRequest.SendRequestToServer(form, GameAPIs.tc_LotryPlaceBetApi, this, null);
        Debug.Log($"Place Bet User ID{GameAPIs.GetUserID()} game ID {round} PID {currentperiodId}");
    }

    // Method to handle the server response
    private void ServerResponseForPlaceBet(string response, GameObject arg2)
    {

        if (response.StartsWith("Error:"))
        {
            roundWinType = 0;
            periodIdUseForRoundResults = currentperiodId;
            selectedRoundIndexForResults = selectedRoundIndex;
            selectedRoundIndexForResults++;
            Debug.Log("error place bet");
            return;
        }
        string jsonData = response;
        Rounds data = JsonUtility.FromJson<Rounds>(jsonData);

        Debug.Log("bet stu " + data.status);
        if (data.status == "success")
        {
            Debug.Log(data.message) ;
            betSuccessPopup.SetActive(true);
            wG_MyBetsHistory.GetMyBetsHistory();

        }

    }


    #endregion
    // Update is called once per frame
    void Update()
    {
        if (isCountingDown)
        {
            // Increment the timer with delta time
            timer += Time.deltaTime; // timer needs to be defined as a private float variable

            // Check if a second has passed
            if (timer >= 1f)
            {
                timer -= 1f; // Reduce the timer by 1 second
                remainingSeconds = Mathf.Max(remainingSeconds - 1, 0);
                UpdateTimeDisplay(remainingSeconds);

                // Check if we need to show a message at 5 seconds
                if (remainingSeconds <= 5)
                {
                    ShowTimeRunningOutMessage();
                    if(SoundManager.instance)
                    SoundManager.instance.PlayCounDownSound();
                }

                // Check if the timer reaches 0 to restart the round
                if (remainingSeconds <= 0)
                {
                    Invoke(nameof(HideTimeRunningOutMessage), 1f);
                    isCountingDown = false;  // Stop counting down
                  
                    //here call result
                    //Invoke(nameof( RoundUpShowReslut),1.5f);
                    Invoke(nameof(CheckWinOrLoss),1f);
                    Invoke(nameof(RestartRound),2.5f);
                    Invoke(nameof(UpdateGameHistory),1.5f);

                }
            }
        }


    }

    void UpdateGameHistory()
    {
        wG_GameHistory.GetMyGameHistory();
    }
    // Convert the remaining seconds to hours, minutes, and seconds and update the display
    private void UpdateTimeDisplay(int totalSeconds)
    {
        // Convert total seconds to hours, minutes, and seconds
        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        // Split each time component into tens and ones digits
        minutesTens.text = (minutes / 10).ToString();
        minutesOnes.text = (minutes % 10).ToString();
        secondsTens.text = (seconds / 10).ToString();
        secondsOnes.text = (seconds % 10).ToString();

        if (totalSeconds <= 5)
        {
            fiveSecondsTxtfiled.text = (seconds % 10).ToString();
        }
    }

    // Method to display a message when 5 seconds remain
    private void ShowTimeRunningOutMessage()
    {
        Debug.Log("Time is running out! Only 5 seconds remaining.");
        fiveSecondsPopup.SetActive(true);
    } 
    private void HideTimeRunningOutMessage()
    {
        fiveSecondsPopup.SetActive(false);
    }
    
    // Method to restart the round and fetch the latest round data
    private void RestartRound()
    {
       
        // Fetch the latest data for the selected round from the server
        GetRoundData(selectedRoundIndex);
        // The countdown will automatically restart when new data is received in the `ServerResponseForRoundsData` method
    }

    // Classes to map the JSON data
    [System.Serializable]
    public class Rounds
    {
        public string status;
        public string message;
        public string period_id;
        public string amount;
        public string betting_on;
        public string win_number;
        public string win_color;
        public string big_small;
        public string game_name;
        public string round_status;

        public Data[] data;
    }

    [System.Serializable]
    public class Data
    {
        public int id;
        public string game_id;
        public string period;
        public string period_id;
        public string color;
        public string number;
        public string win_amount;
        public string loss_amount;
        public string name;
        public string minutes;
        public string status;
        public string date;
        public int remaining_seconds;
    }
}
