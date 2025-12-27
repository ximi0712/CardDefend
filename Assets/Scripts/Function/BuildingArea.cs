using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BuildingArea : Function
{
    [SerializeField] private Renderer NameText;
    
    private void Start()
    {
        NameText.sortingLayerID = SortingLayer.NameToID("Area");
        NameText.sortingOrder = 9;
    }
    
    /// <summary>
    /// 当卡牌放置到建筑区域时触发
    /// </summary>
    /// <param name="card">被放置的卡牌</param>
    public override void OnCardDrop(Card card)
    {
        base.OnCardDrop(card);
        // 如果当前已有子卡牌，则将其移出
        if (sonCard.sonCard != null)
        {
            sonCard.GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, .9f, 1.9f), .2f);
        }
    }

    [field:SerializeField] public List<Transform> targets { get; private set; }

    /// <summary>
    /// 获取最后一个目标变换
    /// </summary>
    /// <returns>最后一个目标变换</returns>
    public Transform GetLastTransformTarget()
    {
        return targets[targets.Count - 1];
    }

    /// <summary>
    /// 获取所有目标变换
    /// </summary>
    /// <returns>所有目标变换的列表</returns>
    public List<Transform> GetAllTransformTarget()
    {
        return targets;
    }
}