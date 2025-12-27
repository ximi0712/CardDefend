using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Sale_Infomation : CardInformation
{
    // 销售区域组件
    private SaleArea saleArea;
    
    // 卡牌显示信息
    private string _name;           // 卡牌名称
    private string _description;    // 卡牌描述
    
    // 卡牌列表
    private List<GameObject> materialList = new List<GameObject>();  // 普通卡牌列表
    private List<GameObject> rarityList = new List<GameObject>();    // 稀有卡牌列表

    /// <summary>
    /// 初始化卡片信息
    /// </summary>
    protected override void Start()
    {
        saleArea = GetComponent<SaleArea>();
        base.Start();
    }

    /// <summary>
    /// 初始化卡片数据
    /// </summary>
    protected override void InitializeCardData()
    {
        if (saleArea == null) return;
        _name = "卡包商店";
        _description = BuildDescriptionText();
    }

    /// <summary>
    /// 刷新卡片显示
    /// </summary>
    protected override void RefreshCardDisplay()
    {
        Title = _name;
        Description = _description;
        base.RefreshCardDisplay();
    }

    /// <summary>
    /// 构建卡包描述文本
    /// </summary>
    /// <returns>卡包描述信息</returns>
    private string BuildDescriptionText()
    {
        // 检查销售区域是否可用
        if (saleArea == null || (saleArea.GetFatherSaleArea() != null && saleArea.GetFatherSaleArea().Saled == false)) 
            return "? ? ?";
        
        // 清空列表，避免重复添加
        materialList.Clear();
        rarityList.Clear();
        
        // 收集所有卡包中的卡牌信息
        foreach (var packData in saleArea.GetPackList())
        {
            // 添加普通卡牌
            foreach (var material in packData.NormalCardList)
            {
                if (material != null && !materialList.Contains(material))
                {
                    materialList.Add(material);
                }
            }

            // 添加稀有卡牌
            foreach (var rarity in packData.RarityCardList)
            {
                if (rarity != null && !rarityList.Contains(rarity))
                {
                    rarityList.Add(rarity);
                }
            }
        }

        // 构建描述文本
        StringBuilder descriptionBuilder = new StringBuilder();
        
        // 构建普通卡描述
        descriptionBuilder.Append("普通卡:");
        StringBuilder normalCardsBuilder = new StringBuilder();
        foreach (var material in materialList)
        {
            if (material != null)
            {
                Card cardComponent = material.GetComponent<Card>();
                if (cardComponent != null && cardComponent.GetCardView() != null && cardComponent.GetCardView().cardData != null)
                {
                    string cardName = cardComponent.GetCardView().cardData.cardName;
                    if (normalCardsBuilder.Length > 0)
                    {
                        normalCardsBuilder.Append("，"); // 使用中文逗号分隔
                    }
                    normalCardsBuilder.Append(cardName);
                }
            }
        }
        
        if (normalCardsBuilder.Length > 0)
        {
            descriptionBuilder.Append(normalCardsBuilder.ToString());
            descriptionBuilder.Append("。"); // 句号结尾
        }
        else
        {
            descriptionBuilder.Append("无...");
        }

        // 构建稀有卡描述
        descriptionBuilder.Append("\n稀有卡:");
        StringBuilder rareCardsBuilder = new StringBuilder();
        foreach (var rarity in rarityList)
        {
            if (rarity != null)
            {
                Card cardComponent = rarity.GetComponent<Card>();
                if (cardComponent != null && cardComponent.GetCardView() != null && cardComponent.GetCardView().cardData != null)
                {
                    string cardName = cardComponent.GetCardView().cardData.cardName;
                    if (rareCardsBuilder.Length > 0)
                    {
                        rareCardsBuilder.Append("，"); // 使用中文逗号分隔
                    }
                    rareCardsBuilder.Append(cardName);
                }
            }
        }
        
        if (rareCardsBuilder.Length > 0)
        {
            descriptionBuilder.Append(rareCardsBuilder.ToString());
            descriptionBuilder.Append("。"); // 句号结尾
        }
        else
        {
            descriptionBuilder.Append("无...");
        }

        return descriptionBuilder.ToString();
    }
}