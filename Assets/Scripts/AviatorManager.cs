using Coffee.UIEffects;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using static GameManager;

public class AviatorManager : MonoBehaviour
{
    public UIShiny flee;
    public UIShiny guessBtn;
    public GameObject starsParticlas;
    public GameObject destryEffect;
    public GameObject Rocket;
    public GameObject idleRocket;

    public float idleTime=11f;
    public float destryTime;

    public GameObject starttxt;
    public Text timerTxt;
    public Image fillerBar;
    public Image bgBar;
    float remiangTime;
    public bool startRocket;

    [Header("Betting")]
    public Text betTxt;
    int betAmount;
    public bool isBetPlaced=false;
    public Sprite[] chipsprites;

   [Header("line Graph")]
    public RectTransform lineV;
    public RectTransform vlineValues;
    float textincrement = 0.20f;
    public int totalvercalsgraph =100;
    [Space(20)]
    public RectTransform lineH;
    public RectTransform hlineValues;
    float htextincrement = 2f;
    public int htotalvercalsgraph = 100;

    [Header("Pre Results ")]

    public Text[] preResultsTxt;
    bool isGameStart;

    [Header("Carsh At ")]
    float crashTarget;

    [Header("Cash Out ")]
    public GameObject cashOutBtn;

    public Button[] chipsBtns;
    public Transform content;
    public GameObject ChipPrefab;

    [Header("Flee Condition")]
    public InputField fleeCondition;

    [Header("win ANimations data")]

    public GameObject win1;
    public GameObject win2;
    public int peridId;

    public void enableAndDisableBet(bool v)
    {
        //for (int i = 0; i < chipsBtns.Length; i++)
        //{
            
        //    chipsBtns[i].interactable = v;
           
        //}
        for (int i = 0; i < content.transform.childCount; i++)
        {
            
            content.transform.GetChild(i).GetComponent<Button>().interactable = v;
           
        }
        guessBtn.GetComponent<Button>().interactable = v;
    }
    void InstantiateVlineValues()
    {
        for (int i = 0; i < totalvercalsgraph; i++)
        {
            // Calculate the position for the new prefab
            float newY = i * 86f; // Distance between each prefab

            // Create a new instance of the prefab
            RectTransform newPrefab = Instantiate(vlineValues, lineV);

            // Set the position of the new prefab
            newPrefab.anchoredPosition = new Vector2(0, newY);

            float textValue = 1.00f + i * textincrement;
            newPrefab.transform.GetChild(0).GetComponent<Text>().text= textValue.ToString("F2")+"x";
           // newText.text = textValue.ToString("F2");
        }
        for (int i = 0; i < htotalvercalsgraph; i++)
        {
            // Calculate the position for the new prefab
            float newY = i * 264f; // Distance between each prefab

            // Create a new instance of the prefab
            RectTransform newPrefab = Instantiate(hlineValues, lineH);

            // Set the position of the new prefab
            newPrefab.anchoredPosition = new Vector2(newY, 0);

            float textValue = i * htextincrement;
            newPrefab.transform.GetChild(0).GetComponent<Text>().text= textValue.ToString()+"s";
           // newText.text = textValue.ToString("F2");
        }
    }

