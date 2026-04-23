using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopChip : MonoBehaviour
{
    string Id;
    public Text chipAmount;
    public string principalValue;
    public string bounsAmount;
    public string bounsPercent;
    public void SetValues(string id,string amount, string principal,string bouns="0",string bounPrecent="0")
    {
        Id = id;    
        chipAmount.text = amount;
        bounsAmount = bouns;
        bounsPercent = bounPrecent;
        principalValue = principal;
    }


}
