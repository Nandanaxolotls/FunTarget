using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static DailyBounsManager;

public class PlayerProfile : MonoBehaviour
{
    public Profile profileAvatar;
    public Image profileImg;
    public Image profileImg1;
    public Image profileImg2;
    public Image profileImgDT;
    public InputField nameTxt;
    public InputField upId;
    public InputField bankName;
    public InputField bankAccount;
    public InputField bankIFSEID;
    public Text bouns;
    public Text nameTxt1;
    public GameObject profilePanel;
    public GameObject avatarPanel;

    private void OnEnable()
    {
        LoginManager.loginSuccess += SerUserProfile;
        nameTxt.onValueChanged.AddListener(ValidateInput);
        upId.onValueChanged.AddListener(ValidateInput);
        bankName.onValueChanged.AddListener(ValidateInput);
        bankAccount.onValueChanged.AddListener(ValidateInput);
        bankIFSEID.onValueChanged.AddListener(ValidateInput);

    }
    private void OnDisable()
    {
        LoginManager.loginSuccess -= SerUserProfile;
    }
    private void SerUserProfile()
    {
        bouns.text=GameAPIs.GetUserBouns().ToString();
        nameTxt.text=GameAPIs.GetUserName();
        nameTxt1.text=GameAPIs.GetUserName();
        upId.text=GameAPIs.GetUserUPID();
        bankName.text = GameAPIs.bankName;
        bankAccount.text = GameAPIs.bankAcountNumber;
        bankIFSEID.text = GameAPIs.bankIFSEID;
        SetImage(GameAPIs.GetAvatarID());
       
    }
    public void SetImage(int val)
    {
        GameAPIs.SetAvatarID(val);
        profileImg.sprite = profileAvatar.sprites[GameAPIs.GetAvatarID()];
        profileImg1.sprite = profileAvatar.sprites[GameAPIs.GetAvatarID()];
        profileImg2.sprite = profileAvatar.sprites[GameAPIs.GetAvatarID()];
        profileImgDT.sprite = profileAvatar.sprites[GameAPIs.GetAvatarID()];
        avatarPanel.SetActive(false);
    }

    private void ValidateInput(string input)
    {
        if (string.IsNullOrEmpty(input.Trim())) // Check if the input is empty or contains only whitespace
        {
            // If the input is empty or contains only whitespace, reset it
            input = null;
        }
    }
    public void UpdateUserProfile()
    {
        if(string.IsNullOrWhiteSpace(nameTxt.text))
        {
            ToastManager.instance.ShowError("Enter Name ",false);
            return;
        }
        if(string.IsNullOrWhiteSpace(upId.text))
        {
            ToastManager.instance.ShowError("Enter UPI ID ",false);
            return;
        }if(string.IsNullOrWhiteSpace(bankName.text))
        {
            ToastManager.instance.ShowError("Enter Bank Name ",false);
            return;
        }if(string.IsNullOrWhiteSpace(bankAccount.text))
        {
            ToastManager.instance.ShowError("Enter Account Number ",false);
            return;
        }if(string.IsNullOrWhiteSpace(bankIFSEID.text))
        {
            ToastManager.instance.ShowError("Enter IFSC code ", false);
            return;
        }
        ServerRequestHelper requestHandler = new ServerRequestHelper();
        requestHandler.OnRequestComplete += HandlebounsClaimResponse;
        WWWForm form = new WWWForm();
        Debug.Log("ID: "+GameAPIs.GetUserID());
        form.AddField("userid", GameAPIs.GetUserID());
        form.AddField("name", nameTxt.text);
        form.AddField("upi_id", upId.text);
        form.AddField("bank_acc", bankAccount.text);
        form.AddField("bank_name", bankName.text);
        form.AddField("bank_ifsc", bankIFSEID.text);

        requestHandler.SendRequestToServer(form, GameAPIs.updateProfileAPi, this, null);
    }

    private void HandlebounsClaimResponse(string response, GameObject gameObject)
    {
        // Do something with the response here
        Debug.Log("Received response: " + response);
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        ProfileData data = JsonUtility.FromJson<ProfileData>(jsonData);
        if (data.status == "success")
        {
            profilePanel.SetActive(false);
            avatarPanel.SetActive(false);
            ToastManager.instance.ShowError(data.message, true);
            GameAPIs.SetUserName(nameTxt.text);
            GameAPIs.SetUserUPId(upId.text);
            SerUserProfile();
        }
        else
        {
            ToastManager.instance.ShowError(data.message, false);
            profilePanel.SetActive(false);
            avatarPanel.SetActive(false);
        }

    }


    [System.Serializable]
    public class ProfileData
    {
        public string status;
        public string message;

    }
}
