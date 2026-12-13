using UnityEngine;

public class nuke : MonoBehaviour
{
    bool blewUp = false;

    public GameObject cloud;

    GameObject currentCloud;

    float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        blewUp = false;
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(this.name != "Nuke")
        {
            if (blewUp)
            {
                timer += Time.deltaTime;
                if (timer >= 1.2f)
                {
                    Destroy(currentCloud);
                    Destroy(this.gameObject);
                }
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if(this.name != "Nuke")
        {
            if (other.tag == "ground" && !blewUp)
            {
                currentCloud = Instantiate(cloud, new Vector3(this.transform.position.x, other.transform.position.y, this.transform.position.z), Quaternion.identity);
                blewUp = true;
                this.transform.localScale = Vector3.zero;
            }
        }

    }
}
