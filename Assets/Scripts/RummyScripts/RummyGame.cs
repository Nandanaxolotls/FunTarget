using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RummyGame : MonoBehaviour
{
    // Enum to represent card ranks
    public enum Rank { Ace, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King };

    // Enum to represent card suits
    public enum Suit { Hearts, Diamonds, Clubs, Spades };

    // Class to represent a card in the RummyGame script
    [Serializable]
    public class RummyGameCard
    {
        public Rank cardRank;
        public Suit cardSuit;
    }

    // Number of cards in a deck
    private const int TotalCardsInDeck = 52;

    // Number of cards in a player's hand
    private const int CardsInHand = 13;

    // List to store the deck of cards
    private List<RummyGameCard> deck = new List<RummyGameCard>();

    // List to store the player's hand
    private List<RummyGameCard> playerHand = new List<RummyGameCard>();

    void Start()
    {
        InitializeDeck();
        ShuffleDeck();
        DealCardsToPlayer();
      //  CheckForSetsAndSequences();
    }

    // Initialize the deck with all 52 cards
    private void InitializeDeck()
    {
        for (int rank = 0; rank < Enum.GetValues(typeof(Rank)).Length; rank++)
        {
            for (int suit = 0; suit < Enum.GetValues(typeof(Suit)).Length; suit++)
            {
                deck.Add(new RummyGameCard { cardRank = (Rank)rank, cardSuit = (Suit)suit });
            }
        }
    }

    // Shuffle the deck using Fisher-Yates algorithm
    private void ShuffleDeck()
    {
        System.Random rng = new System.Random();
        int n = deck.Count;

        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            RummyGameCard value = deck[k];
            deck[k] = deck[n];
            deck[n] = value;
        }
    }

    // Deal random cards from the deck to the player
    private void DealCardsToPlayer()
    {
        for (int i = 0; i < CardsInHand; i++)
        {
            RummyGameCard randomCard = deck[i];
            playerHand.Add(randomCard);
        }
    }

    // Check for possible sets or sequences in the player's hand
    //private void CheckForSetsAndSequences()
    //{
    //    bool hasPossibleSetsOrSequences = RummyLogic.HasPossibleSetsOrSequences(ConvertToRummyLogicCards(playerHand));

    //    if (hasPossibleSetsOrSequences)
    //    {
    //        Debug.Log("Player has possible sets or sequences in their hand.");
    //    }
    //    else
    //    {
    //        Debug.Log("Player does not have possible sets or sequences in their hand.");
    //    }
    //}

    //// Convert RummyGame cards to RummyLogic cards
    //private List<RummyLogic.Card> ConvertToRummyLogicCards(List<RummyGameCard> cards)
    //{
    //    List<RummyLogic.Card> convertedCards = new List<RummyLogic.Card>();

    //    foreach (var card in cards)
    //    {
    //        convertedCards.Add(new RummyLogic.Card
    //        {
    //            cardRank = (RummyLogic.Rank)card.cardRank,
    //            cardSuit = (RummyLogic.Suit)card.cardSuit
    //        });
    //    }

    //    return convertedCards;
    //}
}
