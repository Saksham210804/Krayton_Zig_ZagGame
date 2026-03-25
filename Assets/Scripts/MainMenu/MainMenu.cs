using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public static MainMenu instance { get; private set; }
    public static int levelNum = 1;

    public bool infiniteScriptEnabled;
    public bool levelBasedScriptEnabled;
    [SerializeField] GameObject brokenTileStay;
    [SerializeField] GameObject brokenTileMove;
    [Header("UI/Buttons")]
    [SerializeField] private Button mainMenuButton, shopButton, inventoryButton, rewardsButton, shopButton2;
    private PlayerData playerData;
    [SerializeField] float minSizeofButton  = 0.8f;
    [SerializeField] float maxSizeofButton = 1.35f;
    void Start()
    {
        if (instance == null) instance = this;
        int num = Random.Range(1, 3);
        brokenTileStay.SetActive(num == 1 ? true : false);
        brokenTileMove.SetActive(num == 2 ? true : false);
        Debug.Log(num);
        LoadLevelButton();
        playerData = SaveManager.Instance.LoadData();
        if (playerData == null)
        {
            playerData = new PlayerData(100); // Starting money
        }
        Debug.Log(playerData.money);
      
        Physics.gravity = new Vector3(0, -9.81f, 0);

        SetupMainMenu();
    }
 

    private void SetupMainMenu()
    {
  
        mainMenuButton.interactable = false;
        AdjustButtonScales(mainMenuButton, inventoryButton, shopButton, rewardsButton, shopButton2, minSizeofButton);
        SetActiveButton(mainMenuButton);
        SelectAndScaleButton(mainMenuButton);

    }
    private void SetActiveButton(Button activeButton)
    {
        ResetButtonInteractability();
        activeButton.interactable = false;
        AdjustButtonScales(mainMenuButton, inventoryButton, shopButton, rewardsButton, shopButton2,minSizeofButton);
    }

    private void ResetButtonInteractability()
    {
        mainMenuButton.interactable = true;
        shopButton.interactable = true;
        shopButton2.interactable = true;
        inventoryButton.interactable = true;
        rewardsButton.interactable = true;
    }

    private void AdjustButtonScales(Button main, Button inventory, Button shop, Button rewards, Button shop2,float size)
    {
        ScaleButton(main, size);
        ScaleButton(inventory, size);
        ScaleButton(shop, size);
        ScaleButton(rewards, size);
        ScaleButton(shop2, size);
    }

    private void ScaleButton(Button button, float scale)
    {
        var audioSourceTransform = button.GetComponentInChildren<AudioSource>().transform;
        audioSourceTransform.localScale = new Vector3(scale, scale, scale);
        audioSourceTransform.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 52, 0);
    }

    private void SelectAndScaleButton(Button button)
    {
        button.Select();
        ScaleButton(button, maxSizeofButton);
    }
    public void Inventory()
    {
    
        SetActiveButton(inventoryButton);

        SelectAndScaleButton(inventoryButton);
    }

    public void ShopButton()
    {
       
        SetActiveButton(shopButton);

        SelectAndScaleButton(shopButton);

    }
    public void ShopButton2()
    {
       
        SetActiveButton(shopButton2);
   
        SelectAndScaleButton(shopButton2);

    }

    public void RewardsButton()
    {
      
        SetActiveButton(rewardsButton);
      
        SelectAndScaleButton(rewardsButton);

    }
    public void MainMenuButton()
    {

        SetActiveButton(mainMenuButton);
        SelectAndScaleButton(mainMenuButton);
    }
    public void BackButton()
    {

        SetActiveButton(mainMenuButton);
        SelectAndScaleButton(mainMenuButton);
    }

    public void SaveGame()
    {
        SaveManager.Instance.SaveData(playerData);
    }

    public void AddMoney(int amount)
    {
        playerData.money += amount;
        SaveGame(); // Save after updating money
    }

    public int GetMoney()
    {
        return playerData.money;
    }
    public void LoadLevelButton()
    {
        LevelData levelData = SaveLevel.LoadLevel();
        if (levelData != null)
        {
            levelNum = levelData.levelNum;
            // Save the loaded level number
            SaveLevel.SaveLevelNumber();
        }
    }

    public void InfiniteLevelButton()
    {
        levelBasedScriptEnabled = false;
        infiniteScriptEnabled = true;
        SceneManager.LoadScene(1);
    }

    public void LevelBasedButton()
    {
        levelBasedScriptEnabled = true;
        infiniteScriptEnabled = false;
        SceneManager.LoadScene(1);
    }

    public void MultiplayerLobbyButton()
    {
        SceneManager.LoadScene(2);
    }

    public void QuitButton()
    {
        Application.Quit();
    }

   
}
