using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SimpleButton : MonoBehaviour
{
    public TextMeshProUGUI buttontext;

    public void SetText(string text)
    {
        buttontext.text = text;    
    }
  
}
