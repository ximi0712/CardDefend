using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyOrcFuture_Stats : Enemy_Stats
{
    private bool canUseSkill = true;
    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        AddMoveSpeed();
    }

    private void AddMoveSpeed()
    {
        if (canUseSkill)
        {
            canUseSkill = false;
            enemy.IncreaseMoveSpeed(ValueType.Normal, 75,0.15f);
            enemy.HideMe(0.3f);
        }
    }
}
