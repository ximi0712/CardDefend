using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class RecycleArea : Function
{
    [SerializeField] private GameObject goldCardPrefab;
    [SerializeField] private string poolKey;
    private ItemManager _itemManager;
    
    // 简单状态控制
    private bool isProcessing = false;

    private void Start()
    {
        _itemManager = ItemManager.GetManager(poolKey);
    }

    // 重写基类的ProcessUpdate方法
    protected override void ProcessUpdate()
    {
        if (isProcessing || sonCard == null) return;
        
        isProcessing = true;
        StartCoroutine(ProcessRecycle());
    }

    private IEnumerator ProcessRecycle()
    {
        CanCheck = false;
        
        int totalValue = sonCard.GetTotalValue();
        // 同时创建金币和销毁卡牌
        yield return StartCoroutine(ProcessGoldCreation(totalValue));
        
        CanCheck = true;
        isProcessing = false;
        needsUpdate = true; // 检查是否还有卡牌需要处理
    }

    private IEnumerator ProcessGoldCreation(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            // 创建金币
            CreateGameObject(goldCardPrefab);
            
            // 销毁卡牌（如果还有卡牌）
            if (sonCard != null)
            {
                sonCard.DestroySon();
            }
            
            // 每个操作间隔30ms（保持原有节奏）
            yield return new WaitForSecondsRealtime(0.03f);
        }
    }

    // 重写卡牌移除方法
    public override void OnCardRemoved()
    {
        if (isProcessing)
        {
            isProcessing = false;
        }
        base.OnCardRemoved();
    }

    protected virtual void CreateGameObject(GameObject g)
    {
        AudioManager.Instance.PlaySFX(3);
        Card a = null;
        if (_itemManager == null)
        {
            a = Instantiate(g, transform.position, Quaternion.identity).GetComponent<Card>();
        }
        else
        {
            a = _itemManager.GetItem(transform.position, Quaternion.identity).GetComponent<Card>();
        }
        a.GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, .9f, 1.9f), .2f);
    }
}