using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class spawner : MonoBehaviour
{

    int index = 0;

    public List<GameObject> obstacles;

    public GameObject maxSpawnPos;

    GameObject obstacle;

    public int maxIndex;

    public movement movement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxIndex = movement.maxIndex;

        index = Random.Range(0, maxIndex + 1);

        obstacle = Instantiate(obstacles[index], this.transform.position, this.transform.rotation);

        obstacle.transform.position = this.transform.position + (Random.Range(0, 1f) * new Vector3(maxSpawnPos.transform.position.x - this.transform.position.x, 0, maxSpawnPos.transform.position.z - this.transform.position.z));

        if (index == 0)
        {
            obstacle.transform.localScale *= Random.Range(.8f, 1.2f);
            obstacle.transform.eulerAngles = new Vector3(obstacle.transform.eulerAngles.x, Random.Range(0, 360), obstacle.transform.eulerAngles.z);
        } else if(index == 1 || index == 4)
        {
            obstacle.transform.position = this.transform.position;
            obstacle.GetComponent<shark>().targetObj = maxSpawnPos;
            obstacle.GetComponent<shark>().spawnObj = this.gameObject;
        } else if(index == 3)
        {
            obstacle.transform.eulerAngles = new Vector3(0, Random.Range(0f, 360f), 0);
        } else if(index == 5)
        {
            obstacle.transform.position = (maxSpawnPos.transform.position + this.transform.position) / 2;
            movement.generatingWorld = false;
        }


    }
}
