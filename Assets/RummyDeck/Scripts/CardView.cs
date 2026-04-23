using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static CardData;

public class CardView : MonoBehaviour
{
    public Image img;
    private int childIndex;
    public bool isCardUp = false;
    public bool isCardanim;

    public int ChildIndex { get => childIndex; set => childIndex = value; }

    public Rank cardRank;
    public Suit cardSuit;
    public Sprite cardImage;
    public bool IscardOnOpenDeck=false;

    private void Awake()
    {

        img = GetComponent<Image>();
       
    }
    private void OnEnable()
    {
         if(isCardanim)
        {
            img.GetComponent<RectTransform>().DOAnchorPosX(0, 0.4f);

            // Scale the image on the x-axis from 1 to 0 and then back to 1 over a duration of 2 seconds
            img.GetComponent<RectTransform>().DOScaleX(0.2f, 0.15f).SetLoops(2, LoopType.Yoyo);
            SetCardImg(cardImage);
        }
    }

    public void SetCardImg(Sprite sprite)
    {
        img.sprite = sprite;
    }  
    public void SetCardImgData(CardData cardData)
    {
        img.sprite = cardData.cardImage;
        cardRank=cardData.cardRank;
        cardSuit =cardData.cardSuit;
    }
   
    public void SetFromRaiseEvent(Sprite sprite,Rank rank,Suit suit)
    {
        img.sprite = sprite;
        cardRank = rank;
        cardSuit = suit;

    }
    public void ToggleCardPosition(HorizontalLayoutGroup horizontalLayout,ContentSizeFitter sizeFitter)
    {
        // Toggle the card's position based on its current state
        Vector3 newPosition = transform.position;
        newPosition.y += isCardUp ? -10f : 10f;  // Adjust the value as needed
        transform.position = newPosition;
       
        isCardUp = !isCardUp;  // Toggle the state
        Debug.Log("Index " + childIndex + " is " + isCardUp);
        horizontalLayout.enabled = CheckForIsCardUp(horizontalLayout.transform);
        sizeFitter.enabled = horizontalLayout.enabled;

    }
    bool CheckForIsCardUp(Transform parent)
    {
        foreach (Transform child in parent)
        {
            // Assuming your child objects have a script with the isCardUp property
            CardView childScript = child.GetComponent<CardView>();

            if (childScript != null)
            {
                Debug.Log("Index " + child.GetComponent<CardView>().childIndex + " isCardUp = " + childScript.isCardUp);

                if (childScript.isCardUp)
                {
                    return false; // Found a child with isCardUp=true
                }
            }
        }
        if(GetComponent<CardView>())
        {
            if (GetComponent<CardView>().isCardUp)
            {
                Debug.Log(gameObject.name+" is true");
                return false;

            }
        }
        
        return true; // No child with isCardUp=true found
    }

}
