using UnityEngine;
using Photon.Pun;

public class TileSync : MonoBehaviourPun
{
    private void Start()
    {
        // Ensure that the position is updated when instantiated
        if (photonView.IsMine)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        }
    }

    [PunRPC]
    public void UpdatePosition(Vector3 newPos)
    {
        transform.position = newPos;
    }
}
