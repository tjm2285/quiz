using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SimpleButton : MonoBehaviour
{
    public TextMeshProUGUI buttontext;

    
    public delegate void SimpleButtonHandler(string buttonValue);
    public event SimpleButtonHandler SimpleButtonPressedChanged;    
    
    public void SetText(string text)
    {
        buttontext.text = text;    
    }
    public void OnButtonClick()
    {
        SimpleButtonPressedChanged?.Invoke(buttontext.text);
    }
}
