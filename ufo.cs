using UnityEngine;

public class ufo : MonoBehaviour
{

    public Transform lookAtObj, testObj;
    public Transform player;
    public GameObject laser;

    public float laserSpeed;

    GameObject currentLaser;

    public float timer;

    public float timerMax;

    // Update is called once per frame
    void Update()
    {

        if (this.transform.parent.transform.name[this.transform.parent.transform.name.Length - 1] == ')')
        {

            timer += Time.deltaTime;

            if (timer >= timerMax)
            {
                Destroy(currentLaser);
                currentLaser = Instantiate(laser, lookAtObj.transform.position, lookAtObj.rotation);
                currentLaser.GetComponent<Rigidbody>().linearVelocity = currentLaser.transform.TransformDirection(0, 0, laserSpeed);
                currentLaser.GetComponent<cannonball>().parent = this.transform.parent.gameObject;
                timer = 0;
            }

            lookAtObj.LookAt(player.position - new Vector3(0, 1f, 0));
        }

    }
}
