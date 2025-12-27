using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoliderState 
{
    /// <summary>
    /// 敌人状态基类
    /// </summary>
    protected Solider solider;
    protected SoliderStateMachine soliderStateMachine;
    protected Rigidbody2D rb;
    protected string animName;

    protected float stateTimer;
    
    public bool FinishedTrigger;//动画结束
    
    public SoliderState(Solider _solider,SoliderStateMachine _soliderStateMachine,string _animName)
    {
        solider=_solider;
        soliderStateMachine=_soliderStateMachine;
        animName = _animName;
    }
    
    /// <summary>
    /// 进入状态时调用的方法
    /// </summary>
    public virtual void Enter()
    {
        rb = solider.Rb;//引用刚体
        solider.Anim.SetBool(animName, true);//开启对应动画
        FinishedTrigger = false;//重置
        stateTimer = 0;
    }
    
    
    /// <summary>
    /// 每帧调用的方法 
    /// </summary>
    public virtual void Update()
    {
        stateTimer+=Time.deltaTime;
    }
    
    
    /// <summary>
    /// 退出状态时调用的方法
    /// </summary>
    public virtual void Exit()
    {
        solider.Anim.SetBool(animName, false);//关闭对应动画
    }
}
