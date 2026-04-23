using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using static BetManager;

public class DTcontroller : MonoBehaviour
{
    [SerializeField] BetManager betManager;
    private float nextTickTime = 0f;
    private float tickInterval = 1f;
    public static Action startWinerSpriteMove = null;

    public GameObject placeBetPopup;
    public GameObject stopBetPopup;
    public GameObject gameStartPopup;
    public GameObject stopInputPopup;

    float waitTime = 5f;
    string timerinfoTxt;
    public GameObject timerHolder;
    public Text timerTxt;
    public CardWithDraw dragonCard;
    public CardWithDraw tigerCard;
    public GameObject dragonTempCard;
    public GameObject tigerTempCard;
    public GameObject dragonAnimation;
    public GameObject tigerAnimation;
    public CardsData cardDeck;
    bool gamestart = false;

    private GameState currentGameState = GameState.Waiting;

    private float timerDuration;
    private float timeRemaining;
    private DateTime lastServerSyncTime;
    int winnerId = 0;//1 Dragon 2 Tiger 3 Tie
    int dragonCardId;
    int TigerCardId;
    public static bool betStart = false;
    public string periodId;

    public static event Action betActionStart;
    public static event Action WinerCall;
    public static event Action starCall;

    [Header("final Result Mover")]
    public Image targetImage;
    public Transform startPos;
    public Image images;
    public Sprite[] sprites;
    public Ease ease = Ease.Flash;

    [Header("Previous Result Images ")]
    public Image[] resultImages;
    public ResultImages[] resultSprites;

    List<string> preResultsNames = new List<string>();

    public Text timerTest;
    public Text APIName;


    [Header("Dummy Win Animation on profile")]
    public GameObject[] anims;
    public Sprite[] spritsBluYellow;


    [Header("Buttom Bar Anim")]
    public Text Percentage;
    public GameObject drgonbar;
    public GameObject tigerBar;

    [Header("real win animation of player profile")]
    public GameObject[] playeranims;
    public Sprite[] spritsBluYellowforplayer;
    public Counter counter;
    public static DTcontroller instance;
    public Text walletAmountText;


    [Header("User")]
    [SerializeField] Animator animatorUser;
    private float stAmount;



    private void Start()
    {
        Counter.isAllowWalletUpdate = true;
        //Counter.OnBalanceUpdate += OnBalanceUpdate;
        animatorUser.gameObject.SetActive(false);
        stAmount = GameAPIs.GetUserChips();
    }

    private void OnDestroy()
    {
        //Counter.OnBalanceUpdate -= OnBalanceUpdate; // Unsubscribe from the event to avoid memory leaks
    }

    public void BetPlacedSuccessfully(string betCard, int winnerId)
    {
        // Determine if the bet was successful based on the winnerId
        bool isWin = false;
        if (betCard == "Dragon" && winnerId == 0)
            isWin = true;
        else if (betCard == "Tie" && winnerId == 1)
            isWin = true;
        else if (betCard == "Tiger" && winnerId == 2)
            isWin = true;

        // Determine the sign based on the win status
        string sign = isWin ? "+" : "-";

        // Call the playanimforrealplayer method with the determined sign

    }


    public void playanimforrealplayer()
    {
        Image image = animatorUser.GetComponent<Image>();
        Text text = animatorUser.GetComponentInChildren<Text>();

        float diff = GameAPIs.GetUserChips() - stAmount;

        if (diff == 0) return;

        image.sprite = spritsBluYellowforplayer[1];
        string sign = "";

        if (diff > 0)
        {
            image.sprite = spritsBluYellowforplayer[0];
            sign = "+";
        }

        text.text = sign + diff.ToString("F2");
        animatorUser.gameObject.SetActive(true);
        Counter.isAllowWalletUpdate = true;

        Invoke(nameof(StopANimationOnrealPlayer), 2f);
    }
    public void StopANimationOnrealPlayer()
    {
        animatorUser.gameObject.SetActive(false);
        //  userSign = "0";
    }
    public void PlayAnimationOnDummPlayer()
    {
        for (int i = 0; i < anims.Length; i++)
        {
            anims[i].SetActive(true);
            int num = UnityEngine.Random.Range(0, 2);
            anims[i].transform.GetChild(0).GetComponent<Image>().sprite = spritsBluYellow[num];

            if (num == 0)
                anims[i].transform.GetChild(0).transform.GetChild(0).GetComponent<Text>().text = "+" + (UnityEngine.Random.Range(1100, 6000)).ToString("F2");
            else
                anims[i].transform.GetChild(0).transform.GetChild(0).GetComponent<Text>().text = "-" + (UnityEngine.Random.Range(1100, 6000)).ToString("F2");

        }

        Invoke(nameof(StopANimationOnDumyPlayer), 2f);
    }

