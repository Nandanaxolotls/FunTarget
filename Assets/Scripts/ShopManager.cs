using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    // Start is called before the first frame update
    public Text principal;
    public Text bouns;
    public Text newAmount;
    public Transform ChipParent;
    public GameObject ChipPrefab;

    [Header("purchase methods popup")]
    public GameObject paymentButtonPrefab;
    public Transform content;

    [Header("Manual Purchase Data")]
    public Image QrImage;
    public Text userPhoneTxt;
    public Text amountTxt;
    public Text upiIdTxt;
    public Text banckNameTxt;
    public Text bankaccountTxt;
    public Text IfscIdTxt;
    public Text photoUploadtxt;
    public InputField UtrId;
    public Image uploadedImg;
    public GameObject manualFormPanel;
    public GameObject shopPanel;
    public GameObject paymenmtGatewayPanel;



    string chipId;
    public void LoadFromServer()
    {
        chipId = "0";
        principal.text = "0";
        newAmount.text = "0";
        bouns.text = "0";
    }
    private void OnEnable()
    {
        UtrId.contentType = InputField.ContentType.IntegerNumber;
        LoadShop();
        LoadPaymentMethods();
    }

    public void AddChipPopup(GameObject Popop)
    {
        if (newAmount.text == "0")
            return;
        Popop.SetActive(true);
    }
    public void UpdateAMount(string amount,string principalval,string amountid)
    {
        chipId = amountid;
        principal.text = amount.ToString();
        bouns.text = principalval;
        int number1 = int.Parse(amount);
        int number2 = int.Parse(principalval);

        // Perform addition
        int result = number1 + number2;

        // Convert the result back to a string
        string finalResult = result.ToString();
        newAmount.text = finalResult;
    }


    #region Load Shop
    public void LoadShop()
    {
        WWWForm form = new WWWForm();
        StartCoroutine(WithDrawFromServer(GameAPIs.showShopChipsAPi, form));
    }
    IEnumerator WithDrawFromServer(string apiURL, WWWForm form)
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
                ShopData data = JsonUtility.FromJson<ShopData>(jsonData);
                foreach (Data chipData in data.data)
                {
                    // Instantiate the prefab
                    GameObject chipImage = Instantiate(ChipPrefab, ChipParent);

                    // Access the script on the prefab to set values
                    ShopChip chipImageScript = chipImage.GetComponent<ShopChip>();

                    // Set values from the JSON data
                    chipImageScript.SetValues(chipData.id,chipData.amount,chipData.principle);

                    chipImage.GetComponent<Button>().onClick.AddListener(() =>{

                        string id = chipData.id;
                        UpdateAMount(chipData.amount,chipData.principle,id);
                    });
                }

            }

            request.Dispose();
        }
    }
    #endregion

    #region Load Payment Methods

    public void LoadPaymentMethods()
    {
        WWWForm form = new WWWForm();
        StartCoroutine(LoadPaymentMethodFromServer(GameAPIs.paymentMethodsAPi, form));
    }
    IEnumerator LoadPaymentMethodFromServer(string apiURL, WWWForm form)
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
                ShopData data = JsonUtility.FromJson<ShopData>(jsonData);
                foreach (Data chipData in data.data)
                {
                    // Instantiate the prefab
                    GameObject methodBtn = Instantiate(paymentButtonPrefab, content);

                    Debug.Log("My Image URL " + data.img_path);

                    StartCoroutine(DownloadImage((data.img_path + chipData.img), methodBtn.GetComponent<Image>()));
                    methodBtn.transform.GetChild(0).gameObject.GetComponent<Text>().text = chipData.name;

                    if (String.IsNullOrEmpty(chipData.webview_link))
                    {
                        methodBtn.GetComponent<Button>().onClick.AddListener(() =>
                        {
                            manualFormPanel.SetActive(true);
                        });
                    }
                    else
                    {
                        methodBtn.GetComponent<Button>().onClick.AddListener(() =>
                        {
                            g = Guid.NewGuid();
                            OpenLin(GameAPIs.baseUrl + chipData.webview_link + "?userid=" + GameAPIs.GetUserID() + "&chip_id=" + chipId + "&transaction_id=" + g.ToString());
                        });
                    }

                }

            }
            request.Dispose();
        }
    }
    void OpenLin(string link)
    {
        Debug.Log("url    =====  "+link);
        Application.OpenURL(link);
    }
    IEnumerator DownloadImage(string MediaUrl,Image image)
    {
        Debug.Log("Image Link---- "+MediaUrl);
        //MediaUrl= "https://cloudtechapps.in/axogamez/axxests/img/phonepay.png";
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(MediaUrl);
        yield return request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Error: " + request.error + "  " + MediaUrl);
        }
        else
        {
            Texture2D texture = null;
            while (!request.isDone)
                yield return null;
            texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
            Debug.Log("Image show ------------  " +texture );
            image.gameObject.transform.GetChild(1).transform.GetChild(0).gameObject.GetComponent<Image>().sprite = Sprite.Create(texture,new Rect(0.0f,0.0f,texture.width,texture.height),new Vector2(0,0));

            //while (UnityWebRequestTexture.GetTexture(MediaUrl)==null)
            //    yield return null;
            //Debug.Log("Image show ------------  "+ );
            //image.texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
        }

        request.Dispose();
    }

    #endregion

    static Guid g;
    public static string GetID()
    {
        return g.ToString();
    }
    #region Purchase Chip Manual
    public void LoadQRFromServer()
    {
        banckNameTxt.text = GameAPIs.bankName;
        bankaccountTxt.text = GameAPIs.bankAcountNumber;
        IfscIdTxt.text = GameAPIs.bankIFSEID;
        WWWForm form = new WWWForm();
        StartCoroutine(RequestForQRImage(GameAPIs.getQrUpiAPi, form));
    }
    IEnumerator RequestForQRImage(string apiURL, WWWForm form)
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
                Debug.Log("Request successful! QR CODE" + request.downloadHandler.text);
                string jsonData = request.downloadHandler.text;
                QrData data = JsonUtility.FromJson<QrData>(jsonData);
                if (data.status == "success")
                {
                    foreach (Data chipData in data.data)
                    {
                        upiIdTxt.text = chipData.upi_id;
                       
                     StartCoroutine(DownloadQRImage(data.img_path+chipData.qr_img, QrImage));

                    }

                }

            }

            request.Dispose();
        }
    }
    IEnumerator DownloadQRImage(string MediaUrl, Image image)
    {
        Debug.Log("Image Link QR Image---- " + MediaUrl);
        //MediaUrl= "https://cloudtechapps.in/axogamez/axxests/img/phonepay.png";
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(MediaUrl);
        yield return request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Error: " + request.error + "  " + MediaUrl);
        }
        else
        {
            Texture2D texture = null;
            while (!request.isDone)
                yield return null;
            texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
            Debug.Log("Image show ------------  " + texture);
            image.sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0, 0));

            //while (UnityWebRequestTexture.GetTexture(MediaUrl)==null)
            //    yield return null;
            //Debug.Log("Image show ------------  "+ );
            //image.texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
        }

        request.Dispose();
    }
        public void UpdateFormData()
    {
        userPhoneTxt.text = GameAPIs.GetUserPhone();
        amountTxt.text = newAmount.text;
        upiIdTxt.text = "";
        UtrId.text = "";
        banckNameTxt.text = "";
        bankaccountTxt.text = "";
        IfscIdTxt.text = "";
       // uploadedImg.sprite = null;//just for nobel games we added dumy image from editor image component
        photoUploadtxt.text = "Choose Photo";
        LoadQRFromServer();


    }

    public void ManualPayemtRequest()
    {
        if(String.IsNullOrEmpty(UtrId.text)||UtrId.text.Length<10)
        {
            ToastManager.instance.ShowError("Enter UTR ID",false);
            return;
        }
        if(uploadedImg.sprite == null)
        {
            ToastManager.instance.ShowError("Photo Not Added ", false);
            return;
        }

        Texture2D imageTexture = (Texture2D)uploadedImg.sprite.texture;

        // Convert the texture to bytes (PNG format)
        byte[] imageBytes = imageTexture.EncodeToPNG();

        WWWForm form = new WWWForm();
        form.AddField("phone", GameAPIs.GetUserPhone());
        form.AddField("utr", UtrId.text);
        form.AddField("amount", newAmount.text);
       form.AddBinaryData("img",imageBytes, "image.png");
       
        StartCoroutine(SendManualRequest(GameAPIs.manualPayAPi, form));
    }
    IEnumerator SendManualRequest(string apiURL, WWWForm form)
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
                Debug.Log("Request successful! Send For Manual Payment " + request.downloadHandler.text);
                string jsonData = request.downloadHandler.text;
                QrData data = JsonUtility.FromJson<QrData>(jsonData);
                if(data.message=="success")
                ToastManager.instance.ShowError(data.message,true);
                else
                    ToastManager.instance.ShowError(data.message, false);

                manualFormPanel.gameObject.SetActive(false);
                shopPanel.gameObject.SetActive(false);
                paymenmtGatewayPanel.gameObject.SetActive(false);

            }

            request.Dispose();
        }
    }
    #endregion

    public void CopyUPiID()
    {
        GUIUtility.systemCopyBuffer = upiIdTxt.text;
        ToastManager.instance.ShowShort("copied to clipboard");
    }

    [System.Serializable]
    public class ShopData
    {
        public string status;
        public string message;
        public List<Data> data;
        public string img_path;

    }
    [System.Serializable]
    public class Data
    {
        public string id;
        public string amount;
        public string principle;
        public string name;
        public string webview_link;
        public string img;
        public string qr_img;
        public string upi_id;
      

    }
    [System.Serializable]
    public class QrData
    {
        public string status;
        public string message;
        public List<Data> data;
        public string img_path;

    }
   

}
