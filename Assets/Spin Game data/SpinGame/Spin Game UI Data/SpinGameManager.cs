using Curiologix;
using Photon.Pun.Demo.Asteroids;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using static BetManager;
public class SpinGameManager : MonoBehaviour
{
    #region for custom bet Amount

    [System.Serializable]
    public struct NumbersAndText
    {
        public int number;
        public List<Text> betTexts;
    }

    #endregion

    public FunTargetCounter[] targetCounter;
    int Selectedbet=-1;//set by me for new funtarget
    public List<Text> betShowText;
    public List<GameObject> betShowGreenImage;
    public List<Text> LastTenresulttexts;
    public List<GameObject> betOutline;

    public List<Button> betBtns; 

    public Button cancelBetBtn;
    public Text winnerText;

    public Text betOkText;
    public FortuneWheel wheel;

    public Text guideTxt;
    public LoginManager loginManager;

    [Header("For Custom Bets numbers")]
    public List<NumbersAndText> numbersAndTexts;
    private void OnEnable()
    {
        WWWForm form = new WWWForm();
        StartCoroutine(GetLastResults(GameAPIs.funTargetFinalresultApi, form));

        SetWinnerText();
        SetBetCounttext();
        winnerText.text = GameAPIs.GetUserWinChips().ToString();
        CheckSession(PlayerPrefs.GetString("MobileNumber"));
    }

    public void PlaySpinSound(bool val)
    {
        if(val)
        GetComponent<AudioSource>().Play();
        else
        GetComponent<AudioSource>().Stop();
    }
    public void SelectedBetFun(int bet)
    {
        Selectedbet = bet;
    }
    public void ResetBetTxt()
    {
        for (int i = 0; i < betShowText.Count; i++)
        {
            betShowText[i].text = "0";
            betShowGreenImage[i].SetActive(false);// = "0";
        }
        SetBetCounttext();
        ResetAlCustomlBet();
        pendingBets.Clear();

    }

    public void ToggleBetBtns(bool state)
    {
        foreach(var btn in betBtns)
        {
            btn.enabled = state; 
        }
    }

    public FunTTimeManager time;
    public void ShowOutlineBet(int j)
    {
        for (int i = 0; i < betOutline.Count; i++)
        {
            betOutline[i].SetActive(false);
        }
        betOutline[j].SetActive(true);
    }
    public void BetShowTextFUN(int i)
    {
        if (!time.isBettingEnable)
            return;
        if (Selectedbet <= -1)
            return;
        betShowGreenImage[i].SetActive(true);
        int amount = int.Parse(betShowText[i].text);
        amount = amount + Selectedbet;
        betShowText[i].text =amount.ToString();
    }

    private void Update()
    {
   
    }

    int popupId;
    public void SetPopupID(int id)
    {
        popupId = id;
    }
    public void BetShowTextFUNNew(int i)
    {
        if (!time.isBettingEnable)
            return;
        if (Selectedbet <= -1)
            return;
        //betShowGreenImage[i].SetActive(true);
        int amount = int.Parse(numbersAndTexts[popupId].betTexts[i].text);
        amount = amount + Selectedbet;
        numbersAndTexts[popupId].betTexts[i].text = amount.ToString();
    }
    void ResetAlCustomlBet()
    {
        for (int i = 0; i < numbersAndTexts.Count; i++)
        {
            for (int j = 0; j < numbersAndTexts[i].betTexts.Count; j++)
            {
                numbersAndTexts[i].betTexts[j].text = "0";
            }
        }
    }
    public void Home()
    {
        if(GameManager.gameManager)
        {
            GameManager.gameManager.CloseSpwnGame();
            pendingBets.Clear();
        }
    }

    public void ExitGame()
    {
        Application.Quit();
    }



    #region FunBetting


