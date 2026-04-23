using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WGGameHistoryHolder : MonoBehaviour
{
    public Text p_id;
    public Text number;
    public Text bigSmall;
    public GameObject red;
    public GameObject green;
    public GameObject purple;
    public Color greenCol;


    public void FillData(string pid, string number, string bigsmal,string color)
    {
        p_id.text = pid;
        this.number.text = number;
        bigSmall.text = bigsmal;

        if (color == "red")
        {
            red.SetActive(true);
            this.number.color=Color.red;
        }
        else if (color == "green")
        {
            green.SetActive(true);
            this.number.color = greenCol;

        }
        else if(color== "green violet")
        {
            green.SetActive(true);
            purple.SetActive(true);
            this.number.color = greenCol;

        }
        else if(color== "red violet")
        {
            this.number.color = Color.red;

            red.SetActive(true);
            purple.SetActive(true);
        }


    }
}
