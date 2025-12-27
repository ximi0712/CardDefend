using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Solider : Entity
{
    #region 状态机属性
    
    public SoliderStateMachine SoldierStateMachine { get; private set; }
    public Solider_Idel IdelState { get; private set; }
    public Solider_Move MoveState { get; private set; }
    public Solider_Attack AttackState { get; private set; }
    public Solider_Battle BattleState { get; private set; }
    public Solider_Die DieState { get; private set; }
    
    #endregion

    #region 公共属性
    
    public System.Action<Solider> DeadCallback;
    
    [Header("驻点设置")]
    public Transform TransformTarget;
    
    // [Header("对敌人攻击效果")]
    // [SerializeField] protected List<EffectData> enemyEffects;
    
    // [Header("对自身攻击效果")] 
    // [SerializeField] protected List<EffectData> selfEffects;

    #endregion

    #region Unity生命周期方法

    protected override void Awake()
    {
        base.Awake();
        InitializeStateMachine();
    }

    protected override void Start()
    {
        base.Start();
        SoldierStateMachine.InitializeState(MoveState);
    }

    protected override void Update()
    {
        base.Update();
        SoldierStateMachine.CurrentState.Update();
    }

    #endregion

    #region 初始化配置

    /// <summary>
    /// 初始化士兵配置
    /// </summary>
    /// <param name="transformTarget">目标驻点位置</param>
    public void SetUp(Transform transformTarget)
    {
        TransformTarget = transformTarget;
        HideMe(3f);
    }

    /// <summary>
    /// 初始化状态机及各状态
    /// </summary>
    private void InitializeStateMachine()
    {
        SoldierStateMachine = new SoliderStateMachine();
        
        IdelState = new Solider_Idel(this, SoldierStateMachine, "Idel");
        MoveState = new Solider_Move(this, SoldierStateMachine, "Move");
        BattleState = new Solider_Battle(this, SoldierStateMachine, "Move");
        AttackState = new Solider_Attack(this, SoldierStateMachine, "Attack");
        DieState = new Solider_Die(this, SoldierStateMachine, "Die");
    }

    #endregion

    #region 战斗系统

    protected override void Die()
    {
        base.Die();
        IsDie = true;
        DeadCallback?.Invoke(this);
        SoldierStateMachine.ChangeState(DieState);
    }

    #endregion

    #region 动画系统

    /// <summary>
    /// 动画结束触发器（由动画事件调用）
    /// </summary>
    public void AnimationFinishedTrigger()
    {
        SoldierStateMachine.CurrentState.FinishedTrigger = true;
    }

    #endregion

    #region 公共方法

    /// <summary>
    /// 获取当前目标位置
    /// </summary>
    public Vector3 GetTargetPosition()
    {
        return TransformTarget != null ? TransformTarget.position : transform.position;
    }

    /// <summary>
    /// 检查是否到达目标位置
    /// </summary>
    /// <param name="threshold">距离阈值</param>
    public bool HasReachedTarget(float threshold = 0.1f)
    {
        if (TransformTarget == null) return true;
        
        float distance = Vector3.Distance(transform.position, TransformTarget.position);
        return distance <= threshold;
    }

    #endregion
}