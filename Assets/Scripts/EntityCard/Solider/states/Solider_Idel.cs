using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Solider_Idel : SoliderState
{
    public Solider_Idel(Solider _solider, SoliderStateMachine _soliderStateMachine, string _animName) : base(_solider, _soliderStateMachine, _animName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        //随机动画播放
        solider.IsFighting=false;
        solider.CleanEntityTarget();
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
        //移动静止
        solider.SetZeroVelocity();
    }

    public override void Exit()
    {
        base.Exit();
    }
}
