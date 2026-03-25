
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager Instance { get; private set; }

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel, settingPanel, creditPanel, shopPanel, characterPanel, skyboxPanel, addCoinPanel, quitPanel, rewardPanel, layoutButtons;

    [Header("UI/Text")]
    [SerializeField] private TextMeshProUGUI levelNum;

    [Header("UI/Buttons")]
    [SerializeField] private Button mainMenuButton, shopButton, inventoryButton, rewardsButton, shopButton2;

    [Header("LevelData")]
    public static int savedLevelDifficulty = 6;
    public static int savedLevelNum = 1;
    public static bool tutorialInvoke;

    [Header("Audios")]
    public AudioSource buttonClickSound, characterSelectionClickSound;

    [SerializeField] private Camera mainCamera;
    [SerializeField] private int randomAdsNumber;
    public static int removeAds;

    private void Awake()
    {
        HandleInstance();
        removeAds = PlayerPrefs.GetInt("RemoveAds");
        randomAdsNumber = Random.Range(0, 3);
    }

    private void Start()
    {
        InitializeUI();
        InitializeLevelData();
        SetupMainMenu();
    }

    private void HandleInstance()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void InitializeUI()
    {
        mainMenuPanel.SetActive(true);
        layoutButtons.SetActive(true);
        SetPanelsInactive(settingPanel, rewardPanel, creditPanel, shopPanel, characterPanel, skyboxPanel, addCoinPanel, quitPanel);
    }

    private void InitializeLevelData()
    {
        tutorialInvoke = false;
        mainCamera.transform.position = new Vector3(-114.8f, 1.87f, -4.42f);

        if (CharacterSelectionSaveManager.instance.money < 20000)
        {
            CharacterSelectionSaveManager.instance.money += 50000;
            CharacterSelectionSaveManager.instance.Save();
        }
    }

    private void SetupMainMenu()
    {
       
        levelNum.text = savedLevelNum.ToString();
        
        mainMenuButton.interactable = false;
        AdjustButtonScales(mainMenuButton, inventoryButton, shopButton, rewardsButton, shopButton2);
        SetActiveButton(mainMenuButton);
        SelectAndScaleButton(mainMenuButton);

    }

    public void PlayButton()
    {

        SceneManager.LoadScene(1);
        buttonClickSound.Play();
    }

    public void TutorialButton()
    {
      

        SceneManager.LoadScene(1);
        savedLevelDifficulty = 6;
        savedLevelNum = 1;
        buttonClickSound.Play();
        tutorialInvoke = true;
    }

    public void SettingButton() => TogglePanel(settingPanel);

    public void CreditButton() => TogglePanel(creditPanel);

    public void Inventory()
    {
        TogglePanel(shopPanel);
        SetActiveButton(inventoryButton);
        ResetCameraPosition();
        SelectAndScaleButton(inventoryButton);
    }

    public void ShopButton()
    {
        TogglePanel(addCoinPanel);
        SetActiveButton(shopButton);
        ResetCameraPosition();
        SelectAndScaleButton(shopButton);

    } 
    public void ShopButton2()
    {
        TogglePanel(addCoinPanel);
        SetActiveButton(shopButton2);
        ResetCameraPosition();
        SelectAndScaleButton(shopButton2);

    }

    public void RewardsButton()
    {
        TogglePanel(rewardPanel);
        SetActiveButton(rewardsButton);
        ResetCameraPosition();
        SelectAndScaleButton(rewardsButton);

    }

    public void CharacterButton()
    {
        TogglePanel(characterPanel);
       
        mainCamera.transform.position = new Vector3(0f, 1.87f, -4.42f);
        mainCamera.transform.rotation = Quaternion.Euler(new Vector3(14.291f, 0, 0));
    }

    public void SkyboxButton() => TogglePanel(skyboxPanel);

    public void BackButton()
    {
        SetPanelsInactive(settingPanel, rewardPanel, creditPanel, shopPanel, characterPanel, skyboxPanel, addCoinPanel, quitPanel);
        layoutButtons.SetActive(true);
        mainMenuPanel.SetActive(true);
        buttonClickSound.Play();
 
        ResetCameraPosition();

        SetActiveButton(mainMenuButton);
        SelectAndScaleButton(mainMenuButton);
    }

    private void TogglePanel(GameObject panel)
    {
        SetPanelsInactive(mainMenuPanel, settingPanel, creditPanel, shopPanel, characterPanel, skyboxPanel, addCoinPanel, quitPanel);
        panel.SetActive(true);
        buttonClickSound.Play();
    }

    private void SetPanelsInactive(params GameObject[] panels)
    {
        foreach (var panel in panels)
        {
            panel.SetActive(false);
        }
    }

    private void SetActiveButton(Button activeButton)
    {
        ResetButtonInteractability();
        activeButton.interactable = false;
        AdjustButtonScales(mainMenuButton, inventoryButton, shopButton, rewardsButton, shopButton2);
    }

    private void ResetButtonInteractability()
    {
        mainMenuButton.interactable = true;
        shopButton.interactable = true;
        shopButton2.interactable = true;
        inventoryButton.interactable = true;
        rewardsButton.interactable = true;
    }

    private void ResetCameraPosition()
    {
        mainCamera.transform.position = new Vector3(-114.8f, 1.87f, -4.42f);
    }

    private void AdjustButtonScales(Button main, Button inventory, Button shop, Button rewards, Button shop2)
    {
        ScaleButton(main, 0.8f);
        ScaleButton(inventory, 0.8f);
        ScaleButton(shop, 0.8f);
        ScaleButton(rewards, 0.8f);
        ScaleButton(shop2, 0.8f);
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
        ScaleButton(button, 1.356067f);
    }


    public void QuitButton()
    {
        mainMenuPanel.SetActive(false);
        layoutButtons.SetActive(false);
        quitPanel.SetActive(true);
        mainCamera.transform.position = new Vector3(-114.8f, 1.87f, -4.42f);
        buttonClickSound.Play();
    }
    public void YesButton()
    {
        Application.Quit();
        buttonClickSound.Play();
    }
    public void NoButton()
    {
        mainMenuPanel.SetActive(true);
        layoutButtons.SetActive(true);
        quitPanel.SetActive(false);
        buttonClickSound.Play();

    }
}
