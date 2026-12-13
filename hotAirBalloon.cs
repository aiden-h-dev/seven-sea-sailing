using UnityEngine;

public class hotAirBalloon : MonoBehaviour
{

    float timer;

    public GameObject nuke;

    GameObject currentNuke;

    int count;

    public float nukeFrequency;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        timer += Time.deltaTime;

        this.transform.localEulerAngles = new Vector3(2 * Mathf.Sin(timer), 90, 2 * Mathf.Cos(timer));

        if(timer >= nukeFrequency * count)
        {
            currentNuke = Instantiate(nuke, this.transform.position + new Vector3(0, 6, 0), Quaternion.identity);
            count++;
        }
    }
}
