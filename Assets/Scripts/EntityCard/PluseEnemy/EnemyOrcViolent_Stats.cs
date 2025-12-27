using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyOrcViolent_Stats : Enemy_Stats
{
    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        Attack = Mathf.Min(Attack + 5, 999);
        entityUI.UpdateAttack(Attack);
    }
}
