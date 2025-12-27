using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Normal_Move : EnemyState
{
    Enemy_Normal enemy;
    private Vector3 moveDirection;
    public Normal_Move(Enemy_Normal _enemy,Enemy _enemyBase,EnemyStateMachine _enemyStateMachine, string _animName) : base(_enemyBase, _enemyStateMachine, _animName)
    {
        enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        //随机动画播放
        enemy.Anim.Play(animName, 0, Random.Range(0f, 1f));
        enemy.IsFighting = false;
        enemy.CleanEntityTarget();
    }

    public override void Update()
    {
        base.Update();
        //如果找到目标
        if (enemy.FindTargetEntity(out Collider2D col)!=null)
        {
            //引用目标
            enemy.SetEntityTarget(col.GetComponent<Entity>());
            //改变到战斗状态
            enemy.EnemyStateMachine.ChangeState(enemy.battleState);
            
            //如果目标距离>路径距离，改变路径
            if (enemy.WayPointTarget != null&&enemy.GetDistance2D(enemy.TargetEntity.transform, enemy.transform) > enemy.GetDistance2D(enemy.WayPointTarget.transform, enemy.transform))
            {
                enemy.ChangeWayPointTarget(enemy.WayPointTarget);
            }
        }

        if (enemy.WayPointTarget != null)
        {
            //设置移动方向
            moveDirection = enemy.WayPointTarget.transform.position - enemy.transform.position;
            //移动方法
            enemy.SetVelocity(moveDirection);
        }
        else
        {
            enemy.EnemyStateMachine.ChangeState(enemy.idelState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
