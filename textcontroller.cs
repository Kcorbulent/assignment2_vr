using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class textcontroller : MonoBehaviour
{
    public TMP_Text displayText;

    private int dice1Value;
    private int dice2Value;

    public void SetDice1(int value)
    {
        dice1Value = value;
        UpdateDisplay();
    }

    public void SetDice2(int value)
    {
        dice2Value = value;
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        displayText.text = dice1Value + " + " + dice2Value;
    }
}