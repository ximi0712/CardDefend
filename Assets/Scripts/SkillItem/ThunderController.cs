using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThunderController : SkillController
{
    private void Start()
    {
        AudioManager.Instance.PlaySFX(15);
    }

    private void AttackTargetAnimationTrigger()
    {
        // 获取矩形范围内的所有敌人
        List<Enemy> enemiesInRange = GetEnemiesInRectangleRange();

        // 对每个敌人造成伤害
        foreach (Enemy target in enemiesInRange)
        {
            target.ReduceMoveSpeed(ValueType.Percentage,100,1.5f);
            if (target != null && target.Stats != null)
            {
                Entity_Stats targetStats = target.GetComponent<Entity_Stats>();
                if (targetStats != null)
                {
                    int realdamage = Mathf.Max((int)(0.3f*targetStats.GetMaxHealth()),damage);
                    Debug.Log(targetStats.GetMaxHealth());
                    if (damageType == DamageType.AD)
                    {
                        target.Stats.DoDamage(targetStats, realdamage);
                    }
                    else if (damageType == DamageType.AP)
                    {
                        target.Stats.DoMagicDamage(targetStats, realdamage);
                    }
                }
            }
        }
    }
    private List<Enemy> GetEnemiesInRectangleRange()
    {
        List<Enemy> enemiesInRange = new List<Enemy>();
        
        // 计算矩形中心位置（考虑偏移）
        Vector2 rectangleCenter = (Vector2)transform.position + rectangleCenterOffset;
        
        // 使用OverlapBox进行矩形范围检测
        Collider2D[] colliders = Physics2D.OverlapBoxAll(
            rectangleCenter, 
            rectangleSize, 
            rectangleAngle, 
            enemyLayerMask
        );
        
        foreach (Collider2D collider in colliders)
        {
            Enemy enemy = collider.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemiesInRange.Add(enemy);
            }
        }
        
        return enemiesInRange;
    }
    private void EndAnimationTrigger()
    {
        Destroy(gameObject);
    }
}
