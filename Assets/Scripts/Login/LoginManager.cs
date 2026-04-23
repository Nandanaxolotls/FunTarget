using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class LoginManager : MonoBehaviour
{
    [SerializeField] GameObject objRegisterPanel;
    public bool forRoyalPanda;
    public static bool isLogin = false;
    public InputField user_number;
    public InputField user_password;

    public InputField user_number2;
    public InputField user_password2;

    public GameObject loginUI;
    public static event Action loginSuccess;
    public static event Action loginOut;

    public Text userNameTxt;
    public Text userIdTxt;
    public Text userIdTxtinShop;

    [Header("forget password")]
    public InputField phoneNumberTxt;
    public InputField otpTxt;
    public InputField passwordTxt;

    [Header("Register New User")]
    public InputField r_phoneNumberTxt;
    public InputField r_otpTxt;
    public InputField r_passwordTxt;
    public InputField r_nameTxt;
    public InputField r_refralTxt;

    [Header("Logout data")]
    public GameObject loginPanel;
    public GameObject settingPanel;

    // from server verify
    string userphone;
    string userOtp;

    public void SetOTPfromServer(string Otp, string phone)
    {
        userOtp = Otp;
        userphone = phone;
    }

    private void OnEnable()
    {
        OTPManager.OnOTPReceved += SetOTPfromServer;
    }

    private void OnDisable()
    {
        OTPManager.OnOTPReceved -= SetOTPfromServer;
    }

    private void Start()
    {
        
        user_number.contentType = InputField.ContentType.IntegerNumber;
        user_number2.contentType = InputField.ContentType.IntegerNumber;

        if (PlayerPrefs.GetInt(GameAPIs.login_Done) != 1) return;

        WWWForm form = new WWWForm();
        string phone = PlayerPrefs.GetString(GameAPIs.user_Phone);
        string password = PlayerPrefs.GetString(GameAPIs.user_Password);

        Debug.Log($"Start - Phone: {phone}, Password: {password}");

        form.AddField("phone", phone);
        form.AddField("password", password);
        form.AddField("deviceid", GetDeviceID());
        StartCoroutine(Authenticate(GameAPIs.loginAPi, form, phone));
    }

    public void BTN_Login()
    {
        if (forRoyalPanda)
        {
            user_number.text = user_number2.text;
            user_password.text = user_password2.text;
        }
        SoundManager.instance.PlayClickSound();

        if (string.IsNullOrEmpty(user_number.text) || string.IsNullOrEmpty(user_password.text))
        {
            ToastManager.instance.ShowError("Enter Phone Number and Password", false);
            return;
        }

        WWWForm form = new WWWForm();
        string phone = user_number.text;
        string password = user_password.text;

        Debug.Log($"BTN_Login - Phone: {phone}, Password: {password}");

        form.AddField("phone", phone);
        form.AddField("password", password);
        form.AddField("deviceid", GetDeviceID());
        StartCoroutine(Authenticate(GameAPIs.loginAPi, form, phone));
    }

    public static string GetDeviceID()
    {
        if (Application.platform != RuntimePlatform.Android) return "";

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

    IEnumerator Authenticate(string apiUrl, WWWForm form, string phone)
    {
        DateTime currTime = DateTime.Now;

        using (UnityWebRequest request = UnityWebRequest.Post(apiUrl, form))
        {
            // Log form data
            Debug.Log($"Authenticate - API URL: {apiUrl}");
            foreach (var field in form.data)
            {
                Debug.Log($"Authenticate - Field: {field}");
            }

            // Set Basic Authentication header
            string auth = "Basic " + Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes("phone:password"));
            request.SetRequestHeader("Authorization", auth);

            Debug.Log("Before");
            yield return request.SendWebRequest();
            Debug.Log("After");

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + request.error);
            }
            else
            {
                Counter.isAllowWalletUpdate = true;
                DateTime finishTime = DateTime.Now;

                Debug.Log("Request successful!");
                Debug.Log(request.downloadHandler.text);
                string jsonData = request.downloadHandler.text;
                UserData userData = JsonUtility.FromJson<UserData>(jsonData);
                Debug.Log("Object: " + userData);
                Debug.Log("Status: " + userData.status);
                Debug.Log("User ID: " + userData.data.id);
                Debug.Log("phone Is bound: " + userData.data.is_bounded);

                if (userData.status == "success")
                {
                    
                    PlayerPrefs.SetInt(GameAPIs.login_Done, 1);
                    PlayerPrefs.SetInt(GameAPIs.phoneBinding_Done, int.Parse(userData.data.is_bounded));
                    loginUI.SetActive(false);
                    PlayerPrefs.SetString("MobileNumber", phone);

                    if (!string.IsNullOrEmpty(user_number.text))
                        PlayerPrefs.SetString(GameAPIs.user_Phone, user_number.text);
                    PlayerPrefs.SetInt(GameAPIs.user_id, int.Parse(userData.data.id));
                    if (!string.IsNullOrEmpty(user_password.text))
                        PlayerPrefs.SetString(GameAPIs.user_Password, user_password.text);

                    GameAPIs.SetUserName(userData.data.name);
                    PlayerPrefs.SetString("login_session", userData.login_session);
                    PlayerPrefs.Save();
                    // userNameTxt.text = userData.data.name;
                    userIdTxt.text = "ID:" + (int.Parse(userData.data.id) + 30000);
                    userIdTxtinShop.text = "ID:" + (int.Parse(userData.data.id) + 30000);
                    
                    loginSuccess?.Invoke();
                }
                else
                {
                    if (userData.status == "success")
                        ToastManager.instance.ShowError(userData.message, true);
                    else
                        ToastManager.instance.ShowError(userData.message, false);
                }
            }
        }
    }

    #region ForGetPassword
    public void ForgetPassword()
    {
        SoundManager.instance.PlayClickSound();

        if (string.IsNullOrEmpty(passwordTxt.text))
        {
            ToastManager.instance.ShowError("Enter Password! ", false);
            return;
        }
        if (phoneNumberTxt.text == userphone && otpTxt.text == userOtp)
        {
            WWWForm form = new WWWForm();
            string phone = phoneNumberTxt.text;
            string password = passwordTxt.text;

            Debug.Log($"ForgetPassword - Phone: {phone}, Password: {password}, OTP: {otpTxt.text}");

            form.AddField("phone", phone);
            form.AddField("password", password);
            StartCoroutine(GetFromServerForget(GameAPIs.forGetPasswordAPi, form));
        }
        else
        {
            ToastManager.instance.ShowError("phone number and OTP not matched! ", false);
        }
    }

    IEnumerator GetFromServerForget(string apiURL, WWWForm form)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            // Log form data
            Debug.Log($"GetFromServerForget - API URL: {apiURL}");
            foreach (var field in form.data)
            {
                Debug.Log($"GetFromServerForget - Field: {field}");
            }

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
                    ToastManager.instance.ShowError(data.message, true);
                else
                    ToastManager.instance.ShowError(data.message, false);
            }

            request.Dispose();
        }
    }
    #endregion

    #region Register New User
    public void RegisterUser()
    {
        SoundManager.instance.PlayClickSound();

        if (string.IsNullOrEmpty(r_passwordTxt.text))
        {
            ToastManager.instance.ShowError("Enter Password! ", false);
            return;
        }

        if (r_phoneNumberTxt.text == userphone && r_otpTxt.text == userOtp)
        {
            WWWForm form = new WWWForm();
            string name = r_nameTxt.text;
            string phone = r_phoneNumberTxt.text;
            string password = r_passwordTxt.text;
            string inviteCode = r_refralTxt.text;

            Debug.Log($"RegisterUser - Phone: {phone}, Password: {password}, OTP: {r_otpTxt.text}, Name: {name}, Invite Code: {inviteCode}");

            form.AddField("name", name);
            form.AddField("phone", phone);
            form.AddField("password", password);
            form.AddField("invite_code", inviteCode);
            StartCoroutine(RegisterUserOnServer(GameAPIs.registerUserAPi, form, phone, password));
        }
        else
        {
            ToastManager.instance.ShowError("phone number and OTP not matched! ", false);
        }
    }

    IEnumerator RegisterUserOnServer(string apiURL, WWWForm form, string phone, string pass)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            // Log form data
            Debug.Log($"RegisterUserOnServer - API URL: {apiURL}");
            foreach (var field in form.data)
            {
                Debug.Log($"RegisterUserOnServer - Field: {field}");
            }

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
                    form.AddField("phone", phone);
                    form.AddField("password", pass);
                    form.AddField("deviceid", GetDeviceID());
                    StartCoroutine(Authenticate(GameAPIs.loginAPi, form, phone));
                    ToastManager.instance.ShowError(data.message, true);
                    objRegisterPanel.SetActive(false);
                }
                else
                    ToastManager.instance.ShowError(data.message, false);
            }

            request.Dispose();
        }
    }
    #endregion

    public GameObject funTCanvas;
    #region Logout API
    public void LogOUT()
    {
        SoundManager.instance.PlayClickSound();

        string phone = PlayerPrefs.GetString(GameAPIs.user_Phone);

        Debug.Log($"LogOUT - Phone: {phone}");

        WWWForm form = new WWWForm();
        form.AddField("phone", phone);
        StartCoroutine(LogoutCall(GameAPIs.logOutAPi, form));
    }
    public GameObject funTargetObj;
    IEnumerator LogoutCall(string apiURL, WWWForm form)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(apiURL, form))
        {
            // Log form data
            Debug.Log($"LogoutCall - API URL: {apiURL}");
            foreach (var field in form.data)
            {
                Debug.Log($"LogoutCall - Field: {field}");
            }

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + request.error);
            }
            else
            {
                Debug.Log("Request successful!" + request.downloadHandler.text);
                loginOut?.Invoke();

                loginPanel.SetActive(true);
                loginUI.SetActive(true);
                if (forRoyalPanda)
                    loginUI.transform.GetChild(1).gameObject.SetActive(true);
                else
                    loginUI.transform.GetChild(0).gameObject.SetActive(true);

                settingPanel.SetActive(false);
                PlayerPrefs.SetInt(GameAPIs.login_Done, 0);
                funTargetObj.gameObject.SetActive(false);
                funTCanvas.transform.GetComponent<Canvas>().enabled =true;
                PlayerPrefs.DeleteAll();
                ToastManager.instance.ShowError("Session Expired", false);
            }

            request.Dispose();
        }
    }
    #endregion

    [System.Serializable]
    public class UserData
    {
        public string status;
        public string message;
        public string login_session;   // top-level login_session
        public Data data;
    }

    [System.Serializable]
    public class Data
    {
        public string id;
        public string phone;
        public string password;
        public string email;
        public string name;
        public string wallet;
        public string winning_wallet;
        public string freeze_wallet;
        public string gender;
        public string device_id;
        public string fcm_id;
        public string last_login;
        public string status;
        public string is_bounded;
        public string usercode;
        public string referral_code;
        public string img;
        public string date;
        public string is_login;
        public string upi;
        public string bank_ifsc;
        public string bank_name;
        public string bank_acc;
        public string rank;
        public string user_type;
        public string added_by;
        public string login_session;   // data-level login_session
    }

}