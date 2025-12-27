using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyState
{
    /// <summary>
    /// 敌人状态基类
    /// </summary>
    protected Enemy enemyBase;//实体类
    protected EnemyStateMachine enemyStateMachine;//状态机
    protected Rigidbody2D rb;//刚体
    protected string animName;//Animation名字

    protected float stateTimer;//状态计时器
    
    public bool FinishedTrigger;//动画结束
    
    public EnemyState(Enemy _enemyBase,EnemyStateMachine _enemyStateMachine,string _animName)
    {
        enemyBase = _enemyBase;
        enemyStateMachine = _enemyStateMachine;
        animName = _animName;
    }
    
    /// <summary>
    /// 进入状态时调用的方法
    /// </summary>
    public virtual void Enter()
    {
        rb = enemyBase.Rb;//引用刚体
        enemyBase.Anim.SetBool(animName, true);//开启对应动画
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
        enemyBase.Anim.SetBool(animName, false);//关闭对应动画
    }

}
