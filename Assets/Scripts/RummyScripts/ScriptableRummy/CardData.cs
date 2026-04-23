using UnityEngine;

[CreateAssetMenu(fileName = "New Card", menuName = "Card Game/Card Data", order = 1)]
public class CardData : ScriptableObject
{
    public enum Rank { Ace, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King };
    public enum Suit { Hearts, Diamonds, Clubs, Spades, Joker }; // Include Joker in Suit

    // Additional properties for normal cards
    public Rank cardRank;
    public Suit cardSuit;
    public Sprite cardImage;

    // Additional properties for Joker
    public bool isJoker;
}
