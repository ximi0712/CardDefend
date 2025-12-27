using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WinPanel_UI : MonoBehaviour
{
    [SerializeField]private List<Image> sprites;
    public void Show(int Count)
    {
        AudioManager.Instance.PlaySFX(19);
        gameObject.SetActive(true);
        for (int i = 0; i < Count; i++)
        {
            sprites[i].gameObject.SetActive(true);
        }
    }

    public void Hide()
    {
        AudioManager.Instance.PlaySFX(18);
        gameObject.SetActive(false);
    }
}
