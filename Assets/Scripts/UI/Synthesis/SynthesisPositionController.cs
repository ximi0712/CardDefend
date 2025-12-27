using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] private Button MoveButton;
    [SerializeField] private Sprite InImage;
    [SerializeField] private Sprite OutImage;
    [SerializeField] private float moveDistance = 300f;
    [SerializeField] private float moveDuration = 0.5f;
    
    private bool inImage = true;
    private RectTransform rectTransform;
    private Vector3 originalPosition;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalPosition = rectTransform.localPosition;
        MoveButton.onClick.AddListener(MoveUI);
    }

    private void MoveUI()
    {
        if (inImage)
        {
            MoveLeft();
        }
        else
        {
            MoveRight();
        }
        ChangeImage();
    }
    
    private void MoveLeft()
    {
        Vector3 targetPosition = originalPosition + Vector3.left * moveDistance;
        rectTransform.DOLocalMove(targetPosition, moveDuration)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true); // 不受 Time.timeScale 影响
    }

    private void MoveRight()
    {
        rectTransform.DOLocalMove(originalPosition, moveDuration)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true); // 不受 Time.timeScale 影响
    }

    private void ChangeImage()
    {
        if (inImage)
        {
            inImage = false;
            MoveButton.image.sprite = OutImage;
        }
        else
        {
            inImage = true;
            MoveButton.image.sprite = InImage;
        }
    }
}