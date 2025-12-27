using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Solider_Die : SoliderState
{
    public Solider_Die(Solider _solider, SoliderStateMachine _soliderStateMachine, string _animName) : base(_solider, _soliderStateMachine, _animName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        solider.IsFighting = false;
    }

    public override void Update()
    {
        base.Update();
        if (FinishedTrigger)
        {
            solider.DestroyMe();
            //摧毁游戏物体
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
