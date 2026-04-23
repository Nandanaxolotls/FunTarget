using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Car_HistoryManager : MonoBehaviour
{

    [System.Serializable]
    private class DataItem
    {
        public string id;
        public string img_id;
        public string period_id;
        public string bet_amount;
        public string win_amount;
        public string status;
        public string date;
    }

    [System.Serializable]
    private class ApiResponse
    {
        public string status;
        public List<DataItem> data;
    }

    public List<Image> uiImageList;   // Assign 14 UI Image elements in Inspector
    public List<Sprite> imageSprites; // Assign sprites corresponding to img_id values in Inspector

    public void GetResults()
    {
        StartCoroutine(FetchAndDisplayImages());
    }

    private IEnumerator FetchAndDisplayImages()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(GameAPIs.car_roulette_getResultsApis))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                ApiResponse response = JsonConvert.DeserializeObject<ApiResponse>(request.downloadHandler.text);

                if (response != null && response.data != null)
                {
                    UpdateImages(response.data);
                }
            }
            else
            {
                Debug.LogError("API request failed: " + request.error);
            }
        }
    }

    private void UpdateImages(List<DataItem> dataItems)
    {
        for (int i = 0; i < Mathf.Min(dataItems.Count, uiImageList.Count); i++)
        {
            if (int.TryParse(dataItems[i].img_id, out int imgId) && imgId >= 0 && imgId < imageSprites.Count)
            {
                uiImageList[i].sprite = imageSprites[imgId];
            }
        }
    }
}