    public Dictionary<int, int> pendingBets = new Dictionary<int, int>();
    public int numberCount;
    public void PlaceBetStoreData(int number)
    {
        if (Selectedbet < 1)
            return;

        if(pendingBets.Count<0)
        {
            betOkBtn.interactable = false;
        }
        else
        {
            betOkBtn.interactable = true;
        }

        // If number already has a bet, add to it (optional)
        if (pendingBets.ContainsKey(number))
            pendingBets[number] += Selectedbet;
        else
            pendingBets[number] = Selectedbet;

        Debug.Log($"Stored bet => Number: {number}, Amount: {pendingBets[number]}");
        numberCount += Selectedbet;
        SetBetCounttext($"{pendingBets.Count} (Bet={numberCount})");
        CheckSession(PlayerPrefs.GetString("MobileNumber"));
    }

    public void PlaceBet(int number)
    {
        if (!time.isBettingEnable)
            return;
        if (Selectedbet < 1)
            return;
       
        Debug.Log($"place on {number}");
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        form.AddField("amount", Selectedbet);
        form.AddField("number", number);
        form.AddField("period_id", time.periodId);
        Debug.Log("userid:" + GameAPIs.GetUserID());
        serverRequestHelper.SendRequestToServer(form, GameAPIs.funTargetplaceBetApi, this, null);

    }
    public bool betplaced;
    public void PlaceAllStoredBets()
    {
        if (!time.isBettingEnable)
            return;
        if (pendingBets.Count == 0)
        {
            Debug.Log("=== NO PENDING BETS TO PLACE ===");
            return;
        }

        Debug.Log($"=== PLACING {pendingBets.Count} BETS ===");

        betOkBtn.interactable = false;
        FunTTimeManager timeManager = FindObjectOfType<FunTTimeManager>();

        foreach (var bet in pendingBets)
        {
            int number = bet.Key;
            int amount = bet.Value;

            // ? LOG WHAT WE ARE SENDING
            Debug.Log($"=== SENDING BET ? userid:{GameAPIs.GetUserID()} | number:{number} | amount:{amount} | period_id:{timeManager.periodId}");


            // your existing place bet code
            ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
            serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete;

            WWWForm form = new WWWForm();
            form.AddField("userid", GameAPIs.GetUserID());
            form.AddField("amount", amount);
            form.AddField("number", number);
            form.AddField("period_id", timeManager.periodId);

            serverRequestHelper.SendRequestToServer(form, GameAPIs.funTargetplaceBetApi, this, null);
        }
        betplaced = true;
        cancelBetBtn.interactable = false;
      BlinkImgBetOk.GetComponent<BlinkEffect>().ResetData();
        guideTxt.text = "Bet placed successfully";
        // Optional: Clear bets after placing
        pendingBets.Clear();
    }

    public void OnBetOkButtonPressed()
    {
        PlaceAllStoredBets();
    }


    private void ServerRequestHelper_OnRequestComplete(string response, GameObject gameObject)
    {
        Debug.Log("=== BET RESPONSE FROM SERVER: " + response);
        // Do something with the response here
        if (response.StartsWith("Error:"))
        {
            Debug.LogError("=== BET FAILED: " + response);
            return;
        }


        GetTotalBetsAmountAndCount();

        //for (int i = 0; i < targetCounter.Length; i++)
        //{
        //    targetCounter[i].YourFunctionName();
        //}



    }
    #endregion

    #region ShowWinnerAmount
    public void GetWinnerAmount()
    {
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete1;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        serverRequestHelper.SendRequestToServer(form, GameAPIs.funTargetWinBetApi, this, null);
    }

    private void ServerRequestHelper_OnRequestComplete1(string response, GameObject arg2)
    {
        if (response.StartsWith("Error:"))
        {
            Debug.Log("Received Winner Error  " + response + "\n "+GameAPIs.GetUserID());
            return;
        }
        Debug.Log("Received Winner Amount " + response);
        string jsonData = response;
        LastResult data = JsonUtility.FromJson<LastResult>(jsonData);
        Debug.Log("Win Amount : " + data.win_bets);
       // SetWinnerText(data.win_bets);
    }
    public void SetWinnerText(string amount="0")
    {
        winnerText.text = amount;
    }
    #endregion

