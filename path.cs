using UnityEngine;

public class path : MonoBehaviour
{

    public Transform player;
    
    // Update is called once per frame
    void Update()
    {
        if(this.name != "Left bend" && this.name != "Right Bend" && this.name != "straightaway")
        {
            if (Vector3.Distance(player.position, this.transform.position) > 200f)
            {
                Destroy(this.gameObject);
            }
        }

    }
}
