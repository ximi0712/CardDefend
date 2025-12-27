using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Slider = UnityEngine.UI.Slider;

/// <summary>
/// 盒子卡牌类
/// 负责管理卡牌的存储、处理和生成
/// </summary>
public class BoxCard : ToolCard
{
    [Header("盒子配置")]
    [SerializeField] protected int MaxSize;                  // 最大存储容量
    [SerializeField] protected string poolKey;               // 对象池键值
    
    [Header("UI组件")]
    [SerializeField] protected Slider ProgressBar;           // 进度条
    [SerializeField] protected SpriteRenderer RedDot;        // 红点提示
    [SerializeField] protected TMP_Text CurrentCardAmount;   // 当前卡牌数量文本
    
    protected readonly float DragCheck = 0.1f;               // 拖动检测阈值
    protected float DragingTime;                             // 拖动计时器
    
    [SerializeField] protected int CurrentAmount = 0;        // 当前卡牌数量
    [SerializeField] protected bool isAdding = false;        // 是否正在添加卡牌
    
    protected Vector3 startDragRotation;                     // 开始拖动时的旋转值
    private float ProgressBarSpeed;                          // 进度条填充速度
    private ItemManager _itemManager;                        // 对象池管理器
    
    public System.Action<int> OnAmountChange;                // 数量变化回调

    /// <summary>
    /// 初始化组件和UI
    /// </summary>
    protected override void Start()
    {
        base.Start();
        InitializeUI();
        _itemManager = ItemManager.GetManager(poolKey);
        ProgressBarSpeed = workingSpeed;
    }
    
    /// <summary>
    /// 每帧更新卡牌处理和生成逻辑
    /// </summary>
    private void Update()
    {
        TryProcessCard();        // 尝试处理子卡牌
        InteressToCreatCard();   // 更新进度条和生成卡牌
    }

    /// <summary>
    /// 初始化UI状态
    /// </summary>
    private void InitializeUI()
    {
        UpdateCurrentAmount(0);
        ProgressBar.maxValue = 100;
        ProgressBar.minValue = 0;
    }
    

    /// <summary>
    /// 更新进度条并生成卡牌
    /// </summary>
    private void InteressToCreatCard()
    {
        if (CurrentAmount != 0)
        {
            // 更新进度条值
            ProgressBar.value += ProgressBarSpeed * CurrentAmount * Time.deltaTime;
            
            // 进度条满时生成卡牌并重置
            if (ProgressBar.value >= ProgressBar.maxValue)
            {
                ProgressBar.value = ProgressBar.minValue;
                CreatACard();
            }
        }
    }

    #region 鼠标交互重写方法

    /// <summary>
    /// 鼠标按下事件处理
    /// </summary>
    protected override void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;
        AudioManager.Instance.PlaySFX(0);
        if (isAdding) return;

        // 初始化拖动状态
        InitializeDragState();
        
        // 播放抖动动画
        PlayDragAnimation();
        
        // 设置卡牌层级和位置
        SetDragPosition();
        
