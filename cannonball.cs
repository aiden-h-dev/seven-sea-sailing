using Unity.VisualScripting;
using UnityEngine;

public class cannonball : MonoBehaviour
{

    Rigidbody rb;
    public float ballSpeed;

    public GameObject parent;

    public bool piercing;

    float timer;

    AudioSource AS;

    bool hit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (TryGetComponent<AudioSource>(out AudioSource outAS))
        {
            AS = outAS;
        }

        if (this.tag == "obstacle" || this.tag == "smallBall")
        {


            rb = GetComponent<Rigidbody>();
            rb.linearVelocity = transform.TransformDirection(new Vector3(0, 0, ballSpeed));
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if(timer > 5f && this.name != "cannonball" && this.name != "good cannonball" && this.name != "Small Cannonball" && this.name != "Laser")
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerStay(Collider other)
    {

        if (this.tag == "obstacle" && this.name[this.name.Length-1] == ')')
        {
            if(this.name != "Laser(Clone)")
            {
                if (other != parent)
                {
                    Destroy(this.gameObject);
                }
            }

        }

        if(other.tag == "obstacle" && this.tag != "obstacle" && !piercing)
        {

            AS.pitch = Random.Range(0.85f, 1.15f);
            AS.Play();
            GetComponent<MeshRenderer>().enabled = false;
            GetComponent<SphereCollider>().enabled = false;
            rb.linearVelocity = Vector3.zero;
        }
     

    }
}
