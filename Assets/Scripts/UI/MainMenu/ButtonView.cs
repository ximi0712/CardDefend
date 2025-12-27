using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class ButtonView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("悬停动画设置")]
    [SerializeField] private float hoverScale = 1.1f;      // 悬停时的放大比例
    [SerializeField] private float hoverDuration = 0.3f;   // 悬停动画时长
    [SerializeField] private float hoverRotateAngle = 5f;  // 悬停时的旋转角度
    
    [Header("点击动画设置")]
    [SerializeField] private float clickShakeStrength = 10f; // 点击震动强度
    [SerializeField] private float clickShakeDuration = 0.5f; // 点击震动时长
    [SerializeField] private int clickShakeVibrato = 10;     // 点击震动频率

    private Vector3 originalScale;     // 原始缩放
    private Vector3 originalRotation;  // 原始旋转
    private bool isInitialized = false;

    private void Start()
    {
        InitializeButton();
    }

    private void InitializeButton()
    {
        // 保存原始状态
        originalScale = transform.localScale;
        originalRotation = transform.eulerAngles;
        isInitialized = true;
    }

    // 鼠标进入事件
    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioManager.Instance.PlaySFX(22);
        if (!isInitialized) InitializeButton();
        
        // 停止所有当前动画
        transform.DOKill();
        
        // 创建新的悬停动画序列
        Sequence hoverSequence = DOTween.Sequence();
        
        // 放大动画
        hoverSequence.Append(transform.DOScale(originalScale * hoverScale, hoverDuration));
        
        // 旋转动画（模拟拿起卡牌）
        hoverSequence.Join(transform.DORotate(new Vector3(0, 0, Random.Range(-hoverRotateAngle, hoverRotateAngle)), hoverDuration));
        
        hoverSequence.SetUpdate(true); // 可选：不受TimeScale影响
        hoverSequence.Play();
    }

    // 鼠标离开事件
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isInitialized) InitializeButton();
        
        // 停止所有当前动画
        transform.DOKill();
        
        // 创建放下卡牌的动画序列
        Sequence exitSequence = DOTween.Sequence();
        
        // 恢复原始缩放
        exitSequence.Append(transform.DOScale(originalScale, hoverDuration));
        
        // 恢复原始旋转
        exitSequence.Join(transform.DORotate(originalRotation, hoverDuration));
        
        exitSequence.SetUpdate(true);
        exitSequence.Play();
    }

    // 鼠标点击事件
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!isInitialized) InitializeButton();
        
        // 停止所有当前动画
        transform.DOKill();
        
        // 创建震动动画
        Sequence clickSequence = DOTween.Sequence();
        
        // 添加震动效果
        clickSequence.Append(transform.DOShakeRotation(
            clickShakeDuration, 
            new Vector3(0, 0, clickShakeStrength), 
            clickShakeVibrato
        ));
        
        // 震动结束后恢复原始旋转，但保持悬停缩放
        clickSequence.OnComplete(() => {
            transform.eulerAngles = originalRotation;
            transform.localScale = originalScale; // 保持悬停状态
        });
        
        clickSequence.SetUpdate(true);
        clickSequence.Play();
    }

    private void OnEnable()
    {
        // 每次启用时重新初始化（场景切换后）
        InitializeButton();
    }

    private void OnDisable()
    {
        // 禁用时停止所有动画并恢复原始状态
        transform.DOKill();
        if (isInitialized)
        {
            transform.localScale = originalScale;
            transform.eulerAngles = originalRotation;
        }
    }

    private void OnDestroy()
    {
        // 清理DOTween动画
        transform.DOKill();
    }
}