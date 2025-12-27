using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Normal_Die : EnemyState
{
    Enemy_Normal enemy;
    public Normal_Die(Enemy_Normal _enemy,Enemy _enemyBase, EnemyStateMachine _enemyStateMachine, string _animName) : base(_enemyBase, _enemyStateMachine, _animName)
    {
        enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
        enemy.Col.enabled = false;
        enemy.IsFighting=false;
    }

    public override void Update()
    {
        base.Update();
        if (FinishedTrigger)
        {
            enemy.DestroyMe();
            //摧毁游戏物体
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
