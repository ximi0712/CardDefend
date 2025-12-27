using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Entity_UI : MonoBehaviour
{
    [Header("UI配置")]
    [SerializeField] private SpriteRenderer FxImage; // 特效图片
    [field:SerializeField] public TMP_Text NameText { private set; get; } // 名字文本
    [field: SerializeField] public TMP_Text AttackText { private set; get; } // 攻击力文本
    [field: SerializeField] public TMP_Text HealthText { private set; get; } // 生命值文本
    
    private void Start()
    {
        FxImage.gameObject.SetActive(false);
    }

    /// <summary>
    /// 更新所有UI信息（基础版本）
    /// </summary>
    /// <param name="name">实体名称</param>
    /// <param name="atk">攻击力</param>
    /// <param name="health">生命值</param>
    public virtual void UpdateAllUI(string name, int atk, int health)
    {
        NameText.text = name;
        AttackText.text = atk.ToString();
        HealthText.text = health.ToString();
    }
    
    /// <summary>
    /// 更新所有UI信息（包含防御类型）
    /// </summary>
    /// <param name="name">实体名称</param>
    /// <param name="atk">攻击力</param>
    /// <param name="health">生命值</param>
    /// <param name="defendType">防御类型</param>
    /// <param name="defend">防御值</param>
    public virtual void UpdateAllUI(string name, int atk, int health, DefendType defendType, int defend)
    {
        NameText.text = name;
        AttackText.text = atk.ToString();
        HealthText.text = health.ToString();
    }
    

    /// <summary>
    /// 更新生命值显示
    /// </summary>
    /// <param name="health">当前生命值</param>
    public virtual void UpdataHealth(int health)
    {
        health = Math.Max(0, health);
        HealthText.text = health.ToString();
    }

    /// <summary>
    /// 更新攻击力显示
    /// </summary>
    /// <param name="atk">攻击力值</param>
    public virtual void UpdateAttack(int atk)
    {
        AttackText.text = atk.ToString();
    }

    #region 特效区域

    /// <summary>
    /// 使用受击特效
    /// </summary>
    /// <param name="duration">特效持续时间</param>
    public virtual void UseBeAttackFx(float duration)
    {
        if(!FxImage.gameObject.activeSelf)
            StartCoroutine(OpenFxImage(duration, Color.red));
    }

    /// <summary>
    /// 使用闪避特效
    /// </summary>
    /// <param name="duration">特效持续时间</param>
    public virtual void UseDodgeFx(float duration)
    {
        StartCoroutine(OpenFxImage(duration, Color.white));
    }

    /// <summary>
    /// 开启特效图片协程
    /// </summary>
    /// <param name="duration">显示持续时间</param>
    /// <param name="color">特效颜色</param>
    IEnumerator OpenFxImage(float duration, Color color)
    {
        Color _color = new Color(color.r, color.g, color.b, 0.75f);
        FxImage.color = _color;
        FxImage.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        FxImage.gameObject.SetActive(false);
    }

    #endregion
    
}

/// <summary>
/// 防御类型枚举
/// </summary>
public enum DefendType
{
    Armor,       // 护甲
    MagicDefend  // 魔法防御
}

