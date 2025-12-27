using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MadWarrior_Stats :Solider_Stats
{
    Solider solider=> GetComponent<Solider>();
    [SerializeField] private int PercentageOfGetBlood;
    private int defaultAttack;
    private int avoidDeathCount = 1;
    protected override void Start()
    {
        base.Start();
        defaultAttack = Attack;
    }

    private void Update()
    {
        if (solider.TargetEntity == null&&solider.AttackCoolDown!=AttackCooldown)
        {
            solider.ResetAttackCooldown();
            ChangeAttack(defaultAttack);
            OnHealthChange?.Invoke(CurrentHealth);
        }
    }

    public override void DoDamage(Entity_Stats target, int damage)
    {
        base.DoDamage(target, damage);
        IncreaseCurrentHealth((int)(damage*PercentageOfGetBlood*0.017f));
        solider.ReduceAttackCooldown(.17f);
        ChangeAttack(Attack + Mathf.Max(Mathf.RoundToInt(Mathf.Sqrt(Attack)),3));
    }

    protected override void ReduceHealth(int amount)
    {
        if (CurrentHealth - amount <= 0 && avoidDeathCount > 0)
        {
            avoidDeathCount--;
            return;
        }

        base.ReduceHealth(amount);
    }

    private void ChangeAttack(int atk)
    {
        Attack=atk;
        entityUI.UpdateAttack(atk);
    }
}
