using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.SceneManagement;


public class GameManager_Seam : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private GameObject playerPrefab;
    public static GameManager_Seam Instance;
    [SerializeField] MultiplayerZigZagInfiniteGenerator multiplayerZigZagInfiniteGenerator;
 
    [SerializeField] Text countDownText;
    private bool countdownStarted = false;
    LobbyManager photonManagerSeamExam;
    private int countdownValue = 3;
  public static bool canMove;
    [SerializeField] GameObject runButtonGameobject;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        photonManagerSeamExam = FindObjectOfType<LobbyManager>();
      
        if (PhotonNetwork.IsConnected)
        {
            if (playerPrefab != null)
            {
                Vector3 spawnPosition = new Vector3(1, 1.2f, 1f);
                PhotonNetwork.Instantiate(playerPrefab.name, spawnPosition, Quaternion.identity);

               
            }
            if (PhotonNetwork.CountOfPlayers == 1)
            {
                countDownText.text = "Waiting..." + "\n" + "Code : " + PhotonNetwork.CurrentRoom.Name + "\n" + "Tap Once" + "\n" + "in the screen " + "\n" + " before " + "\n" + " the Game start";
                
            }
            else if (PhotonNetwork.CountOfPlayers == 2)
            {
                photonView.RPC("StartGameRPC", RpcTarget.AllBuffered);


            }
        }
    }
    [PunRPC]
   public void StartGameRPC()
    {
        
            countDownText.text = "Host will start the Game";

        if (PhotonNetwork.IsMasterClient)
        {
            runButtonGameobject.SetActive(true);
        }
        else
        {
            runButtonGameobject.SetActive(false);
        }

    }
   
  
    [PunRPC]
    private void StartCountdown()
    {
        StartCoroutine(StartMovementAfterDelay());
      

    }

    private IEnumerator StartMovementAfterDelay()
    {
        countDownText.text = "3";
        yield return new WaitForSeconds(1);
        countDownText.text = "2";
        yield return new WaitForSeconds(1);
        countDownText.text = "1";
        yield return new WaitForSeconds(1);
        countDownText.text = "Run";
        yield return new WaitForSeconds(1);
        countDownText.gameObject.SetActive(false);
        multiplayerZigZagInfiniteGenerator.enabled = true;
        canMove = true;
        runButtonGameobject.SetActive(false);

    }

    public override void OnJoinedRoom()
    {
        Debug.Log(PhotonNetwork.NickName + " joined to " + PhotonNetwork.CurrentRoom.Name);
       
          
          
       

    }

    
    public void RunButton()
    {
        
            if (!countdownStarted)
            {
                countdownStarted = true;
                photonView.RPC("StartCountdown", RpcTarget.AllBuffered);
            }
        Debug.Log("Run");
       
    }
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log(newPlayer.NickName + " joined to " + PhotonNetwork.CurrentRoom.Name + " " + PhotonNetwork.CurrentRoom.PlayerCount);
        
       
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        base.OnPlayerLeftRoom(otherPlayer);
        countDownText.gameObject.SetActive(true);

        countDownText.text = "Connection Lost to : " + otherPlayer.NickName;
    }

    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("MainMenu");
        Destroy(this.gameObject);
        if (photonManagerSeamExam != null)
        {
            Destroy(photonManagerSeamExam.gameObject);
        }
        PhotonNetwork.Disconnect();
    }

    public void LeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
        PhotonNetwork.LeaveLobby();
    }
}
