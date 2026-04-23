using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using System.Linq;
using DG.Tweening;
using Newtonsoft.Json;
using Unity.VisualScripting;

public class BetManager : MonoBehaviour
{
    [SerializeField] DTcontroller dtController;
    [SerializeField] ChipSetup chipSetup;
    public Transform content;
    public GameObject ChipPrefab;
    public Sprite[] chipsprites;
    public GameObject noBalance;//popup
    public Image chipStartPonits; //player pic pos
    public Chip[] chips;
    public BetCards[] userSelctedBetCard;//find card with number
    Vector2 target;//card on which user bet
    public float duration;
    public Ease ease = Ease.Flash;
    public ChipMover[] dummyPlayers;//dummy players profiles
    int amount = 0;//plyer use for betting amount
    string cardName;//name of the card : Dragon,Tiger,Tie
    public GameObject winTargetImage;

    public Text[] bettingTexts;

    public Text[] userBettingTxts;

    public int betDragon;
    public int betTie;
    public int betTiger;


    void ResetUserBetTxts()
    {
        for (int i = 0; i < userBettingTxts.Length; i++)
        {
            userBettingTxts[i].text = "";
        }

        betDragon = 0;
        betTie = 0;
        betTiger = 0;
    }

    private void OnEnable()
    {
        SetChips();
        DTcontroller.betActionStart += PlaceDummyBet;
        DTcontroller.WinerCall += RemoveAllChipFromBet;
        DTcontroller.starCall += ResetBetTexts;
        startChipMover = false;
        // amount = 0;
    }
    private void OnDisable()
    {
        DTcontroller.betActionStart -= PlaceDummyBet;
        DTcontroller.WinerCall -= RemoveAllChipFromBet;
        DTcontroller.starCall -= ResetBetTexts;
        startChipMover = false;
    }
    public void UpdateUserBettingTxt(Text text, int betAmount)
    {
        if (string.IsNullOrEmpty(text.text)) text.text = "0";

        bettingSelectCard = text.gameObject;
        int v = (betAmount + int.Parse(text.text));
        text.text = v.ToString();

    }
    GameObject bettingSelectCard;


    public void BTN_SetBettingAmount(int amount)
    {
        this.amount = amount;
    }

    public void BTN_Bet(string betCard)
    {
        if (amount < 5) return;

        this.cardName = betCard;

        WWWForm form = new WWWForm();
        form.AddField("userid", PlayerPrefs.GetInt(GameAPIs.user_id));
        form.AddField("card", betCard);
        form.AddField("amount", amount);
        form.AddField("period_id", dtController.periodId);

        StartCoroutine(betPlacing(GameAPIs.placeBettingAPi, form, betCard, amount));
        MovePlayerChip();

        if (betCard.Equals("Dragon")) betDragon += amount;
        if (betCard.Equals("Tie")) betTie += amount;
        if (betCard.Equals("Tiger")) betTiger += amount;
    }

    IEnumerator betPlacing(string apiURL, WWWForm form, string bet, int betAmount)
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
                Debug.Log(request.downloadHandler.text);
                string jsonData = request.downloadHandler.text;
                UserStatus userData = JsonUtility.FromJson<UserStatus>(jsonData);

