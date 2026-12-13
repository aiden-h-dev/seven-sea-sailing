using Unity.VisualScripting;
using UnityEngine;

public class shark : MonoBehaviour
{

    public GameObject targetObj, spawnObj;

    Vector3 startPos, targetPos;

    public int state = 0;

    Rigidbody rb;

    public mousePos manager;

    float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if(this.name != "Shark")
        {

            speed = manager.sharkSpeed + Random.Range(-0.5f, 0.5f);

            rb = GetComponent<Rigidbody>();

            startPos = transform.position;
            targetPos = targetObj.transform.position;
        }

    }

    // Update is called once per frame
    void Update()
    {
        if(this.name != "Shark")
        {
            rb.linearVelocity = transform.TransformDirection(0, 0, manager.sharkSpeed);

            if (state == 0)
            {
                transform.LookAt(new Vector3(targetPos.x, this.transform.position.y, targetPos.z));
                if (Vector3.Distance(this.transform.position, new Vector3(targetPos.x, this.transform.position.y, targetPos.z)) < .5f)
                {
                    state = 1;
                }
            }
            else
            {
                transform.LookAt(new Vector3(startPos.x, this.transform.position.y, startPos.z));
                if (Vector3.Distance(this.transform.position, new Vector3(startPos.x, this.transform.position.y, startPos.z)) < .5f)
                {
                    state = 0;
                }
            }
        }
    }
}
