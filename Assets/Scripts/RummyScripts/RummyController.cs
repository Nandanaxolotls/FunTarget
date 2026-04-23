using DG.Tweening;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RummyController : MonoBehaviour
{
    public GameObject winPanel;
    public GameObject pickCardBtn;
    public Transform playerHand;
    public GameObject[] players;
    public TurnManager turnManager;
    public Image[] arrayCardImages;
    [Header("UI button Ref")]
    public Button groupBtn; 
    public static RummyController Instance;

    public UnityEvent action;
    public bool isCardPicked;
    public bool isCardDroped;
    public bool isMyTurn;
    public GameEvents gameEvents;
    public CardManager cardManager;

    public bool isBotTurn;

    private void Awake()
    {
        if(Instance == null)
          Instance = this;
    }
    private void OnEnable()
    {

        cardManager.cardDeck.cards.Clear();
        foreach (CardData item in cardManager.cardDeckCopy.cards)
        {
            cardManager.cardDeck.cards.Add(item);
        }
       
        winPanel.SetActive(false);
        isMyTurn = false;
        StartCoroutine(InitCardWithAnimation());
        PhotonNetwork.NetworkingClient.EventReceived += GameStartPoint;
       
        setLocalPlayerPosition();
    }
    private void OnDisable()
    {
        PhotonNetwork.NetworkingClient.EventReceived -= GameStartPoint;
    }
    private void GameStartPoint(ExitGames.Client.Photon.EventData obj)
    {
        byte eventCode = obj.Code;
        if (eventCode == (int)GameEvents.SwitchTurn)
        {
            Debug.Log("Game Start Turn " + RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer));
            object[] data = (object[])obj.CustomData;
            int plyerindex = (int)data[0];


            // if(PhotonNetwork.CurrentRoom.PlayerCount>=2)//Faisal24
            if (PhotonNetwork.CurrentRoom.PlayerCount>=1)
            {
                ActivePlayers();
                SetFirstPlayerTurn(plyerindex);
                Invoke(nameof(SetNewCards), 1.5f);


            }
        } 
        if (eventCode == (int)GameEvents.leaveRoom)
        {
            Debug.Log("Game Win " + RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer));
     
            winPanel.SetActive(true);
        } 
        if (eventCode == (int)GameEvents.EmptyCloseDeck)
        {
            Debug.Log("Game Win " + RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer));
     
            pickCardBtn.SetActive(false);
        }
        if (eventCode == (int)GameEvents.WinCall)
        {
            Debug.Log("Game Start Turn " + RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer));
            object[] data = (object[])obj.CustomData;
            int plyerindex = (int)data[0];
            bool isWin = (bool)data[1];


            if (isWin)
            {
                winPanel.SetActive(true);
                winPanel.transform.GetChild(0).GetComponent<Text>().text = "YOU LOSS!";
            }
            else
            {
                winPanel.SetActive(true);
            }
            Time.timeScale = 0f;

        }
    }

    IEnumerator InitCardWithAnimation()
    {
        Camera cam = Camera.main;
        float height = 2f * cam.orthographicSize;
        float widthCard = arrayCardImages[0].rectTransform.sizeDelta.x;
        float x = -8 * (widthCard / 3);
        int layer = 1;
        float z = 13;

        foreach (Image image in arrayCardImages)
        {
            Image imageClone = Instantiate(image, playerHand.position, Quaternion.identity, playerHand);
            imageClone.rectTransform.anchoredPosition = new Vector3(0, 0, z);

            // Using DOTween for movement
            imageClone.rectTransform.DOAnchorPos(new Vector3(x, -80f, z), 0.1f).SetEase(Ease.Linear);

            yield return new WaitForSeconds(0.1f);

            x += (widthCard / 3)+20f;
            // Increase sorting order
           // imageClone.GetComponent<Canvas>().sortingOrder += layer;
            layer++;
            z--;
        }
        Debug.Log("car dels");
       // ActivePlayers();
        
    }
    public void ActivePlayers()
    {
        //for (int i = 0; i < PhotonNetwork.CurrentRoom.PlayerCount; i++)//Faisal24

        //check for two player or six
        int totalplayer = 0;
        if (GameManager.isTwo)
            totalplayer = 2;
        else 
            totalplayer = 4;
        int j = 0;
        for (int i = 0; i < totalplayer; i++)
        {
            players[i].SetActive(true);
            if(i>=PhotonNetwork.CurrentRoom.PlayerCount)
            {
                if(cardManager.firstbotIndex==0)
                    cardManager.firstbotIndex = i;
                cardManager.botHand[i] = new CardManager.BotHand();
            }
            j++;
        }
        cardManager.lastbotIndex = j;

       // turnManager.ActivePLayersCounT = PhotonNetwork.CurrentRoom.PlayerCount;//Faisal24
        turnManager.ActivePLayersCounT = totalplayer;
    }
    private void SetNewCards()
    {
        action?.Invoke();
    }
    void setLocalPlayerPosition()
    {
        if (RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer) == 2)
        {
            GameObject temp = players[0];
            players[0] = players[1];
            players[1] = temp;
        }
        object[] eventData = new object[] {
            RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer)
        };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.All };
        PhotonNetwork.RaiseEvent((int)GameEvents.SwitchTurn, eventData, raiseEventOptions, SendOptions.SendReliable);
    }
    public void SetFirstPlayerTurn(int plyer)
    {
       //if (PhotonNetwork.LocalPlayer.IsMasterClient)
        {
           // isMyTurn = true;
            turnManager.StartNextTurn(0);
        }
        //else
        //    isMyTurn= false;
    }

    public enum GameEvents
    {
        SwitchTurn=5,
        leaveRoom=6,
        DropCard=50,
        PickCardOpenDeck=51,
        DealCard=52,
        PickCardCloseDeck = 53,
        WinCall=54,
        EmptyCloseDeck=55,
        pickCardByBotCloseDeck=56,
        DropCardByBot=57,
        pickCardByBotOpenDeck = 58
    }

    public void Home()
    {
        object[] eventData = new object[] {
            RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer)
        };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.Others };
        PhotonNetwork.RaiseEvent((int)GameEvents.leaveRoom, eventData, raiseEventOptions, SendOptions.SendReliable);
        RummyMultiplayer.Instance.LeaveRoom();

        //Invoke(nameof(HomeGo),0.5f);
        HomeGo();
        
    }

    public void ShowCardForWin()
    {
        object[] eventData = new object[] {
            RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer),
            CardManager.instance.UserCanWin
        };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.Others };
        PhotonNetwork.RaiseEvent((int)GameEvents.WinCall, eventData, raiseEventOptions, SendOptions.SendReliable);

        if (CardManager.instance.UserCanWin)
        {
            winPanel.SetActive(true);
            
        }
        else
        {
            winPanel.SetActive(true);
            winPanel.transform.GetChild(0).GetComponent<Text>().text = "YOU LOSS!";
        }
        Time.timeScale = 0f;
    }

   
    void HomeGo()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
