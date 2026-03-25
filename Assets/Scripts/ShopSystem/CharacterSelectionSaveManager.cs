using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class CharacterSelectionSaveManager : MonoBehaviour
{
    public static CharacterSelectionSaveManager instance { get; private set; }

    //What we want to save
    public int currentCharacter;
    public int money;

    public bool[] characterUnlocked = new bool[19] { true, false ,false,false,false, false, false, false, false,
        false ,false,false,false, false, false, false, false,false,false };


    public int gems;

    private void Awake()
    {
        if (instance != null && instance != this)
            Destroy(gameObject);
        else
            instance = this;

        DontDestroyOnLoad(gameObject);
        Load();
        
    }

    public void Load()
    {
        if (File.Exists(Application.persistentDataPath + "/playerInfo.dat"))
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Open(Application.persistentDataPath + "/playerInfo.dat", FileMode.Open);
            PlayerData_Storage data = (PlayerData_Storage)bf.Deserialize(file);

            money = data.money;
            currentCharacter = data.currentCharacter;
            characterUnlocked = data.characterUnlocked;

          
           

            gems = data.gems;

            if(data.characterUnlocked == null)
            {
                characterUnlocked = new bool[19] { true, false ,false,false,false, false, false, false, false,
        false ,false,false,false, false, false, false, false,false,false };
            }

        

            file.Close();
        }
    }

    public void Save()
    {
        BinaryFormatter bf = new BinaryFormatter();
        FileStream file = File.Create(Application.persistentDataPath + "/playerInfo.dat");
        PlayerData_Storage data = new PlayerData_Storage();

        data.money = money;
        data.currentCharacter = currentCharacter;
        data.characterUnlocked = characterUnlocked;

      
      
        data.gems = gems;
        bf.Serialize(file, data);
        file.Close();
    }
    //public void ResetLevelNumber()
    //{
    //    string path = Application.persistentDataPath + "/playerInfo.dat";
    //    if (File.Exists(path))
    //    {
    //        File.Delete(path);
    //        Debug.Log("Level data deleted.");
    //    }
    //    else
    //    {
    //        Debug.LogWarning("Level data file not found.");
    //    }
    //}
}

[Serializable]
class PlayerData_Storage
{
    public int currentCharacter;
    public int money;
    public bool[] characterUnlocked;

  

    public int gems;
}





















