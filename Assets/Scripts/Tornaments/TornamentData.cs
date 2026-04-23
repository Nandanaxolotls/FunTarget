using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TornamentData : MonoBehaviour
{

    public Text num;
    public Text tname;
    public Text awards;

    public void SetValues(string number,string tname, string awards)
    {
        this.num.text = number;
        this.tname.text = tname;
        this.awards.text = awards;
    }
    
}
