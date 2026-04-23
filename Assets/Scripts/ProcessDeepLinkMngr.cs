using Photon.Pun.Demo.Cockpit;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using static BetManager;

public class ProcessDeepLinkMngr : MonoBehaviour
{
    public static ProcessDeepLinkMngr Instance { get; private set; }
    public string deeplinkURL;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Application.deepLinkActivated += onDeepLinkActivated;
            Application.deepLinkActivated += test;
            if (!string.IsNullOrEmpty(Application.absoluteURL))
            {
                // Cold start and Application.absoluteURL not null so process Deep Link.
                onDeepLinkActivated(Application.absoluteURL);
            }
            // Initialize DeepLink Manager global variable.
            else deeplinkURL = "[none]";
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void test(string t)
    {
        ShopManager script = FindObjectOfType<ShopManager>();
        if (script)
        {
            script.manualFormPanel.gameObject.SetActive(false);
            script.shopPanel.gameObject.SetActive(false);
            script.paymenmtGatewayPanel.gameObject.SetActive(false);
        }
    }
    private void onDeepLinkActivated(string url)
    {
        // Update DeepLink Manager global variable, so URL can be accessed from anywhere.
       
       // deeplinkURL = url;
        PurchaseCallback();
       
        // Decode the URL to determine action. 
        // In this example, the application expects a link formatted like this:
        // unitydl://mylink?scene1
        Debug.Log("Deep link Call============================ " + url);
        test("test");
        //string[] parts = url.Split('?');
        //if (parts.Length > 1)
        //{
        //    string sceneName2 = parts[1];
        //    Debug.Log("Scene Name: " + sceneName2);
        //}
        //string sceneName = url.Split('?')[1];

        //bool validScene;
        //switch (sceneName)
        //{
        //    case "scene1":
        //        validScene = true;
        //        break;
        //    case "scene2":
        //        validScene = true;
        //        break;
        //    default:
        //        validScene = false;
        //        break;
        //}
        //if (validScene) SceneManager.LoadScene(sceneName);
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    public void PurchaseCallback()
    {
        WWWForm form = new WWWForm();
        form.AddField("transaction_id", ShopManager.GetID());

        StartCoroutine(SendChipIdToServer(GameAPIs.transectionAPi, form));
    }
    IEnumerator SendChipIdToServer(string apiURL, WWWForm form)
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
                if (GameManager.isColorGameOpen)
                {
                    GameManager.isColorGameOpen = false;

                }
                else
                {
                    Debug.Log("Request successful! send Chip Id To server" + request.downloadHandler.text);
                    string jsonData = request.downloadHandler.text;
                    ShopData userData = JsonUtility.FromJson<ShopData>(jsonData);
                    if (userData.status == "success")
                    {
                        ToastManager.instance.ShowError(userData.message, true);

                    }
                    else
                        ToastManager.instance.ShowError(userData.message, false);
                }
            }

            request.Dispose();
        }
    }
    [System.Serializable]
    public class ShopData
    {
        public string status;
        public string message;

    }
}