        SetLayer(100);
    }

    /// <summary>
    /// 初始化拖动状态
    /// </summary>
    private void InitializeDragState()
    {
        startDragPos = transform.position;
        DragingTime = 0;
        startDragRotation = transform.eulerAngles;
    }

    /// <summary>
    /// 播放拖动动画
    /// </summary>
    private void PlayDragAnimation()
    {
        transform.DOKill(); // 清除现有动画
        transform.DOShakeRotation(0.3f, 45f, 10, 45, true);
    }

    /// <summary>
    /// 设置拖动位置
    /// </summary>
    private void SetDragPosition()
    {
        Vector3 MousePos = MouseUtil.GetMousePositionInWorldSpace(9.5f);
        SetOffset(MousePos);
        transform.position = new Vector3(transform.position.x, transform.position.y, MousePos.z);
    }

    /// <summary>
    /// 鼠标拖动事件处理
    /// </summary>
    protected override void OnMouseDrag()
    {
        DragingTime += Time.unscaledDeltaTime;
        
        // 拖动时间超过阈值时执行拖动
        if (DragingTime > DragCheck)
        {
            base.OnMouseDrag();
        }
    }

    /// <summary>
    /// 鼠标释放事件处理
    /// </summary>
    protected override void OnMouseUp()
    {
        // 恢复卡牌状态
        RestoreCardState();

        SetLayer(0);
        AudioManager.Instance.PlaySFX(3);
        // 短按行为：取出卡牌
        if (DragingTime < DragCheck)
        {
            OutCard();
            return;
        }
        
        // 检查放置区域
        CheckDropArea();

        //检查周围是否有卡牌
        CheckCollidersInRadius();
        
    }

    /// <summary>
    /// 恢复卡牌状态
    /// </summary>
    private void RestoreCardState()
    {
        Vector3 MousePos = MouseUtil.GetMousePositionInWorldSpace(9.7f);
        transform.DOKill();
        transform.rotation = Quaternion.Euler(startDragRotation);
        transform.position = new Vector3(MousePos.x - Xoffset, MousePos.y - Yoffset, 9.7f);
    }

    #endregion

    #region 放置区域检测

    /// <summary>
    /// 检查放置区域
    /// </summary>
    protected override void CheckDropArea()
    {
        col.enabled = false;
        Collider2D hitCollider = Physics2D.OverlapPoint(transform.position);
        col.enabled = true;
        
        if (hitCollider != null)
        {
            HandleValidDropArea(hitCollider);
        }
        else
        {
            HandleInvalidDropArea();
        }
    }

    /// <summary>
    /// 处理有效放置区域
    /// </summary>
    private void HandleValidDropArea(Collider2D hitCollider)
    {
        // 检查放置区域类型并处理
        if (TryHandleFunctionArea(hitCollider)) return;
        if (TryHandleCardArea(hitCollider)) return;
        
        // 没有合适的放置区域，回到原位
        GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.7f, 1.5f, 9.8f), 0.2f);
    }

    /// <summary>
    /// 尝试处理功能区放置
    /// </summary>
    private bool TryHandleFunctionArea(Collider2D hitCollider)
    {
        if (hitCollider.TryGetComponent(out IFunctionArea functionArea))
        {
            if (functionArea.sonCard == null && functionArea.CanDropCards.Contains(GetCardView().cardData))
            {
                functionArea.OnCardDrop(this);
                return true;
            }
            else
            {
                GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.7f, 1.5f, 9.8f), 0.2f);
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 尝试处理卡牌区域放置
    /// </summary>
    private bool TryHandleCardArea(Collider2D hitCollider)
    {
        if (hitCollider.TryGetComponent(out ICardArea cardArea))
        {
            if (cardArea.CanDropCards.Contains(GetCardView().cardData))
            {
                cardArea.OnCardDrop(this);
                return true;
            }
            else
            {
                GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.7f, 1.5f, 9.8f), 0.2f);
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 处理无效放置区域
    /// </summary>
    private void HandleInvalidDropArea()
    {
        Disconnect();
        transform.position = new Vector3(transform.position.x, transform.position.y, 9.8f);
    }

    #endregion

    #region 卡牌处理逻辑

    /// <summary>
    /// 尝试处理子卡牌
    /// </summary>
    private void TryProcessCard()
    {
        if (sonCard != null && CurrentAmount < MaxSize && !isAdding)
        {
            ProcessCard();
        }
    }

    /// <summary>
    /// 处理卡牌添加逻辑
    /// </summary>
    private void ProcessCard()
    {
        isAdding = true;
        
        // 计算实际可添加的数量
        int sonAmount = sonCard.GetStacking();
        int actualAmount = Mathf.Min(sonAmount, MaxSize - CurrentAmount);
        
        // 执行添加操作
        StartCoroutine(DelayDestroyCard(actualAmount));
        UpdateCurrentAmount(actualAmount);
    }

    /// <summary>
    /// 延迟销毁卡牌协程
    /// </summary>
    /// <param name="amount">销毁数量</param>
    private IEnumerator DelayDestroyCard(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            sonCard.DestroySon();
            yield return new WaitForSecondsRealtime(0.01f);
        }
        
        // 处理剩余卡牌
        if (sonCard != null)
        {
            sonCard.GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.9f, 1.9f), 0.2f);
        }
        
        isAdding = false;
    }

    /// <summary>
    /// 从盒子中取出一张卡牌
    /// </summary>
    protected virtual void OutCard()
    {
        if (CurrentAmount != 0)
        {
            UpdateCurrentAmount(-1);
            CanDrop = true;
            CreatACard();
        }
    }

    /// <summary>
    /// 创建一张卡牌
    /// </summary>
    private void CreatACard()
    {
        Card newCard = _itemManager.GetItem(transform.position, Quaternion.identity).GetComponent<Card>();
        newCard.GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.9f, 1.9f), 0.2f);
    }

    #endregion

    #region UI管理

    /// <summary>
    /// 更新当前卡牌数量
    /// </summary>
    /// <param name="amount">变化数量</param>
    protected virtual void UpdateCurrentAmount(int amount)
    {
        CurrentAmount += amount;
        CurrentAmount = Mathf.Clamp(CurrentAmount, 0, MaxSize);
        
        // 触发回调事件
        OnAmountChange?.Invoke(CurrentAmount);
        
        // 更新UI文本
        CurrentCardAmount.text = CurrentAmount.ToString();
        
        // 更新UI状态
        UpdateUIState();
    }

    /// <summary>
    /// 更新UI状态
    /// </summary>
    private void UpdateUIState()
    {
        if (CurrentAmount == 0)
        {
            // 空盒子状态
            CanDrop = true;
            SetUIActive(false);
        }
        else
        {
            // 有卡牌状态
            CanDrop = (CurrentAmount < MaxSize);
            SetUIActive(true);
            
            // 隐藏进度条如果速度为0
            if (ProgressBarSpeed == 0)
                ProgressBar.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 设置UI激活状态
    /// </summary>
    /// <param name="active">是否激活</param>
    private void SetUIActive(bool active)
    {
        ProgressBar.gameObject.SetActive(active && ProgressBarSpeed != 0);
        RedDot.gameObject.SetActive(active);
        CurrentCardAmount.gameObject.SetActive(active);
    }

    #endregion

    #region 公共方法

    /// <summary>
    /// 获取最大容量
    /// </summary>
    /// <returns>最大容量值</returns>
    public int GetMaxSize()
    {
        return MaxSize;
    }

    #endregion
}