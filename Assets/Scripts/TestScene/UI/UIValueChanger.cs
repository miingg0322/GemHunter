using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIValueChanger : MonoBehaviour
{
    [SerializeField]
    private Button minusButton;
    [SerializeField]
    private Button plusButton;
    [SerializeField]
    private TMP_InputField inputField;
    [SerializeField]
    private int min = 0;

    public int InputValue 
    { 
        get 
        { 
            int result = int.TryParse(inputField.text, out result) ? result : min; 
            return result; 
        } 
    } 

    public void OnValueChangerButton(bool isMinus)
    {
        int amount = isMinus ? -1 : 1;
        int max = (int)Mathf.Pow(10, inputField.characterLimit) - 1;
        
        int value = min;
        if (int.TryParse(inputField.text, out int result))
        {
            value = result;
        }
        value = Mathf.Clamp(value + amount, min, max);
        inputField.text = value.ToString();
    }

    public void ResetInputValue()
    {
        inputField.text = "0";
    }
}
