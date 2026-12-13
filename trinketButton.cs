using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class trinketButton : MonoBehaviour
{

    public GameObject parentObj, gameUi;

    public int id;
    public TextMeshProUGUI title, description;
    public UnityEngine.UI.Image icon;

    public shooting shoot;

    public movement manager;

    public MeshRenderer water;

    public Material purpWat;

    public GameObject proxy;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartPerk()
    {
        switch(id)
        {
            case 0:
                proxy.SetActive(true);
                break;
            case 1:
                break;
            case 2:
                manager.lucky = true;
                break;
            case 3:
                manager.miniBalls = true;
                break;
            case 4:
                manager.expMod = 1.25f;
                water.material = purpWat;
                break;
            case 5:
                shoot.piercing = true;
                break;
        }
        Time.timeScale = 1;
        gameUi.SetActive(true);
        parentObj.SetActive(false);

    }
}
