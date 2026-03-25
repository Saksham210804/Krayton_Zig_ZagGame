using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using System.Net.NetworkInformation;

public class MultiplayerManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    void Start()
    {
        if (PhotonNetwork.IsConnectedAndReady)
        {
            int randomNumber = Random.Range(10, -10);
         PhotonNetwork.Instantiate(playerPrefab.name,new Vector3(randomNumber,0, randomNumber),Quaternion.identity);
         
        }
    }

  
    void Update()
    {
        
    }
}
