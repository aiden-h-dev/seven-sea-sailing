using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class shooting : MonoBehaviour
{

    public GameObject mousePos;

    Vector3 directionVector;

    public float shootSpeed;

    public GameObject cannonball;

    GameObject currentCannonball;

    public movement movement;

    float timer;

    public float shootThreshold;

    public Slider timerUI;

    public bool piercing;

    public float speedIncrease = 1;

    AudioSource AS;

    public bool laser = false;

    public GameObject laserObj;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AS = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

        timerUI.value = timer / shootThreshold;

        timer += Time.deltaTime * speedIncrease;

        directionVector = mousePos.transform.position - this.transform.position;

        if(laser)
        {
            laserObj.SetActive(true);
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Mouse1) && timer >= shootThreshold)
            {
                timer = 0;
                AS.pitch = Random.Range(0.8f, 1.2f);
                AS.Play();
                currentCannonball = Instantiate(cannonball, this.transform.position, Quaternion.identity);
                currentCannonball.GetComponent<cannonball>().piercing = piercing;
                currentCannonball.GetComponent<Rigidbody>().linearVelocity = (directionVector * shootSpeed) + movement.rb.linearVelocity;
            }
        }





    }
}
