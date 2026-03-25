using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WebSocketSharp;
using Photon.Pun;
using Photon.Realtime;
using Hashtable = ExitGames.Client.Photon.Hashtable;
public class PhotonManager : MonoBehaviourPunCallbacks
{
    [Header("InputFields")]
    public InputField userNameText;
    public InputField roomNameText;
    public InputField maxPlayerNumberText;
    public InputField TimerText;

    [Header("Buttons")]
    public Button backButtonFromShowListPanel;
    public Button backButtonFromPlayerListPanel;
    public Button playButton;


    [Header("Texts")]
    public Text ErrorText;

    [Header("Panels")]
    public GameObject playerNamePanel;
    public GameObject lobbyPanel;
    public GameObject roomCreatePanel;
    public GameObject connectingPanel;
    public GameObject roomListPanel;
    public GameObject insideRoomPlayerListPanel;

    [Header("Prefabs")]

    public GameObject roomListPrefab;
    public GameObject playerListItemPrefab;
    [Header("Containers")]
    public GameObject roomListContainerParent;
    public GameObject playerListContainerParent;

    [Header("Dictionaries")]
    Dictionary<string, RoomInfo> roomListData;
    Dictionary<string, GameObject> roomListGameObject;
    Dictionary<int, GameObject> playerListGameObject;
    public int time;
    #region UnityMethods
    private void Awake()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
    }
    private void Start()
    {
        ActivatePanels(playerNamePanel.name);
        roomListData = new Dictionary<string, RoomInfo>();
        roomListGameObject = new Dictionary<string, GameObject>();
        //  playerListGameObject = new Dictionary<int, GameObject>();

        backButtonFromShowListPanel.onClick.AddListener(() => BackButtonFromShowRoomList());
        backButtonFromPlayerListPanel.onClick.AddListener(() => BackButtonFromPlayerList());
    }

    private void Update()
    {
        Debug.Log("Network state " + PhotonNetwork.NetworkClientState);
    }
    #endregion

    #region UI Methods
    public void OnLoginClick()
    {
        string name = userNameText.text;
        if (!string.IsNullOrEmpty(name))
        {
            PhotonNetwork.LocalPlayer.NickName = name;
            PhotonNetwork.ConnectUsingSettings();
            ActivatePanels(connectingPanel.name);

        }
        else
        {
            ErrorText.text = "Please write your name";
        }
    }

    public void OnClickCreateRoom()
    {
        if (int.TryParse(TimerText.text, out int parsedTime))
        {
            time = parsedTime;
        }
        string roomName = roomNameText.text;
        if (!string.IsNullOrEmpty(roomName)  && !string.IsNullOrEmpty((maxPlayerNumberText.text)))
        {
            roomName = roomName + Random.Range(1, 1000);
            RoomOptions roomOptions = new RoomOptions();

            roomOptions.MaxPlayers = (byte)int.Parse(maxPlayerNumberText.text);

            Hashtable options = new Hashtable();
            options.Add("Time", time);
            roomOptions.CustomRoomProperties = options;

            PhotonNetwork.CreateRoom(roomName, roomOptions);
        }
        else if (string.IsNullOrEmpty(TimerText.text) || string.IsNullOrEmpty(roomName) || string.IsNullOrEmpty(maxPlayerNumberText.text))
        {

            ErrorText.text = "Please fill all the inputs";
            StartCoroutine(Error());
        }
       

       
      
    }

    public void OnClickCancelButton()
    {
        ActivatePanels(lobbyPanel.name);
    }

    public void OnClickRoomListButton()
    {
        if (!PhotonNetwork.InLobby)
        {
            PhotonNetwork.JoinLobby();
        }
        ActivatePanels(roomListPanel.name);
    }


    public void BackButtonFromShowRoomList()
    {
        if(PhotonNetwork.InLobby)
        {
            PhotonNetwork.LeaveLobby();
        }
        ActivatePanels(lobbyPanel.name);
    }

    public void BackButtonFromPlayerList()
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }
        ActivatePanels(lobbyPanel.name);
    }

    public void OnPlayButtonClicked()
    {
        if(PhotonNetwork.IsMasterClient)
        {
        PhotonNetwork.LoadLevel("Multiplayer");

        }
    }
    #endregion

    #region Photon_CallBacks
    public override void OnConnected()
    {
        Debug.Log("Connected to Internet");
    }
    public override void OnConnectedToMaster()
    {
        Debug.Log(PhotonNetwork.LocalPlayer.NickName + " isConnected to Photon");
        ActivatePanels(lobbyPanel.name);
    }

    public override void OnCreatedRoom()
    {
        Debug.Log(PhotonNetwork.CurrentRoom.Name + " room is created.");
    }

    public override void OnJoinedRoom()
    {
        if(playerListGameObject == null)
        {
            playerListGameObject = new Dictionary<int, GameObject>();
        }

        if(PhotonNetwork.IsMasterClient)
        {
            playButton.gameObject.SetActive(true);
        }
        else
        {
            playButton.gameObject.SetActive(false);
        }



        Debug.Log(PhotonNetwork.LocalPlayer.NickName + " player is joined.");
        ActivatePanels(insideRoomPlayerListPanel.name);

        foreach(Player p in PhotonNetwork.PlayerList)
        {
            GameObject playerListItem = Instantiate(playerListItemPrefab);
            playerListItem.transform.SetParent(playerListContainerParent.transform);
            playerListItem.transform.localScale = Vector3.one;
            playerListItem.transform.GetChild(0).gameObject.GetComponent<Text>().text = p.NickName;
            if(p.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber)
            {
                playerListItem.transform.GetChild(1).gameObject.SetActive(true);
            }
            else
            {
                playerListItem.transform.GetChild(1).gameObject.SetActive(false);

            }
        playerListGameObject.Add(p.ActorNumber, playerListItem);
        }


    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        GameObject playerListItem = Instantiate(playerListItemPrefab);
        playerListItem.transform.SetParent(playerListContainerParent.transform);
        playerListItem.transform.localScale = Vector3.one;
        playerListItem.transform.GetChild(0).gameObject.GetComponent<Text>().text = newPlayer.NickName;
        if (newPlayer.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber)
        {
            playerListItem.transform.GetChild(1).gameObject.SetActive(true);
        }
        else
        {
            playerListItem.transform.GetChild(1).gameObject.SetActive(false);

        }
        playerListGameObject.Add(newPlayer.ActorNumber, playerListItem);
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        Destroy(playerListGameObject[otherPlayer.ActorNumber]);
        playerListGameObject.Remove(otherPlayer.ActorNumber);

        if (PhotonNetwork.IsMasterClient)
        {
            playButton.gameObject.SetActive(true);
        }
        else
        {
            playButton.gameObject.SetActive(false);
        }
    }

    public override void OnLeftRoom()
    {
        ActivatePanels(lobbyPanel.name);
        foreach(GameObject obj in playerListGameObject.Values)
        {
            Destroy(obj);
        }

    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        //Clear list
        ClearRoomList();
        foreach (RoomInfo rooms in roomList)
        {
            Debug.Log("Room Name " + rooms.Name);

            if (!rooms.IsOpen || !rooms.IsVisible || rooms.RemovedFromList)
            {
                if (roomListData.ContainsKey(rooms.Name))
                {
                    roomListData.Remove(rooms.Name);
                }
            }
            else
            {
                if (roomListData.ContainsKey(rooms.Name))
                {
                    //Updating List
                    roomListData[rooms.Name] = rooms;
                }
                else
                {
                    roomListData.Add(rooms.Name, rooms);
                }
            }
            
        }


        //Generate List item

        foreach(RoomInfo roomItem in roomListData.Values)
        {
            GameObject roomListItemObject = Instantiate(roomListPrefab);
            roomListItemObject.transform.SetParent(roomListContainerParent.transform);
            roomListItemObject.transform.localScale = Vector3.one;
            roomListItemObject.transform.GetChild(0).gameObject.GetComponent<Text>().text = roomItem.Name;
            roomListItemObject.transform.GetChild(1).gameObject.GetComponent<Text>().text = roomItem.PlayerCount+"/"+roomItem.MaxPlayers;
            roomListItemObject.transform.GetChild(2).gameObject.GetComponent<Button>().onClick.AddListener(() => RoomJoinFromList(roomItem.Name));
            roomListGameObject.Add(roomItem.Name, roomListItemObject);
        }
    }

    public override void OnLeftLobby()
    {
       ClearRoomList();
        roomListData.Clear();
    }
    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        ErrorText.text = "Servers are Busy Go Back or Restart the Game";
        
    }
    #endregion


    #region Public Methods

    IEnumerator Error()
    {
        ErrorText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2);
        ErrorText.gameObject.SetActive(false);
    }
    public void ClearRoomList()
    {
        if (roomListGameObject.Count > 0)
        {
            foreach (var v in roomListGameObject.Values)
            {
                Destroy(v);
            }
            roomListGameObject.Clear();
        }
    }
    public void RoomJoinFromList(string roomName)
    {
        if (PhotonNetwork.InLobby)
        {
            PhotonNetwork.LeaveLobby();
            PhotonNetwork.JoinRoom(roomName);
        }
    }
    public void ActivatePanels(string panelName)
    {
        playerNamePanel.SetActive(panelName.Equals(playerNamePanel.name));
        lobbyPanel.SetActive(panelName.Equals(lobbyPanel.name));
        roomCreatePanel.SetActive(panelName.Equals(roomCreatePanel.name));
        connectingPanel.SetActive(panelName.Equals(connectingPanel.name));
        roomListPanel.SetActive(panelName.Equals(roomListPanel.name));
        insideRoomPlayerListPanel.SetActive(panelName.Equals(insideRoomPlayerListPanel.name));
    }



    #endregion
}
