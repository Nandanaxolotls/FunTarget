using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TornamentDeatilsRank : MonoBehaviour
{
    public Text Rank;
    public Text reward;

    public void SetValues(string rank,string reward)
    {
        this.Rank.text = rank;
        this.reward.text = reward;
    }
}
