using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStateMachine 
{
    public EnemyState CurrentState { get;private set; }

    public void InitializeState(EnemyState  state)//初始化状态
    {
        CurrentState = state;
        CurrentState.Enter();
    }

    public void ChangeState(EnemyState newState)//切换状态
    {
        CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }
}
