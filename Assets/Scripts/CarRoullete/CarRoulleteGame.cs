using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;
using System;

public class CarRoulleteGame : MonoBehaviour
{
    public Car_BetManager car_BetManager;
    public TextMeshProUGUI timerText; // UI Text to display the timer
    public Text phaseText; // UI Text to display the current phase
    public Button betButton; // Button for betting

    private int currentSecond; // Current second from the server
    public bool isBettingPhase; // Flag to check if it's betting phase
    public string periodId; // Current period_id from the server
    public int winNumber; // Current period_id from the server

    private string timerApiUrl = "https://gamechanger.otomet.in/api/car_roullete/timer"; // Timer API endpoint
    private string gameDataApiUrl = "https://gamechanger.otomet.in/api/car_roullete"; // Game data API endpoint

    public static event Action isBettingStart;
    public static event Action isBettingStop;

    Car_HistoryManager historyManager;
    void OnEnable()
    {
        historyManager=FindObjectOfType<Car_HistoryManager>();
        winNumber = -1;
        // Initialize UI
        timerText.text = "0";
        phaseText.text = "Waiting for server...";
        betButton.interactable = false;

        // Start the game by fetching server data
        StartCoroutine(InitializeGame());
        historyManager.GetResults();
    }

    IEnumerator InitializeGame()
    {
        //fetch period id at start
        yield return StartCoroutine(FetchPeriodId());

        // Fetch server data to initialize the game
        yield return StartCoroutine(FetchServerData());

        // Start the game loop based on the fetched data
        StartGameLoop();
    }

    void StartGameLoop()
    {
        
        // Determine the phase based on currentSecond
        if (currentSecond >= 0 && currentSecond <= 15 || currentSecond >= 31 && currentSecond <= 45)
        {
            car_BetManager.ResetBettingText();
            StartBettingPhase();
            isBettingStart?.Invoke();
        }
        else if (currentSecond >= 16 && currentSecond <= 30 || currentSecond >= 46 && currentSecond <= 60)
        {
           

            // GetWin(currentSecond,periodId);
            StartResultPhase();

        }

    }

    void StartBettingPhase()
    {
        isBettingPhase = true;
        phaseText.text = "Betting Phase";
        betButton.interactable = true;
        winNumber = -1;
        // Calculate the remaining time for betting
        int remainingTime;
        if (currentSecond >= 0 && currentSecond <= 15)
        {
            remainingTime = 15 - currentSecond;
        }
        else
        {
            remainingTime = 45 - currentSecond;
        }

        // Start the countdown timer
        StartCoroutine(CountdownTimer(remainingTime, true));
    }

    void StartResultPhase()
    {
        isBettingPhase = false;
        phaseText.text = "Result Phase";
        betButton.interactable = false;

        // Calculate the remaining time for the result phase
        int remainingTime;
        if (currentSecond >= 16 && currentSecond <= 30)
        {
            remainingTime = 30 - currentSecond;
        }
        else
        {
            remainingTime = 60 - currentSecond;
        }

       
        // Start the countdown timer (show 0 during result phase)
        StartCoroutine(CountdownTimer(remainingTime, false));

        // Fetch the period_id during the result phase
        StartCoroutine(FetchPeriodId());
        if(remainingTime>=7&&winNumber!=-1)
        FindObjectOfType<CarRoulletManager>().StartRouletteByCarID(winNumber.ToString(), currentSecond);
    }

    IEnumerator CountdownTimer(int startTime, bool isBetting)
    {
        bool calWin = false;
        int timeLeft = startTime;
        while (timeLeft >= 0)
        {
            // Update the timer text only during betting phase
            timerText.text = isBetting ? timeLeft.ToString() : "0";
            if (timeLeft <= 0)
            {
                isBettingPhase = false;
                isBettingStop?.Invoke();
                //if (!startFinder&&!isBetting)
                //{
                //    Debug.Log("StartFinder");
                //    startFinder = true;
                //    FindObjectOfType<CarRoulletManager>().StartRouletteByCarID(winNumber.ToString(), currentSecond);
                //}

            }
            if (isBetting && (timeLeft > 1 && timeLeft <= 2))
            {
                if (!calWin)
                {
                    GetWin(currentSecond,periodId);
                    calWin = true;
                    Debug.Log("CallWin");
                }
            }
            yield return new WaitForSeconds(1);
            timeLeft--;
            
        }

        // When the timer ends, fetch the updated server data
        yield return StartCoroutine(FetchServerData());

        // Restart the game loop with the updated data
        StartGameLoop();
    }

