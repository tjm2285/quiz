using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SimpleButton : MonoBehaviour
{
    public TextMeshProUGUI buttontext;
    
    public delegate void SimpleButtonHandler(SimpleButton button,  string buttonValue);
    public event SimpleButtonHandler SimpleButtonPressedChanged;    
    
    public void SetText(string text)
    {
        buttontext.text = text;    
    }
    public void OnButtonClick()
    {
        SimpleButtonPressedChanged?.Invoke(this, buttontext.text);
    }

    public void SetColors(Color color)
    {
        Button buttonComponent = GetComponent<Button>();
        ColorBlock cb = buttonComponent.colors;
        cb.normalColor = color;
        cb.highlightedColor = color;
        cb.selectedColor = color;
        buttonComponent.colors = cb;
    }
}
