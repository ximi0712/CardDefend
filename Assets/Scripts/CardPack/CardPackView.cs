using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;

/// <summary>
/// 卡包视图类
/// 负责卡包的显示、拖拽交互和卡牌生成
/// </summary>
public class CardPackView : MonoBehaviour
{
    [Header("UI组件")]
    [SerializeField] private TMP_Text packName;          // 卡包名称文本
    [SerializeField] private SpriteRenderer packIcon;    // 卡包图标渲染器
    [SerializeField] private TMP_Text packAmount;        // 卡包数量文本
    
    [field:Header("运行时状态")]
    public CardPack CardPack { get; private set; }       // 卡包数据引用
    private bool isDragging = false;                     // 是否正在拖动
    
    // 拖拽相关变量
    private readonly float DragCheck = 0.15f;            // 拖动时间阈值
    private float DragingTime;                           // 拖动计时器
    private float Xoffset;                               // X轴偏移量
    private float Yoffset;                               // Y轴偏移量
    
    // 组件引用
    private BoxCollider2D col;                           // 碰撞体组件
    
    // 初始状态记录
    private Vector3 startDragPos;                        // 开始拖拽位置
    private Vector3 startDragRotation;                   // 开始拖拽旋转
    private Vector3 startDragScale;                      // 开始拖拽缩放

    /// <summary>
    /// 初始化组件引用和初始状态
    /// </summary>
    private void Start()
    {
        startDragScale = transform.localScale;
        col = GetComponent<BoxCollider2D>();
    }

    #region 鼠标交互方法

