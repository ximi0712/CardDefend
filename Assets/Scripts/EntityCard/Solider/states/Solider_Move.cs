using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Solider_Move : SoliderState
{
    private Vector3 moveDirection;
    public Solider_Move(Solider _solider, SoliderStateMachine _soliderStateMachine, string _animName) : base(_solider, _soliderStateMachine, _animName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        solider.IsFighting=false;
        solider.CleanEntityTarget();
        //随机动画播放
        solider.Anim.Play(animName, 0, Random.Range(0f, 1f));
    }

    public override void Update()
    {
        base.Update();
        //如果检测到目标
        if (solider.FindTargetEntity(out Collider2D col) != null)
        {
            //引用目标
            solider.SetEntityTarget(col.GetComponent<Entity>());
            //改变到战斗状态
            solider.SoldierStateMachine.ChangeState(solider.BattleState);
        }
        else
        {
            //移动方法
            if (solider.TransformTarget != null)
            {
                //设置移动方向
                moveDirection = solider.TransformTarget.position - solider.transform.position;
                //移动方法
                solider.SetVelocity(moveDirection);
                //如果到达驻点范围
                if (solider.GetDistance2D(solider.transform,solider.TransformTarget)<0.35f)
                {
                    //切换到静止状态
                    solider.SoldierStateMachine.ChangeState(solider.IdelState);
                }
            }
            else
            {
                solider.SoldierStateMachine.ChangeState(solider.IdelState);
            }
        }
        
    }

    public override void Exit()
    {
        base.Exit();
    }
}
