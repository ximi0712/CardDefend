using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Normal : Enemy
{
    public Normal_Idel idelState{ get; private set; }
    public Normal_Move moveState { get; private set; }
    public Normal_Attack attackState {get; private set; }
    public Normal_Battle battleState { get; private set; }
    public Normal_Die dieState { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        idelState = new Normal_Idel(this, this, EnemyStateMachine, "Idel");
        moveState = new Normal_Move(this,this,EnemyStateMachine,"Move");
        battleState = new Normal_Battle(this, this, EnemyStateMachine, "Move");
        attackState = new Normal_Attack(this, this, EnemyStateMachine, "Attack");
        dieState = new Normal_Die(this, this, EnemyStateMachine, "Die");
    }

    protected override void Start()
    {
        base.Start();
        //初始化状态
        EnemyStateMachine.InitializeState(idelState);
    }

    protected override void Update()
    {
        base.Update();
    }
    protected override void Die()
    {
        base.Die();
        EnemyStateMachine.ChangeState(dieState);
    }

    protected override void MakeDamageToCastle(PlayerCastleManager castle, int damage)
    {
        base.MakeDamageToCastle(castle, damage);
        Die();
    }
    public override void HideMe(float duration)
    {
        base.HideMe(duration);
        EnemyStateMachine.ChangeState(moveState);
    }
}
