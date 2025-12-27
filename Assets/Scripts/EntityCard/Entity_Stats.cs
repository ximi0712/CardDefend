using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity_Stats : MonoBehaviour
{
    protected Entity_UI entityUI;
    
    [field:Header("属性设置")]
    [field:SerializeField] public string Name{ get; private set; }              //名字
    [field:SerializeField] public string Description{ get; private set; }       //描述
    [field:SerializeField] public string SkillDescription{ get; private set; }  //技能描述
    [field: SerializeField,Range(1,5)] public int MoveSpeed { get; private set; }   //移动速度
    [field: SerializeField] public int MaxHealth{get;private set;}               //最大生命值
    [field: SerializeField] public int Attack{get;protected set;}               //攻击力
    [field: SerializeField] public float AttackCooldown { get; private set; }      //攻击间隔
    [field:SerializeField] public DefendType defendType{get;private set;}           //防御值类型
    [SerializeField, Range(0, 3)] private int DefendValue;                          //防御值
    [field: SerializeField] public int CurrentHealth { get; protected set; }        //当前生命值
    
    /// <summary>
    /// 生命值变化事件
    /// </summary>
    public System.Action<int> OnHealthChange;

    private void Awake()
    {
        entityUI = GetComponent<Entity_UI>();
    }

    /// <summary>
    /// 初始化实体属性
    /// </summary>
    protected virtual void Start()
    {
        CurrentHealth = GetMaxHealth();
        OnHealthChange?.Invoke(CurrentHealth);
        OnHealthChange += entityUI.UpdataHealth;
        entityUI.UpdateAllUI(Name, Attack, CurrentHealth, defendType, DefendValue);
    }

    /// <summary>
    /// 获取最大生命值
    /// </summary>
    /// <returns>最大生命值</returns>
    public virtual int GetMaxHealth()
    {
        return MaxHealth;
    }

    /// <summary>
    /// 造成物理伤害
    /// </summary>
    /// <param name="target">目标实体</param>
    /// <param name="damage">基础伤害值</param>
    public virtual void DoDamage(Entity_Stats target, int damage)
    {
        int realDamage = damage;
        // 计算护甲减伤
        if(target.defendType == DefendType.Armor && target.DefendValue != 0)
            realDamage = (int)(realDamage * (1 - target.DefendValue * 0.3f));
        realDamage = Math.Max(0, realDamage);
        target.TakeDamage(realDamage);
    }

    /// <summary>
    /// 造成魔法伤害
    /// </summary>
    /// <param name="target">目标实体</param>
    /// <param name="damage">基础伤害值</param>
    public virtual void DoMagicDamage(Entity_Stats target, int damage)
    {
        int realDamage = damage;
        // 计算魔法防御减伤
        if(target.defendType == DefendType.MagicDefend && target.DefendValue != 0)
            realDamage = (int)(realDamage * (1 - target.DefendValue * 0.3f));
    
        realDamage = Math.Max(0, realDamage);
        target.TakeDamage(realDamage);
    }

    /// <summary>
    /// 承受伤害
    /// </summary>
    /// <param name="damage">伤害值</param>
    public virtual void TakeDamage(int damage)
    {
        ReduceHealth(damage);
    }

    /// <summary>
    /// 减少生命值
    /// </summary>
    /// <param name="amount">减少的生命值量</param>
    protected virtual void ReduceHealth(int amount)
    {
        CurrentHealth -= amount;
        if (CurrentHealth <= 0)
        {
            Death();
        }
        else
        {
            HurtAudio();   
        }
        entityUI.UseBeAttackFx(0.13f);
        OnHealthChange?.Invoke(CurrentHealth);
    }

    protected virtual void DeathAudio()
    {
        
    }

    protected virtual void HurtAudio()
    {
    }

    protected virtual void Death()
    {
        DeathAudio();
    }

    /// <summary>
    /// 获取当前生命值
    /// </summary>
    /// <returns>当前生命值</returns>
    public virtual int GetCurrentHealth()
    {
        return CurrentHealth;
    }

    /// <summary>
    /// 获取防御值
    /// </summary>
    /// <returns>防御值</returns>
    public virtual int GetDefendValue()
    {
        return DefendValue;
    }

    /// <summary>
    /// 销毁时清理事件
    /// </summary>
    protected virtual void OnDestroy()
    {
        OnHealthChange = null;
    }

    /// <summary>
    /// 增加当前生命值
    /// </summary>
    /// <param name="amount">增加的生命值量</param>
    protected virtual void IncreaseCurrentHealth(int amount)
    {
        if (CurrentHealth + amount >= MaxHealth)
        {
            CurrentHealth = MaxHealth;
        }
        else
        {
            CurrentHealth += amount;
        }
        OnHealthChange?.Invoke(CurrentHealth);
    }

    /// <summary>
    /// 获取移动速度文本描述
    /// </summary>
    /// <returns>移动速度描述文本</returns>
    public string GetMoveText()
    {
        switch (MoveSpeed)
        {
            case 1: return "非常慢";
            case 2: return "慢";
            case 3: return "中";
            case 4: return "快";
            case 5: return "非常快";
            default: return "不详";
        }
    }
}