using UnityEngine;

public class mousePos : MonoBehaviour
{
    public Camera cam;

    [SerializeField] LayerMask lm;

    public float sharkSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if(Physics.Raycast(ray, out RaycastHit hitInfo, float.MaxValue, lm))
        {
            transform.position = hitInfo.point;
        }
        else
        {
            transform.position = new Vector3(08, 06, 12);
        }
    }
}
