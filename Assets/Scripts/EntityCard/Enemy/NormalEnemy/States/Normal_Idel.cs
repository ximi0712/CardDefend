using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Normal_Idel : EnemyState
{
    Enemy_Normal enemy;
    public Normal_Idel(Enemy_Normal _enemy,Enemy _enemyBase,EnemyStateMachine _enemyStateMachine, string _animName) : base(_enemyBase, _enemyStateMachine, _animName)
    {
        enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        //随机动画播放
        enemy.Anim.Play(animName, 0, Random.Range(0f, 1f));
        enemy.IsFighting=false;
        enemy.CleanEntityTarget();
    }

    public override void Update()
    {
        base.Update();
        if (stateTimer >= 0.5f&&enemy.WayPointTarget!=null)
        {
            //到达时间改变至移动状态
            enemy.EnemyStateMachine.ChangeState(enemy.moveState);
        }

        if (enemy.FindTargetEntity(out Collider2D col)!=null)//如果找到目标
        {
            //设置目标
            enemy.SetEntityTarget(col.GetComponent<Entity>());
            //改变到战斗状态
            enemy.EnemyStateMachine.ChangeState(enemy.battleState);
            
            //如果目标距离>路径距离，改变路径
            if (enemy.WayPointTarget!=null&&enemy.GetDistance2D(enemy.TargetEntity.transform, enemy.transform) > enemy.GetDistance2D(enemy.WayPointTarget.transform, enemy.transform))
            {
                enemy.ChangeWayPointTarget(enemy.WayPointTarget.GetNextWayTarget());
            }
        }
        //移动静止
        enemy.SetZeroVelocity();
    }
}
