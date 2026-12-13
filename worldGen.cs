using NUnit.Framework;
using System.Collections.Generic;
using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEngine;

public class worldGen : MonoBehaviour
{


    public float insanity = 0.3f;
    public List<GameObject> paths; // 0 is straight, 1 is left and 2 is right

    public GameObject currentPath;

    public GameObject player;

    GameObject newPath;
    public int bendLevel = 0; //-2 is -90 degrees, -1 is -45 degrees, 0 is straight, 1 is 45 degrees, 2 is 90 degrees

    private void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            int pathVal = Random.Range(0, 3);
            while (((bendLevel == 2 && pathVal == 2) || (bendLevel == -2 && pathVal == 1)))
            {
                pathVal = Random.Range(0, 3);
                if (pathVal == 2)
                {
                    bendLevel++;
                }
                else if (pathVal == 1)
                {
                    bendLevel--;
                }

                newPath = Instantiate(paths[pathVal], currentPath.GetComponentInChildren<spawnPos>().gameObject.transform.position, currentPath.GetComponentInChildren<spawnPos>().gameObject.transform.rotation);

                currentPath = newPath;
            }
        }
    }


    // Update is called once per frame
    void Update()
    {
        if(player.GetComponent<movement>().generatingWorld)
        {
            if (Vector3.Distance(player.transform.position, currentPath.transform.position) < 100f)
            {
                int pathVal = Random.Range(0, 3);
                if (!((bendLevel == 2 && pathVal == 2) || (bendLevel == -2 && pathVal == 1)))
                {
                    if (pathVal == 2)
                    {
                        bendLevel++;
                    }
                    else if (pathVal == 1)
                    {
                        bendLevel--;
                    }

                    newPath = Instantiate(paths[pathVal], currentPath.GetComponentInChildren<spawnPos>().gameObject.transform.position, currentPath.GetComponentInChildren<spawnPos>().gameObject.transform.rotation);

                    currentPath = newPath;
                }
            }
        }
    }
}
