using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class textcontroller : MonoBehaviour
{
    public TMP_Text text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetNumber(int number)
    {
        text.text = number.ToString();
    }
}
