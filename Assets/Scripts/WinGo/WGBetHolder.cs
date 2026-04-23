using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WGBetHolder : MonoBehaviour
{
    public Text p_id;
    public Text date;
    public Text amount;
    public GameObject success;
    public GameObject fail;


    public void FillData(string pid,string date,string amount,string status,string betnumber)
    {
        p_id.text = pid;
        this.date.text= date;
        this.amount.text= "";
        
        if (status == "Loss")
        {
            fail.SetActive(true);
            this.amount.color = Color.red;
            this.amount.text = "- "+amount;
        }
        else if(status =="Win")
        {
            this.amount.color = Color.green;
            this.amount.text = "+ " + amount;
            success.SetActive(true);
        }
       

    }
}
