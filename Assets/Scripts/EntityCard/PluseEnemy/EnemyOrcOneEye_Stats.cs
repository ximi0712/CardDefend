using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyOrcOneEye_Stats : Enemy_Stats
{
    public override void DoDamage(Entity_Stats target, int damage)
    {
        base.DoDamage(target, damage);
        Attack = Random.Range(0, CurrentHealth);
        entityUI.UpdateAttack(Attack);
    }
}