    #region total Bets Amount and Count
    public void GetTotalBetsAmountAndCount()
    {

        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete2;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        serverRequestHelper.SendRequestToServer(form, GameAPIs.funTargetTotalBetsCounApi, this, null);

    }

    private void ServerRequestHelper_OnRequestComplete2(string response, GameObject arg2)
    {
        if (response.StartsWith("Error:"))
        {
            Debug.Log("Received Count Error  " + response + "\n " + GameAPIs.GetUserID());
            return;
        }
        Debug.Log("Received Count Amount " + response);
        string jsonData = response;
        LastResult data = JsonUtility.FromJson<LastResult>(jsonData);

      


    }
    public void SetBetCounttext(string val="0(Bet=0)")
    {
        betOkText.text = val;
       
    }
    #endregion

    #region Cancel all bets

    public Image BlinkImg;
    public Image BlinkImgBetOk;
    public void TakeBtn()
    {
       
       // FunTTimeManager.isBettingEnable = false;
        cancelBetBtn.interactable = false;
        StartCoroutine(PostTakeAPI());
      BlinkImg.GetComponent<BlinkEffect>().enabled = false;
    }

    public WalletManager wallet;

    public IEnumerator PostTakeAPI()
    {
        string url = "https://playkhelojeeto.in/api/Funtarget_v2/take";

        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());

        using (UnityWebRequest request = UnityWebRequest.Post(url, form))
        {
            request.certificateHandler = new BypassCertificateHandler(); // if needed
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("API Error: " + request.error);
              
                yield break;
            }

            string json = request.downloadHandler.text;
            Debug.Log("API Response: " + json);

