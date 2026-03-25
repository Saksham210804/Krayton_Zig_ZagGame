using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;
public class PlayerSetup : MonoBehaviourPunCallbacks
{
    //public MeshRenderer changeColor;
    public PlayerMoveMultiplayer playerMove;
    public Text playerName;
    SkinnedMeshRenderer[] skinnedMeshes;
    [SerializeField] Material p2;
    private void Awake()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
        int layer1 = LayerMask.NameToLayer("Player1");
        int layer2 = LayerMask.NameToLayer("Player2");

    }
    private void Start()
    {

        PhotonNetwork.AutomaticallySyncScene = true;

        if (photonView.IsMine)
        {
            this.gameObject.layer = 3;
            playerName.gameObject.layer = 3;

            this.gameObject.GetComponentInChildren<SkinnedMeshRenderer>().gameObject.layer = 3;


            //   changeColor.material.color = Color.red;
            //playerMove.enabled = true;
            // SetupCamera();
            playerName.text = PhotonNetwork.LocalPlayer.NickName;
        }
        else
        {
            this.gameObject.layer = 6;
            playerName.gameObject.layer = 6;

          
            this.gameObject.tag = "Player2";
            this.gameObject.GetComponentInChildren<SkinnedMeshRenderer>().gameObject.layer = 6;
            playerName.text = PhotonNetwork.LocalPlayer.NickName;
            this.gameObject.GetComponentInChildren<SkinnedMeshRenderer>().material = p2;


            //     changeColor.material.color = Color.black;
            playerMove.enabled = false;


        }





    }
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log(newPlayer.NickName + " Joined to " + PhotonNetwork.CurrentRoom.Name + " " + PhotonNetwork.CurrentRoom.PlayerCount);
    }

    void SetupCamera()
    {
        Camera mainCamera = Camera.main;

        if (PhotonNetwork.LocalPlayer.ActorNumber == 1)
        {
            // This is Player 1
            CameraFollow cameraFollow1 = mainCamera.gameObject.AddComponent<CameraFollow>();
            cameraFollow1.playerTransform = this.transform;

        }
        else if (PhotonNetwork.LocalPlayer.ActorNumber == 2)
        {
            // This is Player 2
            CameraFollow cameraFollow2 = mainCamera.gameObject.AddComponent<CameraFollow>();
            cameraFollow2.playerTransform = this.transform;

        }
    }

}