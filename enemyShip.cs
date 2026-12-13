using UnityEngine;

public class enemyShip : MonoBehaviour
{

    float timer;

    public float threshold;
    int counter;

    public GameObject cannonball;

    public GameObject player;

    GameObject ball;

    ParticleSystem ps;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ps = GetComponentInChildren<ParticleSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        transform.GetChild(0).transform.localEulerAngles = new Vector3(2 * Mathf.Sin(timer), 0, 2 * Mathf.Cos(timer));
        if (name[name.Length - 1] == ')')
        {
            if (timer > threshold * counter)
            {
                ps.Play();
                ball = Instantiate(cannonball, transform.TransformPoint(new Vector3(0, 1, 1.5f)), this.transform.rotation);
                ball.GetComponent<cannonball>().parent = this.gameObject;
                counter++;

                if (Vector3.Distance(transform.position, player.transform.position) < 75f)
                {
                    GetComponent<AudioSource>().pitch = Random.Range(.9f, 1.1f);
                    GetComponent<AudioSource>().Play();
                }
            }
        }
    }
}
