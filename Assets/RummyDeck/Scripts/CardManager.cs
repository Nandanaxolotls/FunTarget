using DG.Tweening;
using ExitGames.Client.Photon;
using Newtonsoft.Json;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static CardData;
using static RummyController;


public class CardManager : MonoBehaviour
{
    //Instance so we can access it from all scripts
    public static CardManager instance;
    public Transform dropCardArea;
    public Transform closeCardArea;
    public RummyController r_Controller;
    [SerializeField] private List<Sprite> cardImages;   //ref to card sprites

    //important gameobjects
    [SerializeField] private GameObject cardHolder, cardPrefab, parentHolder, dummyCardPrefab,cardBackPrefab;

    private CardView selectedCard, previousCard, nextCard,lastPickedCard;  //ref to cards
    int k, childCount;                                      
    private GameObject dummyCardObj;
    public PlayerHand playerHand;
    public CardDeck cardDeck;
    public CardDeck cardDeckCopy;
    public CardView SelectedCard { get => selectedCard; set { selectedCard = value; } }
    public GameObject ParentHolder { get => parentHolder; }

    [Header("Bots Data")]
    [HideInInspector]
    public BotHand[] botHand=new BotHand[10];
    public int firstbotIndex=0;
    public int lastbotIndex=0;


    // public GameObject lastDropZone;
    private void OnEnable()
    {
        
        PhotonNetwork.NetworkingClient.EventReceived += NetworkingClient_EventReceived;

        //PhotonNetwork.JoinRandomRoom();
    }
    private void OnDisable()
    {
        PhotonNetwork.NetworkingClient.EventReceived -= NetworkingClient_EventReceived;
    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private void Start()
    {
        for (int i = 0; i < 1; i++)
        {
            if (PhotonNetwork.IsMasterClient)
            {
                //SpawnCard();
                PhotonView view=GetComponent<PhotonView>();
                view.RPC("TestCardDeals",RpcTarget.All);
                object[] eventData = new object[] {

               RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer),
            };
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.Others };
                PhotonNetwork.RaiseEvent((int)RummyController.GameEvents.DealCard, eventData, raiseEventOptions, SendOptions.SendReliable);
            }
            //else
            //{
            //    Invoke(nameof(SpawnCard), 2.5f);
            //}
        }
    }
    private void NetworkingClient_EventReceived(ExitGames.Client.Photon.EventData obj)
    {
        byte eventCode = obj.Code;
        if (eventCode == (int)RummyController.GameEvents.DropCard)
        {
            Debug.Log("event Call" + RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer));
            object[] data = (object[])obj.CustomData;
            Rank rank = (Rank)data[0];
            Suit suit = (Suit)data[1];
            int playerIndex = (int)data[2];
            playerIndex--;
            Debug.Log(suit + " Rank " + rank);
            DropCardByOpponent(rank, suit, playerIndex);

        }
        if (eventCode == (int)RummyController.GameEvents.PickCardOpenDeck)
        {
            Debug.Log("event Call" + RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer));
            object[] data = (object[])obj.CustomData;
            Rank rank = (Rank)data[0];
            Suit suit = (Suit)data[1];
            int playerIndex = (int)data[2];
            bool iscardOnOpenDeck = (bool)data[3];
            playerIndex--;
            Debug.Log(suit + " Rank " + rank);
            PickedCardByOpponentFromOpenDeck(rank, suit, playerIndex);

        }
        if (eventCode == (int)RummyController.GameEvents.DealCard)
        {
            Debug.Log("event Card List" + RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer));
            /// SpawnCard();
        }
        if (eventCode == (int)RummyController.GameEvents.PickCardCloseDeck)
        {
            Debug.Log("pick From Close" + RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer));
            object[] data = (object[])obj.CustomData;

            int playerIndex = (int)data[0];

            playerIndex--;
            PickedCardByOpponentFromClosDeck(playerIndex);

        } 
        if (eventCode == (int)RummyController.GameEvents.pickCardByBotCloseDeck)
        {
            Debug.Log("pick From Close Bot" );
            object[] data = (object[])obj.CustomData;

            int playerIndex = (int)data[0];

            PickedCardByOpponentFromClosDeck(playerIndex);

        }
        if (eventCode == (int)RummyController.GameEvents.DropCardByBot)
        {
            Debug.Log("event Call Drop Card By Boot" );
            object[] data = (object[])obj.CustomData;
            Rank rank = (Rank)data[0];
            Suit suit = (Suit)data[1];
            int playerIndex = (int)data[2];
            Debug.Log(suit + " Rank " + rank);
            DropCardByOpponent(rank, suit, playerIndex);

        }
        if (eventCode == (int)RummyController.GameEvents.pickCardByBotOpenDeck)
        {
            Debug.Log("event Call bot pick from open deck");
            object[] data = (object[])obj.CustomData;
            Rank rank = (Rank)data[0];
            Suit suit = (Suit)data[1];
            int playerIndex = (int)data[2];
            Debug.Log(suit + " Rank " + rank);
            PickedCardByOpponentFromOpenDeck(rank, suit, playerIndex);

        }
    }

    #region Pick Cards From OpenDeck
    public void PickedCardByMeFromOpenDeck(Rank rank,Suit suit)
    {

        GetDummyCard().SetActive(false);
        GetDummyCard().transform.SetParent(ParentHolder.transform);
        GameObject pickCard = Instantiate(cardPrefab, playerHand.handTransform);
        CardData sprite= cardDeckCopy.cards.FirstOrDefault(card => card.cardRank == rank && card.cardSuit == suit);
        // selectedCard.GetComponent<RectTransform>().anchoredPosition=dropArea.GetComponent<RectTransform>().anchoredPosition;
        pickCard.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
        pickCard.GetComponent<CardView>().SetFromRaiseEvent(sprite.cardImage, rank,suit);

        SetLastPickedCard(pickCard);
        // Calculate the destination position
        Vector3 dropDestinationPosition = playerHand.handTransform.transform.position;
        horizontalLayout.enabled = true;
        sizeFitter.enabled = false;

        // Move the card to the drop zone using DOTween
        pickCard.transform.DOMove(dropDestinationPosition, 0.5f) // Adjust duration as needed
            .SetEase(Ease.OutQuad) // Change easing function as desired
            .OnComplete(() =>
            {
                pickCard.transform.SetParent(playerHand.handTransform);
                pickCard.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
                sizeFitter.enabled = true;

            }) ;
        object[] eventData = new object[] {
            selectedCard.GetComponent<CardView>().cardRank,
            selectedCard.GetComponent<CardView>().cardSuit,
            RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer),
            selectedCard.GetComponent<CardView>().IscardOnOpenDeck,
        };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.Others };
        PhotonNetwork.RaiseEvent((int)RummyController.GameEvents.PickCardOpenDeck, eventData, raiseEventOptions, SendOptions.SendReliable);
    } 
    
    
    public void PickedCardByOpponentFromOpenDeck(Rank rank,Suit suit,int playerIndex)
    {

        GetDummyCard().SetActive(false);
        GetDummyCard().transform.SetParent(ParentHolder.transform);
        DestroyLastChild(dropCardArea.gameObject);
        GameObject pickCard = Instantiate(cardPrefab, dropCardArea.transform);
        CardData sprite= cardDeckCopy.cards.FirstOrDefault(card => card.cardRank == rank && card.cardSuit == suit);
        pickCard.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
        pickCard.GetComponent<CardView>().SetFromRaiseEvent(sprite.cardImage, rank,suit);

        // Calculate the destination position
        Vector3 dropDestinationPosition = r_Controller.players[playerIndex].transform.position;

        // Move the card to the drop zone using DOTween
        pickCard.transform.DOMove(dropDestinationPosition, 0.5f) // Adjust duration as needed
            .SetEase(Ease.OutQuad) // Change easing function as desired
            .OnComplete(() =>
            {
                pickCard.transform.SetParent(r_Controller.players[playerIndex].transform);
                pickCard.GetComponent<RectTransform>().localScale = new Vector3(0.6f, 0.6f, 0.6f);
                Destroy(pickCard, 1f);
            });
    }

    #endregion


    #region Pick Cards From Close Deck
    public void PickMe()
    {
        if (RummyController.Instance.isMyTurn)
        {
            if (!RummyController.Instance.isCardPicked)
            {
                RummyController.Instance.isCardPicked = true;
                CardData card = GetRandomCardFromDeck();
                PickedCardByMeFromCloseDeck(card.cardRank, card.cardSuit);
                RemoveCardFromDeck(card);
            }

            if (RummyController.Instance.isCardPicked && RummyController.Instance.isCardDroped)
            {
                RummyController.Instance.isMyTurn = false;
            }
        }
        if (cardDeck.cards.Count <= 0)
        {
            RummyController.Instance.pickCardBtn.SetActive(false);
            object[] eventData = new object[] {
            RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer)
        };
            RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.Others };
            PhotonNetwork.RaiseEvent((int)GameEvents.EmptyCloseDeck, eventData, raiseEventOptions, SendOptions.SendReliable);
        }
    }

    public void SetLastPickedCard(GameObject card)
    {
        if (card == null)
            return;
        lastPickedCard = card.GetComponent<CardView>();
    }
    public void PickedCardByMeFromCloseDeck(Rank rank, Suit suit)
    {

        GetDummyCard().SetActive(false);
        GetDummyCard().transform.SetParent(ParentHolder.transform);
        GameObject pickCard = Instantiate(cardPrefab, playerHand.handTransform);
        CardData sprite = cardDeckCopy.cards.FirstOrDefault(card => card.cardRank == rank && card.cardSuit == suit);

        SetLastPickedCard(pickCard);

        // selectedCard.GetComponent<RectTransform>().anchoredPosition=dropArea.GetComponent<RectTransform>().anchoredPosition;
        pickCard.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
        pickCard.GetComponent<CardView>().SetFromRaiseEvent(sprite.cardImage, rank, suit);

        // Calculate the destination position
        Vector3 dropDestinationPosition = playerHand.handTransform.transform.position;
        horizontalLayout.enabled = true;
        sizeFitter.enabled = false;

        // Move the card to the drop zone using DOTween
        pickCard.transform.DOMove(dropDestinationPosition, 0.5f) // Adjust duration as needed
            .SetEase(Ease.OutQuad) // Change easing function as desired
            .OnComplete(() =>
            {
                pickCard.transform.SetParent(playerHand.handTransform);
                pickCard.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
                sizeFitter.enabled = true;

            });
        object[] eventData = new object[] {
           RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer)
        };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.Others };
        PhotonNetwork.RaiseEvent((int)RummyController.GameEvents.PickCardCloseDeck, eventData, raiseEventOptions, SendOptions.SendReliable);
    }
    public void PickedCardByOpponentFromClosDeck(int playerIndex)
    {

        GetDummyCard().SetActive(false);
        GetDummyCard().transform.SetParent(ParentHolder.transform);
       
        GameObject pickCard = Instantiate(cardBackPrefab, closeCardArea.transform);
        pickCard.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
        // Calculate the destination position
        Vector3 dropDestinationPosition = r_Controller.players[playerIndex].transform.position;

        // Move the card to the drop zone using DOTween
        pickCard.transform.DOMove(dropDestinationPosition, 0.5f) // Adjust duration as needed
            .SetEase(Ease.OutQuad) // Change easing function as desired
            .OnComplete(() =>
            {
                pickCard.transform.SetParent(r_Controller.players[playerIndex].transform);
                pickCard.GetComponent<RectTransform>().localScale = new Vector3(0.6f, 0.6f, 0.6f);
                Destroy(pickCard, 1f);
            });
    }


    #endregion
    void DestroyLastChild(GameObject droparea)
    {
        if (droparea != null)
            Debug.Log("drop found");
        else
        {
            Debug.Log("Not drop found");

        }
        // Get the last child of the transform
        Transform lastChild = droparea.transform.GetChild(droparea.transform.childCount - 1);

        // Do something with the last child
        if (lastChild != null)
        {
            Debug.Log("Last child name: " + lastChild.name);
            Destroy(lastChild.gameObject);
        }
        else
        {
            Debug.LogWarning("No children found.");
        }
    }
   

    /// <summary>
    /// Method called when we tap on any card
    /// </summary>
    /// <param name="card">Reference of tapped card</param>
    public void SelectCard(CardView card)
    {
        //save the selected card SiblingIndex [Child Index for its parent]

        int selectedIndex = card.transform.GetSiblingIndex();
        selectedCard = card;                        //set selectedCard to card
        selectedCard.ChildIndex = selectedIndex;    //set the selectedCard ChildIndex
        GetDummyCard().SetActive(true);             //activate dummy card
        GetDummyCard().transform.SetSiblingIndex(selectedIndex);    //set dummy card index
                                                    //change the parent of selectedCard
        selectedCard.transform.SetParent(ParentHolder.transform);

        childCount = cardHolder.transform.childCount;

        //check if selectedIndex is less than total childCount
        if (selectedIndex + 1 < childCount)
        {
            //set the next card of the selected card
            nextCard = cardHolder.transform.GetChild(selectedIndex + 1).GetComponent<CardView>();
        }

        if (selectedIndex - 1 >= 0)
        {
            //set the previous card of selected card
            previousCard = cardHolder.transform.GetChild(selectedIndex - 1).GetComponent<CardView>();
        }

        
    }

    /// <summary>
    /// Method called on release of tap
    /// </summary>
    public void OnCardRelease(GameObject dropcard=null)
    {

       // selectedCard.transform.SetParent(lastDropZone.transform);
       // selectedCard.img.raycastTarget = true;
        //if SelectedCard is not null
        if (SelectedCard != null)
        {
            Debug.Log($"{selectedCard.cardSuit} card Rank {selectedCard.cardRank}");
            GetDummyCard().SetActive(false);        //Deactivate Dummy card
            selectedCard.transform.SetParent(cardHolder.transform); //set selectedCard parent
                                                                    //set selectedCard SetSiblingIndex

            if (Mathf.Abs(selectedCard.transform.position.y - GetDummyCard().transform.position.y) > 80)
            {
                GetDummyCard().transform.SetParent(ParentHolder.transform);
                selectedCard.transform.SetSiblingIndex(selectedCard.ChildIndex);
            }
            else
            {
                selectedCard.transform.SetSiblingIndex(GetDummyCard().transform.GetSiblingIndex());
                GetDummyCard().transform.SetParent(ParentHolder.transform);
            }
            
            DropZone(dropcard);
            selectedCard.transform.localScale = Vector3.one;
           selectedCard = null;    //make selectedCard null
        }
        List<Transform> children = new List<Transform>();
        foreach (Transform child in playerHand.handTransform)
        {
            children.Add(child);
        }
        FindDoubleSpace(children);
      
    }

    #region Drop Card 
    public void AutoDropCard()
    {
        Debug.Log("last Rank "+lastPickedCard.cardRank);
        lastPickedCard.transform.SetParent(dropCardArea);
        lastPickedCard.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
        lastPickedCard.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);

        lastPickedCard.GetComponent<CardView>().IscardOnOpenDeck= true;

        object[] eventData = new object[] {
            lastPickedCard.GetComponent<CardView>().cardRank, 
           // dropArea.GetComponent<PhotonView>().ViewID, 
            lastPickedCard.GetComponent<CardView>().cardSuit,
           RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer),
        };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.Others };
        PhotonNetwork.RaiseEvent((int)RummyController.GameEvents.DropCard, eventData, raiseEventOptions, SendOptions.SendReliable);
        SetLastPickedCard(null);
    }
    public void DropZone(GameObject dropArea=null)
    {
        if (dropArea == null)
            return;
      //  r_Controller.isMyTurn = false;
        Debug.Log("Card Droped");
      //  selectedCard = card.GetComponent<CardView>();
        selectedCard.transform.SetParent(dropArea.transform);
       // selectedCard.GetComponent<RectTransform>().anchoredPosition=dropArea.GetComponent<RectTransform>().anchoredPosition;
        selectedCard.GetComponent<RectTransform>().localPosition = new Vector3(0f,0f,0f);
        selectedCard.GetComponent<RectTransform>().localScale = new Vector3(1f,1f,1f);
        object[] eventData = new object[] { 
            selectedCard.GetComponent<CardView>().cardRank, 
           // dropArea.GetComponent<PhotonView>().ViewID, 
            selectedCard.GetComponent<CardView>().cardSuit,
           RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer),
        };
        RaiseEventOptions raiseEventOptions = new RaiseEventOptions { Receivers = ReceiverGroup.Others };
        PhotonNetwork.RaiseEvent((int)RummyController.GameEvents.DropCard, eventData, raiseEventOptions, SendOptions.SendReliable);

    }


    void DropCardByOpponent(Rank rank, Suit suit, int playerIndex)
    {
        Debug.Log("sender index " + playerIndex);
        Debug.Log("total " + r_Controller.players.Length);
        GameObject dropCard = Instantiate(cardPrefab, r_Controller.players[playerIndex].transform);
        CardData sprite = cardDeckCopy.cards.FirstOrDefault(card => card.cardRank == rank && card.cardSuit == suit);
        // selectedCard.GetComponent<RectTransform>().anchoredPosition=dropArea.GetComponent<RectTransform>().anchoredPosition;
        dropCard.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
        dropCard.GetComponent<CardView>().SetFromRaiseEvent(sprite.cardImage, rank, suit);
        dropCard.GetComponent<CardView>().IscardOnOpenDeck = true;
        // Calculate the destination position
        Vector3 dropDestinationPosition = dropCardArea.transform.position;

        // Move the card to the drop zone using DOTween
        dropCard.transform.DOMove(dropDestinationPosition, 0.5f) // Adjust duration as needed
            .SetEase(Ease.OutQuad) // Change easing function as desired
            .OnComplete(() =>
            {
                dropCard.transform.SetParent(dropCardArea.transform);
                dropCard.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
            });
    }

