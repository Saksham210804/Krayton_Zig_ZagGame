using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;
using Photon.Realtime;
using System.Collections;
using UnityEngine.SceneManagement;

public class UIManagerMultiplayer : MonoBehaviourPunCallbacks
{
    public static UIManagerMultiplayer Instance;
    
  
    public GameObject GameplayPanel;
    public GameObject PausePanel;
    public GameObject winPanel;
    public GameObject gameOverPanel;
      private bool gameEnded = false;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
        Time.timeScale = 1.0f;
    }

    [PunRPC]
    public void PlayerDied(int playerId)
    {
        if (gameEnded) return;

        gameEnded = true;
      

        if (PhotonNetwork.LocalPlayer.ActorNumber == playerId)
        {
            // This player lost
            gameOverPanel.SetActive(true);
        }
        else
        {
            // This player won
            winPanel.SetActive(true);
        }
    }

   

   
   


    public void MainMenuButton()
    {
        Time.timeScale = 1.0f;

        SceneManager.LoadScene(0);

    }


}
