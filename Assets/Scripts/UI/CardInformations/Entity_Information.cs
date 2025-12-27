using UnityEngine;

/// <summary>
/// 实体卡牌信息：处理具有状态（血量、攻击力等）的卡牌信息显示
/// </summary>
public class Entity_Information : CardInformation
{
    private Entity_Stats stats;
    private string _name;
    private string _description;
    private string _skillDescription;

    protected override void Start()
    {
        stats = GetComponent<Entity_Stats>();
        base.Start();
        
        // 注册血量变化事件
        if (stats != null)
        {
            stats.OnHealthChange += OnHealthChanged;
        }
    }

    /// <summary>
    /// 初始化实体卡牌的具体信息
    /// </summary>
    protected override void InitializeCardData()
    {
        if (stats == null) return;

        // 收集静态信息
        _name = stats.Name;
        _description = stats.Description;
        _skillDescription = stats.SkillDescription;
    }

    /// <summary>
    /// 刷新卡牌显示：构建显示文本并触发UI更新
    /// </summary>
    protected override void RefreshCardDisplay()
    {
        if (stats == null) return;

        // 构建显示文本
        Title = _name;
        Description = BuildDescriptionText();
        base.RefreshCardDisplay(); // 触发UI更新
    }

    /// <summary>
    /// 构建描述文本
    /// </summary>
    private string BuildDescriptionText()
    {
        string hpText = $"生命值: {stats.CurrentHealth}/{stats.MaxHealth}";
        string defendText = BuildDefendText();
        string attackText = $"攻击: {stats.Attack}";
        string moveText = $"移动速度: {stats.GetMoveText()}";
        if(_skillDescription =="") _skillDescription = "无";
        return $"{_description}\n{hpText}\n{defendText}\n{attackText}  {moveText}\n技能: {_skillDescription}";
    }

    private string BuildDefendText()
    {
        if (stats.GetDefendValue() == 0)
            return $"抗性:无";
        else
        {
            return $"抗性:{stats.defendType}({stats.GetDefendValue()})";
        }
    }

    /// <summary>
    /// 血量变化回调
    /// </summary>
    private void OnHealthChanged(int health)
    {
        RefreshCardDisplay(); // 直接刷新整个显示
    }

    /// <summary>
    /// 对象销毁时清理事件订阅
    /// </summary>
    private void OnDestroy()
    {
        if (stats != null)
        {
            stats.OnHealthChange -= OnHealthChanged;
        }
    }
}