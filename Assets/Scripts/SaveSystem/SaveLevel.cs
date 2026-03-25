
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;

public static class SaveLevel
{
    public static void SaveLevelNumber()
    {
        BinaryFormatter binaryFormatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/level.txt";
        FileStream fileStream = new FileStream(path, FileMode.Create);

        LevelData levelData = new LevelData();
        binaryFormatter.Serialize(fileStream, levelData);
        fileStream.Close();
    }


    public static LevelData LoadLevel()
    {
        string path =  Application.persistentDataPath + "/level.txt";
        if(File.Exists(path))
        {
            BinaryFormatter binaryFormatter = new BinaryFormatter();
            FileStream fileStream = new FileStream(path, FileMode.Open);

            LevelData levelData = binaryFormatter.Deserialize(fileStream) as LevelData;
            fileStream.Close();

            return levelData;
        }
        else
        {
            Debug.Log("Save File not Found in " + path);
            return null;
        }
    }

    public static void ResetLevelNumber()
    {
        string path = Application.persistentDataPath + "/level.txt";
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("Level data deleted.");
        }
        else
        {
            Debug.LogWarning("Level data file not found.");
        }
    }
}
