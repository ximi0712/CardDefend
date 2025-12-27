using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.EventSystems;

/// <summary>
/// 卡牌基类
/// 实现卡牌的拖拽、堆叠、放置等核心功能
/// </summary>
public class Card : MonoBehaviour, ICardArea, IObjectPoolItem
{
    [Header("卡牌售价UI")]
    [SerializeField] private TMP_Text cardValueText;         // 卡牌价值文本
    
    [Header("卡牌属性")]
    [SerializeField] public string description;              // 卡牌描述
    [SerializeField] protected Transform sonCardArea;        // 子卡牌位置
    [field: SerializeField] public Card sonCard { get; set; } // 子卡牌引用
    [SerializeField] private int currentLayer = 0;           // 当前层级
    public List<Renderer> Renderers;                         // 渲染器列表
    
    protected float workingSpeed;                            // 工作速度
    protected int CardValue;                                 // 卡牌价值
    protected int StackAmount = 1;                           // 堆叠数量
    
    // 接口实现
    public bool CanDrop { get; set; } = true;                // 是否可放置
    public List<CardData> CanDropCards { get; set; }         // 可接受的卡牌类型
    public ICardDropArea fatherArea { get; set; }            // 父区域引用
    public ItemManager HomeManager { get; set; }             // 对象池管理器
    
    protected BoxCollider2D col;                             // 碰撞体组件
    protected Vector3 startDragPos;                          // 开始拖拽位置
    protected CardView view => GetComponent<CardView>();     // 卡牌视图组件
    
    // 双击检测
    private float lastClickTime;
    private const float DoubleClickThreshold = 0.2f;         // 双击时间阈值
    
    // 堆叠配置
    private const float StackRadius = 8.5f;                  // 堆叠检测半径
    private const int MAX_STACK_COUNT = 20;                  // 最大堆叠数量
    
    // 拖拽偏移量
    protected float Xoffset;
    protected float Yoffset;

    /// <summary>
    /// 初始化组件和基础属性
    /// </summary>
    protected void Awake()
    {
        col = GetComponent<BoxCollider2D>();
        CardValue = view.cardData.CardValue;
        workingSpeed = view.cardData.WorkingSpeed;
    }

    /// <summary>
    /// 初始化卡牌状态和UI
    /// </summary>
    protected virtual void Start()
    {
        ResetLayer();
        CheckCollidersInRadius();
        CanDropCards = view.cardData.CanDropCards;
        
        UpdateCardValueUI();
    }

    /// <summary>
    /// 更新卡牌价值UI显示
    /// </summary>
    private void UpdateCardValueUI()
    {
        if (cardValueText != null)
        {
            cardValueText.text = CardValue != 0 ? CardValue.ToString() : "?";
        }
    }

    #region 鼠标交互方法

    /// <summary>
    /// 鼠标按下事件处理
    /// </summary>
    protected virtual void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;
        
