using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class LocalSelector : MonoBehaviour
{
    public bool active = false;


    public void ChangeLocateWithDropDown(GetValueFromDropDown getValueFromDropDown)
    {
        int localeID = getValueFromDropDown.GetDropdownValue();
        if (active)
        {
            return;
        }
        StartCoroutine(SetLocal(localeID));

    }
    public void ChangeLocate(int localeID)
    {
        if (active)
        {
            return;
        }
        StartCoroutine(SetLocal(localeID));
    }
    IEnumerator SetLocal(int localeID)
    {
        active = true;
        yield return LocalizationSettings.InitializationOperation;
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[localeID];
        active = false;
    }
}
