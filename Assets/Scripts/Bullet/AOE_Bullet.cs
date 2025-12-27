using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AOE_Bullet : Bullet
{
    private Animator anim;
    [SerializeField]private float BoomRadius;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position,BoomRadius);
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (target != null && other == target.Col)
        {
            anim.SetBool("Idel",false);
            anim.SetBool("Explosion",true);
        }
    }

    private void PerformAOEDamage()
    {
        // 获取爆炸范围内的所有碰撞体
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, BoomRadius);
        
        foreach (Collider2D collider in colliders)
        {
            // 检查碰撞体是否有Enemy组件
            Enemy enemy = collider.GetComponent<Enemy>();
            if (enemy != null && !enemy.IsDie)
            {
                // 根据伤害类型造成伤害
                if (damageType == DamageType.AD)
                {
                    enemy.Stats.DoDamage(enemy.GetComponent<Entity_Stats>(), damage);
                }
                else if (damageType == DamageType.AP)
                {
                    enemy.Stats.DoMagicDamage(enemy.GetComponent<Entity_Stats>(), damage);
                }

                // 遍历效果列表并应用到每个敌人
                foreach (var effectData in effects)
                {
                    effectData.UseEffect(enemy);
                }
            }
        }
    }

    public override void OnReturnToPool()
    {
        base.OnReturnToPool();
    }

    public override void OnGetFromPool()
    {
        base.OnGetFromPool();
        anim.SetBool("Idel",false);
        anim.SetBool("Explosion",true);
    }

    private void ExplosionAnimationFinish()
    {
        HomeManager?.ReturnItem(this.gameObject);
    }

    private void ExplosionDamage()
    {
        PerformAOEDamage();
    }
}
