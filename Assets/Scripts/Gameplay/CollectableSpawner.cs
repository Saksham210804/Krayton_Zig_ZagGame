using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectableSpawner : MonoBehaviour
{
    [SerializeField] GameObject collectable;
    [SerializeField] int minRandomNum = 0;
    [SerializeField] int maxRandomNum = 5;
    [SerializeField] int spawnNum = 4;
    int randomNum;
    void Start()
    {
        randomNum = Random.Range(minRandomNum, maxRandomNum);
        if(randomNum == spawnNum)
            collectable.SetActive(true);
        else
            collectable.SetActive(false);

    }
 

}
