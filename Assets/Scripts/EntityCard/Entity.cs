using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class Entity : MonoBehaviour
{
    #region 组件引用
    public Animator Anim { get; private set; }
    public Rigidbody2D Rb { get; private set; }
    public CircleCollider2D Col { get; private set; }
    public Entity_Stats Stats { get; private set; }
    
    public Entity_Relics Relics { get; private set; }
    
    #endregion

    #region 移动属性
    protected float MoveSpeed { get; private set; }
    private bool isRight = true;
    #endregion

    #region 战斗属性
    [Header("目标检测相关配置")]
    public bool IsFighting = false;
    [HideInInspector] public bool IsDie = false;
    [SerializeField] protected LayerMask CheckLayer;
    [SerializeField] protected Transform CheckPoint;
    [SerializeField] public float CheckRedius;

    [Header("攻击检测相关配置")]
    [SerializeField] public float AttackRedius;
    public float AttackCoolDown { private set; get; }
    public float AnimationSpeed { private set; get; } = 1;

    public Entity TargetEntity { get; protected set; }
    
    public bool IsHiding=false;
    
    private Collider2D[] _cachedColliders;
    private List<Collider2D> _reusableValidTargets;
    
    #endregion

    #region 显示属性
    [Header("图层排序")]
    public List<Renderer> Renderers;

    [Header("图标引用")]
    [SerializeField] private Transform Icon;
    #endregion

    #region Unity生命周期
    protected virtual void Awake()
    {
        Anim = GetComponentInChildren<Animator>();
        Rb = GetComponent<Rigidbody2D>();
        Col = GetComponent<CircleCollider2D>();
        Stats = GetComponent<Entity_Stats>();
        Relics = GetComponent<Entity_Relics>();
        InitialLayer();
    }

    protected virtual void Start()
    {
        // 预分配足够大的数组
        _cachedColliders = new Collider2D[16]; // 根据预期最大数量调整
        _reusableValidTargets = new List<Collider2D>(16);
        
        MoveSpeed = Stats.MoveSpeed;
        ResetAttackCooldown();
        Stats.OnHealthChange += CheckStatsHealth;
    }

    private void InitialLayer()
    {
        for (int i = 0; i < Renderers.Count; i++)
        {
            Renderers[i].sortingLayerID = SortingLayer.NameToID("Entity");
            if (i < 3)
            {
                Renderers[i].sortingOrder = 1;
            }
            else
            {
                Renderers[i].sortingOrder = -i;
            }
        }
    }

    protected virtual void Update()
    {
    }

    protected void OnDestroy()
    {
        if (Stats != null)
            Stats.OnHealthChange -= CheckStatsHealth;
    }
    #endregion

    #region 移动控制
    public void SetVelocity(Vector2 velocity)
    {
        Rb.velocity = (velocity.normalized) * (MoveSpeed * 0.5f);
        
        if (Rb.velocity.x < 0 && isRight)
        {
            FlipIcon();
        }
        else if (Rb.velocity.x > 0 && !isRight)
        {
            FlipIcon();
        }
    }

    public void SetZeroVelocity()
    {
        Rb.velocity = new Vector2(0, 0);
    }

    private void FlipIcon()
    {
        isRight = !isRight;
        Icon.rotation = Quaternion.Euler(0, 180, 0);
    }

    protected void SetLayer(int layer)
    {
        Debug.Log(layer);
        foreach (var item in Renderers)
        {
            item.sortingOrder += layer*9;
        }
    }

    #endregion

    #region 战斗系统
    /// <summary>
    /// 设置实体目标
    /// </summary>
    public void SetEntityTarget(Entity target)
    {
        TargetEntity = target;
    }

    /// <summary>
    /// 根据图层和目标的状态决定是否获取目标碰撞体
    /// </summary>
    public virtual Collider2D FindTargetEntity(out Collider2D targetCollider)
    {
        targetCollider = null;

        if (IsHiding)
        {
            return null;
        }

        // 使用非分配版本的物理检测
        int colliderCount = Physics2D.OverlapCircleNonAlloc(CheckPoint.position, CheckRedius, _cachedColliders, CheckLayer);

        if (colliderCount == 0)
            return null;

        // 复用列表
        _reusableValidTargets.Clear();
        Collider2D selfTargetCandidate = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < colliderCount; i++)
        {
            Collider2D collider = _cachedColliders[i];
            Entity entity = collider.GetComponent<Entity>();
            if (entity == null) 
                continue;

            if (entity.IsDie)
                continue;
            
            if (entity.IsHiding)
            {
                continue;
            }

            if (entity.IsFighting)
            {
                if (entity.TargetEntity == this.GetComponent<Entity>())
                {
                    selfTargetCandidate = collider;
                    break;
                }
                else if (entity.TargetEntity != null)
                {
                    continue;
                }
            }

            float distance = Vector2.Distance(CheckPoint.position, collider.transform.position);
            _reusableValidTargets.Add(collider);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                targetCollider = collider;
            }
        }

        if (selfTargetCandidate != null)
        {
            targetCollider = selfTargetCandidate;
            return targetCollider;
        }

        if (targetCollider != null)
        {
            Entity targetEntity = targetCollider.GetComponent<Entity>();
            if (!targetEntity.IsFighting)
            {
                targetEntity.IsFighting = true;
                targetEntity.TargetEntity = this.GetComponent<Entity>();
            }
            return targetCollider;
        }

        return null;
    }

    /// <summary>
    /// 获取距离方法
    /// </summary>
    public virtual float GetDistance2D(Transform target1, Transform target2)
    {
        return Vector2.Distance(target1.position, target2.position);
    }

    public void CleanEntityTarget()
    {
        TargetEntity = null;
    }
    #endregion

    #region 状态管理
    protected virtual void CheckStatsHealth(int health)
    {
        if (health <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        CleanEntityTarget();
        Col.enabled = false;
        Relics?.GenerateRelics();
    }
    #endregion

    #region 属性控制
    
    /// <summary>
    /// 减少移动速度
    /// </summary>
    /// <param name="type">百分比或直接减少数值</param>
    /// <param name="value">需要减少的数值</param>
    /// <param name="duration">持续时间</param>
    public virtual void ReduceMoveSpeed(ValueType type, int value, float duration)
    {
        StopCoroutine("ReduceMoveSpeedIEnumator");
        StartCoroutine(ReduceMoveSpeedIEnumator(type, value, duration));
    }

    IEnumerator ReduceMoveSpeedIEnumator(ValueType type, int value, float duration)
    {
        int baseSpeed = Stats.MoveSpeed;
        float realValue = baseSpeed;

        if (type == ValueType.Normal)
        {
            realValue = baseSpeed - value;
        }
        else if (type == ValueType.Percentage)
        {
            realValue = baseSpeed * (1 - value * 0.01f);
        }

        MoveSpeed = Mathf.RoundToInt(Mathf.Max(0, realValue));

        yield return new WaitForSeconds(duration);

        MoveSpeed = baseSpeed;
    }
    
    /// <summary>
    /// 提升移动速度
    /// </summary>
    /// <param name="type">百分比或直接提升数值</param>
    /// <param name="value">数值</param>
    /// <param name="duration">持续时间</param>
    public void IncreaseMoveSpeed(ValueType type, int value, float duration)
    {
        StopCoroutine("IncreaseMoveSpeedIEnumator");
        StartCoroutine(IncreaseMoveSpeedIEnumator(type, value, duration));
    }

    IEnumerator IncreaseMoveSpeedIEnumator(ValueType type, int value, float duration)
    {
        int baseSpeed = Stats.MoveSpeed;
        float realValue = baseSpeed;

        if (type == ValueType.Normal)
        {
            realValue = baseSpeed + value;
        }
        else if (type == ValueType.Percentage)
        {
            realValue = baseSpeed * (1 + value * 0.01f);
        }

        MoveSpeed = Mathf.RoundToInt(Mathf.Max(0, realValue));

        yield return new WaitForSeconds(duration);

        MoveSpeed = baseSpeed;
    }

    public virtual void HideMe(float duration)
    {
        StopCoroutine("HideMeIEnumator");
        StartCoroutine(HideMeIEnumator(duration));
    }

    IEnumerator HideMeIEnumator(float duration)
    {
        IsHiding = true;

        // 立即清除战斗状态
        if (TargetEntity != null)
        {
            TargetEntity.SetEntityTarget(null);
            TargetEntity.IsFighting = false;
        }

        SetEntityTarget(null);
        IsFighting = false;
    
        yield return new WaitForSeconds(duration);
    
        IsHiding = false;
    }


    /// <summary>
    /// 减少攻击间隔
    /// </summary>
    /// <param name="cooldown"></param>
    public virtual void ReduceAttackCooldown(float cooldown)
    {
        AttackCoolDown = MathF.Max(0.15f, AttackCoolDown - cooldown);
        AnimationSpeed = MathF.Min(3, AnimationSpeed + 2 * cooldown);
    }
    
    /// <summary>
    /// 设置攻击冷却
    /// </summary>
    /// <param name="cooldown"></param>
    public virtual void SetAttackCooldown(float cooldown)
    {
        AttackCoolDown=MathF.Max(0f,cooldown);
    }

    
    /// <summary>
    /// 重置攻击冷却
    /// </summary>
    public virtual void ResetAttackCooldown()
    {
        AttackCoolDown = Stats.AttackCooldown;
        AnimationSpeed = 1;
    }
    #endregion

    #region 工具方法
    /// <summary>
    /// 摧毁游戏物体
    /// </summary>
    public virtual void DestroyMe()
    {
        Destroy(gameObject);
    }
    #endregion

    #region 调试
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(CheckPoint.position, CheckRedius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(CheckPoint.position, AttackRedius);
    }
    #endregion
}