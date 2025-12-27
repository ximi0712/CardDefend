using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyOrcFourEyedBoy_Stats : Enemy_Stats
{
    [SerializeField] private int DoubleAttackChance;
    public override void DoDamage(Entity_Stats target, int damage)
    {
        base.DoDamage(target, damage);
        enemy.ResetAttackCooldown();
        CheckDoubleAttack();
    }

    private void CheckDoubleAttack()
    {
        if (Random.Range(0, 100) < DoubleAttackChance)
        {
            enemy.SetAttackCooldown(0);
        }
    }

}
