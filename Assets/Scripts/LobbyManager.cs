using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyManager : MonoBehaviourPunCallbacks
{
    [Header("Panels")]
    public GameObject loginPanel;
    public GameObject connectingPanel;
    public GameObject lobbyPanel;

    public InputField playerName;
    public InputField RoomName;
    public InputField RoomNameByName;
    public Text errorText;

    private void Awake()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
       
    }

    private void Start()
    {
    
            DontDestroyOnLoad(gameObject);
            

        
        ActivatePanel(loginPanel.name);
        errorText.text = "";
    }

    public void LoginButton()
    {
        if (!PhotonNetwork.IsConnected)
        {
           // string userName = playerName.text;
            string userName = "Player" + Random.Range(1,999);
            if (!string.IsNullOrEmpty(userName))
            {
                PhotonNetwork.ConnectUsingSettings();
                ActivatePanel(connectingPanel.name);
                errorText.text = "";
                PhotonNetwork.NickName = userName;
            }
            else
            {
                errorText.text = "Please Enter the Name";
            }
        }
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log(PhotonNetwork.NickName + " Connected");
        ActivatePanel(lobbyPanel.name);
    }

    public override void OnConnected()
    {
        Debug.Log("Connected");
    }
    
    public void JoinRoom()
    {
        if (PhotonNetwork.NetworkClientState == ClientState.ConnectedToMasterServer)
        {
            PhotonNetwork.JoinRandomRoom();
            Debug.Log("Joined Room");
        }
        else
        {
            errorText.text = "Cannot join Room";
        }
    }

    public void JoinRoomByName()
    {
        string roomName = RoomNameByName.text;
        if (!string.IsNullOrEmpty(roomName))
        {
            if (PhotonNetwork.NetworkClientState == ClientState.ConnectedToMasterServer)
            {
                PhotonNetwork.JoinRoom(roomName);
            }
            else
            {
                errorText.text = "Cannot find any room with this name";
            }
        }
        else
        {
            errorText.text = "Please Enter Room name";
        }
    }

    public void CreateAndJoinRoom()
    {
        string roomName = RoomName.text;
        if (!string.IsNullOrEmpty(roomName))
        {
            RoomOptions roomOptions = new RoomOptions();
            roomOptions.IsOpen = true;
            roomOptions.IsVisible = true;
            roomOptions.MaxPlayers = 2;
            PhotonNetwork.CreateRoom(roomName, roomOptions);
            if (PhotonNetwork.InLobby)
            {
                PhotonNetwork.LeaveLobby();
                PhotonNetwork.JoinRoom(roomName);
            }
        }
        else
        {
            errorText.text = "Please Enter Room name";
        }
    }

    public void CreateAndJoinRandomRoom()
    {
        string randomRoomName =  Random.Range(1000, 9999).ToString();
        RoomOptions roomOptions = new RoomOptions();
        roomOptions.IsOpen = true;
        roomOptions.IsVisible = true;
        roomOptions.MaxPlayers = 2;
        PhotonNetwork.CreateRoom(randomRoomName, roomOptions);
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        base.OnJoinRandomFailed(returnCode, message);
        Debug.Log(message);
        errorText.text = "Cannot Find Any Room";
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        base.OnJoinRoomFailed(returnCode, message);
        Debug.Log(message);
        errorText.text = "Failed to join room: " + message;
    }

    public override void OnJoinedRoom()
    {
        Debug.Log(PhotonNetwork.NickName + " Joined Room " + PhotonNetwork.CurrentRoom.Name);
        PhotonNetwork.LoadLevel("Multiplayer");
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log(newPlayer.NickName + " Joined to " + PhotonNetwork.CurrentRoom.Name + " " + PhotonNetwork.CurrentRoom.PlayerCount);
    }

    public void ActivatePanel(string panelName)
    {
        loginPanel.SetActive(panelName.Equals(loginPanel.name));
        connectingPanel.SetActive(panelName.Equals(connectingPanel.name));
        lobbyPanel.SetActive(panelName.Equals(lobbyPanel.name));
    }
    public void BackMainMenuButton()
    {
        Destroy(this.gameObject);
        SceneManager.LoadScene(0);
        PhotonNetwork.Disconnect();
       
    }
}
