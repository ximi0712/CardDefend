using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICardDropArea 
{
    Card sonCard { get; set; }//子卡牌
    bool CanDrop { get; set; }
    List<CardData> CanDropCards { get;set;}//可以放置的卡牌类型列表
    void OnCardDrop(Card card);//放置方法
}
