using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GenericDataHolder : MonoBehaviour
{
    public Text id;
    public Text name;
    public Text todayB;
    public Text totalB;

    public void SetIt(int t,int to)
    {
        Debug.Log("Total  "+t.ToString());
        Debug.Log("Today "+to.ToString());
    }
    public void SetValues(string Id,string name,string today,string total)
    {
        //Debug.Log("Total " + total +"Today "+today);

        this.id.text = Id;
        this.name.text = name;
        this.todayB.text = today;
        this.totalB.text = total;
    }
    public void SetRankValues(string Rank,string gameid,string prize)
    {
        this.id.text = Rank;
        this.todayB.text = gameid;
        this.totalB.text = prize;
    } 
    public void SetValueForWeeklyorMonthly(string id,string amount,string date)
    {
        this.id.text = id;
        this.name.text = amount;
        this.todayB.text = date;
    }
    public void SetValuesForAllRecords(string fromuser, string date, string bouns, string type)
    {
        this.id.text = fromuser;
        this.name.text = date;
        this.todayB.text = bouns;
        this.totalB.text = type;
    }
}