#endregion


    /// <summary>
    /// Method called on drag of card
    /// </summary>
    /// <param name="position"></param>
    public void MoveSelectedCard(Vector2 position)
    {
        if (selectedCard != null)                           //if SelectedCard is not null
        {
           // selectedCard.img.raycastTarget = false;

            selectedCard.transform.position = position;     //set selectedCard position
            CheckWithNextCard();                            //check for next card
            CheckWithPreviousCard();                        //check for previous card
            //selectedCard.MoveCard();

        }
    }

    void CheckWithNextCard()
    {
        if (nextCard != null)
        {
            if (selectedCard.transform.position.x > nextCard.transform.position.x)
            {
                int index = nextCard.transform.GetSiblingIndex();
                nextCard.transform.SetSiblingIndex(dummyCardObj.transform.GetSiblingIndex());
                dummyCardObj.transform.SetSiblingIndex(index);

                previousCard = nextCard;
                if (index + 1 < childCount)
                {
                    nextCard = cardHolder.transform.GetChild(index + 1).GetComponent<CardView>();
                }
                else
                {
                    nextCard = null;
                }
            }
        }
    }

    void CheckWithPreviousCard()
    {
        if (previousCard != null)
        {
            if (selectedCard.transform.position.x < previousCard.transform.position.x)
            {
                int index = previousCard.transform.GetSiblingIndex();
                previousCard.transform.SetSiblingIndex(dummyCardObj.transform.GetSiblingIndex());
                dummyCardObj.transform.SetSiblingIndex(index);

                nextCard = previousCard;
                if (index - 1 >= 0)
                {
                    previousCard = cardHolder.transform.GetChild(index - 1).GetComponent<CardView>();
                }
                else
                {
                    previousCard = null;
                }
            }
        }
    }

    [ContextMenu("Arrange")]
    public void ArrangeCardsInSubsets()
    {
        // Disable layout group temporarily during arrangement
        HorizontalLayoutGroup layoutGroup = cardHolder.GetComponent<HorizontalLayoutGroup>();
        layoutGroup.enabled = false;

        int totalCards = cardHolder.transform.childCount;
        int cardsPerSet = totalCards / 4;  // Assuming 4 sets with different card counts

        int currentIndex = 0;

        // Arrange the first three sets with 3 cards each
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < cardsPerSet; j++)
            {
                cardHolder.transform.GetChild(currentIndex).SetSiblingIndex(i * cardsPerSet + j);
                currentIndex++;
            }

            // Add space between sets
            if (i < 2)
            {
                AddSpaceBetweenSets(layoutGroup);
            }
        }

        // Arrange the last set with 4 cards
        for (int j = 0; j < cardsPerSet + 1; j++)
        {
            cardHolder.transform.GetChild(currentIndex).SetSiblingIndex(3 * cardsPerSet + j);
            currentIndex++;
        }

        // Re-enable layout group after arrangement
        layoutGroup.enabled = true;
    }

    private void AddSpaceBetweenSets(HorizontalLayoutGroup layoutGroup)
    {
        // Add space between sets by modifying the layout element's preferred width
        LayoutElement layoutElement = cardHolder.GetComponent<LayoutElement>();
        layoutElement.preferredWidth += 500f;  // Adjust the value as needed
    }
    //Must be in another script
    #region Deal Cards
    [PunRPC]
    void TestCardDeals()
    {
        if (RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer) == 1)
            SpawnCard();
        if (RummyMultiplayer.Instance.GetPlayerIndex(PhotonNetwork.LocalPlayer) == 2)
            Invoke(nameof(SpawnCard),1.5f);
        //deal card to bots
        for (int i = firstbotIndex;i<lastbotIndex;i++)
        {
            
           StartCoroutine( AssignOneCardToBotAtStart(i));
        }
            //SpawnCard();
    }
    void SpawnCard()
    {
        //GameObject card = Instantiate(cardPrefab);
        foreach (Transform child in cardHolder.transform)
        {
            Destroy(child.gameObject);
        }
        DealCardsToPlayer(13);

        playerHand.DisplayCards(cardPrefab);
    }

    void DealCardsToPlayer(int numberOfCards)
    {
        for (int i = 0; i < numberOfCards; i++)
        {
            // Get a random card from the deck
            CardData randomCard = GetRandomCardFromDeck();

            // Add the card to the player's hand
            playerHand.cards.Add(randomCard);

            RemoveCardFromDeck(randomCard);
        }
    }

    [PunRPC]
    void RemoveFromOtherPLayer(int index)
    {
        cardDeck.cards.RemoveAt(index);
    }
    CardData GetRandomCardFromDeck()
    {
        // Implement logic to get a random card from the deck
       // GameObject deck = PhotonView.Find(172)?.gameObject;
        int randomIndex = Random.Range(0, cardDeck.cards.Count);
        PhotonView v=GetComponent<PhotonView>();
        v.RPC("RemoveFromOtherPLayer",RpcTarget.Others,randomIndex);
        //   int randomIndex = Random.Range(0, cardDeck.cards.Count);
        return cardDeck.cards[randomIndex];
    }
    public CardData GetRandomCardFromDeckForBot()
    {
        // Implement logic to get a random card from the deck
       // GameObject deck = PhotonView.Find(172)?.gameObject;
        int randomIndex = Random.Range(0, cardDeck.cards.Count);
        PhotonView v=GetComponent<PhotonView>();
        v.RPC("RemoveFromOtherPLayer",RpcTarget.Others,randomIndex);
        //   int randomIndex = Random.Range(0, cardDeck.cards.Count);
        return cardDeck.cards[randomIndex];
    }

    #endregion
    GameObject GetDummyCard()
    {
        if (dummyCardObj == null)
        {
            dummyCardObj = Instantiate(dummyCardPrefab);
            dummyCardObj.name = "DummyCard";
            dummyCardObj.transform.SetParent(cardHolder.transform);
        }
        else
        {
            if (dummyCardObj.transform.parent != cardHolder.transform)
            {
                dummyCardObj.transform.SetParent(cardHolder.transform);
            }
            return dummyCardObj;
        }

        return dummyCardObj;
    }

  
  

    public void RemoveCardFromDeck(CardData card)
    {
        // Remove the dealt card from the deck (optional)
       // GameObject deck = PhotonView.Find(172)?.gameObject;
          cardDeck.cards.Remove(card);

    }
    public HorizontalLayoutGroup horizontalLayout;
    public ContentSizeFitter sizeFitter;
    public GameObject spacePrefab;


    #region Make Group Of Selected Cards
    public void GroupSelectedCards()
    {
        List<Transform> children = new List<Transform>();
        foreach (Transform child in playerHand.handTransform)
        {
            children.Add(child);
        }

        // Sort the list based on the isCard property
        children.Sort((a, b) => b.GetComponent<CardView>().isCardUp.CompareTo(a.GetComponent<CardView>().isCardUp));
        // Update the hierarchy order
        for (int i = 0; i < children.Count; i++)
        {
            children[i].SetSiblingIndex(i);
        }
        int index = children.LastOrDefault(child => child.GetComponent<CardView>().isCardUp).GetSiblingIndex();
        index++;
        GameObject obj = Instantiate(spacePrefab, playerHand.handTransform);
        // Iterate through the children and find consecutive sibling indices
        obj.transform.SetSiblingIndex(index);
        obj.gameObject.name = "Space " +index;

        FindDoubleSpace(children);
        children.ForEach(child =>
        {
            CardView cardView = child.GetComponent<CardView>();
            if (cardView != null)
            {
                cardView.isCardUp = false;
            }
        });
        horizontalLayout.enabled = true;
        sizeFitter.enabled = true;
        CalculateCardSpace();
    }

    public GameObject testImg;//for group text
    private void CalculateCardSpace()
    {
        // Instantiate two cards to calculate their combined width
        RectTransform card1 = playerHand.handTransform.GetChild(0).GetComponent<RectTransform>();
        RectTransform card2 = playerHand.handTransform.GetChild(1).GetComponent<RectTransform>();

        // Optionally, set properties of the cards like size, padding, etc., if needed

        // Get the combined width of the two cards considering padding and spacing
        float combinedWidth = GetCombinedWidth(card1, card2);

        Debug.Log("Combined Width of Two Cards: " + combinedWidth);

       // GameObject img = Instantiate(testImg, playerHand.handTransform.GetChild(1).transform);

      //  RectTransform imageRectTransform = img.GetComponent<RectTransform>();
      //  imageRectTransform.sizeDelta = new Vector2(combinedWidth, imageRectTransform.sizeDelta.y);
      ///  imageRectTransform.anchorMin = new Vector2(1f, 0f);
      //  imageRectTransform.anchorMax = new Vector2(1f, 0f);
      //  imageRectTransform.pivot = new Vector2(1f, 0f);
    }
    private float GetCombinedWidth(RectTransform card1, RectTransform card2)
    {
        // Get the width of one card
        float cardWidth = card1.sizeDelta.x;

        // Get the spacing applied by the layout group
        float spacing = playerHand.handTransform.GetComponent<HorizontalLayoutGroup>().spacing;

        // Calculate the combined width of the two cards with spacing
        float combinedWidth = (cardWidth * 2) + spacing;

        return combinedWidth;
    }
    #endregion

    void DeleteLastLayoutElement()
    {
        int layoutElementCount = 0;
       

        // Count the number of children with LayoutElement components
        foreach (Transform child in playerHand.handTransform.transform)
        {
            if (child.GetComponent<LayoutElement>() != null)
            {
                layoutElementCount++;
            }
            if (layoutElementCount >= 5)
            {
                Destroy(child.gameObject);
                break;
            }
        }

        //// Check if the count exceeds 5
        //if (layoutElementCount >= 5)
        //{
        //    // Find the last child with a LayoutElement component and delete it
        //    for (int i = children.Count - 1; i >= 0; i--)
        //    {
        //        Transform child = children[i];
        //        if (child.GetComponent<LayoutElement>() != null)
        //        {
        //            Destroy(child.gameObject);
        //            break; // Stop after deleting the last LayoutElement
        //        }
        //    }
        //}
    }

    private  void FindDoubleSpace(List<Transform> children)
    {
        LayoutElement layoutElementCurrent1 = children[0].GetComponent<LayoutElement>();
        LayoutElement layoutElementNext1 = children[children.Count-1].GetComponent<LayoutElement>();
        if(layoutElementCurrent1!=null)
            Destroy(children[0].gameObject); 
        if(layoutElementNext1!=null)
            Destroy(children[children.Count - 1].gameObject);
      
        for (int i = 0; i < children.Count - 1; i++)
        {
            
            // Check if both current and next children have LayoutElement components
            LayoutElement layoutElementCurrent = children[i].GetComponent<LayoutElement>();
            LayoutElement layoutElementNext = children[i + 1].GetComponent<LayoutElement>();

            if (layoutElementCurrent != null && layoutElementNext != null)
            {
                int currentSiblingIndex = children[i].GetSiblingIndex();
                int nextSiblingIndex = children[i + 1].GetSiblingIndex();

                // Check if the sibling indices are consecutive (e.g., 1 and 2)
                if (nextSiblingIndex == currentSiblingIndex + 1)
                {
                    // Destroy one of the layout elements (you can choose which one)
                    Destroy(children[i + 1].gameObject);

                    // Break out of the loop if you only want to destroy one pair
                    break;
                }
            }
        }
        DeleteLastLayoutElement();
        ValidateGroups();
    }

    #region Check Sequence
    public Text SetcounTxt;
    public Text SequenceCountxt;

    int setCount=1;
    int sequenceCount=1;
    public bool UserCanWin;
    void ValidateGroups()
    {
        int LastgroupcardIndex=0;
        int cardCount = 0;
        int validSets = 0;
        int validSequences = 0;
        // Iterate through the child objects of the player's hand
        for (int i = 0; i < playerHand.handTransform.transform.childCount; i++)
        {
            Transform child = playerHand.handTransform.transform.GetChild(i);

            // Check if the child has a LayoutElement component
            LayoutElement layoutElement = child.GetComponent<LayoutElement>();
            if (layoutElement != null)
            {
                LastgroupcardIndex = i;
                // If a LayoutElement is found, collect the cards in the group and pass them for validation
                List<CardView> cards = new List<CardView>();
                for (int j = i - 1; j >= 0; j--)
                {
                    Transform cardChild = playerHand.handTransform.transform.GetChild(j);
                    if (cardChild.GetComponent<LayoutElement>() == null)
                    {
                        cards.Add(cardChild.gameObject.GetComponent<CardView>());
                        cardCount++;
                    }
                    else
                    {
                        break; // End of the current group
                    }
                }

                ValidationResult v = IsGroupValid(cards);
                if(v.message== "ValidSet")
                {
                    validSets++;
                }
                if (v.message == "ValidSequence")
                {
                    validSequences++;
                }
                Debug.Log(v.isValid+ " "+v.message);
            }
        }
        if(cardCount==9||cardCount==10)
        {
            
            List<CardView> cards = new List<CardView>();
            for (int i = LastgroupcardIndex; i < playerHand.handTransform.transform.childCount; i++)
            {
                Transform cardChild = playerHand.handTransform.transform.GetChild(i);
                if (cardChild.GetComponent<LayoutElement>() == null)
                {
                    cards.Add(cardChild.gameObject.GetComponent<CardView>());
                }
            }
            ValidationResult v = IsGroupValid(cards);
            if (v.message == "ValidSet")
            {
                validSets++;
            }
            if (v.message == "ValidSequence")
            {
                validSequences++;
            }
            Debug.Log($"{v.isValid} {cardCount} {LastgroupcardIndex}  {v.message}");
        }
        Debug.Log($"Set COunt {validSets}  sequence {validSequences}");
        SetcounTxt.text= "Set "+validSets.ToString();
        SequenceCountxt.text= "Sequence "+validSequences.ToString();

        if (validSets==setCount&&validSequences==sequenceCount)
        {
            UserCanWin = true;
            Debug.Log("User Can Win");
        }
        else
        {
            UserCanWin = false;
            Debug.Log("User Not Meet Conditions");
        }
    }




    [ContextMenu("CheckGroup")]
    public void CheckCardGroup()
    {
        List<CardView> cards = new List<CardView>();
        for (int i = 0;i<3;i++)
        {
            cards.Add(playerHand.handTransform.GetChild(i).GetComponent<CardView>());
        }

        //bool check=IsGroupValid(cards);
        //Debug.Log(check);
    }


    public ValidationResult IsGroupValid(List<CardView> group)
    {
        if (group.Count < 3 || group.Count > 4)
            return new ValidationResult(false, "Invalid group size.");

        HashSet<Suit> suits = new HashSet<Suit>();
        HashSet<Rank> ranks = new HashSet<Rank>();

        foreach (CardView card in group)
        {
            suits.Add(card.cardSuit);
            ranks.Add(card.cardRank);
        }

        if (suits.Count >= 3 && ranks.Count == 1)
            return new ValidationResult(true, "ValidSet");

        if (suits.Count == 1)
        {
            List<Rank> sortedRanks = new List<Rank>(ranks);
            //sortedRanks.Sort();
            bool isSequence = true;
            for (int i = 0; i < sortedRanks.Count - 1; i++)
            {
                if (Mathf.Abs((int)sortedRanks[i + 1] - (int)sortedRanks[i]) != 1)
                {
                    isSequence = false;
                    break;
                }
            }
            if (isSequence)
                return new ValidationResult(true, "ValidSequence");
            else
                return new ValidationResult(false, "Invalid sequence.");
        }

        return new ValidationResult(false, "Invalid group.");
    }
    [System.Serializable]
    public class ValidationResult
    {
        public bool isValid;
        public string message;

        public ValidationResult(bool isValid, string message)
        {
            this.isValid = isValid;
            this.message = message;
        }
    }
    #endregion

    #region Player Hand Class

    [System.Serializable]
    public class PlayerHand
    {
        public List<CardData> cards = new List<CardData>();
        public Transform handTransform;
        public GameObject cardPrefab;
        public void DisplayCards(GameObject cardPrefab)
        {
            int i = 0;
            foreach (var cardData in cards)
            {
                i++;
                // Instantiate a card prefab
                GameObject cardObject = Instantiate(cardPrefab, handTransform);
                CardView cardDisplay = cardObject.GetComponent<CardView>();
                cardDisplay.SetCardImgData(cardData);
                // Access the script on the instantiated card object to set its data

            }
           //ArrangeSetsAndSequences();
        }
        void ArrangeSetsAndSequences()
        {
            // Sort the cards for easier analysis
            cards.Sort((a, b) => a.cardSuit.CompareTo(b.cardSuit));

            // Check for sets or sequences (customize this logic based on your game rules)
            // For simplicity, let's assume a set is three cards with the same rank and a sequence is three consecutive ranks of the same suit

            // TODO: Implement your set and sequence checking logic here

            // After identifying sets or sequences, rearrange the cards
            ArrangeCards();
        }

        void ArrangeCards()
        {
            // Remove existing cards from the layout
            foreach (Transform child in handTransform)
            {
                Destroy(child.gameObject);
            }

            // Sort the cards based on the rearranged order (customize this based on your game rules)
            cards.Sort((a, b) => a.cardSuit.CompareTo(b.cardSuit));
            int j = 0;
            // Display the rearranged cards
            foreach (var cardData in cards)
            {
                j++;
                // Instantiate a card prefab
                GameObject cardObject = Instantiate(cardPrefab, handTransform);
                Debug.Log(cardObject.name);
                cardObject.name = "Card " + j.ToString();
                // Access the script on the instantiated card object to set its data
                CardView cardDisplay = cardObject.GetComponent<CardView>();
                cardDisplay.SetCardImgData(cardData);
            }
        }
       
    }

    #endregion


    #region Bot Hand

    IEnumerator AssignOneCardToBotAtStart(int botindex)
    {
        yield return new WaitForSeconds(2f);
        CardData card=GetRandomCardFromDeckForBot();
        botHand[botindex].cards.Add(card);
        RemoveCardFromDeck(card);
    }
    public class BotHand
    {
        public List<CardData> cards = new List<CardData>();
    }
    #endregion
}
