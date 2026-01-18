using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

public class ChangeDynamicTextValue : MonoBehaviour
{
    [SerializeField] private LocalizedString localizedString;
    [SerializeField] private TMP_Text textComp;

    private string value;

    private void OnEnable()
    {
        localizedString.Arguments = new object[] { value };
        localizedString.StringChanged += UpdateText;
    }
    private void OnDisable()
    {
        localizedString.StringChanged -= UpdateText;
    }

    private void UpdateText(string value)
    {
        textComp.text = value;
    }
    
    public void SetValue(string value)
    {
        this.value = value;
        localizedString.Arguments[0] = value;
        localizedString.RefreshString();
    }
    
}
