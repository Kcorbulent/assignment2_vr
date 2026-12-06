using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class checkroll : MonoBehaviour
{
    Rigidbody body;
    int number;
    public textcontroller text;
    private Vector3 startingPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        body = GetComponent<Rigidbody>();
        if (collision.gameObject.CompareTag("dicefloor"))
        {
            if (collision.thisCollider.layerOverridePriority == 6)
            {
                number = 1;
            }
            else if (collision.thisCollider.layerOverridePriority == 5)
            {
                number = 2;
            }
            else if (collision.thisCollider.layerOverridePriority == 4)
            {
                number = 3;
            }
            else if (collision.thisCollider.layerOverridePriority == 3)
            {
                number = 4;
            }
            else if (collision.thisCollider.layerOverridePriority == 2)
            {
                number = 5;
            }
            else if (collision.thisCollider.layerOverridePriority == 1)
            {
                number = 6;
            }
            /*
        if (Mathf.Abs(body.rotation.x) % 360 < 10 && Mathf.Abs(body.rotation.z) % 360 < 10)
        {
            number = 2;
        }
        else if (Mathf.Abs(body.rotation.x) -90 % 360 < 10 && Mathf.Abs(body.rotation.y) % 360 < 10)
        {
            number = 6;
        }
        else if (Mathf.Abs(body.rotation.x) - 180 % 360 < 10 && Mathf.Abs(body.rotation.z) % 360 < 10)
        {
            number = 5;
        }
        else if (Mathf.Abs(body.rotation.x) - 270 % 360 < 10 && Mathf.Abs(body.rotation.y) % 360 < 10)
        {
            number = 1;
        }
        else if (Mathf.Abs(body.rotation.x) % 360 < 10 && Mathf.Abs(body.rotation.z) % 360 - 90 < 10)
        {
            number = 4;
        }
        else
        {
            number = 3;
        }
        */
            text.SetNumber(number);
        }
    }

    public void resetPosition()
    {
        transform.position = startingPosition;
    }
}
