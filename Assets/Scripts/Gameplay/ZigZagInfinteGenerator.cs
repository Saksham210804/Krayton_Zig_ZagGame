using System.Collections;
using UnityEngine;

public class ZigZagInfinteGenerator : MonoBehaviour
{


    public GameObject[] platform;
    public Transform player;
    public Transform lastplatform;
    public int tileTypeNumber = 1;
    public int tileLength = 10;
    Vector3 lasPos;
    Vector3 newPos;
    public float Max_Spawn_Distance = 200f;

    public bool stop;

    private void Start()
    {
        
           lasPos = lastplatform.position;

        StartCoroutine(GenerateTile());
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

  
    IEnumerator GenerateTile()
    {
        while (!stop)
        {
           /* if (Vector3.Distance(player.position, newPos) < Max_Spawn_Distance)
            {*/
                GeneratePos();
                Instantiate(platform[tileTypeNumber], newPos, Quaternion.identity);
                lasPos = newPos;
            /*}*/

            // Always yield to avoid infinite tight loop
            yield return new WaitForSeconds(0.1f);
        }
    }

}

