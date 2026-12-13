using UnityEngine;

public class obstacle : MonoBehaviour
{

    public float hp;

    float hpStart;
    public movement manager;

    private void Start()
    {
        hpStart = hp;
    }

    // Update is called once per frame
    void Update()
    {
        if (this.name[this.name.Length - 1] == ')')
        {
            if (hp <= 0)
            {
                manager.experience += .5f * hpStart;
                Destroy(this.gameObject);
            }
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (this.name[this.name.Length - 1] == ')')
        {
            if (other.tag == "ball")
            {
                hp -= 1f * manager.damageMod;
            }
            else if (other.tag == "smallBall")
            {
                hp -= .5f * manager.damageMod;
            }
        }
    }
}
