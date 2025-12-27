using System;
using UnityEngine;

/// <summary>
/// 卡牌信息基类：负责管理单张卡牌的数据和鼠标交互事件
/// 所有具体卡牌类型都应继承自此基类
/// </summary>
public abstract class CardInformation : MonoBehaviour
{
    // 卡牌标题
    public string Title { get; protected set; } = "...";
    
    // 卡牌详细描述
    public string Description { get; protected set; } = "...";
    
    // 卡牌售价
    public string Value { get; protected set; } = "";

    // 信息更新事件：当卡牌数据发生变化时触发
    public event Action<CardInformation> OnInformationUpdated;



    /// <summary>
    /// 游戏对象启动时调用：初始化卡牌信息
    /// </summary>
    protected virtual void Start()
    {
        InitializeCardData();    // 初始化卡牌数据
        RefreshCardDisplay();    // 刷新显示并通知UI
    }

    /// <summary>
    /// 初始化卡牌数据：抽象方法，子类必须实现以设置具体的卡牌数据
    /// </summary>
    protected abstract void InitializeCardData();

    /// <summary>
    /// 刷新卡牌显示：设置最终的显示文本并触发UI更新
    /// </summary>
    protected virtual void RefreshCardDisplay()
    {
        UpdateUI();
    }

    /// <summary>
    /// 触发UI更新：当卡牌数据变化时调用此方法来通知UI刷新显示
    /// </summary>
    protected void UpdateUI()
    {
        OnInformationUpdated?.Invoke(this);
    }

    /// <summary>
    /// 鼠标进入卡牌区域时触发：通知UI显示此卡牌的信息
    /// </summary>
    protected virtual void OnMouseEnter()
    {
        CardInformation_UI.Instance.Enter(this);
    }

    /// <summary>
    /// 鼠标离开卡牌区域时触发：通知UI清除显示的卡牌信息
    /// </summary>
    protected virtual void OnMouseExit()
    {
        CardInformation_UI.Instance.Exit();
    }
}