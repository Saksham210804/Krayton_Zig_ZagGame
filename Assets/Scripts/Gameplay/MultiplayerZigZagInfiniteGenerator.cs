using System.Collections;
using UnityEngine;
using Photon.Pun;

public class MultiplayerZigZagInfiniteGenerator : MonoBehaviourPunCallbacks
{
    public GameObject[] platform;

    public Transform lastplatform;
    public int tileTypeNumber = 1;
    public int tileLength = 10;
    Vector3 lasPos;
    Vector3 newPos;

    public bool stop;

    private void Start()
    {
        if (PhotonNetwork.IsMasterClient) // Only the master client should generate tiles
        {
            lasPos = lastplatform.position;
            StartCoroutine(GenerateTile());
        }
    }

    void GeneratePos()
    {
        newPos = lasPos;

        int rand = Random.Range(0, 2);
        if (rand > 0)
        {
            newPos.x += tileLength;
        }
        else
        {
            newPos.z += tileLength;
        }
    }

    IEnumerator GenerateTile()
    {
        while (!stop)
        {
            GeneratePos();
            // Instantiate and synchronize the platform across the network
            GameObject tile = PhotonNetwork.Instantiate(platform[tileTypeNumber].name, newPos, Quaternion.identity);
            // Optionally, you can call a method to update the position if needed
            tile.GetComponent<PhotonView>().RPC("UpdatePosition", RpcTarget.AllBuffered, newPos);
            lasPos = newPos;
            yield return new WaitForSeconds(0.1f);
        }
    }
}
