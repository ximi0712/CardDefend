using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class CardPack
{
    // 卡包类
    
    public readonly CardPackData cardData; // 引用卡包数据
    
    // 公共属性
    public string Name => cardData.Name; // 卡包名
    public Sprite Icon => cardData.Icon; // 卡包图标
    public List<GameObject> NormalCardList => cardData.NormalCardList; // 普通卡牌列表（只读）
    public List<GameObject> RarityCardList => cardData.RarityCardList; // 稀有卡牌列表（只读）
    public int Amount { get; private set; } // 卡牌数量
    public int rarityCardChance { get; private set; } // 稀有牌概率
    
    // 私有字段
    private List<GameObject> availableNormalCards; // 可用的普通卡牌列表
    private bool useAllCards => cardData.UseAllCards;
    
    public CardPack(CardPackData cardData)
    {
        this.cardData = cardData; // 初始化
        
        // 创建普通卡牌副本，避免修改原始 ScriptableObject
        availableNormalCards = new List<GameObject>(cardData.NormalCardList);
        
        // 如果 useAllCards 为 true，Amount = 列表长度；否则使用随机数量
        if (useAllCards)
        {
            Amount = availableNormalCards.Count;
        }
        else
        {
            Amount = Mathf.Max(1, cardData.Amount + Random.Range(-1, 1)); // 卡包容量
        }
        
        rarityCardChance = Math.Clamp(cardData.RarityCardChance, 0, 100); // 稀有牌概率
    }
    
    public GameObject GetCard() // 获取卡牌--返回卡牌游戏物体
    {
        if (Amount <= 0) return null; // 判断数量
        Amount--; // 数量--

        if (useAllCards)
        {
            if (availableNormalCards.Count == 0) return null;
            
            var card = availableNormalCards[0];
            availableNormalCards.RemoveAt(0);
            return card;
        }

        // 随机值或者稀有列表为空则返回普通列表中的卡牌物体
        if (Random.Range(0, 100) < rarityCardChance && RarityCardList != null && RarityCardList.Count > 0)
        {
            return GetRandomCard(RarityCardList);
        }
        
        return GetRandomCard(NormalCardList);
    }
    
    private GameObject GetRandomCard(List<GameObject> cardList)
    {
        if (cardList.Count == 0) return null;
        int randomIndex = Random.Range(0, cardList.Count);
        return cardList[randomIndex];
    }
}