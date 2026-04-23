using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class GameSupport : MonoBehaviour
{
    public GameObject btnPrefab;
    public Transform content;
    public Transform contentshop;

    private void Start()
    {
        LoadSupportMethods(content,btnPrefab);
        LoadSupportMethods(contentshop,btnPrefab);
    }
    public void LoadSupportMethods(Transform ctn,GameObject btn)
    {
        WWWForm form = new WWWForm();
        StartCoroutine(LoadSupportFromServer(GameAPIs.gameSupportAPi, form,ctn,btn));
    }
    IEnumerator LoadSupportFromServer(string apiURL, WWWForm form, Transform ctn, GameObject btn)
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
                SupportData data = JsonUtility.FromJson<SupportData>(jsonData);
                if (data.status == "success")
                {
                    foreach (Data chipData in data.data)
                    {
                        // Instantiate the prefab
                        GameObject methodBtn = Instantiate(btn, ctn);

                        Debug.Log("My Image URL " + data.img_path);

                        StartCoroutine(DownloadImage((data.img_path + chipData.img), methodBtn.GetComponent<Image>()));
                        methodBtn.transform.GetChild(0).gameObject.GetComponent<Text>().text = chipData.name;

                        if (!String.IsNullOrEmpty(chipData.link))
                        {
                            methodBtn.GetComponent<Button>().onClick.AddListener(() =>
                            {
                                Application.OpenURL(chipData.link);
                            });
                        }


                    }
                }

            }

            request.Dispose();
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
            Debug.Log("Image show Support------------  " + texture);
            image.gameObject.GetComponent<Image>().sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0, 0));

            //while (UnityWebRequestTexture.GetTexture(MediaUrl)==null)
            //    yield return null;
            //Debug.Log("Image show ------------  "+ );
            //image.texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
        }

        request.Dispose();
    }

    [System.Serializable]
    public class SupportData
    {
        public string status;
        public List<Data> data;
        public string img_path;

    }
    [System.Serializable]
    public class Data
    {
        public string name;
        public string link;
        public string img;
    }
}