    public void DisableFleeEffect()
    {
        flee.enabled = false;
        flee.gameObject.transform.GetChild(0).gameObject.SetActive(false);
    }
    float fleincremnt=0.1f;
    public void FleeUP()
    {
        if(string.IsNullOrEmpty(fleeCondition.text))
        {
            fleeCondition.text = fleincremnt.ToString();
        }
        else
        {
            flee.gameObject.transform.GetChild(0).gameObject.SetActive(false);
            fleincremnt =float.Parse(fleeCondition.text);
            fleeCondition.text = (fleincremnt + 0.1f).ToString();
        }
         
    }
    public void FleeDown()
    {
        if(string.IsNullOrEmpty(fleeCondition.text))
        {
            return;
        }
        else
        {
            fleincremnt=float.Parse(fleeCondition.text);
            if ((fleincremnt - 0.1f) <= 0)
                fleeCondition.text = "0.00";
            else
            fleeCondition.text = (fleincremnt - 0.1f).ToString();
        }
         
    }

    
    private void OnEnable()
    {
        peridId = 0;
        Rocket.GetComponent<RocketMover>().tail.fillAmount = 0f;
        //SetChips();
        ClearBet();
        HideWin();
        fleincremnt = 0.1f;
        fleeCondition.text = null;
        flee.gameObject.transform.GetChild(0).gameObject.SetActive(true);
        flee.enabled= true;
        guessBtn.enabled = false;
        guessBtn.gameObject.transform.GetChild(1).gameObject.SetActive(false);
        starsParticlas.SetActive(false);
        isBetPlaced = false;
        crashTarget = 2f;
        GetDBTime();
        isGameStart = false;
        InstantiateVlineValues();
        //remiangTime = idleTime;
        SoundManager.instance.PlayBGMusicAviator();
        ShowIdleState();
        GetPreResults();

        SetChips();
        InvokeRepeating(nameof(GetCarshTarget), 0f, 2f);
    }
    private void OnDisable()
    {
        Rocket.GetComponent<RectTransform>().anchoredPosition = new Vector2(200f, 42f);
        SoundManager.instance.StopAviatorRocketSound();
        SoundManager.instance.StopBGMusicAviator();
        Rocket.SetActive(false);
    }
    private void Update()
    {
        if (!isGameStart)
            return;
        if (startRocket)
        {
            return;
        }
        remiangTime -= Time.deltaTime;
        fillerBar.fillAmount = remiangTime /idleTime;
        timerTxt.text=remiangTime.ToString("0.00");
        if (remiangTime<=0& !startRocket)
        {
            startRocket = true;
            StartRocket();
        }
    }
    public void ShowIdleState()
    {
        starsParticlas.SetActive(false);
        isBetPlaced = false;
        betAmount = 0;
        enableAndDisableBet(true);
        cashOutBtn.SetActive(false);
        Rocket.GetComponent<RocketMover>().distancetxt.text = "1.00x".ToString();
        starttxt.SetActive(true);
        timerTxt.text = 0.ToString();
        isGameStart = false;
        //remiangTime = idleTime;
        startRocket = false;
        idleRocket.SetActive(true);
        Rocket.SetActive(false);
        fillerBar.gameObject.SetActive(true);
        fillerBar.fillAmount = 1;
        timerTxt.gameObject.SetActive(true);
        bgBar.gameObject.SetActive(true);
    }
    void StartRocket()
    {
        guessBtn.gameObject.transform.GetChild(1).gameObject.SetActive(false);
        SoundManager.instance.PlayAviatorRocketSound();
        if (!string.IsNullOrEmpty(fleeCondition.text))
            Rocket.GetComponent<RocketMover>().SetFleeValue(float.Parse(fleeCondition.text),true);
        else
            Rocket.GetComponent<RocketMover>().SetFleeValue(0.0f,false);

        starsParticlas.SetActive(true);
        enableAndDisableBet(false);
        if (betTxt.text != "0"&&isBetPlaced)
        {
           cashOutBtn.SetActive(true);
        }
        starttxt.SetActive(false);
       // Rocket.GetComponent<RocketMover>().SetTimer(Random.Range(2,25));
        idleRocket.SetActive(false);
        Rocket.SetActive(true);
        fillerBar.gameObject.SetActive(false);
        fillerBar.fillAmount = 1;
        timerTxt.gameObject.SetActive(false);
        bgBar.gameObject.SetActive(false);


    }

    #region Set Crash Target
    public void GetCarshTarget()
    {
        if (peridId <= 0)
            return;
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete3; 
        WWWForm form = new WWWForm();
       
        form.AddField("period_id",peridId);
        serverRequestHelper.SendRequestToServer(form, GameAPIs.aviatorcrash_atApi, this, null);
    }

    private void ServerRequestHelper_OnRequestComplete3(string response, GameObject arg2)
    {
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        Debug.Log($"Time si Crash At{ jsonData}");
        Aviator data = JsonUtility.FromJson<Aviator>(jsonData);
        if (data.status == "success")
        {
            crashTarget = float.Parse(data.crash_at);
            Rocket.GetComponent<RocketMover>().DestroyAT(crashTarget);
            //InvokeRepeating(nameof(GetCarshTarget), 0f, 2f);
            //Rocket.GetComponent<RocketMover>().SetFleeValue(float.Parse(fleeCondition.text));
        }
    }
    #endregion


    #region Update Game APi AT Crash

