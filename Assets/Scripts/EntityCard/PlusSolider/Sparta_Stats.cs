using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sparta_Stats : Solider_Stats
{
    private int powerAmount;

    public void AddPower()
    {
        if(powerAmount <3)
            powerAmount++;
    }

    public override void DoDamage(Entity_Stats target, int damage)
    {
        AddPower();
        base.DoDamage(target, damage);
    }

    public override void TakeDamage(int damage)
    {
        if (powerAmount == 3)
        {
            powerAmount = 0;
            return;
        }
        AddPower();
        base.TakeDamage(damage);
    }
}
