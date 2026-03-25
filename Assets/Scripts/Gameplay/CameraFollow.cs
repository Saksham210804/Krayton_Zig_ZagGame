using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    
    public Transform playerTransform;
    public float smoothness = 5f;
    public Vector3 cameraOffset;
    [SerializeField] string playerTag;

    private void Start()
    {
      playerTransform = GameObject.FindGameObjectWithTag(playerTag).transform;

    }
    void Update()
    {
        if (playerTransform == null) return;

        // Calculate the target position for the camera
        Vector3 targetPosition = playerTransform.position + cameraOffset;

        // Smoothly interpolate the camera position
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothness * Time.deltaTime);

        // Calculate the target rotation for the camera
        Quaternion targetRotation = Quaternion.LookRotation(playerTransform.position - transform.position, Vector3.up);

        // Smoothly interpolate the camera rotation
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, smoothness * Time.deltaTime);
    }

  

}