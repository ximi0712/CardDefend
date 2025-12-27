using System;
using DG.Tweening;
using UnityEngine;

public class EnemyCastleAnimation : MonoBehaviour
{
    [Header("旋转设置")]
    [SerializeField] private float rotationDuration = 2f;
    [SerializeField] private float rotationAngle = 22.5f;
    
    [Header("变大动画设置")]
    [SerializeField] private float scaleDuration = 0.3f; // 单次缩放持续时间
    [SerializeField] private float scaleMultiplier = 1.2f; // 缩放倍数

    private Vector3 _originalScale; // 记录原始大小
    private Tween _scaleTween; // 保存缩放动画引用

    private void Start()
    {
        // 保存原始大小
        _originalScale = transform.localScale;
        StartSmoothRotation();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            BeBigger();
        }
    }

    private void StartSmoothRotation()
    {
        // 直接从当前位置开始向两边旋转，使用YoYo循环实现无缝衔接
        transform.DORotate(new Vector3(0, 0, -rotationAngle), rotationDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    public void BeBigger()
    {
        // 如果已有缩放动画在进行，先杀死它
        _scaleTween?.Kill();
        
        // 重置为原始大小（确保从正确状态开始）
        transform.localScale = _originalScale;
        
        // 创建缩放动画序列
        Sequence scaleSequence = DOTween.Sequence();
        
        // 第一步：变大
        scaleSequence.Append(transform.DOScale(_originalScale * scaleMultiplier, scaleDuration)
            .SetEase(Ease.OutBack)); // 使用OutBack会有轻微的 overshoot 效果，更有弹性
        
        // 第二步：缩小回原始大小
        scaleSequence.Append(transform.DOScale(_originalScale, scaleDuration)
            .SetEase(Ease.InOutSine));
        
        // 保存动画引用
        _scaleTween = scaleSequence;
    }

    private void OnDestroy()
    {
        transform.DOKill();
        _scaleTween?.Kill();
    }
    
}