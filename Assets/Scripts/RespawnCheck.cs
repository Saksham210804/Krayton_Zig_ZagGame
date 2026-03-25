using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnCheck : MonoBehaviour
{
 [SerializeField] PlayerMovement playerMovement;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Cubes")
        {
            playerMovement.respawnPoint.position = other.transform.position;
        }
    }
    private void OnDrawGizmos()
    {
        // Set the Gizmo color
        Gizmos.color = Color.blue;

        // Draw a solid sphere at the object's position with the specified radius
        Gizmos.DrawSphere(playerMovement.respawnPoint.transform.position, 1);
    }
}
