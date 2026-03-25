using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;


public class PlayerSetupSeam : MonoBehaviourPunCallbacks
{
    [SerializeField] private GameObject fpsCamera;
    void Start()
    {
        PhotonNetwork.AutomaticallySyncScene = true;

        if (photonView.IsMine)
        {
           
            fpsCamera.GetComponent<CameraFollow>().enabled = true;

        }
        else
        {
           
            fpsCamera.GetComponent<CameraFollow>().enabled = false;

        }
    }

  
}