        AudioManager.Instance.PlaySFX(0);
        InitializeDragState();
        CheckForDoubleClick();
        NotifyParentCardShowCardInfo();
    }

    /// <summary>
    /// 初始化拖拽状态
    /// </summary>
    private void InitializeDragState()
    {
        transform.DOKill();
        SetLayer(1000);
        startDragPos = transform.position;
        
        Vector3 MousePos = MouseUtil.GetMousePositionInWorldSpace(9.5f);
        SetOffset(MousePos);
        transform.position = new Vector3(transform.position.x, transform.position.y, MousePos.z);
    }

    /// <summary>
    /// 鼠标拖拽事件处理
    /// </summary>
    protected virtual void OnMouseDrag()
    {
        FollowMouse();
        TakeSonCard();
    }

    /// <summary>
    /// 鼠标释放事件处理
    /// </summary>
    protected virtual void OnMouseUp()
    {
        transform.DOKill();
        CheckDropArea();
        CheckCollidersInRadius();
        PutSonCard();
        NotifyParentCardHideCardInfo();
    }

    #endregion

    #region 拖拽和移动逻辑

    /// <summary>
    /// 设置拖拽偏移量
    /// </summary>
    /// <param name="targetPos">目标位置</param>
    protected virtual void SetOffset(Vector3 targetPos)
    {
        Xoffset = targetPos.x - startDragPos.x;
        Yoffset = targetPos.y - startDragPos.y;
    }

    /// <summary>
    /// 跟随鼠标移动
    /// </summary>
    private void FollowMouse()
    {
        Vector3 MousePos = MouseUtil.GetMousePositionInWorldSpace(9.5f);
        float newXoffset = MousePos.x - transform.position.x;
        float newYoffset = MousePos.y - transform.position.y;
        
        if (Xoffset != newXoffset || Yoffset != newYoffset)
        {
            MoveTo(new Vector3(MousePos.x - Xoffset, MousePos.y - Yoffset, MousePos.z), 0.1f);
        }
    }

    /// <summary>
    /// 移动到目标位置
    /// </summary>
    /// <param name="target">目标位置</param>
    /// <param name="duration">移动时间</param>
    private void MoveTo(Vector3 target, float duration)
    {
        transform.DOMove(target, duration).SetUpdate(UpdateType.Normal, true);
    }

    #endregion

    #region 放置区域检测

    /// <summary>
    /// 检查放置区域
    /// </summary>
    protected virtual void CheckDropArea()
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
        // 检查放置区域类型限制
        if (hitCollider.TryGetComponent(out ICardDropArea dropArea))
        {
            if (!dropArea.CanDropCards.Contains(view.cardData))
            {
                GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.7f, 1.5f, 9.8f), 0.2f);
                return;
            }
        }

        // 处理功能区放置
        if (hitCollider.TryGetComponent(out IFunctionArea functionArea))
        {
            if (functionArea.sonCard == null && functionArea.CanDrop)
            {
                functionArea.OnCardDrop(this);
                AudioManager.Instance.PlaySFX(2);
            }
            else
                GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.7f, 1.5f, 9.8f), 0.2f);
        }
        // 处理卡牌区放置
        else if (hitCollider.TryGetComponent(out ICardArea cardArea))
        {
            if (cardArea.CanDrop)
            {
                cardArea.OnCardDrop(this);
                AudioManager.Instance.PlaySFX(2);
            }
            else
                GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.7f, 1.5f, 9.8f), 0.2f);
        }
        else
        {
            transform.position = startDragPos;
            AudioManager.Instance.PlaySFX(1);
        }
    }

    /// <summary>
    /// 处理无效放置区域
    /// </summary>
    private void HandleInvalidDropArea()
    {
        Disconnect();
        AudioManager.Instance.PlaySFX(1);
        transform.position = new Vector3(transform.position.x, transform.position.y, 9.8f);
    }

    /// <summary>
    /// ICardArea接口实现 - 放置卡牌
    /// </summary>
    public void OnCardDrop(Card card)
    {
        card.Disconnect();
        AddSonCard(card);
    }

    #endregion

    #region 卡牌堆叠管理

    /// <summary>
    /// 添加子卡牌
    /// </summary>
    /// <param name="card">要添加的卡牌</param>
    /// <param name="CheckLimited">是否检查堆叠限制</param>
    public void AddSonCard(Card card, bool CheckLimited = false)
    {
        HideCardInfo();
        
        // 检查堆叠数量限制
        if (CheckLimited && GetStacking() + card.GetStacking() > MAX_STACK_COUNT)
        {
            if (card.GetType() == GetType())
            {
                Debug.Log($"堆叠数量已达上限 {MAX_STACK_COUNT}，无法继续堆叠");
                card.transform.position = card.startDragPos;
                return;
            }
        }

        card.Disconnect();
        
        if (sonCard == null)
        {
            // 直接添加子卡牌
            sonCard = card;
            sonCard.fatherArea = this;
            sonCard.SetLayer(currentLayer + 1);
            sonCard.transform.position = sonCardArea.position;
        }
        else
        {
            // 递归添加到子卡牌
            sonCard.AddSonCard(card);
        }
    }

    /// <summary>
    /// 携带子卡牌（拖拽时）
    /// </summary>
    private void TakeSonCard()
    {
        if (sonCard != null)
        {
            HideCardInfo();
            sonCard.col.enabled = false;
            sonCard.MoveTo(sonCardArea.transform.position, 0.009f - sonCard.GetStacking() * 0.002f);
            sonCard.SetLayer(currentLayer + 1);
            sonCard.TakeSonCard();
        }
    }

    /// <summary>
    /// 放置子卡牌（释放时）
    /// </summary>
    private void PutSonCard()
    {
        GetStacking();
        if (sonCard != null)
        {
            sonCard.col.enabled = true;
            sonCard.transform.DOKill();
            sonCard.transform.position = sonCardArea.transform.position;
            sonCard.SetLayer(currentLayer + 1);
            sonCard.PutSonCard();
        }
    }

    #endregion

    #region 层级管理

    /// <summary>
    /// 重置层级设置
    /// </summary>
    protected void ResetLayer()
    {
        for (int i = 0; i < Renderers.Count; i++)
        {
            Renderers[i].sortingLayerID = SortingLayer.NameToID("Card");
            Renderers[i].sortingOrder = 0 - i;
        }
    }

    /// <summary>
    /// 设置卡牌层级
    /// </summary>
    /// <param name="layer">目标层级</param>
    public void SetLayer(int layer)
    {
        currentLayer = layer;
        int targetOrder = layer * 10;
        ResetLayer();
        
        foreach (Renderer renderer in Renderers)
        {
            renderer.sortingOrder += targetOrder;
        }
    }

    #endregion

    #region 卡牌UI显示控制

    /// <summary>
    /// 隐藏渲染器（堆叠时）
    /// </summary>
    private void HideCardInfo()
    {
        for (int i = 1; i < Renderers.Count - 1; i++)
        {
            Renderers[i].gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 显示渲染器（分离时）
    /// </summary>
    private void ShowCardInfo()
    {
        for (int i = 0; i < Renderers.Count; i++)
        {
            Renderers[i].gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// 通知父卡牌显示渲染
    /// </summary>
    private void NotifyParentCardShowCardInfo()
    {
        if (fatherArea != null)
        {
            Card fatherCard = fatherArea as Card;
            fatherCard?.ShowCardInfo();
        }
    }

    /// <summary>
    /// 通知父卡牌隐藏渲染
    /// </summary>
    private void NotifyParentCardHideCardInfo()
    {
        if (fatherArea != null)
        {
            Card fatherCard = fatherArea as Card;
            fatherCard?.HideCardInfo();
        }
    }

    #endregion

    #region 连接管理

    /// <summary>
    /// 断开连接
    /// </summary>
    public void Disconnect()
    {
        if (fatherArea != null)
        {
            // 通知父区域卡牌被移除
            if (fatherArea is Function functionArea)
            {
                functionArea.OnCardRemoved();
            }
            else if (fatherArea is Card fatherCard)
            {
                fatherCard.ShowCardInfo();
            }
            
            fatherArea.sonCard = null;
            fatherArea = null;
        }

        SetLayer(0);
        PutSonCard();
    }

    #endregion

    #region 双击和自动堆叠

    /// <summary>
    /// 检测双击事件
    /// </summary>
    private void CheckForDoubleClick()
    {
        float currentTime = Time.realtimeSinceStartup;
    
        if (currentTime - lastClickTime <= DoubleClickThreshold)
        {
            AutoStackSameTypeCards();
            lastClickTime = 0;
        }
        else
        {
            lastClickTime = currentTime;
        }
    }

    /// <summary>
    /// 自动堆叠同类型卡牌
    /// 在指定半径范围内检测可堆叠的同类型卡牌，并按距离排序后自动堆叠到当前卡牌底部
    /// </summary>
    private void AutoStackSameTypeCards()
    {
        // 使用对象池避免GC - 在指定半径范围内进行圆形碰撞检测
        var hitColliders = Physics2D.OverlapCircleAll(transform.position, StackRadius);
        if (hitColliders.Length == 0) return; // 如果没有检测到碰撞体，直接返回

        // 预计算当前位置，避免在循环中重复访问transform.position
        Vector3 currentPos = transform.position;
    
        // 第一遍遍历：统计有效卡牌数量，避免动态列表的GC分配
        int validCount = 0;
        for (int i = 0; i < hitColliders.Length; i++)
        {
            // 检查碰撞体是否有Card组件且符合堆叠条件
            if (hitColliders[i].TryGetComponent(out Card otherCard) && 
                IsValidCardForStacking(otherCard))
            {
                validCount++;
            }
        }

        // 如果没有有效卡牌，直接返回
        if (validCount == 0) return;
    
        // 创建固定大小的数组来存储有效卡牌引用
        var validCards = new Card[validCount];
        int index = 0;
    
        // 第二遍遍历：填充有效卡牌数组
        for (int i = 0; i < hitColliders.Length && index < validCount; i++)
        {
            if (hitColliders[i].TryGetComponent(out Card otherCard) && 
                IsValidCardForStacking(otherCard))
            {
                validCards[index++] = otherCard;
            }
        }
    
        // 按距离排序：使用平方距离避免开方运算，提高性能
        System.Array.Sort(validCards, (a, b) => 
        {
            float distA = (a.transform.position - currentPos).sqrMagnitude;
            float distB = (b.transform.position - currentPos).sqrMagnitude;
            return distA.CompareTo(distB); // 升序排序，最近的排在前面
        });

        // 限制每次自动堆叠的卡牌数量，防止一次操作堆叠过多卡牌
        int maxStackPerClick = 9;
    
        // 获取当前堆叠的底部卡牌（如果当前卡牌已经在堆叠中）
        Card bottomCard = GetBottomCardOfThisStack();

        // 遍历排序后的有效卡牌进行堆叠操作
        for (int i = 0; i < Mathf.Min(validCards.Length, maxStackPerClick); i++)
        {
            // 检查堆叠数量是否超过最大限制
            if (bottomCard.GetStacking() + validCards[i].GetStacking() <= MAX_STACK_COUNT)
            {
                // 将卡牌堆叠到底部卡牌上
                StackCardToBottom(validCards[i], bottomCard);
            }
        }
    }

    /// <summary>
    /// 检查卡牌是否符合堆叠条件
    /// </summary>
    private bool IsValidCardForStacking(Card otherCard)
    {
        if (otherCard == this) return false;
        if (otherCard.fatherArea != null) return false;
        if (otherCard.sonCard != null) return false;
        if (!IsSameCardType(otherCard)) return false;
        if (!CanDropCards.Contains(otherCard.view.cardData)) return false;
        if (GetStacking() + otherCard.GetStacking() > MAX_STACK_COUNT) return false;
        
        return true;
    }

    /// <summary>
    /// 检查卡牌类型是否相同
    /// </summary>
    private bool IsSameCardType(Card otherCard)
    {
        return view.cardData == otherCard.view.cardData;
    }

    /// <summary>
    /// 将卡牌堆叠到底部
    /// </summary>
    private void StackCardToBottom(Card cardToStack, Card bottomCard)
    {
        if (bottomCard.GetStacking() + cardToStack.GetStacking() > MAX_STACK_COUNT)
        {
            Debug.Log($"堆叠数量已达上限 {MAX_STACK_COUNT}，无法继续堆叠");
            return;
        }
        
        cardToStack.col.enabled = false;
        cardToStack.TakeSonCard();

        Vector3 targetPosition = bottomCard.sonCardArea.position;
        cardToStack.MoveTo(targetPosition, 0.3f);

        StartCoroutine(DelayedStack(cardToStack, bottomCard, 0.03f));
    }

    /// <summary>
    /// 延迟堆叠协程
    /// </summary>
    private IEnumerator DelayedStack(Card cardToStack, Card bottomCard, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        
        bottomCard.AddSonCard(cardToStack, true);
        cardToStack.PutSonCard();
        cardToStack.col.enabled = true;

        Debug.Log($"成功堆叠 {cardToStack.view.cardData.cardName} 到 {bottomCard.view.cardData.cardName}");
    }

    #endregion

    #region 卡牌销毁和移除

    /// <summary>
    /// 删除最底层子卡牌
    /// </summary>
    public void DestroySon()
    {
        if (sonCard != null)
        {
            sonCard.DestroySon();
        }
        else
        {
            DestroyMe();
        }
    }

    /// <summary>
    /// 销毁自身
    /// </summary>
    public void DestroyMe()
    {
        int layer = currentLayer;
        NotifyParentCardShowCardInfo();
        
        sonCard?.GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.9f, 1.9f), 0.2f);
        Disconnect();
        SetLayer(layer);
        StartCoroutine(DeathAnimation());
    }

    /// <summary>
    /// 死亡动画协程
    /// </summary>
    protected virtual IEnumerator DeathAnimation()
    {
        col.enabled = false;
        Transform targetTransform = transform;
    
        Sequence deathSequence = DOTween.Sequence().SetUpdate(true);
    
        deathSequence.Append(targetTransform.DOScale(targetTransform.localScale * 1.3f, 0.05f)
            .SetEase(Ease.OutBack));
    
        deathSequence.Append(targetTransform.DOScale(Vector3.zero, 0.25f)
            .SetEase(Ease.InBack));
    
        deathSequence.Join(targetTransform.DOShakePosition(0.2f, 0.3f, 20, 90f, false, true));

        yield return deathSequence.WaitForCompletion(true);
    
        if (HomeManager == null)
        {
            Destroy(gameObject);
        }
        else
        {
            HomeManager.ReturnItem(gameObject);
        }
    }

    /// <summary>
    /// 移出卡牌
    /// </summary>
    public void GetOut(Vector3 target, float duration)
    {
        Disconnect();
        StartCoroutine(GetOutAnimation(target, duration));
        AudioManager.Instance.PlaySFX(1);
    }

    /// <summary>
    /// 移出动画协程
    /// </summary>
    private IEnumerator GetOutAnimation(Vector3 target, float duration)
    {
        TakeSonCard();

        Tween tween = transform.DOMove(target, duration).SetUpdate(true);

        while (tween != null && tween.IsActive() && tween.IsPlaying())
        {
            TakeSonCard();
            yield return null;
        }

        PutSonCard();
    
        if (tween != null && tween.IsActive())
        {
            yield return tween.WaitForCompletion(true);
        }
    
        CheckCollidersInRadius();
    }

    #endregion

    #region 碰撞体检测

    /// <summary>
    /// 检测周围碰撞体并调整层级
    /// </summary>
    protected void CheckCollidersInRadius()
    {
        Collider2D[] colliders = Physics2D.OverlapBoxAll(transform.position, new Vector2(1.5f, 2.4f), 0f);

        foreach (Collider2D other in colliders)
        {
            Card cardComponent = other.GetComponent<Card>();
            if (cardComponent != null && fatherArea == null && sonCard == null)
            {
                if (cardComponent != this)
                {
                    if(currentLayer>cardComponent.currentLayer) continue;
                    SetLayer(cardComponent.currentLayer+1);
                }
            }
        }
    }

    #endregion

    #region 堆叠信息获取

    /// <summary>
    /// 获取当前堆叠的最底层卡牌
    /// </summary>
    private Card GetBottomCardOfThisStack()
    {
        if (fatherArea != null && fatherArea is Card parentCard)
        {
            return parentCard.GetBottomCardOfThisStack();
        }
        
        Card current = this;
        while (current.sonCard != null)
        {
            current = current.sonCard;
        }
        return current;
    }

    /// <summary>
    /// 获取当前堆叠的最底层卡牌（公共版本）
    /// </summary>
    public Card GetBottomCardOnThisStack()
    {
        if (fatherArea != null && fatherArea is Card parentCard)
        {
            return parentCard.GetBottomCardOnThisStack();
        }
        
        return this;
    }

    /// <summary>
    /// 获取堆叠数量
    /// </summary>
    public int GetStacking()
    {
        int total = StackAmount;
        Card current = sonCard;
        var visited = new HashSet<Card> { this };
    
        while (current != null && !visited.Contains(current))
        {
            visited.Add(current);
            total += current.StackAmount;
            current = current.sonCard;
        
            // 安全限制
            if (visited.Count > 1000) break;
        }
        return total;
    }

    /// <summary>
    /// 获取总工作速度
    /// </summary>
    public float GetAllWorkingSpeed()
    {
        float total = workingSpeed;
        Card current = sonCard;
        var visited = new HashSet<Card> { this };
    
        while (current != null && !visited.Contains(current))
        {
            visited.Add(current);
            total += current.workingSpeed;
            current = current.sonCard;
        }
        return total;
    }

    /// <summary>
    /// 获取单卡工作速度
    /// </summary>
    public float GetWorkingSpeed()
    {
        return workingSpeed;
    }

    /// <summary>
    /// 获取总价值
    /// </summary>
    public int GetTotalValue()
    {
        int total = CardValue;
        Card current = sonCard;
        var visited = new HashSet<Card> { this };
    
        while (current != null && !visited.Contains(current))
        {
            visited.Add(current);
            total += current.CardValue;
            current = current.sonCard;
        }
        return total;
    }

    /// <summary>
    /// 获取所有卡牌数据统计
    /// </summary>
    public Dictionary<CardData, int> GetAllCardDataCount()
    {
        Dictionary<CardData, int> cardDataCount = new Dictionary<CardData, int>();
        
        if (view != null && view.cardData != null)
        {
            CardData myCardData = view.cardData;
            cardDataCount[myCardData] = cardDataCount.ContainsKey(myCardData) ? cardDataCount[myCardData] + 1 : 1;
        }
        
        Card current = sonCard;
        while (current != null)
        {
            if (current.view != null && current.view.cardData != null)
            {
                CardData cardData = current.view.cardData;
                cardDataCount[cardData] = cardDataCount.ContainsKey(cardData) ? cardDataCount[cardData] + 1 : 1;
            }
            current = current.sonCard;
        }
        
        return cardDataCount;
    }

    /// <summary>
    /// 获取堆叠卡牌列表
    /// </summary>
    public List<Card> GetStackCardList()
    {
        List<Card> cardList = new List<Card>();
        Card bottomCard = GetBottomCardOnThisStack();
    
        Card current = bottomCard;
        while (current != null)
        {
            cardList.Add(current);
            current = current.sonCard;
        }
    
        return cardList;
    }

    /// <summary>
    /// 获取堆叠完整信息
    /// </summary>
    public (List<Card> cardList, int totalValue, float totalWorkingSpeed) GetStackInfo()
    {
        List<Card> cardList = GetStackCardList();
        Card bottomCard = GetBottomCardOnThisStack();
    
        int totalValue = bottomCard.GetTotalValue();
        float totalWorkingSpeed = bottomCard.GetAllWorkingSpeed();
    
        return (cardList, totalValue, totalWorkingSpeed);
    }

    #endregion

    #region 对象池接口实现

    /// <summary>
    /// 返回对象池时的清理
    /// </summary>
    public void OnReturnToPool()
    {
        transform.DOKill();
        SetLayer(0);
        StackAmount = 1;
        col.enabled = true;
    }

    /// <summary>
    /// 从对象池取出时的初始化
    /// </summary>
    public void OnGetFromPool()
    {
        transform.localScale = new Vector3(1, 1, 1);
        Disconnect();
    }

    #endregion

    #region 工具方法

    /// <summary>
    /// 获取卡牌视图
    /// </summary>
    public CardView GetCardView()
    {
        return view;
    }

    #endregion

    /// <summary>
    /// 销毁时的清理
    /// </summary>
    protected virtual void OnDestroy()
    {
        transform.DOKill();
        StopAllCoroutines();
    }
}