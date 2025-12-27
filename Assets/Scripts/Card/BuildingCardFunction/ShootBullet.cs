using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// 子弹射击系统
/// 负责管理子弹的生成、射击逻辑和伤害计算
/// </summary>
public class ShootBullet : Work
{
    [Header("子弹配置")]
    [SerializeField] private string poolKey;           // 对象池键值
    [SerializeField] private int MinDamage;            // 最小伤害值
    [SerializeField] private int MaxDamage;            // 最大伤害值
    [SerializeField] private int flySpeed;             // 子弹飞行速度
    [SerializeField] private DamageType damageType;    // 伤害类型（AD/AP等）
    
    [Header("射击配置")] 
    [SerializeField] private float shootRedius;                 // 射击半径
    [SerializeField] private float shootCoolDown;               // 射击冷却时间
    [SerializeField] private SpriteRenderer RediusImage;        // 半径显示图像
    
    private ItemManager _itemManager;           // 对象池管理器
    private float Timer;                        // 射击计时器
    private Transform _target;                  // 射击目标点
    private Enemy enemy;                        // 当前锁定的敌人
    private List<Enemy> DeadEnemy = new List<Enemy>();  // 已死亡敌人列表
    private int TotalDamage;                    // 对当前目标造成的总伤害

    /// <summary>
    /// 在Scene视图中绘制射击半径
    /// </summary>
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, shootRedius);
    }

    /// <summary>
    /// 初始化组件
    /// </summary>
    private void Start()
    {
        RediusImage.gameObject.SetActive(false);
        _itemManager = ItemManager.GetManager(poolKey);
    }

    /// <summary>
    /// 每帧更新射击逻辑
    /// </summary>
    private void Update()
    {
        Timer -= Time.deltaTime;
        if (_target == null) return;

        // 如果当前没有锁定敌人，寻找新的目标
        if (enemy == null)
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, shootRedius);
            enemy = GetNearestEnemyToTransformTarget(colliders, _target);
            if (enemy == null) DeadEnemy.Clear(); // 清空死亡列表，避免内存泄漏
        }
        else
        {
            // 检查敌人是否死亡或超出范围
            if (enemy.IsDie || enemy.GetDistance2D(enemy.transform, transform) > shootRedius)
                enemy = null;
            else
            {
                // 冷却结束且可以射击
                if (Timer <= 0)
                {
                    CreatBullet(GetDamage(), flySpeed, ref enemy);
                }
            }
        }
    }

    /// <summary>
    /// 判断是否能击杀目标
    /// </summary>
    /// <returns>true表示可以击杀，false表示不能</returns>
    private bool CanKillTarget()
    {
        if (TotalDamage > enemy.Stats.GetMaxHealth() + 0.3f * (MinDamage + MaxDamage))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// 预测计算对目标造成的总伤害，防止发射多余的子弹
    /// </summary>
    /// <param name="damage">单次伤害值</param>
    private void AddTotalDamage(int damage)
    {
        if (enemy == null) return;
        
        int Defend = enemy.Stats.GetDefendValue();
        int realDamage = damage;
        
        // 根据伤害类型计算实际伤害
        if (damageType == DamageType.AD && Defend != 0)
        {
            realDamage = (int)(damage * (1 - Defend * 0.3 + (0.3 - Defend * 0.1)));
        }
        else if (damageType == DamageType.AP && Defend != 0)
        {
            realDamage = (int)(damage * (1 - Defend * 0.2 + (0.2 - Defend * 0.1)));
        }
        
        realDamage = Math.Max(0, realDamage);
        TotalDamage += realDamage;
        
        // 如果能够击杀目标，重置总伤害并标记敌人为死亡
        if (CanKillTarget())
        {
            TotalDamage = 0;
            DeadEnemy.Add(enemy);
            enemy = null;
        }
    }

    /// <summary>
    /// 获取离目标点最近的敌人
    /// </summary>
    /// <param name="colliders">范围内的碰撞体数组</param>
    /// <param name="target">目标点</param>
    /// <returns>最近的敌人，如果没有返回null</returns>
    private Enemy GetNearestEnemyToTransformTarget(Collider2D[] colliders, Transform target)
    {
        Enemy nearestEnemy = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider2D collider in colliders)
        {
            Enemy currentEnemy = collider.GetComponent<Enemy>();
        
            // 过滤条件：必须有Enemy组件、不是死亡敌人、不是null
            if (currentEnemy != null && !DeadEnemy.Contains(currentEnemy) && !currentEnemy.IsDie)
            {
                float distance = Vector2.Distance(currentEnemy.transform.position, target.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestEnemy = currentEnemy;
                }
            }
        }

        return nearestEnemy;
    }

    #region Work类重写方法
    
    /// <summary>
    /// 鼠标移入时显示射击半径
    /// </summary>
    public override void OnMouseEnter()
    {
        OpenRadiusImage(); 
    }

    /// <summary>
    /// 鼠标移出时隐藏射击半径
    /// </summary>
    public override void OnMouseExit()
    {
        CloseRadiusImage();
    }

    /// <summary>
    /// 开始工作，获取目标点
    /// </summary>
    public override void DoWork()
    {
        _target = GetComponentInParent<BuildingCard>().buildingArea?.GetLastTransformTarget();
        CloseRadiusImage();
    }

    /// <summary>
    /// 停止工作，清空目标
    /// </summary>
    public override void StopWork()
    {
        _target = null;
        CloseRadiusImage();
    }
    
    #endregion

    #region 半径显示控制
    
    /// <summary>
    /// 显示射击半径图像
    /// </summary>
    public void OpenRadiusImage()
    {
        if (_target != null)
            RediusImage.gameObject.SetActive(true);
    }

    /// <summary>
    /// 隐藏射击半径图像
    /// </summary>
    public void CloseRadiusImage()
    {
        RediusImage.gameObject.SetActive(false);
    }
    
    #endregion

    #region 子弹生成和伤害计算
    
    /// <summary>
    /// 获取随机伤害值
    /// </summary>
    /// <returns>在最小和最大伤害之间的随机值</returns>
    private int GetDamage()
    {
        return Random.Range(MinDamage, MaxDamage);
    }

    /// <summary>
    /// 创建子弹并设置子弹信息
    /// </summary>
    /// <param name="damage">伤害值</param>
    /// <param name="flySpeed">飞行速度</param>
    /// <param name="enemy">目标敌人</param>
    private void CreatBullet(int damage, int flySpeed, ref Enemy enemy)
    {
        Timer = shootCoolDown;
        
        if (_itemManager == null)
        {
            Debug.LogError("_itemManager is null!");
            return;
        }

        // 从对象池获取子弹
        GameObject bulletGameObject = _itemManager.GetItem(
            TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.1f, 1f, 10f), 
            Quaternion.identity);
            
        if (bulletGameObject == null)
        {
            Debug.LogError("GetItem returned null!");
            return;
        }

        // 获取子弹组件并设置信息
        Bullet _bullet = bulletGameObject.GetComponent<Bullet>();
        if (_bullet == null)
        {
            Debug.LogError($"Bullet component is null on object: {bulletGameObject.name}");
            return;
        }

        _bullet.SetUpBulletInfo(damage, flySpeed, enemy);
        AddTotalDamage(damage);
    }
    
    #endregion

    #region 属性获取方法
    
    /// <summary>
    /// 获取最大伤害值
    /// </summary>
    public int GetMaxDamage()
    {
        return MaxDamage;
    }

    /// <summary>
    /// 获取最小伤害值
    /// </summary>
    public int GetMinDamage()
    {
        return MinDamage;
    }

    /// <summary>
    /// 获取伤害类型
    /// </summary>
    public DamageType GetDamageType()
    {
        return damageType;
    }

    /// <summary>
    /// 根据射击半径返回描述文本
    /// </summary>
    public string GetRadius()
    {
        switch (shootRedius)
        {
            case < 6:
                return "近";
            case < 7.5f:
                return "中";
            case < 8.5f:
                return "远";
            default:
                return "非常远";
        }
    }

    /// <summary>
    /// 根据冷却时间返回攻击速度描述
    /// </summary>
    public string GetAttackCooldown()
    {
        switch (shootCoolDown)
        {
            case < 0.3f:
                return "非常快";
            case < 1f:
                return "快";
            case < 1.25f:
                return "中";
            case < 1.75f:
                return "慢";
            default:
                return "非常慢";
        }
    }
    
    #endregion
}