using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReplayButton : MonoBehaviour
{
    public delegate void ReplayButtonHandler();
    public event ReplayButtonHandler ReplayButtonPressedChanged;    
    
    public void OnButtonClick()
    {
        ReplayButtonPressedChanged?.Invoke();
    }
}
