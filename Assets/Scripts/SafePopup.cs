using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static PlayerProfile;

public class SafePopup : MonoBehaviour
{

    public UnityEvent enableCallback;

    public InputField amount;
    int safeOrFreez = 0;//0 safe 1 out
    public GameObject safearrow;
    public GameObject outarrow;
    public Text saveText;

    private void OnEnable()
    {
       ResetPopup();
    }
    public void ResetPopup()
    {
        Debug.Log("8=========================9");
        saveText.text = "Save";
        safearrow.SetActive(true);
        outarrow.SetActive(false);
        safeOrFreez = 0;
        amount.text = "";
        amount.contentType = InputField.ContentType.IntegerNumber;
        amount.onValueChanged.AddListener(ValidateInput);
        enableCallback?.Invoke();

    }
    private void ValidateInput(string input)
    {
        if (string.IsNullOrEmpty(input.Trim())) // Check if the input is empty or contains only whitespace
        {
            // If the input is empty or contains only whitespace, reset it
            input = null;
        }
    }
    public void SetValue(int value)
    {
        safeOrFreez = value;
    }
    public void FreeOrUnfreezChips()
    {
        if (string.IsNullOrWhiteSpace(amount.text))
        {
            ToastManager.instance.ShowError("Enter Correct Amount ", false);
            return;
        }
       
        ServerRequestHelper requestHandler = new ServerRequestHelper();
        requestHandler.OnRequestComplete += HandlebounsClaimResponse;
        WWWForm form = new WWWForm();
        form.AddField("userid", GameAPIs.GetUserID());
        form.AddField("amount", amount.text);

        if (safeOrFreez == 0)
        {
            requestHandler.SendRequestToServer(form, GameAPIs.walletToFreezAPi, this, null);
        }
        else
            requestHandler.SendRequestToServer(form, GameAPIs.freezToWalletAPi, this, null);
    }
    private void HandlebounsClaimResponse(string response, GameObject gameObject)
    {
        // Do something with the response here
        Debug.Log("Received response: " + response);
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        SafeData data = JsonUtility.FromJson<SafeData>(jsonData);
        if (data.status == "success")
        {
            ToastManager.instance.ShowError(data.message, true);
        }
        else
        {
            ToastManager.instance.ShowError(data.message, false);
        }
        this.gameObject.SetActive(false);
    }

    [System.Serializable]
    public class SafeData
    {
        public string status;
        public string message;

    }
}
