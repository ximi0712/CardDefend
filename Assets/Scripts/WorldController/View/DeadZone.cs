using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DeadZone : MonoBehaviour
{
    [Header("移动设置")]
    [SerializeField] private float moveDuration = 0.1f; // 移动的持续时间
    [SerializeField] private float moveDistance = 2f;   // 移动的距离
    [SerializeField] private float triggerDelay = 0.2f; // 触发延迟时间
    
    [Header("移动方向配置")]
    [SerializeField] private Direction moveDirection = Direction.Down; // 选择移动方向
    
    private enum Direction
    {
        Down,
        Up,
        Left,
        Right
    }
    
    // 存储卡牌和对应的协程
    private Dictionary<Card, Coroutine> cardCoroutines = new Dictionary<Card, Coroutine>();
    // 存储卡包和对应的协程
    private Dictionary<CardPackView, Coroutine> cardPackCoroutines = new Dictionary<CardPackView, Coroutine>();
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 检查碰撞对象是否为Card
        if (other.TryGetComponent(out Card card))
        {
            HandleCardEnter(card);
        }
        // 检查碰撞对象是否为CardPack
        else if (other.TryGetComponent(out CardPackView cardPackView))
        {
            HandleCardPackEnter(cardPackView);
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        // 检查碰撞对象是否为Card
        if (other.TryGetComponent(out Card card))
        {
            HandleCardExit(card);
        }
        // 检查碰撞对象是否为CardPack
        else if (other.TryGetComponent(out CardPackView cardPackView))
        {
            HandleCardPackExit(cardPackView);
        }
    }
    
    /// <summary>
    /// 处理卡牌进入
    /// </summary>
    private void HandleCardEnter(Card card)
    {
        // 如果卡牌已经在字典中，先停止之前的协程
        if (cardCoroutines.ContainsKey(card))
        {
            StopCoroutine(cardCoroutines[card]);
            cardCoroutines.Remove(card);
        }
        
        // 启动新的延迟触发协程
        Coroutine coroutine = StartCoroutine(DelayedCardTrigger(card));
        cardCoroutines[card] = coroutine;
    }
    
    /// <summary>
    /// 处理卡包进入
    /// </summary>
    private void HandleCardPackEnter(CardPackView cardPackView)
    {
        // 如果卡包已经在字典中，先停止之前的协程
        if (cardPackCoroutines.ContainsKey(cardPackView))
        {
            StopCoroutine(cardPackCoroutines[cardPackView]);
            cardPackCoroutines.Remove(cardPackView);
        }
        
        // 启动新的延迟触发协程
        Coroutine coroutine = StartCoroutine(DelayedCardPackTrigger(cardPackView));
        cardPackCoroutines[cardPackView] = coroutine;
    }
    
    /// <summary>
    /// 处理卡牌离开
    /// </summary>
    private void HandleCardExit(Card card)
    {
        // 如果卡牌离开触发器，停止对应的协程
        if (cardCoroutines.ContainsKey(card))
        {
            StopCoroutine(cardCoroutines[card]);
            cardCoroutines.Remove(card);
        }
    }
    
    /// <summary>
    /// 处理卡包离开
    /// </summary>
    private void HandleCardPackExit(CardPackView cardPackView)
    {
        // 如果卡包离开触发器，停止对应的协程
        if (cardPackCoroutines.ContainsKey(cardPackView))
        {
            StopCoroutine(cardPackCoroutines[cardPackView]);
            cardPackCoroutines.Remove(cardPackView);
        }
    }
    
    /// <summary>
    /// 延迟触发卡牌移动
    /// </summary>
    private IEnumerator DelayedCardTrigger(Card card)
    {
        // 等待指定的延迟时间
        yield return new WaitForSeconds(triggerDelay);
        
        // 延迟结束后执行移动逻辑
        Vector3 targetPosition = card.transform.position + GetDirectionVector() * (moveDistance + Random.Range(-1f, 1f));

        if (card.fatherArea == null)
        {
            // 调用Card的GetOut方法，使其向目标位置移动
            card.transform.DOKill();
            card.GetOut(targetPosition, moveDuration);
        }


        // 从字典中移除
        cardCoroutines.Remove(card);
    }
    
    /// <summary>
    /// 延迟触发卡包移动
    /// </summary>
    private IEnumerator DelayedCardPackTrigger(CardPackView cardPackView)
    {
        // 等待指定的延迟时间
        yield return new WaitForSeconds(triggerDelay);
        
        // 延迟结束后执行移动逻辑
        Vector3 targetPosition = cardPackView.transform.position + GetDirectionVector() * (moveDistance + Random.Range(-1f, 1f));
        
        // 使用DOMove移动卡包
        cardPackView.transform.DOKill();
        cardPackView.transform.DOMove(targetPosition, moveDuration)
            .SetEase(Ease.OutCubic);
        
        // 从字典中移除
        cardPackCoroutines.Remove(cardPackView);
    }
    
    /// <summary>
    /// 获取方向向量
    /// </summary>
    private Vector3 GetDirectionVector()
    {
        switch (moveDirection)
        {
            case Direction.Down:
                return Vector3.down;
            case Direction.Up:
                return Vector3.up;
            case Direction.Left:
                return Vector3.left;
            case Direction.Right:
                return Vector3.right;
            default:
                return Vector3.down;
        }
    }
    
    private void OnDestroy()
    {
        // 清理所有卡牌协程
        foreach (var coroutine in cardCoroutines.Values)
        {
            if (coroutine != null)
                StopCoroutine(coroutine);
        }
        cardCoroutines.Clear();
        
        // 清理所有卡包协程
        foreach (var coroutine in cardPackCoroutines.Values)
        {
            if (coroutine != null)
                StopCoroutine(coroutine);
        }
        cardPackCoroutines.Clear();
    }
}