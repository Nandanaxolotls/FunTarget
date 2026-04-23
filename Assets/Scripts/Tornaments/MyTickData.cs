using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyTickData : MonoBehaviour
{
    public Text tickedId;
    public Text tornamentType;
    public Text ticketType;
    public Text collectionTime;
    public Text expireTime;
    public Text status;
    public Text tornamentId;
    public Text userId;


    public void SetValues(string tId,string torType,string tickType,string collectTime,string expiretime,string stats,string torId,string userid)
    {
        tickedId.text = tId;
        tornamentType.text = torType;
        ticketType.text = tickType;
        collectionTime.text = collectTime;
        expireTime.text = expiretime;
        status.text = stats;
        tornamentId.text = torId;
        userId.text = userid;
    }
}
