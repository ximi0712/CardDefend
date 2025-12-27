using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Normal_Battle : EnemyState
{
    Enemy_Normal enemy;
    public Normal_Battle(Enemy_Normal _enemy,Enemy _enemyBase, EnemyStateMachine _enemyStateMachine, string _animName) : base(_enemyBase, _enemyStateMachine, _animName)
    {
        enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        
        if (enemy.TargetEntity == null||enemy.TargetEntity.IsDie||enemy.GetDistance2D(enemy.TargetEntity.transform,enemy.transform)>enemy.CheckRedius+enemy.Col.radius)//丢失目标或目标死亡
        {
            //切换到移动状态
            enemy.EnemyStateMachine.ChangeState(enemy.moveState);
        }
        else
        {
            if (enemy.TargetEntity.IsFighting && enemy.TargetEntity.TargetEntity !=null&&enemy.TargetEntity.TargetEntity !=enemy)//如果对方在战斗且对象不为空且不是自己
            {

                enemy.EnemyStateMachine.ChangeState(enemy.moveState);
                return;
            } 

            if (enemy.GetDistance2D(enemy.transform, enemy.TargetEntity.transform) > enemy.AttackRedius)
            {
                //如果目标不在攻击范围内——向目标移动
                enemy.SetVelocity(enemy.TargetEntity.transform.position-enemy.transform.position);
            }
            else
            {
                //如果在攻击范围内——静止
                enemy.SetZeroVelocity();
                //如果状态时间>攻击冷却则进入攻击状态
                if (stateTimer > enemy.AttackCoolDown)
                {
                    enemy.EnemyStateMachine.ChangeState(enemy.attackState);
                }
            }
        }
    }
}
