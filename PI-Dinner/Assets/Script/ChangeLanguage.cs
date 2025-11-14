using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;
public class ChangeLanguage : MonoBehaviour
{
    bool active = false;
    private void Start()
    {
        int ID = PlayerPrefs.GetInt("LocaleKey", 1);
        ChangeLocale(ID);
    }
    public void ChangeLocale(int localeID)
    {
        if (active)
            return;
        StartCoroutine(ChangeLanguageCoroutine(localeID));
    }
    IEnumerator ChangeLanguageCoroutine(int localeID)
    {
        active = true;
        yield return LocalizationSettings.InitializationOperation;
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[localeID];
        PlayerPrefs.SetInt("LocaleKey", localeID);
        active = false;
    }
}