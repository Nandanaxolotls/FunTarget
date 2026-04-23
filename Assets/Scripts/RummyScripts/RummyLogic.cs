using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RummyLogic : MonoBehaviour
{
    //// Enum to represent card ranks
    //public enum Rank { Ace, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King };

    //// Enum to represent card suits
    //public enum Suit { Hearts, Diamonds, Clubs, Spades };

    //// Class to represent a card
    //[Serializable]
    //public class Card
    //{
    //    public Rank cardRank;
    //    public Suit cardSuit;

    //    // You may add more properties as needed
    //}

    //// Check for a valid run (consecutive cards of the same suit)
    //private static bool IsRun(List<Card> cards)
    //{
    //    var sortedCards = cards.OrderBy(card => card.cardRank).ToList();

    //    for (int i = 0; i < sortedCards.Count - 1; i++)
    //    {
    //        if ((int)sortedCards[i + 1].cardRank - (int)sortedCards[i].cardRank != 1 || sortedCards[i].cardSuit != sortedCards[i + 1].cardSuit)
    //        {
    //            return false;
    //        }
    //    }

    //    return true;
    //}

    //// Check for a valid set (cards of the same rank)
    //private static bool IsSet(List<Card> cards)
    //{
    //    var groupedByRank = cards.GroupBy(card => card.cardRank);

    //    foreach (var group in groupedByRank)
    //    {
    //        if (group.Count() >= 3) // Assuming a set requires at least 3 cards
    //        {
    //            return true;
    //        }
    //    }

    //    return false;
    //}

    //// Check for possible sets or sequences in a set of 13 cards
    //public static bool HasPossibleSetsOrSequences(List<Card> cards)
    //{
    //    if (cards.Count != 13)
    //    {
    //        Debug.LogError("The number of cards must be 13 for Rummy.");
    //        return false;
    //    }

    //    // Check all possible combinations of 3 or more cards
    //    for (int i = 0; i < cards.Count; i++)
    //    {
    //        for (int j = i + 2; j < cards.Count; j++)
    //        {
    //            var subset = cards.GetRange(i, j - i + 1);

    //            if (IsRun(subset) || IsSet(subset))
    //            {
    //                return true;
    //            }
    //        }
    //    }

    //    return false;
    //}

    //// Example usage:
    //void Start()
    //{
    //    // Create a list of 13 cards
    //    var cards = new List<Card>
    //    {
    //        new Card { cardRank = Rank.Ace, cardSuit = Suit.Hearts },
    //        // Add the rest of the cards as needed
    //    };

    //    // Check if there are possible sets or sequences
    //    bool hasPossibleSetsOrSequences = HasPossibleSetsOrSequences(cards);

    //    if (hasPossibleSetsOrSequences)
    //    {
    //        Debug.Log("There are possible sets or sequences in the given 13 cards.");
    //    }
    //    else
    //    {
    //        Debug.Log("There are no possible sets or sequences in the given 13 cards.");
    //    }
    //}
}