    public void UpdateGameAPI(float v)
    {
        GetPreResults();
        Debug.Log("Crash AT " + v);
        //ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        //serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete4;
        //WWWForm form = new WWWForm();
        //form.AddField("crash_at",v.ToString());
        //serverRequestHelper.SendRequestToServer(form, GameAPIs.aviatorUpdateGameApi, this, null);
    }

    private void ServerRequestHelper_OnRequestComplete4(string response, GameObject arg2)
    {
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        Debug.Log(jsonData);
        Aviator data = JsonUtility.FromJson<Aviator>(jsonData);
        if (data.status == "success")
        {
            GetPreResults();
        }
        else
        {
            Debug.Log("np get update results");
        }
    }
    #endregion


    #region Game Start Api
    public void GetDBTime()
    {
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete1; ;
        WWWForm form = new WWWForm();
        serverRequestHelper.SendRequestToServer(form,GameAPIs.aviatorGameStartApi,this,null);
    }

    private void ServerRequestHelper_OnRequestComplete1(string response, GameObject arg2)
    {
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        Debug.Log("AviatorTimer "+jsonData);
        Aviator data = JsonUtility.FromJson<Aviator>(jsonData);
        if (data.status == "success")
        {
            int t=int.Parse(data.time);
            float f=float.Parse(data.fly_at);
            if (f < 1.00&&f!=0.00f)
            {
                f = f + 1f;
            }

            //int finl = (int)f;
            Debug.Log("Time Si "+ t+" and "+ f
                +" and "+ Rocket.GetComponent<RocketMover>().flying);
           
            peridId=int.Parse(data.period_id);
            GetCarshTarget();
            if (t >= 10f&& f>=1)
            {
                Rocket.GetComponent<RocketMover>().flyAt = f;
                Rocket.GetComponent<RocketMover>().flying = true;

                remiangTime= 0;
                isGameStart = true;
            }
            else
            {
                int lasttime = t % 10;
                remiangTime = (float)(10 - lasttime);
                isGameStart = true;
            }


            //int t = int.Parse(data.time);
            //int lasttime = t % 10;
            //remiangTime = (float)(10 - lasttime);
            //isGameStart = true;
        }
    }


    #endregion

    #region Betting

    public void SetPlayChips()
    {
        for (int i = 0; i < chipsBtns.Length; i++)
        {

        }
    }

    public void ClearBet()
    {
        betTxt.text = 0.ToString();
    }
    public void SetBetAmount(int amount)
    {
        if (startRocket)
            return;
        betAmount += amount;
        betTxt.text = betAmount.ToString();
        guessBtn.gameObject.transform.GetChild(1).gameObject.SetActive(true);
        guessBtn.enabled = true;
        //if (betAmount < 0)
        //    return;

    }

   
    public void PlaceBet()
    {
        if (betAmount <= 0)
            return;
        guessBtn.enabled = false;
        guessBtn.gameObject.transform.GetChild(1).gameObject.SetActive(false);
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        form.AddField("amount", betAmount);
        form.AddField("period_id", peridId);
        if (String.IsNullOrEmpty(fleeCondition.text))
            form.AddField("flee_condition", 0);
            else
        form.AddField("flee_condition", fleeCondition.text);
        serverRequestHelper.SendRequestToServer(form, GameAPIs.aviatorBetApi, this, null);
    }
    private void ServerRequestHelper_OnRequestComplete(string response, GameObject arg2)
    {
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        Debug.Log(jsonData);
        Aviator data = JsonUtility.FromJson<Aviator>(jsonData);
        if (data.status == "success")
        {
            isBetPlaced=true;
            if(startRocket)
            {
                cashOutBtn.SetActive(true);
            }
            Debug.Log("BetDone "+jsonData);
        }

    }

   
    [System.Serializable]
    public struct Aviator
    {
        public string status;
        public string time;
        public string period_id;
        public string fly_at;
        public string crash_at;
        public Data[] data;
        public string img_path;



    }

    public struct Data
    {
        public string id;
        public string img;
        public string amount;

    }
    #endregion


    #region PreResults

