using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class upgrade : MonoBehaviour
{

    public TextMeshProUGUI counterTXT;
    public int counter = 0;

    public shooting manager;

    public GameObject parent;

    public movement movement;

    public GameObject gameUI;

    public GameObject crankIt;

    public Color colour;

    public Sprite crankItImage;

    public string altTitle, altDesc;

    public TextMeshProUGUI title, description;

    public UnityEngine.UI.Image icon;
    // Update is called once per frame
    void Update()
    {


        if(counter >= 9)
        {
            icon.sprite = crankItImage;
            title.text = altTitle;
            description.text = altDesc;
            crankIt.SetActive(true);
            this.GetComponent<UnityEngine.UI.Image>().color = colour;
        }

        counterTXT.text = "LV " + (int)(counter + 1) + "/10";
    }

    public void BallFaster()
    {

        if(counter >= 9)
        {
            movement.gainExperience = false;
            manager.laser = true;
        }
        else
        {
            manager.speedIncrease += 0.15f;
            counter++;
        }

        ResetGame();
    }

    public void FasterBall()
    {

        if(counter >= 9)
        {
            movement.gainExperience = false;
            manager.shootSpeed = 100f;
        }
        else
        {
            manager.shootSpeed *= 1.1f;
            counter++;
        }

        ResetGame();
    } 

    public void DamageBall()
    {

        if(counter >= 9)
        {
            movement.gainExperience = false;
            movement.damageMod = 9999f;
            manager.piercing = true;
        }
        else
        {
            movement.damageMod += 0.2f;
            counter++;
        }

        ResetGame();
    }

    private void ResetGame()
    {
        parent.SetActive(false);
        Time.timeScale = 1.0f;
        gameUI.SetActive(true);
    }
}
