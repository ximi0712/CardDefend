using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StonOutCropController : SkillController
{
    [SerializeField] private int AtkCount;
    private int TargetNumber = 0;
    private bool endAnim=false;

    private void Start()
    {
        anim = GetComponent<Animator>();
        col = GetComponent<Collider2D>();
    }

    private void AttackTargetAnimationTrigger()
    {
        // 获取矩形范围内的所有敌人
        List<Enemy> enemiesInRange = GetEnemiesInRectangleRange();

        // 对每个敌人造成伤害
        foreach (Enemy target in enemiesInRange)
        {
            target.ReduceMoveSpeed(ValueType.Percentage,70,1f);
            if (target != null && target.Stats != null)
            {
                Entity_Stats targetStats = target.GetComponent<Entity_Stats>();
                if (targetStats != null)
                {
                    if (damageType == DamageType.AD)
                    {
                        target.Stats.DoDamage(targetStats, damage);
                    }
                    else if (damageType == DamageType.AP)
                    {
                        target.Stats.DoMagicDamage(targetStats, damage);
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
            if (enemy != null&&!enemy.canFly)
            {
                enemiesInRange.Add(enemy);
            }
        }
        
        return enemiesInRange;
    }

    private void EndAnimationTrigger()
    {
        AtkCount--;
        if(AtkCount<=0)Destroy(gameObject);
        if(endAnim==false)return;
        anim.SetBool("Atk", false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Enemy>() != null)
        {
            TargetNumber += 1;
            endAnim = false;
            anim.SetBool("Atk", true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Enemy>() != null)
        {
            TargetNumber -= 1;
            if (TargetNumber <= 0) 
            {
                endAnim=true;
                TargetNumber = 0; // 确保不会变成负数
            }
        }
    }
    
}
