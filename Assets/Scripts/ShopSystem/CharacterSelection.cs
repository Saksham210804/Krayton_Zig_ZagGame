
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class CharacterSelection : MonoBehaviour
{
    [Header("Character")]   
    [Header("Play/Buy Buttons")]
    [SerializeField] private Button select;
    [SerializeField] private Button selected;
    [SerializeField] private Button buy;
    [SerializeField] private Button buy2;
    [SerializeField] private Text priceText;
    [SerializeField] private Text priceTextGems;
    

    [Header("Character Attributes")]
    [SerializeField] private int[] characterPrices;
    [SerializeField] private int[] characterGemsPrices;
    private int currentCharacter;


    [SerializeField] private ShopScript shopScript;




    //[Header("Sound")]
    //[SerializeField] private AudioClip purchase;
    //private AudioSource source;

    private void Start()
    {
        currentCharacter = CharacterSelectionSaveManager.instance.currentCharacter;
    
        SelectCharacter(currentCharacter);
    
    }
    private void SelectCharacter(int index)
    {
       // previousButton.interactable = (index != 0);
       // nextButton.interactable = (index != transform.childCount-1);

        for (int i = 0;i < transform.childCount;i++)
        {
            transform.GetChild(i).gameObject.SetActive(i == index);
        }
        UpdateUI();
    }
  
    private void Update()
    {
        //Check if we have enough money
        if (buy.gameObject.activeInHierarchy)
            buy.interactable = (CharacterSelectionSaveManager.instance.money >= characterPrices[currentCharacter]);

       
     //   if (buy2.gameObject.activeInHierarchy)
      //      buy2.interactable = (CharacterSelectionSaveManager.instance.gems >= characterGemsPrices[currentCharacter]);



        buy2.gameObject.SetActive(false);

    }
    private void UpdateUI()
    {
        //If current car unlocked show the play button
        if (CharacterSelectionSaveManager.instance.characterUnlocked[currentCharacter])
        {
            select.gameObject.SetActive(true);
            buy.gameObject.SetActive(false);
            buy2.gameObject.SetActive(false);
        }
        //If not show the buy button and set the price
        else
        {
            select.gameObject.SetActive(false);
            selected.gameObject.SetActive(false);
            buy.gameObject.SetActive(true);
            buy2.gameObject.SetActive(true);
            priceText.text = characterPrices[currentCharacter] + "$";
            priceTextGems.text = characterGemsPrices[currentCharacter] + "$";
          


        }
    }
   
    public void ChangeCharacter(int change)
    {
        currentCharacter += change;
        if(currentCharacter > transform.childCount -1)
        {
            currentCharacter = 0;
        }
        else if(currentCharacter < 0)
        {
            currentCharacter = transform.childCount - 1;
        }
      

        SelectCharacter(currentCharacter);
        SelectedUpdateUI();
     

    }

    
    public void BuyCharacter()
    {
        CharacterSelectionSaveManager.instance.money -= characterPrices[currentCharacter];
        CharacterSelectionSaveManager.instance.characterUnlocked[currentCharacter] = true;
        CharacterSelectionSaveManager.instance.currentCharacter = currentCharacter;
        CharacterSelectionSaveManager.instance.Save();
        StartCoroutine(shopScript.startCoinShakeEffect(CharacterSelectionSaveManager.instance.money + characterPrices[currentCharacter], CharacterSelectionSaveManager.instance.money, .5f, shopScript.moneyTxt));

        UpdateUI();
        SelectedUpdateUI();
    }
    public void BuyCharacterWithGems()
    {
        CharacterSelectionSaveManager.instance.gems -= characterGemsPrices[currentCharacter];
        CharacterSelectionSaveManager.instance.characterUnlocked[currentCharacter] = true;
        CharacterSelectionSaveManager.instance.currentCharacter = currentCharacter;
        CharacterSelectionSaveManager.instance.Save();
        StartCoroutine(shopScript.startCoinShakeEffect(CharacterSelectionSaveManager.instance.gems + characterGemsPrices[currentCharacter], CharacterSelectionSaveManager.instance.gems, .5f, shopScript.gemText));

        UpdateUI();
        SelectedUpdateUI();
    }

    
   
    public void SelectCharactertButton()
    { 

        CharacterSelectionSaveManager.instance.currentCharacter = currentCharacter;
        
        CharacterSelectionSaveManager.instance.Save();
     
        
        SelectedUpdateUI();
    }
   
    private void SelectedUpdateUI()
    {
        //If current car unlocked show the play button
        if (CharacterSelectionSaveManager.instance.characterUnlocked[currentCharacter])
        {
           if (CharacterSelectionSaveManager.instance.currentCharacter == currentCharacter)
            {
                selected.gameObject.SetActive(true);
                select.gameObject.SetActive(false);
               
            }
            else
            {
                selected.gameObject.SetActive(false);
                select.gameObject.SetActive(true);
            }
           
        }
       
    }
   


}
