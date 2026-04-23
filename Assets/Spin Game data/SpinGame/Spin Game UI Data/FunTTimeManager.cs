using Curiologix;
using Photon.Pun.Demo.PunBasics;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class FunTTimeManager : MonoBehaviour
{
    public testMyapi _testMyapi;
    public FortuneWheel fortunewheel;
    public Text timerTxt;
    public float totalTime;
    public bool startTime;
    float timeRemaing ;
    public  bool isBettingEnable;
    public static event Action onTimeStart;
    public int periodId=-1;

    private void OnEnable()
    {
        isBettingEnable = true;
        // GetServerTime();
        //fortunewheel.onClickSpinNow();

        Invoke(nameof(StartGetTimer),1f);
    }

    void StartGetTimer()
    {
        onTimeStart?.Invoke();

    }
    private void Start()
    {
        if (int.Parse(fortunewheel.spinGameManager.winnerText.text) > 0)
        {
            fortunewheel.spinGameManager.BlinkImg.GetComponent<BlinkEffect>().enabled = true;
        }
        else
        {
            fortunewheel.spinGameManager.BlinkImg.GetComponent<BlinkEffect>().ResetData();

        }
    }
    public void StartTimer(float timer)
    {
        fortunewheel.arrowAnim.enabled = true;
        //ToggleTickSound();
        timeRemaing = timer;
        totalTime = timeRemaing;
        startTime = true;
    }
    bool getNumbercall;
    private void Update()
    {
        
      //  Debug.Log("isBettingEnable " + isBettingEnable);
        if (!startTime)
            return;
        totalTime -= Time.deltaTime;
       // timerTxt.text = totalTime.ToString("NO");
        timerTxt.text = $"{(int)(totalTime / 60):00}:{(int)(totalTime % 60):00}";
        if (totalTime>0 && totalTime<10 && getNumbercall==false)
        {
           fortunewheel.arrowAnim.enabled = false;
            fortunewheel.spinGameManager.guideTxt.text = "bet time over";
            fortunewheel.spinGameManager.PlaceAllStoredBets();
            fortunewheel.spinGameManager.cancelBetBtn.interactable = false;
            isBettingEnable = false;
            fortunewheel.spinGameManager.ToggleBetBtns(false);

            //Debug.Log("isBettingEnable "+isBettingEnable);

        }

        if (totalTime<30 && totalTime > 0  && !fortunewheel.spinGameManager.betplaced && fortunewheel.spinGameManager.pendingBets.Count>0)
        {
            fortunewheel.spinGameManager.BlinkImgBetOk.GetComponent<BlinkEffect>().enabled = true;

        }
        else
        {
            fortunewheel.spinGameManager.BlinkImgBetOk.GetComponent<BlinkEffect>().ResetData();

        }


        if (totalTime>0 && totalTime<5 && getNumbercall == false)
        {
            getNumbercall = true;
            GetResultNumber();
        }
        if (totalTime <= 0)
        {
            // GetResultNumber();
            fortunewheel.spinGameManager.guideTxt.text = "For Amusement Purpose Only";
            Invoke(nameof(StratSpin),0.5f);
            startTime = false;
            fortunewheel.spinGameManager.numberCount = 0;

            fortunewheel.onClickSpinNow();
            

        }
    }
    void StratSpin()
    {
        onTimeStart?.Invoke();
       // fortunewheel.spinGameManager.ResetBetTxt();
       // getNumbercall = false;
        Invoke(nameof(againEnableNumbet), 7f);

        if(int.Parse(fortunewheel.spinGameManager.winnerText.text)>0)
        {
            fortunewheel.spinGameManager.BlinkImg.GetComponent<BlinkEffect>().enabled = true;
        }
        else
        {
            fortunewheel.spinGameManager.BlinkImg.GetComponent<BlinkEffect>().ResetData();


        }

    }

    void againEnableNumbet()
    {
        isBettingEnable = true;
       fortunewheel.spinGameManager.betplaced = false;

        getNumbercall = false;
        fortunewheel.spinGameManager.ToggleBetBtns(true);
        isCalled = false;
        fortunewheel.spinGameManager.guideTxt.text = "You can either make bet or Press BetOK Button";
       fortunewheel.spinGameManager.betOkBtn.interactable = true;


    }
    #region Get Last Time Of result Saved
    public void GetServerTime()
    {
        Debug.Log("Server Inoke");
        //ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
      //  serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete;

        //WWWForm form = new WWWForm();
        StartCoroutine( PostServerRequest(GameAPIs.funTargetTimerApi));
       // serverRequestHelper.SendRequestToServer(form, GameAPIs.funTargetTimerApi, this, null);

    }
    private IEnumerator PostServerRequest(string apiURL)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(apiURL))
        {
            request.certificateHandler = new BypassCertificateHandler();
            yield return request.SendWebRequest();
            Debug.Log("Server no error request Done");
            if (request.result != UnityWebRequest.Result.Success )
            {
                Debug.LogError("Error: " + request.error);
               // OnRequestComplete?.Invoke("Error: " + request.error, GO);
            }
            else
            {
                Debug.Log("Server no error Inoke");
                string jsonData = request.downloadHandler.text;
                jsonData = jsonData.Replace("\"", "");
                System.DateTime dateTime = System.DateTime.ParseExact(jsonData, "HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);

                // Extract seconds from DateTime and store in a float variable
                float seconds = dateTime.Second;
                float t = 60f - seconds;
                StartTimer(t);

                Debug.Log("Seconds: " + seconds);
                // Debug.Log("Request successful! Response: " + response);
                //OnRequestComplete?.Invoke(response, GO);
            }
        }
    }
    private void ServerRequestHelper_OnRequestComplete(string response, GameObject gameObject)
    {
        // Do something with the response here
        Debug.Log("Received response Deposite: " + response);
        string jsonData = response;

        if (response.StartsWith("Error:"))
            return;

        else
        {
            Debug.Log("Request successful!");

            jsonData = jsonData.Replace("\"", "");
            System.DateTime dateTime = System.DateTime.ParseExact(jsonData, "HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);

            // Extract seconds from DateTime and store in a float variable
            float seconds = dateTime.Second;
            float t = 60f - seconds;
            StartTimer(t);

            Debug.Log("Seconds: " + seconds);
        }

    }
    #endregion

    #region SetResultNumber

    bool isCalled = false;
    public void GetResultNumber()
    {
        if (isCalled)
            return;
        isCalled = true;
        
        WWWForm form = new WWWForm();

        Debug.Log($"Stop {periodId}");
        form.AddField("period_id", periodId);
        StartCoroutine(PostServerRequestNumber(GameAPIs.funTargetFinalresultApi,form));
      

    }
    private IEnumerator PostServerRequestNumber(string apiURL,WWWForm form )
    {
        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            request.certificateHandler = new BypassCertificateHandler();
            Debug.Log($"=== SENDING TO RESULT API | period_id: {periodId}"); // ? fix
            yield return request.SendWebRequest();
            Debug.Log("Server number Inoke");
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error: " + request.error);
                // OnRequestComplete?.Invoke("Error: " + request.error, GO);
            }
            else
            {
                Debug.Log("=== RESULT FROM SERVER: " + request.downloadHandler.text); // ? RECEIVED

                string jsonData = request.downloadHandler.text;
                ResultNum data = JsonUtility.FromJson<ResultNum>(jsonData);
                int n = int.Parse(data.number);
                int n1 = int.Parse(data.mtk_number);
               fortunewheel._isJoker = data.is_joker;
                Debug.Log("is Joker : " + data.is_joker);
                fortunewheel.targetToStopOn = n;
                fortunewheel.betpopupWinNumber = n1;
                Debug.Log($"{periodId} \n Stop On Target: {n} request {jsonData}");
                //fortunewheel.onClickSpinNow();

            }
        }
    }


   

    [System.Serializable]
    public class ResultNum
    {
        public string status;
        public string number;
        public string mtk_number;
        public bool is_joker;
    } 
    
   
    #endregion
}
