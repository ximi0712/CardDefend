using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Solider_Attack : SoliderState
{
    public Solider_Attack(Solider _solider, SoliderStateMachine _soliderStateMachine, string _animName) : base(_solider, _soliderStateMachine, _animName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        solider.Anim.speed = solider.AnimationSpeed;
    }

    public override void Update()
    {
        base.Update();
        solider.SetZeroVelocity();
        
        if (FinishedTrigger)
        {
            //当状态结束时切换至战斗状态
            solider.SoldierStateMachine.ChangeState(solider.BattleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        solider.Anim.speed = 1;
    }
}
