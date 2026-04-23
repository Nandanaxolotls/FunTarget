using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ShowGamesApi : MonoBehaviour
{
    public bool UseAPI;
    public GameObject[] gameIconsPrefabs;
    public Transform iconHolder;
    private void Start()
    {
        ShowAvailableGames();
    }
    void ShowAvailableGames()
    {
        WWWForm form = new WWWForm();
        StartCoroutine(LoadAllGames(GameAPIs.showGamesAPi, form));
    }
    IEnumerator LoadAllGames(string apiURL, WWWForm form)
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
                Debug.Log("Request successful!" + GameAPIs.GetUserPhone());
                string jsonData = request.downloadHandler.text;
                GamesList gameList = JsonUtility.FromJson<GamesList>(jsonData);
                Debug.Log("status: " + gameList.games[0].name);

                if (gameList.status == "success")
                {
                    if (UseAPI)
                        SpawnGamesIons(gameList);
                }
            }

            request.Dispose();
        }
    }

    void SpawnGamesIons(GamesList list)
    {
        for (int i = 0; i < list.games.Length; i++)
        {
            GameObject btn = Instantiate(gameIconsPrefabs[i], iconHolder);
            int j = i;
            btn.GetComponent<Button>().onClick.AddListener(
                () =>
                {
                    GameManager.gameManager.OpenGame(j);
                });

        }
    }
    [System.Serializable]
    public class GameData
    {
        public string id;
        public string name;
    }

    [System.Serializable]
    public class GamesList
    {
        public string status;
        public GameData[] games;
    }
}
