using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using static BetManager;

public class Car_BetManager : MonoBehaviour
{
    public GameObject[] betingCars;
    public GameObject[] userbetingtexts;
    public Car_FriendsChips friendsChips;
    public GameObject friendsChipsDummy;
    public GameObject friendsChipsDummy2;
    public CarRoulleteGame roulleteGame;

    public ChipMover[] DummyPlayers;
    public Coroutine dummyPlayerCortine;
    int userBetAmount;
    private void OnEnable()
    {
        userBetAmount = 0;
        CarRoulleteGame.isBettingStart += StartBotBet;
        CarRoulleteGame.isBettingStop += StopBotBet;
    }
    private void OnDisable()
    {
        CarRoulleteGame.isBettingStart -= StartBotBet;
        CarRoulleteGame.isBettingStop -= StopBotBet;
    }

    #region DummyPlayers Betting
    internal void StartBotBet()
    {
        dummyPlayerCortine = StartCoroutine(IEPlaceDummyBet());
        // StopAllCoroutines();
       // StartCoroutine(IEPlaceDummyBet());
    }

    internal void StopBotBet()
    {
        //userBetAmount = 0;
        if (dummyPlayerCortine != null)
        {
            StopCoroutine(dummyPlayerCortine);
            dummyPlayerCortine = null;
        }
    }

    private IEnumerator IEPlaceDummyBet()
    {
        while (true)
        {
            for (int i = 0; i < DummyPlayers.Length; i++)
            {
                if (Random.value > 0.10f) continue;    //0.75f
                DummyPlayers[i].StartMove();
            }

            yield return new WaitForSecondsRealtime(0.25f);
        }
    }


    #endregion



    public void SetBetAmount(int index)
    {
       bool v= FindObjectOfType<ChipSelectedAnimation>().IsUp(index);
        if(v)
        {
            userBetAmount = FindObjectOfType<ChipSelectedAnimation>().imageData[index].amount;
            Debug.Log("Amount Set "+userBetAmount);
        }
        else
            userBetAmount=0;
    }

    public void PlaceBet(int imgId)
    {
        if (!roulleteGame.isBettingPhase)
            return;
        if (userBetAmount <= 0)
        {
            Debug.Log("Zero AMount");
            return;
        }

        WWWForm form = new WWWForm();
        form.AddField("userid", PlayerPrefs.GetInt(GameAPIs.user_id));
        form.AddField("img_id", imgId);
        form.AddField("bet_amount", userBetAmount);
        form.AddField("period", roulleteGame.periodId);

        StartCoroutine(betPlacing(GameAPIs.car_roulette_placeBetApis, form, imgId, userBetAmount));
    }

    IEnumerator betPlacing(string apiURL, WWWForm form, int bet, int betAmount)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            Debug.Log("my request");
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
                    Debug.Log($"place bet on {bet} amount {betAmount}");
                    UpdateBetAmountRealUser(betAmount,bet);


                }
                else if (userData.status == "error")
                {
                    Debug.Log($"bet not place on {roulleteGame.periodId}");
                }
            }
        }
    }



    public void UpdateBetAmountFriends(int amount,int car)
    {
        Debug.Log("Add Amount " );

        float amountt = 0;
        // if (string.IsNullOrEmpty(bettingTexts[betCards.cardId].text)) bettingTexts[betCards.cardId].text = "00";
        if (betingCars[car].GetComponent<Text>().text.Length > 0 && 
            !string.IsNullOrEmpty(betingCars[car].GetComponent<Text>().text)) 
            amountt = float.Parse(betingCars[car].GetComponent<Text>().text);

        // float amountt = float.Parse(bettingTexts[betCards.cardId].text);
        float finalamount = amount + amountt;
        finalamount = Mathf.Clamp(finalamount, 0, 1000000);
        betingCars[car].GetComponent<Text>().text = finalamount.ToString();
    } 
    
    public void UpdateBetAmountRealUser(int amount,int car)
    {
        Debug.Log("Call Real User Add Amount " );

        float amountt = 0;
        // if (string.IsNullOrEmpty(bettingTexts[betCards.cardId].text)) bettingTexts[betCards.cardId].text = "00";
        if (userbetingtexts[car].GetComponent<Text>().text.Length > 0 && 
            !string.IsNullOrEmpty(userbetingtexts[car].GetComponent<Text>().text)) 
            amountt = float.Parse(userbetingtexts[car].GetComponent<Text>().text);

        // float amountt = float.Parse(bettingTexts[betCards.cardId].text);
        float finalamount = amount + amountt;
        //finalamount = Mathf.Clamp(finalamount, 0, 1000000);
        userbetingtexts[car].GetComponent<Text>().text = finalamount.ToString();
    }


    public void ResetBettingText()
    {
        for (int i = 0; i < betingCars.Length; i++)
        {
            betingCars[i].GetComponent<Text>().text = "0";
            userbetingtexts[i].GetComponent<Text>().text = "0";
        }
        friendsChips.DestroyAllChips();
        FindObjectOfType<CarRoulletManager>().HideANimText();
    }


    public void MoveChipToCarMetter(int winner)
    {
        friendsChips.DestroyNonWinnerCarChips(winner);
        friendsChipsDummy.SetActive(true);
        Invoke(nameof(HideDummy),0.5f);
        StartCoroutine(SendChipFromMeterToCar());
    }

    void HideDummy()
    {
        friendsChipsDummy.SetActive(false);
    }

    IEnumerator SendChipFromMeterToCar()
    {
        yield return new WaitForSeconds(1);
        friendsChipsDummy2.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        friendsChipsDummy2.SetActive(false);
        yield return new WaitForSeconds(1f);
        friendsChips.DestroyAllChips();
        FindObjectOfType<CuipDistributer>().SendChipsToWinners();

    }
}
