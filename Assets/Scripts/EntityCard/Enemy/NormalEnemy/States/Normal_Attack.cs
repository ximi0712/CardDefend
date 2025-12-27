using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Normal_Attack : EnemyState
{
    Enemy_Normal enemy;
    public Normal_Attack(Enemy_Normal _enemy,Enemy _enemyBase, EnemyStateMachine _enemyStateMachine, string _animName) : base(_enemyBase, _enemyStateMachine, _animName)
    {
        enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        enemy.Anim.speed = enemy.AnimationSpeed;
    }

    public override void Update()
    {
        base.Update();
        enemy.SetZeroVelocity();
        
        if (FinishedTrigger)
        {
            //当状态结束时切换至战斗状态
            enemy.EnemyStateMachine.ChangeState(enemy.battleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
