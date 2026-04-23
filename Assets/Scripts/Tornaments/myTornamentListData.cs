using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class myTornamentListData : MonoBehaviour
{
    public Text game_name;
    public Text start_date;
    public Text tournament_id;
    public Text ticket_id;
    public Text rank;
    public Text status;
    public Text winning_amount;

    public void SetValues(string gameName,string start_date,string tournament_id,string ticket_id,string rank,string status,string winAMount)
    {
        game_name.text = gameName;
        this.start_date.text = start_date;
        this.tournament_id.text = tournament_id;
        this.ticket_id.text = ticket_id;
        this.rank.text = rank;
        this.status.text = status;
        winning_amount.text=winAMount;
    }
}
