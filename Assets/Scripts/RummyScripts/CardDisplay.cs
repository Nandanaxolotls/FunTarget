using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardDisplay : MonoBehaviour
{
    public Image cardImage; // Reference to the image component on the card
   // public Text cardText; // Reference to any text component for additional card info

    public void SetCardData(CardData cardData)
    {
        // Set the card image and text based on the card data
        cardImage.sprite = cardData.cardImage;
      //  cardText.text = $"{cardData.cardRank} of {cardData.cardSuit}";
    }
}
