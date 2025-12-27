
using UnityEngine;


public class LevelPanel_UI : MonoBehaviour
{
    public void Hide()
    {
        AudioManager.Instance.PlaySFX(18);
        gameObject.SetActive(false);
    }

    public void Show()
    {
        AudioManager.Instance.PlaySFX(17);
        gameObject.SetActive(true);
    }
}