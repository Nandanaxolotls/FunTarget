using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class PhoneBinding : MonoBehaviour
{

    public GameObject otpBtn;
    public GameObject timeBtn;
    public InputField phoneNumber;
    public InputField passwardTxt;
    public InputField rpasswardTxt;
    public InputField otpTxt;
    public OTPManager oTPManager;

    private void OnEnable()
    {
        phoneNumber.text = PlayerPrefs.GetString("MobileNumber");
        OTPManager.OnOTPReceved += SetOTPfromServer;
    }
    private void OnDisable()
    {
        OTPManager.OnOTPReceved -= SetOTPfromServer;
    }
    public void GetOTP()
    {
        if (string.IsNullOrEmpty(phoneNumber.text))
        {
            ToastManager.instance.ShowError("Enter Phone Number", false);
            return;
        }
        OTPManager.startTimer = true;
        otpBtn.SetActive(false);
        timeBtn.SetActive(true);
        oTPManager.GetOtp(phoneNumber.text);
    }


    // Update is called once per frame
    private void Update()
    {
        if (OTPManager.startTimer)
        {
            otpBtn.SetActive(false);
            timeBtn.SetActive(true);
        }
        else
        {
            otpBtn.SetActive(true);
            timeBtn.SetActive(false);
        }
    }

    string userphone;
    string userOtp;

    public void SetOTPfromServer(string Otp, string phone)
    {
        userOtp = Otp;
        userphone = phone;
    }

    #region Binding Phone
    public void BindingPhone()
    {
        if (string.IsNullOrEmpty(passwardTxt.text))
        {
            ToastManager.instance.ShowError("Enter Password! ", false);
            return;
        }
        if (phoneNumber.text == userphone && otpTxt.text == userOtp)
        {
            WWWForm form = new WWWForm();
            form.AddField("phone", phoneNumber.text);
            form.AddField("fcmid", "123456");
            form.AddField("deviceid", GetDeviceID());
            StartCoroutine(BindOnServer(GameAPIs.phonBindingAPi, form));
        }
        else
        {
            ToastManager.instance.ShowError("phone number and OTP not matched! ", false);
        }
    }
    IEnumerator BindOnServer(string apiURL, WWWForm form)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            // Set Basic Authentication header
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + request.error);
            }
            else
            {
                Debug.Log("Request successful!" + request.downloadHandler.text);
                string jsonData = request.downloadHandler.text;
                UserData data = JsonUtility.FromJson<UserData>(jsonData);

                if (data.status == "success")
                {
                    PlayerPrefs.SetInt(GameAPIs.phoneBinding_Done, 1);
                    ToastManager.instance.ShowError(data.message, true);
                    this.gameObject.SetActive(false);
                }
                else
                    ToastManager.instance.ShowError(data.message, false);


            }
        }
    }
    #endregion
    // Get Android DeviceID
    public static string GetDeviceID()
    {
        // Get Android ID
        AndroidJavaClass clsUnity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject objActivity = clsUnity.GetStatic<AndroidJavaObject>("currentActivity");
        AndroidJavaObject objResolver = objActivity.Call<AndroidJavaObject>("getContentResolver");
        AndroidJavaClass clsSecure = new AndroidJavaClass("android.provider.Settings$Secure");

        string android_id = clsSecure.CallStatic<string>("getString", objResolver, "android_id");

        // Get bytes of Android ID
        System.Text.UTF8Encoding ue = new System.Text.UTF8Encoding();
        byte[] bytes = ue.GetBytes(android_id);

        // Encrypt bytes with md5
        System.Security.Cryptography.MD5CryptoServiceProvider md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
        byte[] hashBytes = md5.ComputeHash(bytes);

        // Convert the encrypted bytes back to a string (base 16)
        string hashString = "";

        for (int i = 0; i < hashBytes.Length; i++)
        {
            hashString += System.Convert.ToString(hashBytes[i], 16).PadLeft(2, '0');
        }

        string device_id = hashString.PadLeft(32, '0');

        return device_id;
    }
    [System.Serializable]
    public class UserData
    {
        public string status;
        public string message;
    }
}