                if (userData.status == "success")
                {
                    Debug.Log($"place bet on {cardName} amount {amount}");
                    bettingSelectCard?.gameObject.SetActive(true);
                    if (bet.Equals("Dragon")) UpdateUserBettingTxt(userBettingTxts[0], betAmount);
                    else if (bet.Equals("Tie")) UpdateUserBettingTxt(userBettingTxts[1], betAmount);
                    else if (bet.Equals("Tiger")) UpdateUserBettingTxt(userBettingTxts[2], betAmount);
                }
                else if (userData.status == "error")
                {
                    // bettingSelectCard?.gameObject.SetActive(false);
                    noBalance.SetActive(true);
                    noBalance.transform.GetChild(0).transform.GetChild(0).gameObject.GetComponent<Text>().text = userData.message;
                    Invoke(nameof(HideNoBalane), 2f);
                }
            }
        }
    }

    void HideNoBalane()
    {
        noBalance.SetActive(false);
    }
    public void MovePlayerChip()
    {
        int ch = Random.Range(0, 4);
        BetCards betCards = userSelctedBetCard.FirstOrDefault(b => b.cardNAme == this.cardName);
        target = GetRandomPointInRect(betCards.betImage.rectTransform);
        Image newPlayerImage = Instantiate(chips[ch].chipSprite, betCards.betImage.transform);
        newPlayerImage.rectTransform.position = chipStartPonits.rectTransform.position;
        MovePlayerImageToTarget(newPlayerImage);

        // Update betting text amounts when a chip is placed
        UpdateBetTextAmounts(betCards.cardId, amount); // Update the betting amount for the selected card

    }



    // Update betting text amounts when a chip is placed
    void MovePlayerImageToTarget(Image image)
    {
        // Move the image to the target position using DoTween
        image.rectTransform.DOMove(target, duration)
            .SetEase(ease)
            .OnComplete(() =>
            {
            }); // Destroy the image after reaching the target
    }
    Vector2 GetRandomPointInRect(RectTransform rectTransform)
    {
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);

        Vector2 min = new Vector2(corners[0].x, corners[0].y);
        Vector2 max = new Vector2(corners[2].x, corners[2].y);

        // Generate random point within the bounds, clamped to the rectTransform boundaries
        float randomX = Mathf.Clamp(Random.Range(min.x, max.x), min.x, max.x);
        float randomY = Mathf.Clamp(Random.Range(min.y, max.y), min.y, max.y);

        return new Vector2(randomX, randomY);
    }
    public void RemoveAllChipFromBet()
    {
        for (int i = 0; i < userSelctedBetCard.Length; i++)
        {
            foreach (Transform child in userSelctedBetCard[i].betImage.transform)
            {
                // Destroy each child
                Destroy(child.gameObject);
            }
        }
        //RoundCompleted();
    }

    #region DummyPlayer Betting
    public void PlaceDummyBet()
    {
        // int plr = Random.Range(0, dummyPlayers.Length);
        // dummyPlayers[plr].StartMove();

        StartBotBet();
    }

    internal void StartBotBet()
    {
        // StopAllCoroutines();
        StartCoroutine(IEPlaceDummyBet());
    }

    internal void StopBotBet()
    {
        StopAllCoroutines();
    }

    private IEnumerator IEPlaceDummyBet()
    {
        while (true)
        {
            for (int i = 0; i < dummyPlayers.Length; i++)
            {
                if (Random.value > 0.10f) continue;    //0.75f
                dummyPlayers[i].StartMove();
            }

            yield return new WaitForSecondsRealtime(0.25f);
        }
    }

    #endregion

    #region Update BettingTexts
    public void UpdateBetTextAmounts(int cardNum, float amount)
    {

        BetCards betCards = userSelctedBetCard.FirstOrDefault(b => b.cardId == cardNum);

        float amountt = 0;
        // if (string.IsNullOrEmpty(bettingTexts[betCards.cardId].text)) bettingTexts[betCards.cardId].text = "00";
        if (bettingTexts[cardNum].text.Length > 0 && !string.IsNullOrEmpty(bettingTexts[betCards.cardId].text)) amountt = float.Parse(bettingTexts[betCards.cardId].text);

        // float amountt = float.Parse(bettingTexts[betCards.cardId].text);
        float finalamount = amount + amountt;
        finalamount = Mathf.Clamp(finalamount, 0, 1000000);
        bettingTexts[betCards.cardId].text = finalamount.ToString();
    }




    public void ResetBetTexts()
    {
        for (int i = 0; i < bettingTexts.Length; i++)
        {
            bettingTexts[i].text = "";
        }
        ResetUserBetTxts();
    }
    #endregion

    #region Combine betting Coins

    public int winCardId;
    public void CombineBettingChips(int id)
    {
        winCardId = id;
        for (int i = 0; i < userSelctedBetCard.Length; i++)
        {
            if (i != winCardId)
            {
                Transform betImageTransform = userSelctedBetCard[i].betImage.transform;
                int childCount = betImageTransform.childCount;

                // Iterate through the children in reverse to avoid issues with destroying objects
                for (int j = childCount - 1; j >= 0; j--)
                {
                    Transform childTransform = betImageTransform.GetChild(j);

                    if (childTransform != null)
                    {
                        GameObject childObject = childTransform.gameObject;
                        childTransform.SetParent(userSelctedBetCard[winCardId].betImage.transform);
                        childTransform.GetComponent<Image>().rectTransform.anchoredPosition = Vector2.zero;
                        // Ensure the child object still exists after parenting
                        if (childObject != null)
                        {
                            //childObject.SetActive(false);
                            Destroy(childObject);
                        }

                        // Debug.Log("Moved child object");
                    }
                }
            }
        }
    }


    private void DestroyAfterDelay()
    {
        for (int i = 0; i < userSelctedBetCard.Length; i++)
        {
            if (i != winCardId)
            {
                Transform betImageTransform = userSelctedBetCard[i].betImage.transform;
                int childCount = betImageTransform.childCount;

                // Iterate through the children in reverse to avoid issues with destroying objects
                for (int j = childCount - 1; j >= 0; j--)
                {
                    Transform childTransform = betImageTransform.GetChild(j);

                    if (childTransform != null)
                    {
                        GameObject childObject = childTransform.gameObject;
                        childTransform.SetParent(userSelctedBetCard[winCardId].betImage.transform);
                        childTransform.GetComponent<Image>().rectTransform.anchoredPosition = Vector2.zero;
                        // Ensure the child object still exists after parenting
                        if (childObject != null)
                        {
                            //childObject.SetActive(false);
                            Destroy(childObject);
                        }

                        // Debug.Log("Moved child object");
                    }
                }
            }
        }
    }




    void SendWinerCHip()
    {
        int chip = Random.Range(0, chips.Length);
        Image newPlayerImage = Instantiate(chips[chip].chipSprite, winTargetImage.transform);
        newPlayerImage.rectTransform.localScale = new Vector2(0.5f, 0.5f);
        newPlayerImage.rectTransform.position = userSelctedBetCard[winCardId].betImage.transform.position;
        MoveChipsToWinners(newPlayerImage, winTargetImage.transform.position, 0.6f);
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
    public static bool startChipMover;
    private void Update()
    {
        if (startChipMover)
        {
            SendWinerCHip();
            SendWinerCHip();
        }
    }
    #endregion

    #region Call Final API
    public void RoundCompleted()
    {
        WWWForm form = new WWWForm();
        StartCoroutine(GameEndCall(GameAPIs.afterWinAPi, form));
    }
    IEnumerator GameEndCall(string apiURL, WWWForm form)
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

                Debug.Log(request.downloadHandler.text);
            }
        }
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

    public void SetChips()
    {
        CleanContent();

        for (int i = 0; i < chipSetup.chips.Count; i++)
        {
            GameObject chipBtn = Instantiate(ChipPrefab, content);

            chipBtn.GetComponent<Image>().sprite = chipSetup.chips[i].sprite;

            chipBtn.GetComponent<buttoncounter>().counter = i;
            chipBtn.GetComponent<buttoncounter>().amount = chipSetup.chips[i].amount;

            chipBtn.GetComponent<Button>().onClick.AddListener(() =>
            {
                ChipSelectedAnimation chipSelectedAnimation = GetComponent<ChipSelectedAnimation>();
                int amount = chipBtn.GetComponent<buttoncounter>().amount;

                if (!chipSelectedAnimation.GetChip(amount).isUp) BTN_SetBettingAmount(amount);
                else BTN_SetBettingAmount(0);
                SoundManager.instance.PlayChipSelectSound();
                chipSelectedAnimation.OnImageClick(chipBtn.GetComponent<buttoncounter>().counter);
            });

            GetComponent<ChipSelectedAnimation>().SetChipDataFromServer(chipBtn.GetComponent<Image>(), i, chipSetup.chips[i].amount);
        }

        GetComponent<ChipSelectedAnimation>().UpdateCoinStatus("", GameAPIs.GetUserWinChips());
        Invoke(nameof(InSetDefaultCoin), 3);
    }

    private void InSetDefaultCoin()
    {
        GetComponent<ChipSelectedAnimation>().OnImageClick(0);
        BTN_SetBettingAmount(10);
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
            while (!request.isDone) yield return null;
            texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
            image.sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0, 0));
        }
    }



    #endregion

    [System.Serializable]
    public class Chip
    {
        public Image chipSprite;
        public int chipId = 0;
    }

    [System.Serializable]
    public class BetCards
    {
        public Image betImage;
        public string cardNAme;
        public int cardId;
    }

    [System.Serializable]
    public class UserStatus
    {
        public string status;
        public string message;
    }
}