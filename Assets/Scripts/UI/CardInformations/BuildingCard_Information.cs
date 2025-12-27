using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class BuildingCard_Information : CardInformation
{
    // 建筑卡牌组件
    BuildingCard buildingCard;
    // 射击子弹组件（用于攻击型建筑）
    private ShootBullet shootBullet;
    // 射击士兵组件（用于兵营型建筑）
    private ShootSoldier _shootSoldier;
    
    // 卡牌显示信息
    private string _name;           // 卡牌名称
    private string _description;    // 卡牌描述
    private string _value;          // 卡牌价值
    
    // 堆叠卡牌列表
    List<Card> StackCardList;

    /// <summary>
    /// 初始化卡片信息
    /// </summary>
    protected override void Start()
    {
        buildingCard = GetComponent<BuildingCard>();
        shootBullet = GetComponentInChildren<ShootBullet>();
        _shootSoldier = GetComponentInChildren<ShootSoldier>();
        base.Start();
    }

    /// <summary>
    /// 初始化卡片数据
    /// </summary>
    protected override void InitializeCardData()
    {
        RefreshCardInfo();
    }

    /// <summary>
    /// 刷新卡片显示
    /// </summary>
    protected override void RefreshCardDisplay()
    {
        Title = _name;
        Description = _description;
        Value = _value;
        base.RefreshCardDisplay();
    }

    /// <summary>
    /// 鼠标悬停时刷新信息
    /// </summary>
    protected override void OnMouseEnter()
    {
        RefreshCardInfo();
        RefreshCardDisplay();
        base.OnMouseEnter();
    }

    /// <summary>
    /// 刷新卡牌信息
    /// </summary>
    private void RefreshCardInfo()
    {
        // 获取堆叠信息
        var (cardList, totalValue, speed) = buildingCard.GetStackInfo();
        StackCardList = cardList;
        
        // 根据堆叠数量设置不同的显示
        if (StackCardList.Count < 2)
        {
            // 单张卡牌
            _name = buildingCard.GetCardView().cardData.cardName;
            _description = BuildAloneDescriptionText();
            _value = buildingCard.GetCardView().cardData.CardValue + "￥";
        }
        else
        {
            // 堆叠卡牌
            _name = $"堆叠卡牌 x{StackCardList.Count}";
            _description = BuildDescriptionText();
            _value = totalValue + "￥";
        }
    }

    /// <summary>
    /// 构建单张卡牌描述文本
    /// </summary>
    /// <returns>单张卡牌描述</returns>
    private string BuildAloneDescriptionText()
    {
        if (shootBullet != null)
        {
            // 攻击型建筑描述
            return $"攻击力:{shootBullet.GetMinDamage()}-{shootBullet.GetMaxDamage()}" +
                   $"\n攻击速度:{shootBullet.GetAttackCooldown()}" +
                   $"\n伤害类型:{shootBullet.GetDamageType().ToString()}" +
                   $"\n攻击范围:{shootBullet.GetRadius()}";
        }
        else
        {
            // 兵营型建筑描述
            return $"兵种:{_shootSoldier.GetSolider().GetComponent<Entity_Stats>().Name}" +
                   $"\n复活时间:{_shootSoldier.GetSoliderCoolDown()}";
        }
    }

    /// <summary>
    /// 构建堆叠卡牌描述文本
    /// </summary>
    /// <returns>堆叠卡牌描述</returns>
    private string BuildDescriptionText()
    {
        if (StackCardList == null || StackCardList.Count == 0)
            return "无卡牌信息";
        
        // 统计每种卡牌的数量
        Dictionary<string, int> cardCount = new Dictionary<string, int>();
        foreach (var card in StackCardList)
        {
            if (card?.GetCardView()?.cardData != null)
            {
                string cardName = card.GetCardView().cardData.cardName;
                if (cardCount.ContainsKey(cardName))
                {
                    cardCount[cardName]++;
                }
                else
                {
                    cardCount[cardName] = 1;
                }
            }
        }
        
        // 构建描述文本
        StringBuilder descriptionBuilder = new StringBuilder();
        bool firstCard = true;
        
        foreach (var kvp in cardCount)
        {
            if (!firstCard)
            {
                descriptionBuilder.Append("，");
            }
            
            if (kvp.Value > 1)
            {
                descriptionBuilder.Append($"{kvp.Key} x{kvp.Value}");
            }
            else
            {
                descriptionBuilder.Append(kvp.Key);
            }
            
            firstCard = false;
        }
        
        descriptionBuilder.Append("。");
        
        return descriptionBuilder.ToString();
    }
}