            TakeResponse data = JsonUtility.FromJson<TakeResponse>(json);
            winnerText.text = data.win_wallet.ToString();
            WalletManager.instance.LoadChipsFromServer();
            guideTxt.text = data.message;
           
        }
    }



    [System.Serializable]
    public class TakeResponse
    {
        public string status;
        public string message;
        public int win_wallet;
    }

    public void CancelStoredBets()
    {
        pendingBets.Clear();
    }

    public void CancelAllBets()
    {
        FunTTimeManager timeManager = FindObjectOfType<FunTTimeManager>();
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete3; 
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        form.AddField("period_id", timeManager.periodId);
        serverRequestHelper.SendRequestToServer(form, GameAPIs.funTargetCancelAllBetsApi, this, null);
        betOkBtn.interactable = true;

    }

    public Button betOkBtn;
    private void ServerRequestHelper_OnRequestComplete3(string response, GameObject arg2)
    {
        if (response.StartsWith("Error:"))
        {
            Debug.Log("Received Bets Error  " + response + "\n " + GameAPIs.GetUserID());
            return;
        }

        Debug.Log("Received Bets Cancel");
        ResetBetTxt();
        numberCount = 0;
      //  SetWinnerText();
    }

    #endregion


    #region cancel last Bet
    public void CancelLasBet()
    {
        FunTTimeManager timeManager = FindObjectOfType<FunTTimeManager>();
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete4;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        form.AddField("period_id", timeManager.periodId);
        serverRequestHelper.SendRequestToServer(form, GameAPIs.funTargetCancelLastBetsApi, this, null);
    }

    private void ServerRequestHelper_OnRequestComplete4(string response, GameObject arg2)
    {
        if (response.StartsWith("Error:"))
        {
            Debug.Log("Received Bets Error  " + response + "\n " + GameAPIs.GetUserID());
            return;
        }

        Debug.Log("Received Bets Cancel");
        ResetBetTxt();
       // SetWinnerText();
    }

    #endregion

    #region GetLast10 Results
    public void ShowLastResultsFromServer()
    {
       
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_fromServer;
        WWWForm form = new WWWForm();
        serverRequestHelper.SendRequestToServer(form, GameAPIs.funTargetFinalresultApi, this, null);

    }
    public IEnumerator GetLastResults(string apiURL, WWWForm form)
    {
        using (UnityWebRequest req = UnityWebRequest.Post(apiURL, form))
        {
            // Optional: if you need to bypass HTTPS certificate
            req.certificateHandler = new BypassCertificateHandler();

            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("API Error: " + req.error);
                yield break;
            }

            // Parse response
            string json = req.downloadHandler.text;
            Debug.Log("Response: " + json);
            Debug.Log("=== LAST 10 RESULTS RAW JSON === " + json); // ? ADD THIS
            // Convert to class
            LastResult data = JsonUtility.FromJson<LastResult>(json);

            // Assign UI text
            AssignLastResults(data);
        }
    }
    private void AssignLastResults(LastResult data)
    {
        Debug.Log("=== ASSIGN LAST RESULTS COUNT: " + data.last_res.Count);
        int index = 0;

        foreach (Results r in data.last_res)
        {
            LastTenresulttexts[index].text = r.win_number;
            index++;
        }

        // Save the latest winning number
        PlayerPrefs.SetInt("LastNum", int.Parse(data.last_res[0].win_number));
        Debug.Log("Last Num stored as : " + int.Parse(data.last_res[0].win_number));
        PlayerPrefs.Save();
        wheel.SetInitialSegment(PlayerPrefs.GetInt("LastNum", 0));
    }

   private void ServerRequestHelper_fromServer(string response, GameObject gameObject)
{
    if (response.StartsWith("Error:"))
        return;

    Debug.Log("=== FROM SERVER RAW: " + response);
    
    LastResult data = JsonUtility.FromJson<LastResult>(response);
    
    for (int i = 0; i < data.last_res.Count; i++)
    {
        if (i >= LastTenresulttexts.Count) break; // bounds safety
        LastTenresulttexts[i].text = data.last_res[i].win_number;
        Debug.Log($"Set text[{i}] = {data.last_res[i].win_number}");
    }

    PlayerPrefs.SetInt("LastNum", int.Parse(data.last_res[0].win_number));
    PlayerPrefs.Save();
}
    #endregion


    #region

    [System.Serializable]
    public class SessionApiResponse
    {
        public string status;
        public string message;
        public string current_login_session;
    }

    public void CheckSession(string phone)
    {
        StartCoroutine(CheckSessionCoroutine(phone));
    }
  

    IEnumerator CheckSessionCoroutine(string phone)
    {
        WWWForm form = new WWWForm();
        form.AddField("phone", phone);

        using (UnityWebRequest www = UnityWebRequest.Post(GameAPIs.funTargetMatchSessionApi, form))
        {
            www.timeout = 10;

            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Session Check Failed: " + www.error);
                yield break;
            }

            string json = www.downloadHandler.text;
            Debug.Log("Session API Response: " + json);

            SessionApiResponse response = JsonUtility.FromJson<SessionApiResponse>(json);

            string storedSession = PlayerPrefs.GetString("login_session", "");

            if (response.status == "success")
            {
                if (storedSession != response.current_login_session)
                {
                    Debug.LogWarning("SESSION MISMATCH! Logging out!");

                    // Logout user
                    PlayerPrefs.DeleteKey("login_session");
                    PlayerPrefs.Save();
                    loginManager.LogOUT();
                  //  ShowSessionExpiredPopup();
                }
                else
                {
                    Debug.Log("Session Verified. Same device.");
                }
            }
            else
            {
                Debug.LogWarning("API returned failed status.");
            }
        }
    }


    #endregion

    [System.Serializable]
    public class LastResult
    {
        public string status;
        public string win_bets;
        public string total_bet_amount;
        public string total_bet_count;

        public List<Results> last_res;
    }

    [System.Serializable]
    public class Results
    {
        public string win_number;
    }
}
