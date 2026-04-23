using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using static DailyBounsManager;

public class NoticePopupManager : MonoBehaviour
{
    public GameObject[] popups; // Reference to your popup GameObjects in the Unity Editor
    public Text[] hotsBtnText;
    public Image[] hotimgs;
    public Text[] noticeBtnText;
    public Image[] noticeimgs;
    public void OpenPopup(int popupIndex)
    {
        for (int i = 0; i < popups.Length; i++)
        {
            popups[i].SetActive(i == popupIndex);
        }
    }
    private void OnEnable()
    {
        LoadNoticeImages();

    }
    public void LoadNoticeImages()
    {
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete;
        WWWForm form = new WWWForm();
        serverRequestHelper.SendRequestToServer(form,GameAPIs.noticeAndHotAPi,this,null);
    }

    private void ServerRequestHelper_OnRequestComplete(string response, GameObject go)
    {
        Debug.Log("Received response: " + response);
        if (response.StartsWith("Error:"))
            return;

        string jsonData = response;
        ImagesData data = JsonUtility.FromJson<ImagesData>(jsonData);
        if (data.status == "success")
        {

            for (int i = 0; i < data.data.Count; i++)
            {
                if (data.data[i].category == "Hots")
                {

                    hotsBtnText[i].text = data.data[i].title;
                    StartCoroutine(DownloadImage((data.img_path + data.data[i].img), hotimgs[i]));
                }
            } 
            for (int i = 0; i < data.data.Count; i++)
            {
                if (data.data[i].category == "Notice")
                {
                    Debug.Log("Nottt  "+i);
                    noticeBtnText[i-6].text = data.data[i].title;
                    StartCoroutine(DownloadImage((data.img_path + data.data[i].img), noticeimgs[i-6]));
                }
            }
           
        }

    }
    IEnumerator DownloadImage(string MediaUrl, Image image)
    {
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
            Debug.Log("Image show Support------------ for notice ");
            image.sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0, 0));

            //while (UnityWebRequestTexture.GetTexture(MediaUrl)==null)
            //    yield return null;
            //Debug.Log("Image show ------------  "+ );
            //image.texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
        }
    }

    [System.Serializable]
    public class ImagesData
    {
        public string status;
        public string message;
        public List<Data> data;
        public string img_path;

    }
    [System.Serializable]
    public class Data
    {
        public string title;
        public string category;
        public string img;
    }
}
