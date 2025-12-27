using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LosePanel_UI : MonoBehaviour
{
    public void Show()
    {
        AudioManager.Instance.PlaySFX(20);
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        AudioManager.Instance.PlaySFX(18);
        gameObject.SetActive(false);
    }
}