    public void StopANimationOnDumyPlayer()
    {
        for (int i = 0; i < anims.Length; i++)
        {
            anims[i].SetActive(false);
        }
    }


    [System.Serializable]
    public struct ResultImages
    {
        public Sprite sprite;
        public string name;
    }

    System.DateTime testTi;
    IEnumerator GetGameTimer(string apiURL, WWWForm form)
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
                Debug.Log("Request successful!");
                string time = request.downloadHandler.text;
                Debug.Log(time);
                time = time.Replace("\"", "");
                System.DateTime dateTime = System.DateTime.ParseExact(time, "HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);

                testTi = dateTime;

                if (dateTime.Second > 30f)
                {
                    timeRemaining = dateTime.Second - 30;
                }
                else
                    timeRemaining = dateTime.Second;

                if (timeRemaining < 5)
                {
                    if (timeRemaining >= 3)
                    {
                        gameStartPopup.SetActive(true);
                    }
                    currentGameState = GameState.Waiting;
                    stopInputPopup.SetActive(true);
                    timerinfoTxt = "Free Time ";
                    Counter.isAllowWalletUpdate = true;
                    betStart = false;

                }
                else if (timeRemaining < 20)
                {
                    timeRemaining = Math.Abs(timeRemaining - 20);
                    currentGameState = GameState.Betting;
                    betStart = true;
                    stopInputPopup.SetActive(false);
                    timerinfoTxt = "Betting Time ";
                    Counter.isAllowWalletUpdate = true;
                    betActionStart?.Invoke();
                }
                else if (timeRemaining <= 30)
                {
                    WinerCall?.Invoke();
                    betStart = false;
                    timeRemaining = Mathf.Abs(timeRemaining - 30);
                    currentGameState = GameState.Winning;
                    timerHolder.SetActive(false);
                    stopInputPopup.SetActive(true);

                    // DisplayPreResultsOnStart(true);today
                }
                Debug.Log("Remaing " + timeRemaining);
                gamestart = true;


            }
        }
    }

    IEnumerator GetPreviousResult(string apiURL, WWWForm form)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + request.error);
            }
            else
            {
                // Debug.Log("Results Request successful !");
                preResultsNames.Clear();

                string jsonData = request.downloadHandler.text;

                PreGameResults userData = JsonUtility.FromJson<PreGameResults>(jsonData);
                periodId = userData.period_id;
                // Debug.Log("========================= Period Id : " + periodId);
                System.Array.Sort(userData.results, (x, y) => x.id.CompareTo(y.id));
                
                int diff = (userData.results.Length - resultImages.Length);
                for (int i = diff; i < userData.results.Length; i++)
                {
                    int idx = 0;
                    if (userData.results[i].win_card.Equals("Tiger")) idx = 1;
                    else if (userData.results[i].win_card.Equals("Tie")) idx = 2;

                    resultImages[i - diff].sprite = resultSprites[idx].sprite;
                }
            }
        }
    }

    // string lastresult;
    // private void DisplayPreResultsOnStart(bool includeLast)
    // {
    //     if (includeLast)
    //     {
    //         int id = Array.FindIndex(resultSprites, rs => rs.name == lastresult);

    //         if (id != -1)
    //         {
    //             resultImages[0].sprite = resultSprites[id].sprite;
    //             Debug.Log($"card name 0 {id} {preResultsNames[id]}");
    //         }



    //         for (int i = 0; i < resultImages.Length - 1; i++)
    //         {
    //             int id2 = Array.FindIndex(resultSprites, rs => rs.name == preResultsNames[i]);
    //             if (id2 != -1)
    //                 resultImages[i + 1].sprite = resultSprites[id2].sprite;

    //         }

    //     }
    //     else
    //     {
    //         for (int i = 0; i < resultImages.Length; i++)
    //         {

    //             int id2 = Array.FindIndex(resultSprites, rs => rs.name == preResultsNames[i]);
    //             if (id2 != -1)
    //                 resultImages[i].sprite = resultSprites[id2].sprite;
    //         }

    //     }

    //     for (int i = 0; i < resultImages.Length; i++)
    //     {
    //         spriteList.Add(resultImages[i].sprite);
    //     }

    // }
    // public List<Sprite> spriteList = new List<Sprite>();
    // public void MoveSprites()
    // {
    //     // Shift all sprites to the next index
    //     for (int i = spriteList.Count - 1; i > 0; i--)
    //     {
    //         spriteList[i] = spriteList[i - 1];
    //     }

    //     // Add a new sprite at the first index
    //     // (you need to set your new sprite here, this is just a placeholder)
    //     spriteList[0] = sprites[winnerId];

    //     // Remove the last sprite
    //     //  spriteList.RemoveAt(spriteList.Count - 1);
    //     for (int i = 0; i < resultImages.Length; i++)
    //     {
    //         resultImages[i].sprite = spriteList[i];
    //     }
    // }
    private void OnEnable()
    {
        nextTickTime = tickInterval;
        SoundManager.instance.PlayBGMusic();
        WWWForm form = new WWWForm();
        StartCoroutine(GetPreviousResult(GameAPIs.previousResultsAPi, form));

        Counter.isAllowWalletUpdate = true;
        mover = false;
        gamestart = false;
        betStart = false;
        stopInputPopup.SetActive(true);

        StartCoroutine(GetGameTimer(GameAPIs.timerApi, form));
        //StartCoroutine(GetCardsFromServer(GameAPIs.withDrawCardsAPi,form));//test
        placeBetPopup.SetActive(false);
        stopBetPopup.SetActive(false);
        dragonTempCard.SetActive(false);
        tigerTempCard.SetActive(false);
        dragonAnimation.SetActive(false);
        timerHolder.SetActive(true);
        startWinerSpriteMove += MoverStrt;
    }
    private void OnDisable()
    {
        CancelInvoke("PlayCoundDownSound");
        SoundManager.instance.StopBGMusic();
        startWinerSpriteMove -= MoverStrt;
    }
    void MoverStrt()
    {
        // DisplayPreResultsOnStart(true);//today
        mover = true;
    }
    public static bool mover;
    float elapsedTime;
    private void Update()
    {
        if (!gamestart)
            return;

        testTi = testTi.AddSeconds(Time.deltaTime);
        TimeSpan timeSpan = testTi.TimeOfDay;
        string formattedTime = string.Format("{0:D2}:{1:D2}:{2:D2}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
        // Update the UI Text to display the server time
        timerTest.text = "Server Time: " + formattedTime;

        timeRemaining -= Time.deltaTime;
        timerTxt.text = timerinfoTxt + timeRemaining.ToString("N0");

        if (currentGameState == GameState.Betting)
        {

            if (timeRemaining < 4 && !counDownStart)
            {
                counDownStart = true;
                InvokeRepeating("PlayCoundDownSound", 1f, 1f);
            }
        }
        if (timeRemaining <= 0)
        {
            if (currentGameState == GameState.Waiting)
                currentGameState = GameState.Betting;
            else if (currentGameState == GameState.Betting)
                currentGameState = GameState.Winning;
            else if (currentGameState == GameState.Winning)
                currentGameState = GameState.Waiting;
            SwitchToNextPhase();
        }

        if (mover)
        {
            SendWinerCHip();
        }
        else
        {
            spr = false;
        }
    }
    float timer = 4f;
    bool counDownStart = false;
    void PlayCoundDownSound()
    {
        if (timeRemaining <= 0.2f)
        {
            CancelInvoke("PlayCoundDownSound");
            return;
        }
        timer--;
        if (timer > 0)
            SoundManager.instance.PlayCounDownSound();
        else
            CancelInvoke("PlayCoundDownSound");
    }
    private void SwitchToNextPhase()
    {
        switch (currentGameState)
        {
            case GameState.Waiting:

                //stAmount = GameAPIs.GetUserWinChips();
                timer = 4;//for counrtdown
                counDownStart = false;
                stopInputPopup.SetActive(true);
                betStart = false;
                print("waiting...");
                WWWForm form = new WWWForm();
                // StartCoroutine(GetPreviousResult(GameAPIs.previousResultsAPi, form));//today 3/1
                APIName.text = "API = ShowPreviosResult";
                timerinfoTxt = "Free Time ";
                Counter.isAllowWalletUpdate = true;
                gameStartPopup.SetActive(true);
                dragonTempCard.SetActive(false);
                tigerTempCard.SetActive(false);
                timerHolder.SetActive(true);
                placeBetPopup.SetActive(false);
                stopBetPopup.SetActive(false);
                timerDuration = 5f; // Set the duration for the betting phase
                starCall?.Invoke();
                break;

            case GameState.Betting:
                //currentGameState = GameState.Winning;

                stAmount = GameAPIs.GetUserChips();
                betActionStart?.Invoke();
                betStart = true;
                stopInputPopup.SetActive(false);
                timerinfoTxt = "Betting Time ";
                Counter.isAllowWalletUpdate = true;
                placeBetPopup.SetActive(true);
                SoundManager.instance.PlayBettingPopupSound();
                timerDuration = 15f; // Set the duration for the winning phase
                break;

            case GameState.Winning:
                betStart = false;
                print("Winnn...");

                stopInputPopup.SetActive(true);
                timerHolder.SetActive(false);
                betManager.StopBotBet();
                stopBetPopup.SetActive(true);
                SoundManager.instance.PlayBettingPopupSound();
                timerDuration = 10f; // Set the duration for the waiting phase
                Counter.isAllowWalletUpdate = false;
                Invoke(nameof(TestCardShow), 1f);
                Invoke(nameof(ShowDragonCard), 2.5f);
                Invoke(nameof(ShowTigerCard), 3.5f);
                Invoke(nameof(PlayWinAnimation), 4.5f);
                ///
                drgonbar.SetActive(false);
                tigerBar.SetActive(false);
                AdjustButtomBar(UnityEngine.Random.Range(0, 2));
                //DisplayPreResultsOnStart(true);
                break;
        }

        timeRemaining = timerDuration;
    }

    public void AdjustButtomBar(int num)
    {
        Percentage.text = "Rate: " + UnityEngine.Random.Range(40, 90);
        if (num == 0)
            drgonbar.SetActive(true);
        else
            tigerBar.SetActive(true);
        Invoke(nameof(HideBothBars), 7f);
    }

    void HideBothBars()
    {
        drgonbar.SetActive(false);
        tigerBar.SetActive(false);
    }
    void TestCardShow()
    {
        WWWForm form1 = new WWWForm();
        form1.AddField("period_id", periodId);

        StartCoroutine(GetCardsFromServer(GameAPIs.withDrawCardsAPi, form1));
        APIName.text = "API = ShowCard";

    }
    void ShowDragonCard()
    {
        dragonCard.StartCardAnimation();
    }
    void ShowTigerCard()
    {
        tigerCard.StartCardAnimation();
    }


    void PlayWinAnimation()
    {
        GetComponent<BetManager>().CombineBettingChips(winnerId);
        print("winner ID == " + winnerId);
        PlayAnimationOnDummPlayer();
        playanimforrealplayer();

        WWWForm formHistory = new WWWForm();
        StartCoroutine(GetPreviousResult(GameAPIs.previousResultsAPi, formHistory));

        if (winnerId == 0)
            dragonAnimation.SetActive(true);
        else if (winnerId == 2)
            tigerAnimation.SetActive(true);
        else
        {
            SendWinerCHip();
        }
        WinerCall?.Invoke();
    }
    private void DisplayGameStateInfo()
    {
        // Debug.Log($"Current Game State: {currentGameState}");
        // Debug.Log($"Remaining Time: {timeRemaining} seconds");
    }
    public enum GameState
    {
        Waiting,
        Betting,
        Winning
    }

    #region Card WIthDrwa 
    IEnumerator GetCardsFromServer(string apiURL, WWWForm form)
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
                GameResult cards = JsonUtility.FromJson<GameResult>(jsonData);

                if (!cards.status.Equals("success")) yield break;

                dragonTempCard.GetComponent<Image>().sprite = cardDeck.cards[cards.dragon_card_id - 1].cardSprite;
                tigerTempCard.GetComponent<Image>().sprite = cardDeck.cards[cards.tiger_card_id - 1].cardSprite;
                if (cards.win_card.Contains("Tiger"))
                {
                    winnerId = 2;
                    Debug.Log("Tiger-----");
                }
                else if (cards.win_card.Contains("Dragon"))
                {
                    winnerId = 0;
                    Debug.Log("DRAGON-----");
                }
                else if (cards.win_card.Contains("Tie"))
                {
                    winnerId = 1;
                    Debug.Log("TIE-----");
                }
            }
        }
    }
    [System.Serializable]
    public class GameResult
    {
        public string status;
        public int tiger_card_id;
        public int dragon_card_id;
        public string win_card;
    }
    #endregion

    #region ResultMove
    bool spr = false;
    void SendWinerCHip()
    {
        Image newPlayerImage = Instantiate(images, targetImage.transform);
        newPlayerImage.sprite = sprites[winnerId];
        if (!spr)
        {
            spr = true;
            // MoveSprites();
        }
        //targetImage.sprite = newPlayerImage.sprite;today
        newPlayerImage.rectTransform.localScale = new Vector2(0.5f, 0.5f);
        newPlayerImage.rectTransform.position = startPos.transform.position;
        MoveChipsToWinners(newPlayerImage, targetImage.transform.position, 0.6f);

    }
    void MoveChipsToWinners(Image image, Vector2 tar, float time)
    {
        // Move the image to the target position using DoTween
        image.rectTransform.DOMove(tar, time)
            .SetEase(ease)
            .OnComplete(() =>
            {
                Destroy(image.gameObject);
            }); // Destroy the image after reaching the target
    }
    #endregion

    public void HoMe()
    {
        betStart = false;
    }
    public void changeMusic(Toggle toggle)
    {
        ///bgMusic.mute = toggle.isOn;
    }


    [System.Serializable]
    public class PreGameResults
    {
        public string status;
        public string period_id;
        public Results[] results;
    }
    [System.Serializable]
    public class Results
    {
        public string id;
        public string win_card;
    }
}