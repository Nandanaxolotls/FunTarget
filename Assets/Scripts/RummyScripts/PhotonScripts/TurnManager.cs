using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static CardData;
using static RummyController;

public class TurnManager : MonoBehaviour
{
    public float turnDuration = 30f; // Duration of each turn in seconds
    private int currentPlayerIndex = 0;
    private Coroutine turnTimerCoroutine;
    int p;
    public RummyController controller;
    void Start()
    {
        ////ActivePlayers();
        //for (int i = 0; i < players.Length; i++)
        //{
        //    if (players[i].activeSelf)
        //    {
        //        p++;
        //        playerImages.Add(players[i].transform.GetChild(2).GetComponent<Image>());
        //    }
        //}
        //StartNextTurn();
    }
    public int ActivePLayersCounT
    {
        get { return p; }
        set { p = value; }
    }
    public void StartNextTurn(int playerIndex)
    {
        Debug.Log("Turn Call "+playerIndex);

        controller.isMyTurn = true;
        controller.isCardDroped = false;
        controller.isCardPicked = false;

        if (RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer) == (playerIndex + 1))
        {
            controller.isMyTurn = true;
            controller.isBotTurn = false;
        }
        else
        {
            controller.isMyTurn = false;
            //3/24
            controller.isBotTurn = true;
            StartCoroutine(BotTurnCall(playerIndex));
        }
        ////

        currentPlayerIndex = playerIndex;
        if (turnTimerCoroutine != null)
            StopCoroutine(turnTimerCoroutine);

        // Reset all player images
        foreach (GameObject image in controller.players)
        {
            image.transform.GetChild(2).GetComponent<Image>().enabled = false;
            image.transform.GetChild(2).GetComponent<Image>().fillAmount = 0f;
            // Reset or set a default image
            // image.sprite = defaultSprite;
        }

        // Fill the image of the current player
        // playerImages[currentPlayerIndex].sprite = currentPlayerSprite;

        // Start the turn timer
        turnTimerCoroutine = StartCoroutine(TurnTimer(playerIndex));
    }

    IEnumerator TurnTimer(int index)
    {
        //index parametrer is just use for bots 
        Debug.Log("INdex "+ currentPlayerIndex);
        GetComponent<AudioSource>().Play();
        Image currentPlayerImage = controller.players[currentPlayerIndex].transform.GetChild(2).GetComponent<Image>();
        currentPlayerImage.enabled = true;
        float timer = turnDuration;
        float startFillAmount = currentPlayerImage.fillAmount;
        float endFillAmount = 1f; // Fill amount when time is up
        float elapsedTime = 0f;

        while (timer > 0f)
        {
            elapsedTime += Time.deltaTime; // Add time passed since last frame

            // Calculate the current fill amount using lerp
            currentPlayerImage.fillAmount = Mathf.Lerp(startFillAmount, endFillAmount, elapsedTime / turnDuration);

            yield return null; // Wait for the next frame
            timer -= Time.deltaTime; // Decrement timer by time passed since last frame
        }

        // Ensure the fill amount is set to the end value when time's up
        currentPlayerImage.fillAmount = endFillAmount;

        // Time's up, move to the next player
        currentPlayerIndex = (currentPlayerIndex + 1) % p;
        // currentPlayerIndex = (currentPlayerIndex + 1) % playerImages.Length;

        if(controller.isMyTurn)
        {
            //if (!controller.isCardPicked)
            //    CardManager.instance.PickMe();
            if (!controller.isCardDroped)
            CardManager.instance.AutoDropCard();
        }
        else
        {
            if (controller.isBotTurn)
            {
                Debug.Log("Drop Boot Call = "+index);
                Debug.Log("Drop "+ CardManager.instance.botHand[index]);
                //24/3
                int r = Random.Range(0, CardManager.instance.botHand[index].cards.Count);
                CardData card = CardManager.instance.botHand[index].cards[r];
                CardManager.instance.botHand[index].cards.Remove(card);
                object[] eventData = new object[] {
                 card.cardRank,
                 card.cardSuit,
                 index
            };
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
                PhotonNetwork.RaiseEvent((int)RummyController.GameEvents.DropCardByBot, 
                    eventData, raiseEventOptions, SendOptions.SendReliable);
            }
        ////
        }
        StartNextTurn(currentPlayerIndex);
    }
  


    IEnumerator BotTurnCall(int playerIndex)
    {
            Debug.Log("BOTTURNCALL");
        int wait = Random.Range(1, 5);
        int pickType=Random.Range(0, 2);

       if(pickType==0&&CardManager.instance.cardDeck.cards.Count==0)
            pickType = 1;

        yield return new WaitForSeconds(wait);
        if(pickType==0)
        {
            CardData card = CardManager.instance.GetRandomCardFromDeckForBot();
            CardManager.instance.botHand[playerIndex].cards.Add(card);
            Debug.Log("Bot Turn Bot Pick Card " + card.cardRank + " " + card.cardSuit);
            CardManager.instance.RemoveCardFromDeck(card);
            object[] eventData = new object[] {
            playerIndex
        };
            RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
            PhotonNetwork.RaiseEvent((int)RummyController.GameEvents.pickCardByBotCloseDeck, eventData, raiseEventOptions, SendOptions.SendReliable);


            if (CardManager.instance.cardDeck.cards.Count <= 0)
            {
                RummyController.Instance.pickCardBtn.SetActive(false);
                object[] eventData1 = new object[] {
            RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer)
        };
                RaiseEventOptions raiseEventOptions1 = new RaiseEventOptions { Receivers = ReceiverGroup.Others };
                PhotonNetwork.RaiseEvent((int)GameEvents.EmptyCloseDeck, eventData1, raiseEventOptions1, SendOptions.SendReliable);
            }

        }
        else
        {
            int frontCardIndex= CardManager.instance.dropCardArea.transform.childCount - 1;
            Rank rank = CardManager.instance.dropCardArea.transform.GetChild(frontCardIndex).GetComponent<CardView>().cardRank;
            Suit suit = CardManager.instance.dropCardArea.transform.GetChild(frontCardIndex).GetComponent<CardView>().cardSuit;
            CardData card = CardManager.instance.cardDeckCopy.cards.FirstOrDefault(card => card.cardRank == rank && card.cardSuit == suit);
            CardManager.instance.botHand[playerIndex].cards.Add(card);
            object[] eventData = new object[] {
                card.cardRank,
                card.cardSuit,
            playerIndex
        };
            RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
            PhotonNetwork.RaiseEvent((int)RummyController.GameEvents.pickCardByBotOpenDeck, eventData, raiseEventOptions, SendOptions.SendReliable);

            //Destroy(CardManager.instance.dropCardArea.transform.GetChild(frontCardIndex).gameObject);
        }


       


       
    }
}

