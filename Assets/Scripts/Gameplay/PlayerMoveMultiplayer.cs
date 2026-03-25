using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


public class PlayerMoveMultiplayer : MonoBehaviourPunCallbacks
{
    public float playerSpeed;
    bool faceLeft;
    public Vector3 newGravity;
    public Material brokenMaterial;
    public GameObject brokenTile;
    public Vector3 offset = new Vector3(0, -1.25f, 0);
    public static bool gameover = false;
    [SerializeField] float time;
    [SerializeField] float maxTime;

    [SerializeField] Rigidbody rb;
    [SerializeField] Animator playerAnimator;
    [SerializeField] float rotationSpeed = 5f;  // Speed of rotation
    Quaternion targetRotation;
   
    
   
    private void Start()
    {
        playerSpeed = Mathf.Clamp(playerSpeed, 10, 45);


        PhotonNetwork.AutomaticallySyncScene = true;
        

        gameover = false;
        newGravity = new Vector3(0, -100f, 0);
        faceLeft = true;
        Physics.gravity = newGravity;
        time = 0;
        maxTime = 7;
        playerAnimator = GetComponentInChildren<Animator>();
        targetRotation = transform.rotation;  // Initialize target rotation
        playerSpeed = 15;
     

    }

  
    // Update is called once per frame
    void Update()
    {

        CheckInput();
        if (!GameManager_Seam.canMove) return;
        Move();
        SmoothRotation();  // Apply smooth rotation

        if (!gameover)
        {
            CalculateSpeed();
        }
    }

 
  

    

  
  
    void CalculateSpeed()
    {
        playerSpeed = Mathf.Clamp(playerSpeed, 10, 45);

        time += Time.deltaTime;
        if (time > maxTime)
        {
            playerSpeed += playerSpeed * 0.1f;
            time = 0;
        }

        // Calculate the animation speed based on player speed
        float animationSpeed = CalculateAnimationSpeed(playerSpeed);
        playerAnimator.SetFloat("RunSpeed", animationSpeed);
    }

    float CalculateAnimationSpeed(float speed)
    {
        // Assuming speed 15 corresponds to animation speed 1, and speed 45 corresponds to animation speed 3
        // Linearly interpolate the animation speed based on player speed
        float minSpeed = 15f;
        float maxSpeed = 45f;
        float minAnimSpeed = 1f;
        float maxAnimSpeed = 3f;

        return Mathf.Lerp(minAnimSpeed, maxAnimSpeed, (speed - minSpeed) / (maxSpeed - minSpeed) / 2);
    }

    private bool IsPointerOverUIObject()
    {
        PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
        eventDataCurrentPosition.position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
        return results.Count > 0;
    }

    void Move()
    {
        if (!GameManager_Seam.canMove) return;
        transform.position += transform.forward * playerSpeed * Time.deltaTime;
       
    }
   

    void CheckInput()
    {
        if (!IsPointerOverUIObject() && Input.GetMouseButtonDown(0))
        {
            if (!GameManager_Seam.canMove) return;

            ChangeDir();
        }
    }

    void ChangeDir()
    {
        if (faceLeft)
        {
            faceLeft = false;
            targetRotation = Quaternion.Euler(0, 90, 0);
        }
        else
        {
            faceLeft = true;
            targetRotation = Quaternion.Euler(0, 0, 0);
        }
    }

    void SmoothRotation()
    {

        if (!GameManager_Seam.canMove) return;
        // Interpolate between the current rotation and the target rotation
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Cubes"))
        {
            StartCoroutine(ChangeMaterial(collision));
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Cubes"))
        {
            // StartCoroutine(ChangeMaterial(collision));
        }
    }

    IEnumerator ChangeMaterial(Collision collision)
    {
        yield return new WaitForSeconds(0.5f);
        // Get all Renderer components in the collided GameObject's children
        Renderer[] renderers = collision.gameObject.GetComponentsInChildren<Renderer>();

        // Loop through each Renderer and change its material to the brokenMaterial
        foreach (Renderer renderer in renderers)
        {
            if (renderer.gameObject.tag == "Tile")
                renderer.material = brokenMaterial;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Cubes"))
        {
         //   Destroy(collision.gameObject);
         //   GameObject rb = Instantiate(brokenTile, collision.gameObject.transform.position + offset, Quaternion.identity);
        //    Destroy(rb, 2f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Water"))
        {
            // Notify the GameManager that this player has died
            if (photonView.IsMine)
            {
                UIManagerMultiplayer.Instance.photonView.RPC("PlayerDied", RpcTarget.All, PhotonNetwork.LocalPlayer.ActorNumber);
            }
            GameManager_Seam.canMove = false;

        }

    }
}