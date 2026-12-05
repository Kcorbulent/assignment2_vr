using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class checkroll : MonoBehaviour
{
    Rigidbody body;
    int number;
    public textcontroller text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool isDice1;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        body = GetComponent<Rigidbody>();
        print(collision.gameObject.tag);
        if (collision.gameObject.CompareTag("dicefloor"))
        {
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
            if (isDice1)
            {
                text.SetDice1(number);
            }
            else
            {
                text.SetDice2(number);
            }
        }
        
        }
    }

