using UnityEngine;

public class laser : MonoBehaviour
{

    public Transform camera;

    // Update is called once per frame
    void Update()
    {
        this.transform.position = camera.transform.position - new Vector3(0, 1, 0);
        this.transform.rotation = camera.transform.rotation;
    }

    private void OnTriggerStay(Collider other)
    {
        if(other.TryGetComponent<obstacle>(out obstacle obs))
        {
            obs.hp -= 1.5f * Time.deltaTime;
        }
    }
}
