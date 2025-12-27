using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public enum DamageType
{
    AD,
    AP
}


public class Bullet : MonoBehaviour, IObjectPoolItem
{
    [SerializeField] protected DamageType damageType;
    [SerializeField] protected List<EffectData> effects;
    
    [Header("贝塞尔曲线设置")]
    [SerializeField] private bool useCurve = true;
    [SerializeField] private float curveStrengthMultiplier = 0.3f; // 曲线强度乘数
    [SerializeField] private float curveSpeedMultiplier = 0.3f; // 曲线速度乘数
    
    protected int damage;
    protected int flySpeed;
    protected Enemy target;
    protected float Timer;
    
    // 贝塞尔曲线变量
    private Vector3 startPosition;
    private Vector3 controlPoint;
    private float curveProgress;

    private void Update()
    {
        Timer -= Time.deltaTime;
        if (target == null || target.IsDie || Timer <= 0)
        {
            DestrotMe();
            return;
        }

        if (useCurve)
        {
            // 使用贝塞尔曲线移动
            FlyWithBezierCurve();
        }
        else
        {
            // 原有的直线移动
            FlyStraight();
        }
    }

    private void FlyWithBezierCurve()
    {
        curveProgress += Time.deltaTime * flySpeed * curveSpeedMultiplier;
        
        if (curveProgress >= 1f)
        {
            // 曲线飞行结束，直接到达目标位置
            transform.position = target.transform.position;
            CheckHitTarget();
            return;
        }

        // 计算贝塞尔曲线位置
        Vector3 currentPosition = CalculateBezierPoint(curveProgress);
        transform.position = currentPosition;

        // 更新朝向（朝向移动方向）
        UpdateCurveRotation(curveProgress);
    }

    private Vector3 CalculateBezierPoint(float t)
    {
        // 二次贝塞尔曲线公式: B(t) = (1-t)²P₀ + 2(1-t)tP₁ + t²P₂
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        
        Vector3 point = uu * startPosition + 
                       2 * u * t * controlPoint + 
                       tt * target.transform.position;
        
        return point;
    }

    private void UpdateCurveRotation(float t)
    {
        // 计算切线方向（曲线的导数）
        float u = 1 - t;
        Vector3 tangent = 2 * u * (controlPoint - startPosition) + 
                         2 * t * (target.transform.position - controlPoint);
        
        if (tangent != Vector3.zero)
        {
            transform.up = tangent.normalized;
        }
    }

    private void FlyStraight()
    {
        // 原有的直线移动逻辑
        Vector2 direction = (target.transform.position - transform.position).normalized;
        transform.position += (Vector3)direction * flySpeed * Time.deltaTime;
        transform.up = (Vector3)direction;
    }

    private void CheckHitTarget()
    {
        // 手动检查是否击中目标（当曲线飞行结束时）
        if (target != null && target.Col != null)
        {
            // 模拟触发碰撞
            OnTriggerEnter2D(target.Col);
        }
        else
        {
            DestrotMe();
        }
    }

    public void SetUpBulletInfo(int damage, int flySpeed, Enemy target)
    {
        this.damage = damage;
        this.flySpeed = flySpeed;
        this.target = target;
        
        if (target == null) 
        {
            return;
        }

        if (damageType == DamageType.AD)
        {
            AudioManager.Instance.PlaySFX(14);
        }
        else if (damageType == DamageType.AP)
        {
            
        }

        // 初始化贝塞尔曲线
        InitializeBezierCurve();
    }

    private void InitializeBezierCurve()
    {
        startPosition = transform.position;
        curveProgress = 0f;
        
        // 生成随机控制点
        GenerateRandomControlPoint();
    }

    private void GenerateRandomControlPoint()
    {
        Vector3 targetPosition = target.transform.position;
        Vector3 direction = (targetPosition - startPosition).normalized;
        float distance = Vector3.Distance(startPosition, targetPosition);
        
        // 中点
        Vector3 midPoint = (startPosition + targetPosition) * 0.5f;
        
        // 随机选择垂直方向（左或右）
        Vector3 perpendicular = Vector3.Cross(direction, Vector3.forward).normalized;
        float curveDirection = UnityEngine.Random.Range(0, 2) == 0 ? 1f : -1f;
        
        // 使用Inspector中设置的曲线强度
        float curveStrength = distance * curveStrengthMultiplier * UnityEngine.Random.Range(0.8f, 1.2f);
        
        // 计算控制点
        controlPoint = midPoint + perpendicular * curveDirection * curveStrength;
        
        // 可选：添加一些随机高度变化
        controlPoint += Vector3.up * UnityEngine.Random.Range(-0.3f, 0.3f) * distance * 0.1f;
    }

    private void CleanBulletInfo()
    {
        this.damage = 0;
        this.flySpeed = 0;
        this.target = null;
        // 注意：不要重置useCurve，保持Inspector中的设置
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (target != null && other == target.Col)
        {
            if (damageType == DamageType.AD)
            {
                target.Stats.DoDamage(other.GetComponent<Entity_Stats>(), damage);
            }
            else if (damageType == DamageType.AP)
            {
                target.Stats.DoMagicDamage(other.GetComponent<Entity_Stats>(), damage);
            }

            foreach (var data in effects)
            {
                data.UseEffect(target);
            }
            DestrotMe();
        }
    }

    public void DestrotMe()
    {
        if (HomeManager == null)
        {
            Destroy(gameObject);
        }
        else
        {
            HomeManager.ReturnItem(gameObject);
        }
    }

    public ItemManager HomeManager { get; set; }

    public virtual void OnReturnToPool()
    {
        CleanBulletInfo();   
    }

    public virtual void OnGetFromPool()
    {
        Timer = 3.5f;
    }
    
}