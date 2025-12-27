using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Entity
{
    [field:Header("是否为飞行单位")]
    [field:SerializeField] public bool canFly { private set; get; } = false;
    [field:Header("伤害")]
    [field:SerializeField] public int Damage { private set; get; } = 1;
    [field:SerializeField] public bool isBoss { private set; get; } = false;

    [field: SerializeField] public WayPoint WayPointTarget { get; protected set; }
    public EnemyStateMachine EnemyStateMachine { get; private set; }
    public System.Action<Enemy> DeadCallback;

    #region Unity生命周期方法
    
    protected override void Awake()
    {
        base.Awake();
        EnemyStateMachine = new EnemyStateMachine();
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
        EnemyStateMachine.CurrentState.Update();
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        HandleWayPointCollision(collision);
        HandleCastleCollision(collision);
    }
    
    #endregion

    #region 初始化配置
    
    /// <summary>
    /// 初始化敌人配置
    /// </summary>
    /// <param name="wayPointTarget">目标路径点</param>
    /// <param name="onDeadMethod">死亡回调方法</param>
    public void Setup(WayPoint wayPointTarget, System.Action<Enemy> onDeadMethod=null,int layer=0)
    {
        this.WayPointTarget = wayPointTarget;
        DeadCallback += onDeadMethod;
        SetLayer(layer);
    }
    
    #endregion

    #region 路径点管理
    
    /// <summary>
    /// 切换目标路径点
    /// </summary>
    public void ChangeWayPointTarget(WayPoint currentWayPoint)
    {
        WayPointTarget = currentWayPoint.GetNextWayTarget();
    }
    
    #endregion

    #region 碰撞处理
    
    /// <summary>
    /// 处理路径点碰撞
    /// </summary>
    private void HandleWayPointCollision(Collider2D collision)
    {
        if (collision.TryGetComponent(out WayPoint wayPoint))
        {
            if (wayPoint != WayPointTarget) return;
            ChangeWayPointTarget(wayPoint);
        }
    }

    /// <summary>
    /// 处理城堡碰撞
    /// </summary>
    private void HandleCastleCollision(Collider2D collision)
    {
        PlayerCastleManager castle = collision.GetComponent<PlayerCastleManager>();
        if (castle != null)
        {
            MakeDamageToCastle(castle, 1);
        }
    }
    
    #endregion

    #region 战斗系统
    
    /// <summary>
    /// 对城堡造成伤害
    /// </summary>
    protected virtual void MakeDamageToCastle(PlayerCastleManager castle, int damage)
    {
        castle.TakeDamage(Damage);
    }

    protected override void Die()
    {
        base.Die();
        IsDie = true;
        DeadCallback?.Invoke(this);
    }
    

    #endregion

    #region 动画系统
    
    /// <summary>
    /// 动画结束触发器（由动画事件调用）
    /// </summary>
    public void AnimationFinishedTrigger()
    {
        EnemyStateMachine.CurrentState.FinishedTrigger = true;
    }

    public override void ReduceMoveSpeed(ValueType type, int value, float duration)
    {
        if (isBoss) return;
 
        base.ReduceMoveSpeed(type, value, duration);
    }

    #endregion
}