using UnityEngine;

public class steering : MonoBehaviour
{
    Vector3 prevPos;
    Vector3 currPos;

    Vector2 posDiff;

    public GameObject mouse;

    public GameObject ship;

    public GameObject shipMesh;

    public float turnSensitivity;

    public float shipTurnRatio;

    bool mouseSelected;

    float wheelRot = 0;

    float timer;

    public float spawnableTimer;

    public GameObject gameUI;

    // Update is called once per frame
    void Update()
    {
        spawnableTimer += Time.deltaTime;
        timer += Time.deltaTime;
        shipMesh.transform.localEulerAngles = new Vector3(Mathf.Sin(timer), 0, Mathf.Sin(timer));

        if (Input.GetKey(KeyCode.Mouse0) && mouseSelected && gameUI.activeInHierarchy) //this code is kinda garbage but it works and its mine so I'm keeping it. 
        {

            currPos = mouse.transform.localPosition;

            transform.localEulerAngles = new Vector3(0, -90, wheelRot);

            ship.transform.eulerAngles = new Vector3(0, 90 + (wheelRot / shipTurnRatio), 0);

            posDiff = new Vector2(currPos.x - prevPos.x, currPos.y - prevPos.y);

            if (mouse.transform.localPosition.z > this.transform.localPosition.z)
            {
                if (posDiff.y > 0)
                {
                    wheelRot += Mathf.Abs(posDiff.y * turnSensitivity);
                }
                else
                {
                    wheelRot -= Mathf.Abs(posDiff.y * turnSensitivity);
                }
            }
            else
            {
                if (posDiff.y > 0)
                {
                    wheelRot -= Mathf.Abs(posDiff.y * turnSensitivity);
                }
                else
                {
                    wheelRot += Mathf.Abs(posDiff.y * turnSensitivity);
                }
            }

            if (mouse.transform.localPosition.z > this.transform.localPosition.z)
            {
                if (posDiff.x > 0)
                {
                    wheelRot -= Mathf.Abs(posDiff.y * turnSensitivity);
                }
                else
                {
                    wheelRot += Mathf.Abs(posDiff.y * turnSensitivity);
                }
            }
            else
            {
                if (posDiff.x > 0)
                {
                    wheelRot += Mathf.Abs(posDiff.y * turnSensitivity);
                }
                else
                {
                    wheelRot -= Mathf.Abs(posDiff.y * turnSensitivity);
                }
            }

            //END OF FUNCTION
            prevPos = currPos;

        }


    }

    private void OnTriggerStay(Collider other)
    {
        if(other.tag == "mouse")
        {
            mouseSelected = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if(other.tag == "mouse")
        {
            mouseSelected = false;
        }
    }

}
