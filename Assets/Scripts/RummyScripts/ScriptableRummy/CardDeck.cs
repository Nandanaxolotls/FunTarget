using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Deck", menuName = "Card Game/Deck", order = 2)]
public class CardDeck : ScriptableObject
{
    public List<CardData> cards;
}