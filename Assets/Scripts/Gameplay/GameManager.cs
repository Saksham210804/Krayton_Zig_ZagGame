using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public ZigZagInfinteGenerator InfiniteLevelGenerator;
    public ZigzagLevelBasedGenerator LevelBasedGenerator;
    void Start()
    {
        if(SceneManager.GetActiveScene().name == "Multiplayer")
        {
            InfiniteLevelGenerator.enabled = true;
            LevelBasedGenerator.enabled = false;
        }
        else
        {
            InfiniteLevelGenerator.enabled = MainMenu.instance.infiniteScriptEnabled;
            LevelBasedGenerator.enabled = MainMenu.instance.levelBasedScriptEnabled;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