    public void GetPreResults()
    {
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete2;
        WWWForm form = new WWWForm();
        serverRequestHelper.SendRequestToServer(form, GameAPIs.aviatorPreResultsApi, this, null);
    }
    private void ServerRequestHelper_OnRequestComplete2(string response, GameObject arg2)
    {
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        Debug.Log("Faisal "+jsonData);
        AviatorPreResults data = JsonUtility.FromJson<AviatorPreResults>(jsonData);
        if (data.status == "success")
        {

            for (int i = 0; i < preResultsTxt.Length; i++)
            {
                preResultsTxt[i].text = data.results[i].winning+"x";
            }
        }

    }
    [System.Serializable]
    public struct AviatorPreResults
    {
        public string status;
        public string winning;
        public Results[] results;

    }
    [System.Serializable]
    public struct Results
    {
        public string winning;
    }
    #endregion

    #region cashOut APi
    public void CashOut(float v)
    {

        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete5;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        form.AddField("cash_at",v.ToString());
        form.AddField("period_id", peridId);
        serverRequestHelper.SendRequestToServer(form, GameAPIs.aviatorCashOutApi, this, null);
    }

    private void ServerRequestHelper_OnRequestComplete5(string response, GameObject arg2)
    {
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        Debug.Log("Faisal " + jsonData);
        AviatorPreResults data = JsonUtility.FromJson<AviatorPreResults>(jsonData);
        if (data.status == "success")
        {
            float amount = float.Parse(data.winning);
            Debug.Log("faisalDoneCash");
            if (Rocket.GetComponent<RocketMover>().autoCashOut)
            {
                Rocket.GetComponent<RocketMover>().autoCashOut = false;
                SHowWin(amount);
            }
            else
            {
                Rocket.GetComponent<RocketMover>().autoCashOut = false;
                SHowWin(amount);
            }
        }

    }
    #endregion


    #region WIn ANimation

    public void SHowWin(float amount)
    {
        win1.transform.GetChild(0).GetComponent<Text>().text = amount.ToString();
        win2.transform.GetChild(0).GetComponent<Text>().text = amount.ToString();
        win1.SetActive(true);
        win2.SetActive(true);
        Invoke(nameof(HideWin),1.5f);
    }

    void HideWin()
    {
        win1.SetActive(false);
        win2.SetActive(false);
    }
    #endregion

    #region Set PLayChip From DB
    void CleanContent()
    {
        for (int i = 0; i < content.transform.childCount; i++)
        {
            Destroy(content.transform.GetChild(i).gameObject);
        }
    }


    public class CoinData
    {
        public string id;
        public string img;
        public int amount;
    }

    public class ResponseData
    {
        public string status;
        public List<CoinData> data;
        public string img_path;
    }

    //these are loads at start of game
    public void SetChips()
    {
        CleanContent();
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete6;
        WWWForm form = new WWWForm();
        serverRequestHelper.SendRequestToServer(form, GameAPIs.playchipAPi, this, null);
    }

    private void ServerRequestHelper_OnRequestComplete6(string response, GameObject arg2)
    {
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        Debug.Log(jsonData);
        ResponseData data = JsonConvert.DeserializeObject<ResponseData>(jsonData);
        if (data.status == "success")
        {
            int j = 0;
            foreach(CoinData coin in data.data)
            {
                GameObject chipBtn = Instantiate(ChipPrefab,content);
                StartCoroutine(DownloadImage((data.img_path + coin.img), chipBtn.GetComponent<Image>()));

              //  chipBtn.GetComponent<Image>().sprite = chipsprites[j];
                chipBtn.transform.GetChild(0).gameObject.GetComponent<Text>().text="";
                chipBtn.GetComponent<Button>().onClick.AddListener(()=>
                {
                    SetBetAmount(coin.amount);

                });
                //chipBtn.GetComponent<Image>().sprite=item.img
                j++;
            }
            if(startRocket)
                enableAndDisableBet(false);
            else
                enableAndDisableBet(true);

        }
    }

    IEnumerator DownloadImage(string MediaUrl, Image image)
    {
       // Debug.Log("Image Link---- " + MediaUrl);
        //MediaUrl= "https://cloudtechapps.in/axogamez/axxests/img/phonepay.png";
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(MediaUrl);
        yield return request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Error: " + request.error + "  " + MediaUrl);
        }
        else
        {
            Texture2D texture = null;
            while (!request.isDone)
                yield return null;
            texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
           // Debug.Log("Image show ------------  " + texture);
            image.sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0, 0));

            //while (UnityWebRequestTexture.GetTexture(MediaUrl)==null)
            //    yield return null;
            //Debug.Log("Image show ------------  "+ );
            //image.texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
        }
    }


    #endregion
}
