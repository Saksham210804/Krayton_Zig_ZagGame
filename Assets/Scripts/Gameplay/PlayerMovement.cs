using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.Events;

public class PlayerMovement : MonoBehaviour
{
    public float playerSpeed;
    [SerializeField] bool faceLeft;
    public Vector3 newGravity;
    public Material brokenMaterial;
    public GameObject brokenTile;
    public Vector3 offset = new Vector3(0, -1.25f, 0);
    public static bool gameover = false;
    [SerializeField] float time;
    [SerializeField] float maxTime;
    public UnityEvent onCollectables;
    [SerializeField] Rigidbody rb;
    [SerializeField] Animator playerAnimator;
    [SerializeField] float rotationSpeed = 5f;  // Speed of rotation
    public Quaternion targetRotation;
    public static bool run;

   public Transform respawnPoint;
   
    private void Start()
    {
        run = false;
        playerSpeed = Mathf.Clamp(playerSpeed, 10, 45);



        gameover = false;
        newGravity = new Vector3(0, -100f, 0);
        faceLeft = true;
        Physics.gravity = newGravity;
        time = 0;
        maxTime = 7;
        playerAnimator = GetComponentInChildren<Animator>();
        targetRotation = transform.rotation;  // Initialize target rotation


    }
    public void CalculateSpeedInLevelBasedMode()
    {
        if (MainMenu.instance.levelBasedScriptEnabled == true)
        {
            /*playerSpeed += MainMenu.levelNum;*/
            playerSpeed = Mathf.Clamp(playerSpeed, 10, 45);

            time += Time.deltaTime;
            if (time > 2)
            {
                playerSpeed += playerSpeed * 0.1f;
                time = 0;
            }

            // Calculate the animation speed based on player speed
            float animationSpeed = CalculateAnimationSpeed(playerSpeed);
            playerAnimator.SetFloat("RunSpeed", animationSpeed);
        }
        else
        {
            playerSpeed = 15;
        }
    }
    // Update is called once per frame
    void Update()
    {
        CheckInput();
        if (!run) return;

        Move();
        SmoothRotation();  // Apply smooth rotation

        if (MainMenu.instance.infiniteScriptEnabled == true && !gameover)
        {
            CalculateSpeed();
        }


    }
   
    void CalculateSpeed()
    {
        if (!run) return;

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

    void Move()
    {
        if (!run) return;
        transform.position += transform.forward * playerSpeed * Time.deltaTime;
    }

    public void CheckInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (!run) return;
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
        if (!run) return;

        // Interpolate between the current rotation and the target rotation
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }

    void GameWon()
    {
        playerSpeed = 0;
        UIManager.Instance.WonPanel.SetActive(true);
        UIManager.Instance.GameplayPanel.SetActive(false);
        Time.timeScale = 0;
    }

    [ContextMenu("Respawn")]
    public void Respawn()
    {
        this.transform.position = new Vector3(respawnPoint.position.x, 7, respawnPoint.position.z);

        if (targetRotation == Quaternion.Euler(0, 90, 0))
        {

        targetRotation = Quaternion.Euler(0, 0, 0);
        }
        else if(targetRotation == Quaternion.Euler(0,0,0))
        {

        targetRotation = Quaternion.Euler(0, 90, 0);
        }

        playerAnimator.SetBool("Falling", false);
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.mass = 10;
        playerSpeed = 10;
        Debug.Log("Fall");
        gameover = false;
        run = true;
        UIManager.Instance.GameoverPanel.SetActive(false);
        UIManager.Instance.GameplayPanel.SetActive(true);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Cubes"))
        {
         
            StartCoroutine(ChangeMaterial(collision));
        }

        if (collision.gameObject.CompareTag("LastTile"))
        {
            Invoke("GameWon", 0.1f);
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
        if (collision.gameObject is not null)
        {
            // Get all Renderer components in the collided GameObject's children
            Renderer[] renderers = collision.gameObject.GetComponentsInChildren<Renderer>();

            // Loop through each Renderer and change its material to the brokenMaterial
            foreach (Renderer renderer in renderers)
            {
                if (renderer.gameObject.tag == "Tile")
                    renderer.material = brokenMaterial;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Cubes"))
        {
            Destroy(collision.gameObject);
            GameObject rb = Instantiate(brokenTile, collision.gameObject.transform.position + offset, Quaternion.identity);
            Destroy(rb, 2f);
            UIManager.Instance.distance++;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Gameover"))
        {
            UIManager.Instance.GameoverPanel.SetActive(true);
            UIManager.Instance.GameplayPanel.SetActive(false);
            gameover = true;
        }

        if (other.CompareTag("Collectable"))
        {
            Destroy(other.gameObject);
            onCollectables.Invoke();
        }

        if (other.CompareTag("Water"))
        {
            playerAnimator.SetBool("Falling", true);
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.mass = 0;
            playerSpeed = 0;
            Debug.Log("Fall");
            run = false;
            gameover = true;
            UIManager.Instance.GameoverPanel.SetActive(true);
            UIManager.Instance.GameplayPanel.SetActive(false);
        }
    }
}
