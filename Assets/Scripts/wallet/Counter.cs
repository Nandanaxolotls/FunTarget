using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
//oldproject
public class Counter : MonoBehaviour
{
    public bool showWinningBalance;
    public bool showBonusBalance;
    public bool showFreeChipBalance;
    Text text;
    private float timer = 0f;
    private float interval = 0.25f;
    internal float previousBalance = 0f;
    public GameObject dragonplacebetarea;
    public GameObject tigerplacebetarea;
    int winnerId = 0;
    public CardsData cardDeck;
    public GameObject dragonTempCard;
    public GameObject tigerTempCard;
    public Text winText;
    internal float winningValue;
    internal Text currentRountWinTxt;
    public static bool isAllowWalletUpdate = true;
    public delegate void BalanceUpdateEventHandler(string sign, float newBalance);
    public static event BalanceUpdateEventHandler OnBalanceUpdate;

    private void YourFunctionName()
    {
        float currentBalance = 0f;

        // winText.text = "Updated wallet amount: " + FormatScore(currentBalance);
        //  Debug.Log("Starting YourFunctionName");
        //  if (OnBalanceUpdate != null)
        //  {
        //    OnBalanceUpdate(currentBalance);
        // }


        // Update the previous balance for the next iteration


        // Invoke the event with the new balance


       //  Debug.Log("Starting YourFunctionName");
        
        if (WalletManager.instance)
        {
           // Debug.Log("WalletManager instance exists");
            WalletManager.instance.LoadChipsFromServer();
        }

        //  float currentBalance = 0f;
        float winningValue = 0f;

        if (showBonusBalance)
        {
            //Debug.Log("Showing bonus balance");
            currentBalance = GameAPIs.GetUserBouns();
         //   Debug.Log("Bonus API response: " + currentBalance);
        }
        else if (showFreeChipBalance)
        {
            Debug.Log("Showing free chip balance");
            currentBalance = GameAPIs.GetUserFreezChips();
            Debug.Log("Free Chips API response: " + currentBalance);
        }
        else if (showWinningBalance)
        {
            // Debug.Log("Showing winning balance");
            currentBalance = GameAPIs.GetUserWinChips();
            winningValue = currentBalance - previousBalance;
            // Call playanimforrealplayer with appropriate sign and currentBalance
            // Debug.Log("Winning Chips API response: " + currentBalance);
             Debug.Log("Winning value: " + winningValue);
            UpdateBetText(winningValue);
        }
        else
        {
            // Debug.Log("Showing normal balance");
            currentBalance = GameAPIs.GetUserChips();
            // Debug.Log("Normal Chips API response: " + currentBalance);
        }

        // Debug.Log("Updated wallet amount: " + currentBalance);
        // Debug.Log("Previous balance: " + previousBalance);
        // Debug.Log("Current balance: " + currentBalance);

        float difference = currentBalance - previousBalance;
         Debug.Log("Balance difference: " + difference);

        if (currentBalance != previousBalance)
        {
            OnBalanceUpdate?.Invoke("", currentBalance);
        }

        // text.text = FormatScore(currentBalance); // Format current balance as score
        // text.text = currentBalance.ToString("F2"); // Format current balance as score
        if (isAllowWalletUpdate) text.text = currentBalance.ToString("F2"); // Format current balance as score

        previousBalance = currentBalance;
        UpdateBetText(currentBalance);
    }
    // Invoke the event with the new balance
    public IEnumerator AnimateBalanceTransfer(float previousBalance, float currentBalance)
    {
        float winAmount = currentBalance - previousBalance;
        float deducted = 0f;

        float duration = 1.0f; // total animation time
        float timer = 0f;

        // Initial UI setup
        currentRountWinTxt.text = winAmount.ToString("F2");

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;

            // How much of the reward is already added
            float amountAdded = Mathf.Lerp(0, winAmount, t);

            // Update main wallet text
            text.text = (previousBalance + amountAdded).ToString("F2");

            // Remaining amount in the win text
            float remaining = winAmount - amountAdded;
            currentRountWinTxt.text = remaining.ToString("F2");

            yield return null;
        }

        // Ensure final values (no rounding errors)
        text.text = currentBalance.ToString("F2");
        currentRountWinTxt.text = "0.00";
    }



    public void Start()
    {
        text = GetComponent<Text>();
        YourFunctionName();
    }

    private void Update()
    {

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            YourFunctionName();
            timer = 0f;
        }
    }



    private void UpdateBetText(float winAmount)
    {

        winText.text = FormatScore(winAmount); // Format win amount as score
        Debug.Log("Win amount: " + winAmount);

        // Activate the desired game object
        if (winAmount > 0)
        {
            // If winAmount is greater than 0, activate the game object
            //anims.SetActive(true);
            Debug.Log("Win amount is greater than 0");
        }
        else
        {
            Debug.Log("Win amount is not greater than 0");
            // If winAmount is not greater than 0, deactivate the game object
            // anims.SetActive(false);
        }
    }

    IEnumerator GetCardsFromServer(string apiURL, WWWForm form)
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
                Debug.Log("Request successful!" + request.downloadHandler.text);
                string jsonData = request.downloadHandler.text;
                GameResult cards = JsonUtility.FromJson<GameResult>(jsonData);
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



    private string FormatScore(float score)
    {
        // Format the score value to display like a score
        return score.ToString("N0");
    }

    // Method to place the bet
    IEnumerator PlaceBet(System.Action<bool> onBetPlaced)
    {
        // Your code to place the bet using API calls
        // Example: using UnityWebRequest to send the bet request

        // Simulating a delay before responding with success or failure
        yield return new WaitForSeconds(2f);

        // Simulate bet placement success
        bool success = true;

        // Call the callback function to notify whether bet placement was successful or not
        onBetPlaced(success);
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