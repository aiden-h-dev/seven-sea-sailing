using System.Transactions;
using UnityEngine;

public class passingStuff : MonoBehaviour
{

    public movement manager;

    bool updated = false;

    private void Update()
    {
        if(!manager.dead)
        {
            transform.position = manager.transform.position;
            transform.eulerAngles = new Vector3(0, manager.transform.eulerAngles.y + 90, 0);
        }

        if(manager.dead && !updated)
        {
            transform.position = manager.transform.position;
            transform.eulerAngles = new Vector3(0, manager.transform.eulerAngles.y + 90, 0);
            updated = true;
        }    
    }

    private void OnTriggerEnter(Collider other)
    {
        if(!(other.gameObject.layer == 6) && other.tag == "obstacle" && !other.TryGetComponent<spawnPos>(out spawnPos stuff))
        {
            manager.experience += 1.25f;
        }
    }
}
