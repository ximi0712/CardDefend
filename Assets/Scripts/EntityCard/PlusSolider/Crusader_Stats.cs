using System;
using System.Collections;
using System.Collections.Generic;
using System.Timers;
using UnityEngine;
using Random = UnityEngine.Random;

public class Crusader_Stats : Solider_Stats
{
    private float Timer = 0;
    private float LastSkillReturnHealthTime;

    private void Update()
    {
        SkillReturnHealth();
        Timer += Time.deltaTime;
    }

    /// <summary>
    /// 承受伤害
    /// </summary>
    /// <param name="damage">伤害值</param>
    public override void TakeDamage(int damage)
    {
        // 检查是否能够格挡伤害
        if (CheckCanBlocked())
        {
            entityUI.UseDodgeFx(0.07f);
            return;
        }
        base.TakeDamage(damage);
    }

    /// <summary>
    /// 检查是否能够格挡伤害
    /// 根据当前生命值百分比计算格挡概率
    /// </summary>
    /// <returns>true: 格挡成功, false: 格挡失败</returns>
    private bool CheckCanBlocked()
    {
        int healthPercent = GetCurrentHealth() * 100 / GetMaxHealth();
        return Random.Range(0, 100) < (75 - healthPercent);
    }

    /// <summary>
    /// 技能：生命恢复
    /// 每秒触发一次，根据当前生命值百分比恢复不同量的生命值
    /// </summary>
    private void SkillReturnHealth()
    {
        // 检查是否满足触发间隔（1秒）
        if (Timer - LastSkillReturnHealthTime <= 1) return;
        
        LastSkillReturnHealthTime = Time.time;
        int _healthPt = GetCurrentHealth() * 100 / GetMaxHealth();
        
        // 根据生命值百分比决定恢复量
        if (_healthPt >= 100)
        {
            // 生命值满时只恢复1点
            IncreaseCurrentHealth(1);
        }
        else
        {
            // 生命值不满时，恢复最大生命值的1%或(100-当前生命值百分比)*0.3中的较大值
            IncreaseCurrentHealth(Math.Max((int)(GetMaxHealth() * 0.02f), Mathf.RoundToInt((100 - _healthPt) * 0.2f)));
        }
    }

    /// <summary>
    /// 增加当前生命值
    /// </summary>
    /// <param name="amount">增加的生命值量</param>
    protected override void IncreaseCurrentHealth(int amount)
    {
        CurrentHealth += amount;
        OnHealthChange?.Invoke(CurrentHealth);
    }
}