using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DailyBounsManager : MonoBehaviour
{

    public GameObject btnPrefab;
    public Sprite greenSprite;
    public Sprite greenclaimSprite;
    public Sprite orangeSprite;
    public Transform content;
    private ServerRequestHelper requestHandler;

    private void Start()
    {
        requestHandler = new ServerRequestHelper();
        requestHandler.OnRequestComplete += HandleServerResponse;
        MakeServerRequest();
    }
    public void MakeServerRequest()
    {
        // Prepare your form data
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());

        requestHandler.SendRequestToServer(form, GameAPIs.dailyBounsAPi,this,null);
    }

    private void HandleServerResponse(string response,GameObject gameObject)
    {
        // Do something with the response here
        Debug.Log("Received response: " + response);
        if (response.StartsWith("Error:"))
            return;

        string jsonData = response;
        BounsData data = JsonUtility.FromJson<BounsData>(jsonData);
        if (data.status == "success")
        {
            foreach (Data chipData in data.data)
            {
                // Instantiate the prefab
                GameObject methodBtn = Instantiate(btnPrefab, content);


                methodBtn.transform.GetChild(1).gameObject.GetComponent<Text>().text = "Day "+chipData.day;
                methodBtn.transform.GetChild(2).gameObject.GetComponent<Text>().text = "Bouns "+chipData.amount;
                if(chipData.status=="0")
                {
                    methodBtn.GetComponent<Image>().sprite = greenSprite;
                }
                else if(chipData.status=="1")
                {
                    methodBtn.GetComponent<Image>().sprite = greenclaimSprite;
                    methodBtn.transform.GetChild(3).gameObject.SetActive(true);

                }
                else if(chipData.status=="2")
                {
                    methodBtn.GetComponent<Button>().interactable = false;

                }

                  methodBtn.GetComponent<Button>().onClick.AddListener(() =>
                    {
                        BounsClaim(chipData.id,methodBtn);
                    });
               
            }
        }



    }
   
   
    public void BounsClaim(string BounsId,GameObject btn)
    {
        ServerRequestHelper requestHandler = new ServerRequestHelper();
        requestHandler.OnRequestComplete += HandlebounsClaimResponse;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        form.AddField("bonus_id", BounsId);

        requestHandler.SendRequestToServer(form, GameAPIs.bounsClaimAPi,this,btn);
    }

    private void HandlebounsClaimResponse(string response, GameObject gameObject)
    {
        // Do something with the response here
        Debug.Log("Received response: " + response);
        if (response.StartsWith("Error:"))
            return;

        string jsonData = response;
        BounsData data = JsonUtility.FromJson<BounsData>(jsonData);
        if (data.status == "success")
        {
            ToastManager.instance.ShowError(data.message, true);
            gameObject.GetComponent<Image>().sprite = greenclaimSprite;
            gameObject.transform.GetChild(3).gameObject.SetActive(true);
        }
        else
        {
            ToastManager.instance.ShowError(data.message, false);
        }

    }
    [System.Serializable]
    public class BounsData
    {
        public string status;
        public string message;
        public List<Data> data;

    }
    [System.Serializable]
    public class Data
    {
        public string amount;
        public string status;
        public string day;
        public string id;
    }
}
