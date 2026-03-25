using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    public GameObject GameplayPanel;
    public GameObject PausePanel;
    public GameObject WonPanel;
    public GameObject GameoverPanel;
    public TextMeshProUGUI distanceText;
    public TextMeshProUGUI gemsText;
    public float distance;
    public float distanceHighscore;
   
    public int collectables {get;private set;}
    [SerializeField] TextMeshProUGUI levelNumText;
    [SerializeField] TextMeshProUGUI highscoreText;
    [SerializeField] PlayerMovement playerMovement;
    private void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
        Time.timeScale = 1.0f;
        distanceText.text = "Distance : " + (int)distance;
        gemsText.text = "Gems : " + collectables;
        if(MainMenu.instance.levelBasedScriptEnabled == true )
        {
            levelNumText.gameObject.SetActive(true);
            distanceText.gameObject.SetActive(false);
            levelNumText.text = "Level : " + MainMenu.levelNum;
        }
        distanceHighscore = PlayerPrefs.GetFloat("Distance",0);
        highscoreText.text = "Highscore : " + (int)distanceHighscore;
    }
    private void Update()
    {
        if (PlayerMovement.gameover) return;
        if (!PlayerMovement.run) return;
     
        distanceText.text = "Distance : " + (int)distance;
        gemsText.text = "Gems : " + collectables;
        if (distance > distanceHighscore)
        {
            PlayerPrefs.SetFloat("Distance", distance);
            distanceHighscore = PlayerPrefs.GetFloat("Distance", 0);

            highscoreText.text = "Highscore : " + (int)distanceHighscore;

        }
    }

    public void AddCollectables()
    {
        collectables++;
        Debug.Log(collectables);
    }
    public void PauseButton()
    {
        Time.timeScale = 0f;

    }
    public void ResumeButton()
    {
        Time.timeScale = 1.0f;
    }
    public void MainMenuButton()
    {
        Time.timeScale = 1.0f;

        SceneManager.LoadScene(0);
        SaveLevel.SaveLevelNumber();
    }
    public void RestartButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        SaveLevel.SaveLevelNumber();
    }
    public void NextLevelButton()
    {
       
            MainMenu.levelNum ++;
            SceneManager.LoadScene(1);
            Time.timeScale = 1f;
        SaveLevel.SaveLevelNumber();

    }

    public void RunButton()
    {
      
        PlayerMovement.run = true;
       playerMovement.targetRotation = Quaternion.Euler(0, 0, 0);
    }

}
