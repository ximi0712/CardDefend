using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ToolCard_Information : CardInformation
{
    // 工具卡牌组件
    ToolCard toolCard;
    
    // 堆叠卡牌列表
    List<Card> StackCardList;
    
    // 卡牌显示信息
    private string _name;           // 卡牌名称
    private string _description;    // 卡牌描述
    private int _value;             // 卡牌价值
    private float speed;            // 采集速度

    /// <summary>
    /// 初始化卡片信息
    /// </summary>
    protected override void Start()
    {
        toolCard = GetComponent<ToolCard>();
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
        Value = _value + "￥";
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
        var (cardList, totalValue, totalSpeed) = toolCard.GetStackInfo();
        StackCardList = cardList;
        
        // 根据堆叠数量设置不同的显示
        if (StackCardList.Count < 2)
        {
            // 单张卡牌
            speed = toolCard.GetWorkingSpeed();
            _name = toolCard.GetCardView().cardData.cardName;
            _description = toolCard.description + $"\n采集速度:{speed}";
            _value = toolCard.GetCardView().cardData.CardValue;
        }
        else
        {
            Debug.Log("0000000");
            // 堆叠卡牌
            speed = totalSpeed;
            _name = $"堆叠卡牌 x{StackCardList.Count}";
            _description = BuildDescriptionText() + $"\n采集速度:{speed}";
            _value = totalValue;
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