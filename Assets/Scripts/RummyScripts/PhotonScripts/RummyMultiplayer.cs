using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RummyMultiplayer : MonoBehaviourPunCallbacks
{
    public static RummyMultiplayer Instance;

    public static event Action OnjoinRoom;
    public static event Action OnjoinRoomFailed;

    //public override void OnEnable()
    //{
    //    base.OnEnable();
        
    //    if (Instance == null)
    //    {
    //        Instance = this;
    //        Debug.Log("RummyMultiplayerAwake");
    //        PhotonNetwork.ConnectUsingSettings();
    //    }
    //    else
    //        Destroy(this.gameObject);

    //    DontDestroyOnLoad(Instance);
    //}
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("RummyMultiplayerAwake");
            PhotonNetwork.ConnectUsingSettings();
        }
        else
            Destroy(this.gameObject);

        DontDestroyOnLoad(Instance);
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Conneded To Photon");
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        SetPlayerIndex(PhotonNetwork.LocalPlayer, -1);
        Debug.Log("Lobby Joined");
       // PhotonNetwork.JoinOrCreateRoom("Room A", new RoomOptions { MaxPlayers = 4 }, null);
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        OnjoinRoomFailed?.Invoke();
        Debug.Log("Room Join Failed "+message);
    }

    public override void OnJoinedRoom()
    {
        // When successfully joined a room
       int num= PhotonNetwork.CurrentRoom.PlayerCount;
        //int playerIndex = GetNextPlayerIndex();
        SetPlayerIndex(PhotonNetwork.LocalPlayer, num);
        //OnjoinRoom?.Invoke();
        Debug.Log("Joined room: " + PhotonNetwork.CurrentRoom.Name);
    }

    public override void OnLeftRoom()
    {
        base.OnLeftRoom();
        ExitGames.Client.Photon.Hashtable playerCustomProperties = new ExitGames.Client.Photon.Hashtable();
        
        SetPlayerIndex(PhotonNetwork.LocalPlayer, -1);
        
       // Debug.Log("Player Left The Room B" + GetPlayerIndex(PhotonNetwork.LocalPlayer));
    }
    //public override void OnPlayerLeftRoom(Player otherPlayer)
    //{
    //    base.OnPlayerLeftRoom(otherPlayer);
    //    ExitGames.Client.Photon.Hashtable playerCustomProperties = new ExitGames.Client.Photon.Hashtable();
    //    nextPlayerIndex--;
    //    playerCustomProperties.Remove("PlayerIndex");
    //    PhotonNetwork.LocalPlayer.SetCustomProperties(playerCustomProperties);
    //    Debug.Log("Player Left The Room B" + GetPlayerIndex(PhotonNetwork.LocalPlayer));
    //}

    private void Update()
    {
        //Debug.Log("Player Left The Room B" + GetPlayerIndex(PhotonNetwork.LocalPlayer));
    }
    public override void OnPlayerPropertiesUpdate(Player targetPlayer, ExitGames.Client.Photon.Hashtable changedProps)
    {
        base.OnPlayerPropertiesUpdate(targetPlayer, changedProps);
        Debug.Log("Chnag Properties");
        OnjoinRoom?.Invoke();
    }
    //public override void OnDisconnected(DisconnectCause cause)
    //{
    //    Debug.Log("Player Disconnected ");
    //}
    private int nextPlayerIndex = 0;
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log("Player Enter Room  ");
        // Assign unique player index to the newly entered player
        //int playerIndex = GetNextPlayerIndex();
        //SetPlayerIndex(newPlayer, playerIndex);
    }
    private int GetNextPlayerIndex()
    {
        return ++nextPlayerIndex;
    }

    private void SetPlayerIndex(Player player, int playerIndex)
    {
        // Store player index as custom property
        ExitGames.Client.Photon.Hashtable playerCustomProperties = new ExitGames.Client.Photon.Hashtable();
        playerCustomProperties["PlayerIndex"] = playerIndex;
        player.SetCustomProperties(playerCustomProperties);
    }

    // Method to check the current player index
    public int GetPlayerIndex(Player player)
    {
        object playerIndexObj;
        
        // Check if the custom property "PlayerIndex" exists for the player
        if (player.CustomProperties.TryGetValue("PlayerIndex", out playerIndexObj))
        {
            Debug.Log("found Player Index");
            // Convert the custom property value to an integer
            return (int)playerIndexObj;
        }
        else
        {
            // If the custom property doesn't exist, return a default value or handle the case as needed
            Debug.LogWarning("Player index not found for player: " + player.NickName);
            return -1; // Or any other default value
        }
    } 
  

    public void LeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }
}
