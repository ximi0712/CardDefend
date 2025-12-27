using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoliderStateMachine
{
    public SoliderState CurrentState { get;private set; }

    public void InitializeState(SoliderState  state)
    {
        CurrentState = state;
        CurrentState.Enter();
    }

    public void ChangeState(SoliderState newState)
    {
        CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }
}
