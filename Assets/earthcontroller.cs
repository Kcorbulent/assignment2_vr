using TMPro;
using UnityEngine;

public class earthcontroller : MonoBehaviour
{
    public TMP_Text input1;
    public TMP_Text input2;
    public TMP_Text answer;
    public float moveSpeed;
    public float distance = 500f;
    
    private bool isMoving = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         moveSpeed = 50f;
}

    // Update is called once per frame
    void Update()
    {
        if (isMoving)
        {
            Vector3 target = new Vector3(
            transform.position.x,
            transform.position.y,
            distance
            );

            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );

            if (transform.position.z <= target.z)
            {
                isMoving = false;
            }
        }
    }

    public void ComeCloser()
    {
        int x = int.Parse(input1.text);
        int y = int.Parse(input2.text);
        int z = int.Parse(answer.text);
        if (x+y==z)
        {
            if (transform.position.z >= 100)
            {
                distance -= 50;
                isMoving = true;
                input1.text = "☐";
                input2.text = "☐";
                answer.text = "☐";
            }
        }
        
       
    }
}
