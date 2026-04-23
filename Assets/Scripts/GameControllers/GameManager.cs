using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Canvas mainCanvus;
    public static GameManager gameManager;

    public GameObject[] games;

    public GameObject[] GamesPrefab;

    public string colorGameUrl;
    public string RummyGameName;
    public GameObject rummyloading;

    [Header("User NOte Anim Data")]
    public GameObject userNoteAnim;
    public Text uername;
    public Text userGame;
    public Text userAmount;
    private void Awake()
    {
        if (gameManager == null)
            gameManager = this;
        else
            Destroy(this.gameObject);
    }
    private void OnEnable()
    {
        RummyMultiplayer.OnjoinRoom += OpenRummyGame;
        RummyMultiplayer.OnjoinRoomFailed += RoomFailedJoin;
    }
    private void OnDisable()
    {
        RummyMultiplayer.OnjoinRoom -= OpenRummyGame;
        RummyMultiplayer.OnjoinRoomFailed -= RoomFailedJoin;

    }
    public void OpenGame(int gameId)
    {
        for (int i = 0; i < games.Length; i++)
        {
            games[i].SetActive(i == gameId);
        }
    }
    private void Start()
    {
        LoadColorGame();
        isColorGameOpen = false;
        //PlayUserNoteAnim();
        Invoke(nameof(CallUserNote), 8f);

    }
    public static bool isColorGameOpen;

    public void OpenColor()
    {
        if (string.IsNullOrWhiteSpace(colorGameUrl) || !CheckPhoneParameter("phone") || !CheckPhoneParameter("pass"))
        {
            LoadColorGame();
            return;
        }

        isColorGameOpen = true;
        Application.OpenURL(colorGameUrl);
    }

    public bool CheckPhoneParameter(string param)
    {
        System.Uri uri = new System.Uri(colorGameUrl);
        NameValueCollection queryParameters = HttpUtility.ParseQueryString(uri.Query);
        return !string.IsNullOrEmpty(queryParameters[param]);
    }

    public void LoadColorGame()
    {
        colorGameUrl = "";
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete;
        WWWForm form = new WWWForm();
        serverRequestHelper.SendRequestToServer(form, GameAPIs.colorGameAPi, this, null);
    }

    private void ServerRequestHelper_OnRequestComplete(string response, GameObject gameObject)
    {
        colorGameUrl = "";
        // Do something with the response here
        Debug.Log("Received response Deposite: " + response);
        if (response.StartsWith("Error:")) return;

        string jsonData = response;
        MyStruct data = JsonUtility.FromJson<MyStruct>(jsonData);
        if (data.status == "success")
        {
            colorGameUrl = data.link + "?phone=" + GameAPIs.GetUserPhone() + "&pass=" + GameAPIs.GetUserPassword();
        }

    }

    GameObject spawnGameRef;
    public void SpawnGame(int num)
    {
        spawnGameRef = Instantiate(GamesPrefab[num]);
        mainCanvus.enabled = false;
    }

    public void CloseSpwnGame()
    {
        mainCanvus.enabled = true;
        if (spawnGameRef)
            Destroy(spawnGameRef);
    }
    public void OpenGameInScene(string gameScene)
    {
        Debug.Log("Connected = " + PhotonNetwork.IsConnected);
        Debug.Log("in Loby = " + PhotonNetwork.InLobby);
        if (PhotonNetwork.IsConnected)
        {
            if (PhotonNetwork.InLobby)
            {
                rummyloading.SetActive(true);
                RoomOptions options = new RoomOptions();
                options.MaxPlayers = 1;
                options.BroadcastPropsChangeToAll = true;
                // Join a room
                int r = Random.Range(1, 1000);
                PhotonNetwork.JoinOrCreateRoom("Room_" + r, options, null);
            }
            else
            {
                Debug.Log("in Loby joining");
                PhotonNetwork.JoinLobby();
            }

        }
    }

    void OpenRummyGame()
    {
        rummyloading.SetActive(false);

        SceneManager.LoadScene(RummyGameName);
    }
    void RoomFailedJoin()
    {
        rummyloading.SetActive(false);
    }

    public static bool isTwo = false;
    public static bool homeFromRummy = false;
    public static bool homeFromWinGo = false;


    public void OpenWinGo()
    {
        homeFromWinGo = true;
        SceneManager.LoadScene("WinGo");
    }
    public void SetRoomPlayer(bool val)
    {
        homeFromRummy = true;
        isTwo = val;
    }

    #region User Note Animation
    int lastuserId = -1;//not show anima if again return same user
    void CallUserNote()
    {
        InvokeRepeating(nameof(PlayUserNoteAnim), 0f, 20f);
    }
    public void PlayUserNoteAnim()
    {
        ServerRequestHelper serverRequestHelper = new ServerRequestHelper();
        serverRequestHelper.OnRequestComplete += ServerRequestHelper_OnRequestComplete1; ;
        WWWForm form = new WWWForm();
        serverRequestHelper.SendRequestToServer(form, GameAPIs.blinkAnimationUserNoteAPi, this, null);
    }

    private void ServerRequestHelper_OnRequestComplete1(string response, GameObject arg2)
    {
        // Do something with the response here
        Debug.Log("Received response Deposite: " + response);
        if (response.StartsWith("Error:"))
            return;

        string jsonData = response;
        MyStruct data = JsonUtility.FromJson<MyStruct>(jsonData);
        if (data.status == "success")
        {

            if (int.Parse(data.data.id) != lastuserId)
            {
                lastuserId = int.Parse(data.data.id);
                uername.text = data.data.name;
                userGame.text = data.data.game;
                userAmount.text = data.data.amount;
                userNoteAnim.gameObject.SetActive(true);
            }
            Debug.Log("OOPQ" + data.data.name);

            Invoke(nameof(StopuserNote), 8f);
        }
    }

    void StopuserNote()
    {
        userNoteAnim.GetComponent<Animator>().Play("Stop");
        Invoke(nameof(HIdeuserNote), 1f);
    }
    void HIdeuserNote()
    {
        uername.text = "";
        userGame.text = "";
        userAmount.text = "";
        userNoteAnim.gameObject.SetActive(false);
    }

    #endregion

    [System.Serializable]
    public struct MyStruct
    {
        public string status;
        public string link;
        public Data data;
    }
    [System.Serializable]
    public struct Data
    {
        public string id;
        public string name;
        public string game;
        public string amount;
    }
}
