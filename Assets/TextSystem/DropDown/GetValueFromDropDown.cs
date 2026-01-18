using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GetValueFromDropDown : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdown;


    public int GetDropdownValue()
    {
        return dropdown.value;
    }
}
