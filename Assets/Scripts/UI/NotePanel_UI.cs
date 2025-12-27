using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NotePanel_UI : MonoBehaviour
{
    [field:Header("父物体")]
    public GameObject notePanel;
    
    [field:Header("子节点")]
    [field:SerializeField]public NotePanel_UI ChildNotePanel{ private set; get; } 
    public NotePanel_UI ParentNotePanel { private set; get; }
    [field:Header("按钮")]
    [field:SerializeField]public Button prevBtn { private set; get; }
    [field:SerializeField]public Button nextBtn { private set; get; }
    [field:SerializeField]public Button closeBtn { private set; get; }

    private void Start()
    {
        if(ChildNotePanel == null){ nextBtn.interactable = false;}
        else
        {
            ChildNotePanel.ParentNotePanel = this;
        }
        if(ParentNotePanel == null) prevBtn.interactable = false;
        prevBtn?.onClick.AddListener(() => ChangeNotePanel(ParentNotePanel));
        nextBtn?.onClick.AddListener(() => ChangeNotePanel(ChildNotePanel));
        closeBtn?.onClick.AddListener(() => CloseNotePanel());
        closeBtn?.onClick.AddListener(() => GameManager.Instance.ToggleGamePause());
    }

    private void ChangeNotePanel(NotePanel_UI notePanel)
    {
        notePanel.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }

    private void CloseNotePanel()
    {
        AudioManager.Instance.PlaySFX(18);
        notePanel?.gameObject.SetActive(false);
    }

}
