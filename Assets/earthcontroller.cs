using TMPro;
using UnityEngine;

public class earthcontroller : MonoBehaviour
{
    public TMP_Text input1;
    public TMP_Text input2;
    public TMP_Text answer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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
                transform.Translate(0.0f, 0.0f, -50.0f);
                input1.text = "☐";
                input2.text = "☐";
                answer.text = "☐";
            }
        }
        
       
    }
}
