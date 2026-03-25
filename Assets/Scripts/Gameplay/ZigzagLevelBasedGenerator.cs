using System.Collections.Generic;
using UnityEngine;

public class ZigzagLevelBasedGenerator : MonoBehaviour
{
    public GameObject platform;
    public GameObject lastPlatform;

    public Transform lastplatform;
    Vector3 lasPos;
    Vector3 newPos;
    public int tileLength;
    public int num;
    public bool stop;
    public List<GameObject> list;

    private void Start()
    {
        num += MainMenu.levelNum * 2;
        lasPos = lastplatform.position;
        GeneratePlatforms(num); // Adjust the number of platforms you want to generate
        Debug.Log(num);
    }

    void GeneratePos()
    {
        newPos = lasPos;

        int rand = Random.Range(0, 2);
        if (rand > 0)
        {
            newPos.x += tileLength;
        }
        else
        {
            newPos.z += tileLength;
        }
    }

    void GeneratePlatforms(int numPlatforms)
    {
        for (int i = 0; i < numPlatforms; i++)
        {
            GeneratePos();
            GameObject tile = Instantiate(platform, newPos, Quaternion.identity);
            list.Add(tile);
            lasPos = newPos;
        }

        if (list.Count > 0)
        {
            GameObject lastTile = list[list.Count - 1];
            Instantiate(lastPlatform, lastTile.transform.position, Quaternion.identity);
            lastTile.gameObject.tag = "LastTile";

            Debug.Log("Last tile name: " + lastTile.name);
        }
    }
}
