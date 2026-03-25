using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DailyRewards : MonoBehaviour
{
    [SerializeField] int lastDate;
    [SerializeField] int day1;
    [SerializeField] int day2;
    [SerializeField] int day3;
    [SerializeField] int day4;
    [SerializeField] int day5;
    [SerializeField] int day6;
    [SerializeField] int day7;
    
    [Header("Day1")]
    [SerializeField] private GameObject off_1, active_1, checkIn_1;
    [Header("Day2")]
    [SerializeField] private GameObject off_2, active_2, checkIn_2;
    [Header("Day3")]
    [SerializeField] private GameObject off_3, active_3, checkIn_3;
    [Header("Day4")]
    [SerializeField] private GameObject off_4, active_4, checkIn_4;
    [Header("Day5")]
    [SerializeField] private GameObject off_5, active_5, checkIn_5;
    [Header("Day6")]
    [SerializeField] private GameObject off_6, active_6, checkIn_6;
    [Header("Day7")]
    [SerializeField] private GameObject off_7, active_7, checkIn_7;



 //   [SerializeField] private ShopScript shopScript;
    [SerializeField] private GameObject rewards;
    [SerializeField] private GameObject coinRewardsImage;



    private void Awake()
    {
        PlayerPrefs.DeleteKey("day1");
        PlayerPrefs.DeleteKey("day2");
        PlayerPrefs.DeleteKey("day3");
        PlayerPrefs.DeleteKey("day4");
        PlayerPrefs.DeleteKey("day5");
        PlayerPrefs.DeleteKey("day6");
        PlayerPrefs.DeleteKey("day7");
        PlayerPrefs.DeleteKey("lastDate");
    }
    private void Start()
    {
        day1 = PlayerPrefs.GetInt("day1");
        day2 = PlayerPrefs.GetInt("day2");
        day3 = PlayerPrefs.GetInt("day3");
        day4 = PlayerPrefs.GetInt("day4");
        day5 = PlayerPrefs.GetInt("day5");
        day6 = PlayerPrefs.GetInt("day6");
        day7 = PlayerPrefs.GetInt("day7");
        lastDate = PlayerPrefs.GetInt("lastDate");

        rewards.SetActive(false);

        if (lastDate != System.DateTime.Now.Day)
        {
            if(day1 == 0)
            {
                day1 = 1;
            }
            else if(day2 == 0)
            {
                day2 = 1;
            }
            else if (day3 == 0)
            {
                day3 = 1;
            }
            else if (day4 == 0)
            {
                day4 = 1;
            }
            else if (day5 == 0)
            {
                day5 = 1;
            }
            else if (day6 == 0)
            {
                day6 = 1;
            }
            else if (day7 == 0)
            {
                day7 = 1;
            }

        }
        Reward();
     

    }
   
    public void Reward()
    {
        if(day1 == 0)
        {
            off_1.SetActive(true);
            active_1.SetActive(false);
            checkIn_1.SetActive(false);


        }
        if (day1 == 1)
        {
            active_1.SetActive(true);
            off_1.SetActive(false);
            checkIn_1.SetActive(false);
        }
        if (day1 == 2)
        {
            checkIn_1.SetActive(true);
            off_1.SetActive(true);
            active_1.SetActive(false);
        }

        if (day2 == 0)
        {
            off_2.SetActive(true);
            checkIn_2.SetActive(false);
            active_2.SetActive(false);
        }
        if (day2 == 1)
        {
            active_2.SetActive(true);
            checkIn_2.SetActive(false);
            off_2.SetActive(false);
        }
        if (day2 == 2)
        {
            checkIn_2.SetActive(true);
            off_2.SetActive(true);
            active_2.SetActive(false);
        }


        if (day3 == 0)
        {
            off_3.SetActive(true);
            active_3.SetActive(false);
            checkIn_3.SetActive(false);
        }
        if (day3 == 1)
        {
            active_3.SetActive(true);
            off_3.SetActive(false);
            checkIn_3.SetActive(false);

        }
      if (day3 == 2)
        {
           
            checkIn_3.SetActive(true);
            off_3.SetActive(true);
            active_3.SetActive(false);
        }


        if (day4 == 0)
        {
            off_4.SetActive(true);
            active_4.SetActive(false);
            checkIn_4.SetActive(false);
        }
        if (day4 == 1)
        {
            active_4.SetActive(true);
            off_4.SetActive(false);
            checkIn_4.SetActive(false);
        }
        if (day4 == 2)
        {
            checkIn_4.SetActive(true);
            off_4.SetActive(true);
            active_4.SetActive(false);

        }


        if (day5 == 0)
        {
            off_5.SetActive(true);
            active_5.SetActive(false);
            checkIn_5.SetActive(false);
        }
        if (day5 == 1)
        {
            active_5.SetActive(true);
            off_5.SetActive(false);
            checkIn_5.SetActive(false);
        }
        if (day5 == 2)
        {
            checkIn_5.SetActive(true);
            off_5.SetActive(true);
            active_5.SetActive(false);
        }


        if (day6 == 0)
        {
            off_6.SetActive(true);
            checkIn_6.SetActive(false);
            active_6.SetActive(false);

        }
        if (day6 == 1)
        {
            active_6.SetActive(true);
            checkIn_6.SetActive(false);
            off_6.SetActive(false);

        }
        if (day6 == 2)
        {
            checkIn_6.SetActive(true);
            active_6.SetActive(false);
            off_6.SetActive(true);

        }


        if (day7 == 0)
        {
            off_7.SetActive(true);
            active_7.SetActive(false);
            checkIn_7.SetActive(false);
        }
        if (day7 == 1)
        {
            active_7.SetActive(true);
            off_7.SetActive(false);
            checkIn_7.SetActive(false);
        }
        if (day7 == 2)
        {
            checkIn_7.SetActive(true);
            off_7.SetActive(true);
            active_7.SetActive(false);
        }







    }

    public void GetReward_1()
    {
        lastDate = System.DateTime.Now.Day;
        PlayerPrefs.SetInt("lastDate", lastDate);
        Debug.Log("Reward 1");

        day1 = 2;
        PlayerPrefs.SetInt("day1", 2);

        Reward();
    }


    public void GetReward_2()
    {
        lastDate = System.DateTime.Now.Day;
        PlayerPrefs.SetInt("lastDate", lastDate);
        Debug.Log("Reward 2");

        day2 = 2;
        PlayerPrefs.SetInt("day2", 2);

        Reward();
    }

    public void GetReward_3()
    {
        lastDate = System.DateTime.Now.Day;
        PlayerPrefs.SetInt("lastDate", lastDate);
        Debug.Log("Reward 3");

        day3 = 2;
        PlayerPrefs.SetInt("day3", 2);

        Reward();
    }
    public void GetReward_4()
    {
        lastDate = System.DateTime.Now.Day;
        PlayerPrefs.SetInt("lastDate", lastDate);
        Debug.Log("Reward 4");

        day4 = 2;
        PlayerPrefs.SetInt("day4", 2);

        Reward();
    }
    public void GetReward_5()
    {
        lastDate = System.DateTime.Now.Day;
        PlayerPrefs.SetInt("lastDate", lastDate);
        Debug.Log("Reward 5");

        day5 = 2;
        PlayerPrefs.SetInt("day5", 2);

        Reward();
    }
    public void GetReward_6()
    {
        lastDate = System.DateTime.Now.Day;
        PlayerPrefs.SetInt("lastDate", lastDate);
        Debug.Log("Reward 6");

        day6 = 2;
        PlayerPrefs.SetInt("day6", 2);

        Reward();
    }
    public void GetReward_7()
    {
        lastDate = System.DateTime.Now.Day;
        PlayerPrefs.SetInt("lastDate", lastDate);
        Debug.Log("Reward 7");

        day7 = 2;
        PlayerPrefs.SetInt("day7", 2);

        Reward();
        PlayerPrefs.DeleteKey("day1");
        PlayerPrefs.DeleteKey("day2");
        PlayerPrefs.DeleteKey("day3");
        PlayerPrefs.DeleteKey("day4");
        PlayerPrefs.DeleteKey("day5");
        PlayerPrefs.DeleteKey("day6");
        PlayerPrefs.DeleteKey("day7");
        PlayerPrefs.DeleteKey("lastDate");
    }
    public void AddRewards(int coins)
    {
       
       rewards.SetActive(true);
       
     //  CharacterSelectionSaveManager.instance.money += coins;
       
    //    StartCoroutine(shopScript.startCoinShakeEffect(CharacterSelectionSaveManager.instance.money - coins, CharacterSelectionSaveManager.instance.money, .5f, shopScript.moneyTxt));
     
        Invoke("DestroyReward", 3f);
   //     CharacterSelectionSaveManager.instance.Save();

    }

    public void AddImage(Sprite sprite)
    {
        rewards.GetComponent<Image>().sprite = sprite;
        rewards.GetComponent<Image>().SetNativeSize();


    }
    public void AddCoinImage(Sprite sprite)
    {
        coinRewardsImage.GetComponent<Image>().sprite = sprite;
        coinRewardsImage.GetComponent<Image>().SetNativeSize();
    }


    public void AddGemRewards(int gems)
    {
       
        rewards.SetActive(true);
      
     //   CharacterSelectionSaveManager.instance.gems += gems;
    //    CharacterSelectionSaveManager.instance.Save();
        Invoke("DestroyReward", 3f);

    }
    void DestroyReward()
    {
        rewards.SetActive(false);
    }
  

}