    IEnumerator FetchServerData()
    {
        // Create a UnityWebRequest to fetch timer data from the API
        using (UnityWebRequest webRequest = UnityWebRequest.Get(timerApiUrl))
        {
            // Send the request and wait for the response
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error fetching server data: " + webRequest.error);
            }
            else
            {
                // Parse the JSON response
                string jsonResponse = webRequest.downloadHandler.text;
                TimerData timerData = JsonUtility.FromJson<TimerData>(jsonResponse);
                //if(timerData.st)
                // Update currentSecond and phase
                currentSecond = timerData.current_second;
                Debug.Log("Fetched timer data: " + jsonResponse);
            }
        }
    }

    IEnumerator FetchPeriodId()
    {
        // Create a UnityWebRequest to fetch game data (including period_id) from the API
        using (UnityWebRequest webRequest = UnityWebRequest.Get(gameDataApiUrl))
        {
            // Send the request and wait for the response
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error fetching game data: " + webRequest.error);
            }
            else
            {
                // Parse the JSON response
                string jsonResponse = webRequest.downloadHandler.text;
                GameData gameData = JsonUtility.FromJson<GameData>(jsonResponse);

                // Update period_id
                periodId = gameData.data.period_id;
                Debug.Log("Current period_id: " + periodId);
            }
        }
    }

    System.Diagnostics.Stopwatch timerToGetResult;
    public void GetWin( float remingSeconds,string pid)
    {
        timerToGetResult = new System.Diagnostics.Stopwatch();
        WWWForm form = new WWWForm();
        
        form.AddField("period", pid);
        StartCoroutine(FetchWinNumber(form, remingSeconds,pid));
    }

    //get win number
    IEnumerator FetchWinNumber(WWWForm form,float seconds,string id)
    {
        // Create a UnityWebRequest to fetch game data (including period_id) from the API
        using (UnityWebRequest webRequest = UnityWebRequest.Post(GameAPIs.car_roulette_getWinNumberApis,form))
        {
            // Send the request and wait for the response
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error fetching game data: " + webRequest.error);
            }
            else
            {
                // Parse the JSON response
                string jsonResponse = webRequest.downloadHandler.text;
                GameData gameData = JsonUtility.FromJson<GameData>(jsonResponse);
                if (gameData.status.StartsWith("success"))
                {
                    if (timerToGetResult.Elapsed.TotalSeconds > 2.5)
                    {
                        Debug.Log("Slow Server");
                        yield break;
                    }
                    Debug.Log("Server Response Time "+ timerToGetResult.Elapsed.TotalSeconds);
                   
                    winNumber = int.Parse(gameData.win_number);
                   // winNumber = 4;
                   // FindObjectOfType<CarRoulletManager>().StartRouletteByCarID(winNumber.ToString(), seconds);
                  //  FindObjectOfType<CarRoulletManager>().StartRoulette(winNumber, seconds);
                    Debug.Log($"Current Win Number {gameData.win_number} For P_ID {id}");
                }
                else
                {
                    Debug.Log("Server Error for win and pI  "+webRequest.error+" ID "+periodId);
                }
            }
        }
    }

    // Button click handler for betting
    public void OnBetButtonClicked()
    {
        if (isBettingPhase)
        {
            Debug.Log("Bet placed with period_id: " + periodId);
            // Add your betting logic here, using the period_id
        }
    }

    // Class to parse timer data
    [System.Serializable]
    public class TimerData
    {
        public string time;
        public string phase;
        public int current_second;
    }

    // Class to parse game data
    [System.Serializable]
    public class GameData
    {
        public string status;
        public string message;
        public string win_number;
        public GameDataDetails data;
    }

    [System.Serializable]
    public class GameDataDetails
    {
        public string id;
        public string name;
        public string period_id;
    }


   

   
}
