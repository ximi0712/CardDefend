using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Solider_Battle : SoliderState
{
    public Solider_Battle(Solider _solider, SoliderStateMachine _soliderStateMachine, string _animName) : base(_solider, _soliderStateMachine, _animName)
    {
    }
    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
        if (solider.TargetEntity == null||solider.TargetEntity.IsDie||solider.GetDistance2D(solider.TargetEntity.transform,solider.transform)>solider.CheckRedius+solider.Col.radius)//丢失目标或目标死亡
        {
            //切换到移动状态
            solider.SoldierStateMachine.ChangeState(solider.MoveState);
        }
        else
        {
            if (solider.TargetEntity.IsFighting && solider.TargetEntity.TargetEntity !=null&&solider.TargetEntity.TargetEntity !=solider)//如果对方在战斗且对象不为空且不是自己
            {

                solider.SoldierStateMachine.ChangeState(solider.MoveState);
                return;
            } 

            if (solider.GetDistance2D(solider.transform, solider.TargetEntity.transform) > solider.AttackRedius)
            {
                //如果目标不在攻击范围内——向目标移动
                solider.SetVelocity(solider.TargetEntity.transform.position-solider.transform.position);
            }
            else
            {
                //如果在攻击范围内——静止
                solider.SetZeroVelocity();
                //如果状态时间>攻击冷却则进入攻击状态
                if (stateTimer > solider.AttackCoolDown)
                {
                    solider.SoldierStateMachine.ChangeState(solider.AttackState);
                }
            }
        }

    }

    public override void Exit()
    {
        base.Exit();
    }
}
