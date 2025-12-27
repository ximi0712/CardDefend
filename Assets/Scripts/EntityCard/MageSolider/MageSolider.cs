using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MageSolider : Solider
{
    [field:SerializeField] public float LiveTime {private set; get; }

    protected override void Update()
    {
        base.Update();
        if (TargetEntity == null)
        {
            LiveTime -= Time.deltaTime;
            if (LiveTime <= 0)
            {
                SoldierStateMachine.ChangeState(DieState);
            }
        }
    }
}
