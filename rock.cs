using UnityEngine;

public class rock : MonoBehaviour
{

    float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        this.transform.eulerAngles = new Vector3(Mathf.Cos(timer) * 5, this.transform.eulerAngles.y, Mathf.Sin(timer) * 5);
    }
}
