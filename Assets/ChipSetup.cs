using UnityEngine;
using Newtonsoft.Json;
using System.Collections;
using UnityEngine.Networking;
using System.Collections.Generic;


public class ChipSetup : MonoBehaviour
{
    public List<ChipData> chips;

    private void Start()
    {
        chips = new List<ChipData>();
        StartCoroutine(IEGetChipData());
    }

    private IEnumerator IEGetChipData()
    {
        UnityWebRequest request = UnityWebRequest.Get(GameAPIs.playchipAPi);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success) IEDownloadChips(request.downloadHandler.text);
    }

    private void IEDownloadChips(string response)
    {
        if (response.StartsWith("Error:")) return;

        ResponseData data = JsonConvert.DeserializeObject<ResponseData>(response);

        if (data.status == "success")
        {
            for(int i = 0; i < data.data.Count; i++)
            {
                ChipData chipData = new ChipData();
                chipData.amount = data.data[i].amount;
                StartCoroutine(IEDownloadImage((data.img_path + data.data[i].img), chipData));

                chips.Add(chipData);
            }
        }
    }

    IEnumerator IEDownloadImage(string url, ChipData chipData)
    {
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        yield return request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Error: " + request.error + "  " + url);
        }
        else
        {
            Texture2D texture = null;
            while (!request.isDone) yield return null;
            texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
            chipData.sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0, 0));
        }
    }

    public class CoinData
    {
        public string id;
        public string img;
        public int amount;
    }
    public class ResponseData
    {
        public string status;
        public List<CoinData> data;
        public string img_path;
    }
}

[System.Serializable]
public class ChipData
{
    public int amount;
    public Sprite sprite;
}
