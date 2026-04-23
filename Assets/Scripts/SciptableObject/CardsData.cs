using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName ="Cards",menuName = "CreatCardsDate")]
public class CardsData : ScriptableObject
{
    public Cards[] cards;

   [System.Serializable]
    public class Cards
    {
        public Sprite cardSprite;
        public int cardID;

    }
}
