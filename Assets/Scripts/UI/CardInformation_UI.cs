using TMPro;
using UnityEngine;

/// <summary>
/// 卡牌信息UI管理器：负责显示和更新卡牌信息界面
/// 使用单例模式确保全局只有一个UI实例
/// </summary>
public class CardInformation_UI : Singleton<CardInformation_UI>
{
    [Header("UI组件引用")]
    [SerializeField] private TextMeshProUGUI titleText;// 标题文本组件
    [SerializeField] private TextMeshProUGUI descriptionText;  // 描述文本组件  
    [SerializeField] private TextMeshProUGUI valueText;// 数值文本组件

    [Header("状态跟踪")]
    private CardInformation currentCard;  // 当前正在显示的卡牌引用

    /// <summary>
    /// 进入显示模式：开始显示指定卡牌的信息
    /// </summary>
    /// <param name="card">要显示信息的卡牌对象</param>
    public void Enter(CardInformation card)
    {
        // 如果之前正在显示其他卡牌，先取消其更新订阅
        if (currentCard != null)
            currentCard.OnInformationUpdated -= UpdateUI;

        // 设置新的当前卡牌并订阅其更新事件
        currentCard = card;
        currentCard.OnInformationUpdated += UpdateUI;
        
        // 立即更新UI显示
        UpdateUI(card);
    }

    /// <summary>
    /// 退出显示模式：停止显示当前卡牌信息
    /// </summary>
    public void Exit()
    {
        // 安全地取消事件订阅
        if (currentCard != null)
        {
            currentCard.OnInformationUpdated -= UpdateUI;
            currentCard = null;
        }
        
        // 清除UI显示内容
        ClearUI();
    }

    /// <summary>
    /// 更新UI显示：根据卡牌数据刷新所有文本内容
    /// </summary>
    /// <param name="card">提供显示数据的卡牌对象</param>
    private void UpdateUI(CardInformation card)
    {
        // 设置各个文本组件的内容
        titleText.text = card.Title;
        descriptionText.text = card.Description;
        if (card.Value=="") valueText.text = "无法出售";
        else
        {
            valueText.text = card.Value;
        }
        // 可以在这里添加额外的UI效果，如动画、颜色变化等
    }

    /// <summary>
    /// 清除UI显示：将所有文本重置为默认状态
    /// </summary>
    private void ClearUI()
    {
        titleText.text = "... ...";
        descriptionText.text = "... ...";
        valueText.text = "... ...";
        
        // 可以在这里添加清除时的过渡动画
    }

    /// <summary>
    /// 对象销毁时调用：确保事件订阅被正确清理，防止内存泄漏
    /// </summary>
    private void OnDestroy()
    {
        // 安全地取消当前卡牌的事件订阅
        if (currentCard != null)
            currentCard.OnInformationUpdated -= UpdateUI;
    }
}