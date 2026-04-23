using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SocialShareing : MonoBehaviour
{
    public string GameURL=null;

    private void Start()
    {
        BounsRequest();
    }
    public void BounsRequest()
    {
        ServerRequestHelper serverRequest = new ServerRequestHelper();
        serverRequest.OnRequestComplete += ServerResponseForFirstBoun;
        WWWForm form = new WWWForm();
        form.AddField("userid",GameAPIs.GetUserID());
        serverRequest.SendRequestToServer(form, GameAPIs.gameLinkAPi, this, null);
    }

    private void ServerResponseForFirstBoun(string response, GameObject arg2)
    {
        Debug.Log("Received response REFER: " + response);
        Debug.Log("Received response REFER: " + GameAPIs.GetUserID());
        if (response.StartsWith("Error:"))
            return;
        string jsonData = response;
        Data data = JsonUtility.FromJson<Data>(jsonData);
        if (data.status == "success")
        {
            GameURL = data.message;
        }
    }

    public void ShareOnWhatsApp()
    {
        AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent");
        AndroidJavaObject intentObject = new AndroidJavaObject("android.content.Intent");

        intentObject.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
        intentObject.Call<AndroidJavaObject>("setType", "text/plain");
        intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), GameURL);

        // Set WhatsApp package name
        intentObject.Call<AndroidJavaObject>("setPackage", "com.whatsapp");

        AndroidJavaClass unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unity.GetStatic<AndroidJavaObject>("currentActivity");

        AndroidJavaObject chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intentObject, "Share via");
        currentActivity.Call("startActivity", chooser);
    }

    public void ShareOnFb()
    {
        AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent");
        AndroidJavaObject intentObject = new AndroidJavaObject("android.content.Intent");

        intentObject.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
        intentObject.Call<AndroidJavaObject>("setType", "text/plain");
        intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), GameURL);

        AndroidJavaClass unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unity.GetStatic<AndroidJavaObject>("currentActivity");

        AndroidJavaObject chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intentObject, "Share via");
        currentActivity.Call("startActivity", chooser);
    }

    public void CopyGameLin()
    {
        GUIUtility.systemCopyBuffer = GameURL;
        ToastManager.instance.ShowShort("copied to clipboard");
    }
    [System.Serializable]
    public class Data
    {
        public string status;
        public string message;
        
    }
}
