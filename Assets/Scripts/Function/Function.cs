using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Function : MonoBehaviour,IFunctionArea
{
    [SerializeField] protected bool CanCheck=true;//能否检查数量
    [SerializeField] protected int SonAmount;//子卡牌的数量
    public bool CanDrop { get; set; } = true;//能否放置
    [field: SerializeField] public List<CardData> CanDropCards { get;set;}//可防止的子卡牌列表
    [field:SerializeField] public Card sonCard { get; set; }//子卡牌
    
    // 添加性能优化字段
    protected bool needsUpdate = false;
    protected float lastUpdateTime = 0f;
    protected const float UPDATE_INTERVAL = 0.1f; // 限频更新
    
    
    protected virtual void Update()
    {
        if (needsUpdate && Time.unscaledTime- lastUpdateTime >= UPDATE_INTERVAL)
        {
            ProcessUpdate();
            lastUpdateTime = Time.unscaledTime;
        }
        
        ProcessContinueUpdate();
    }
    
    
    public virtual void OnCardDrop(Card card)//放置方法
    {
        card.Disconnect();//断开链接
        sonCard = card;//引用子卡牌
        sonCard.SetLayer(0);//设置层级
        sonCard.fatherArea = this;//设置子卡牌的父卡牌
        sonCard.transform.position = new Vector3(transform.position.x, transform.position.y,transform.position.z-.1f);//更新子卡牌位置
        // 标记需要更新
        needsUpdate = true;
    }
    // 卡牌移除方法
    public virtual void OnCardRemoved()
    {
        sonCard = null;
        needsUpdate = false;
    }
    // 子类重写这个方法来处理业务逻辑
    protected virtual void ProcessUpdate()
    {
        //限制频率更新
    }
    protected virtual void ProcessContinueUpdate()
    {
        //每帧更新
    }
    protected virtual void CreateGameObject(GameObject g)
    {
        AudioManager.Instance.PlaySFX(3);
        GameObject a = Instantiate(g, transform.position, Quaternion.identity, CardManager.Instance.Card);
        a.transform.DOMove(TrueRandom.GetRandomPointBetweenRadii(transform.position, .9f, 1.9f), .2f).SetUpdate(true);
    }
    
    protected virtual IEnumerator DestroySon(int amount)
    {
        CanDrop = false;
        CanCheck = false;
        for (int j = 0; j < amount; j++)
        {
            if (sonCard != null)
            {
                sonCard.DestroySon();
                yield return new WaitForSecondsRealtime(0.07f);
            }
        }
        CanCheck = true;
        CanDrop = true;
        needsUpdate = true; // 处理完成后可能需要再次更新
    }

    
}
