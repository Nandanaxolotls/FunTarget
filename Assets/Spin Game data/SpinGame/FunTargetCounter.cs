using Curiologix;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class FunTargetCounter : MonoBehaviour
{
    public bool showWinningBet;
    public bool showtotalBet;
    public bool showtotalBetANdAMount;
    Text text;
    private float timer = 0f;
    private float interval = 0.8f;
    private void Start()
    {
        text = GetComponent<Text>();
        YourFunctionName();
    }
    private void Update()
    {
        //// Increment the timer with the time since the last frame
        //timer += Time.deltaTime;

        //// Check if the interval has passed
        //if (timer >= interval)
        //{
        //    // Call your function
        //    YourFunctionName();

        //    // Reset the timer
        //    timer = 0f;
        //}
    }

    // The function to be called
    public void YourFunctionName()
    {

        if (showtotalBet)
            GetResultTotalBet(GameAPIs.funTargetTotalBetApi);
        else if (showtotalBetANdAMount)
            GetResultTotalBet(GameAPIs.funTargetTotalBetApi);
        else if (showWinningBet)
            GetResultTotalBet(GameAPIs.funTargetWinBetApi);
    }

    public void GetResultTotalBet(string Api)
    {
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_forResultNumber;
        WWWForm form = new WWWForm();
        form.AddField("userid",GameAPIs.GetUserID());
        serverRequestHelper.SendRequestToServer(form, Api, this, null);

    }

    private void ServerRequestHelper_forResultNumber(string response, GameObject gameObject)
    {
        // Do something with the response here
        //Debug.Log("Received response Deposite: " + response);
        string jsonData = response;

        if (response.StartsWith("Error:"))
        {
            return;
        }
        else
        {
            DBStatus data = JsonUtility.FromJson<DBStatus>(jsonData);
            if (showtotalBet)
                text.text = data.total_bet_amount;
            else if(showWinningBet)
                text.text = data.win_bets;
            else if(showtotalBetANdAMount)
            {
                text.text = $"Bet {data.total_bet_count} ({data.total_bet_amount})";
            }
        }

    }

    [System.Serializable]
    public class DBStatus
    {
        public string status;
        public string total_bet_amount;
        public string total_bet_count;
        public string win_bets;
    }
}