    /// <summary>
    /// 鼠标按下事件处理
    /// </summary>
    private void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;
        AudioManager.Instance.PlaySFX(0);
        InitializeDragState();
        PlayClickAnimation();
        CalculateDragOffset();
    }

    /// <summary>
    /// 初始化拖拽状态
    /// </summary>
    private void InitializeDragState()
    {
        DragingTime = 0;
        startDragPos = transform.position;
        startDragRotation = transform.eulerAngles;
    }

    /// <summary>
    /// 播放点击动画
    /// </summary>
    private void PlayClickAnimation()
    {
        transform.DOShakeRotation(0.3f, 45f, 10, 45, true).SetUpdate(true);
    }

    /// <summary>
    /// 计算拖拽偏移量
    /// </summary>
    private void CalculateDragOffset()
    {
        Vector3 MousePos = MouseUtil.GetMousePositionInWorldSpace(9.4f);
        SetOffset(MousePos);
    }

    /// <summary>
    /// 鼠标拖拽事件处理
    /// </summary>
    private void OnMouseDrag()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;
        DragingTime += Time.unscaledDeltaTime;
        
        // 拖动时间超过阈值时执行拖动
        if (DragingTime > DragCheck)
        {
            DragMe();
        }
    }

    /// <summary>
    /// 鼠标释放事件处理
    /// </summary>
    private void OnMouseUp()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;
        AudioManager.Instance.StopSFX(0);
        // 短按行为：生成卡牌
        if (DragingTime < DragCheck)
        {
            CreatCard();
        }
        else
        {
            AudioManager.Instance.PlaySFX(1);
        }
       
        RestoreCardState();
    }

    /// <summary>
    /// 恢复卡包状态
    /// </summary>
    private void RestoreCardState()
    {
        Vector3 MousePos = MouseUtil.GetMousePositionInWorldSpace(9.7f);
        transform.DOKill();
        transform.rotation = Quaternion.Euler(startDragRotation);
        transform.position = new Vector3(MousePos.x - Xoffset, MousePos.y - Yoffset, 9.7f);
    }

    #endregion

    #region 拖拽逻辑

    /// <summary>
    /// 拖拽方法
    /// </summary>
    private void DragMe()
    {
        Vector3 MousePos = MouseUtil.GetMousePositionInWorldSpace(9.3f);
        float newXoffset = MousePos.x - transform.position.x;
        float newYoffset = MousePos.y - transform.position.y;
        
        if (Xoffset != newXoffset || Yoffset != newYoffset)
        {
            MoveTo(new Vector3(MousePos.x - Xoffset, MousePos.y - Yoffset, MousePos.z), 0.17f);
        }
    }

    /// <summary>
    /// 设置拖拽偏移量
    /// </summary>
    /// <param name="targetPos">目标位置</param>
    private void SetOffset(Vector3 targetPos)
    {
        Xoffset = targetPos.x - startDragPos.x;
        Yoffset = targetPos.y - startDragPos.y;
    }

    /// <summary>
    /// 移动到目标位置
    /// </summary>
    /// <param name="target">目标位置</param>
    /// <param name="duration">移动时间</param>
    private void MoveTo(Vector3 target, float duration)
    {
        transform.DOMove(target, duration).SetUpdate(true);
    }

    #endregion

    #region 卡牌生成

    /// <summary>
    /// 创建卡牌
    /// </summary>
    private void CreatCard()
    {
        AudioManager.Instance.PlaySFX(3);
        // 从卡包获取卡牌预制体
        GameObject cardPrefab = CardPack.GetCard();
        if (cardPrefab == null)
        {
            Debug.LogWarning("卡包空了，无法生成卡牌");
            HandleEmptyCardPack();
            return;
        }

        // 实例化卡牌
        CreateCardInstance(cardPrefab);
        
        // 更新UI和状态
        UpdateCardPackState();
    }

    /// <summary>
    /// 处理空卡包情况
    /// </summary>
    private void HandleEmptyCardPack()
    {
        // 可以在这里添加空卡包的特殊效果
        return;
    }

    /// <summary>
    /// 创建卡牌实例
    /// </summary>
    /// <param name="cardPrefab">卡牌预制体</param>
    private void CreateCardInstance(GameObject cardPrefab)
    {
        Card newCard = Instantiate(
            cardPrefab, 
            transform.position, 
            Quaternion.identity, 
            CardManager.Instance.Card
        ).GetComponent<Card>();
        
        // 设置卡牌弹出效果
        newCard.GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.7f, 2f), 0.2f);
    }

    /// <summary>
    /// 更新卡包状态
    /// </summary>
    private void UpdateCardPackState()
    {
        // 更新数量显示
        packAmount.text = CardPack.Amount.ToString();
        
        // 检查卡包是否为空
        if (CardPack.Amount <= 0)
        {
            StartCoroutine(DeathAnimation());
        }
    }

    #endregion

    #region 初始化和配置

    /// <summary>
    /// 初始化卡包视图
    /// </summary>
    /// <param name="pack">卡包数据</param>
    public void SetUp(CardPack pack)
    {
        CardPack = pack;
        UpdateCardPackUI();
    }

    /// <summary>
    /// 更新卡包UI显示
    /// </summary>
    private void UpdateCardPackUI()
    {
        packName.text = CardPack.Name;
        packIcon.sprite = CardPack.Icon;
        packAmount.text = CardPack.Amount.ToString();
    }

    #endregion

    #region 动画效果

    /// <summary>
    /// 死亡动画协程（卡包为空时）
    /// </summary>
    public IEnumerator DeathAnimation()
    {
        // 禁用碰撞体
        col.enabled = false;
        Transform targetTransform = transform;
    
        // 创建动画序列
        Sequence deathSequence = DOTween.Sequence().SetUpdate(true);
    
        // 第一步：放大效果
        deathSequence.Append(targetTransform.DOScale(targetTransform.localScale * 1.3f, 0.07f)
            .SetEase(Ease.OutBack));
    
        // 第二步：缩小至消失
        deathSequence.Append(targetTransform.DOScale(Vector3.zero, 0.35f)
            .SetEase(Ease.InBack));
    
        // 添加震动效果
        deathSequence.Join(targetTransform.DOShakePosition(0.3f, 0.3f, 20, 90f, false, true));

        // 等待动画完成
        yield return deathSequence.WaitForCompletion(true);
    
        // 销毁对象
        Destroy(gameObject);
    }

    #endregion

    #region 生命周期管理

    /// <summary>
    /// 销毁时的清理
    /// </summary>
    private void OnDestroy()
    {
        transform.DOKill();
    }

    #endregion
}