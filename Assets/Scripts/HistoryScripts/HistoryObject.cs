using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HistoryObject : MonoBehaviour
{
    public Text number;
    public Text amount;
    public Text id;
    public Text date;
    public Text status;

    public void Setvalues(string num, string amt, string id, string date, string status)
    {
        this.number.text = num;
        this.amount.text = amt;
        this.id.text = id;
        this.date.text = date;
        this.status.text = status;
        UpdateStatusColor(status);
    }

    void UpdateStatusColor(string val)
    {
        switch (val)
        {
            case "Paid":
                Debug.Log("Payment is successful.");
                status.color = Color.green;
                break;
            case "Failed":
                Debug.Log("Payment failed.");
                status.color = Color.red;
                break;
            case "PAYMENT_ERROR":
                Debug.Log("Payment error occurred.");
                status.color = Color.red;
                break;
            case "Pending":
                Debug.Log("Payment is pending.");
                status.color = Color.yellow;
                break;
            case "Hold":
                Debug.Log("Payment is on hold.");
                status.color = Color.yellow;
                break;
            case "Rejected":
                Debug.Log("Payment is rejected.");
                status.color = Color.red;
                break;
            case "Proccessing":
                Debug.Log("Payment is being processed.");
                status.color = Color.yellow;
                break;
            case "Debit":
                Debug.Log("Payment is being processed.");
                status.color = Color.green;
                break;
            case "Credit":
                Debug.Log("Payment is being processed.");
                status.color = Color.red;
                break;
            default:
                Debug.Log("Unknown status.");
                break;
        }
    }
}
