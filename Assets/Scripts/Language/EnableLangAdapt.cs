using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnableLangAdapt : MonoBehaviour
{
    public GameObject nonEnglishAdapt;

    private void Awake()
    {
        if (LanguageManager.GetLanguageInt() != 0)
        {
            nonEnglishAdapt.SetActive(true);
        }
        else
        {
            nonEnglishAdapt.SetActive(false);
        }
    }


}
