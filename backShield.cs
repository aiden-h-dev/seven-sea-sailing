using UnityEngine;

public class backShield : MonoBehaviour
{

    public GameObject player;

    // Update is called once per frame
    void Update()
    {
        this.transform.position = player.transform.position;
        this.transform.eulerAngles = player.transform.eulerAngles;
    }
}
