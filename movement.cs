using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class movement : MonoBehaviour
{

    public float startSpeed;

    public float speed;

    float timer;

    public Rigidbody rb;


    public float experience;

    public float levelUpThreshold;

    public Slider expSlider;

    public GameObject gameUI;


    public bool miniBalls;

    float timer2;

    public GameObject miniBall;

    public float expMod = 1;

    public float damageMod = 1;
    public bool lucky = false;

    public GameObject upgradeScreen;

    public int maxIndex;

    public bool dead = false;

    public GameObject hitDetection;

    public GameObject ps;

    public GameObject[] colliders;

    public AudioSource AS;

    bool soundplayed = false;

    public GameObject gameUIobj;

    public int upgradeCounter = 1;

    public bool generatingWorld;

    public GameObject winUI;

    public bool gainExperience;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        gainExperience = true;
        generatingWorld = true;

        maxIndex = 2;
        
        Time.timeScale = 0;

        speed = startSpeed;

        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!dead)
        {
            timer2 += Time.deltaTime;


            if(gainExperience)
            {
                experience += Time.deltaTime * expMod;
            }
            else
            {
                experience = 0;
            }

            if (timer2 > 3f && miniBalls)
            {
                Instantiate(miniBall, new Vector3(this.transform.position.x, -0.66f, this.transform.position.z), Quaternion.Euler(this.transform.eulerAngles + new Vector3(0, 90, 0)));
                timer2 = 0;
            }


            if (experience >= levelUpThreshold)
            {
                upgradeCounter++;
                upgrade();
            }


            if(upgradeCounter == 5)
            {
                maxIndex = 3;
            } else if(upgradeCounter == 10)
            {
                maxIndex = 4;
            } else if(upgradeCounter == 12)
            {
                maxIndex = 5;
            }

            expSlider.value = experience / levelUpThreshold;

            timer += Time.deltaTime;
            if (6 * Mathf.Log(timer / 2) > 0)
            {
                speed = (3 * Mathf.Log(timer)) + startSpeed;
            }

            rb.linearVelocity = transform.TransformDirection(new Vector3(speed, 0, 0));
        } if (dead)
        {
            gameUI.SetActive(false);
            rb.constraints = RigidbodyConstraints.None;
            rb.linearVelocity = new Vector3(0, -3, 0);

            for(int i = 0; i < colliders.Length; i++)
            {
                if(colliders[i].TryGetComponent<BoxCollider>(out BoxCollider bc))
                {
                    bc.enabled = false;
                } else if(colliders[i].TryGetComponent<CapsuleCollider>(out CapsuleCollider cc))
                {
                    cc.enabled = false;
                }
            }

        }

    }

    private void OnTriggerStay(Collider other)
    {

        if(other.tag == "win")
        {
            Time.timeScale = 0;
            winUI.SetActive(true);
            gameUI.SetActive(false);
            hitDetection.SetActive(true);
            GetComponentInChildren<Camera>().enabled = false;
            hitDetection.transform.GetComponentInChildren<Camera>().enabled = true;

        }

        if (other.tag == "obstacle")
        {
            if(other.TryGetComponent<spawnPos>(out spawnPos placeholder) && lucky)
            {
                if(Random.Range(0, 4) != 0)
                {
                    Debug.Log("lucky");
                    Destroy(other.gameObject);
                }
                else
                {
                    hitDetection.SetActive(true);
                    GetComponentInChildren<Camera>().enabled = false;
                    hitDetection.transform.GetComponentInChildren<Camera>().enabled = true;
                    dead = true;
                    ps.SetActive(true);
                    ps.GetComponent<ParticleSystem>().Play();
                    gameUIobj.SetActive(true);
                    if (!soundplayed)
                    {
                        soundplayed = true;
                        AS.pitch = Random.Range(0.8f, 1.2f);
                        AS.Play();
                    }
                    Debug.Log("Die");
                }
            }
            else
            {
                hitDetection.SetActive(true);
                GetComponentInChildren<Camera>().enabled = false;
                hitDetection.transform.GetComponentInChildren<Camera>().enabled = true;
                ps.SetActive(true);
                ps.GetComponent<ParticleSystem>().Play();
                dead = true;
                gameUIobj.SetActive(true);
                if (!soundplayed)
                {
                    soundplayed = true;
                    AS.pitch = Random.Range(0.8f, 1.2f);
                    AS.Play();
                }
                Debug.Log("Die");
            }
        }
    }

    public void upgrade()
    {
        gameUI.SetActive(false);
        upgradeScreen.SetActive(true);
        Time.timeScale = 0;
        experience = 0;
    }


    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void menu()
    {
        SceneManager.LoadScene("Menu");
    }
}
