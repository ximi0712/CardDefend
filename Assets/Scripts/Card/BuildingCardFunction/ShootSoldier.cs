using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 士兵生成和管理系统
/// 负责士兵的生成、分配、管理和回收
/// </summary>
public class ShootSoldier : Work
{
    [Header("士兵配置")] 
    [SerializeField] private GameObject solider;            // 士兵预制体
    [SerializeField] private float soliderCoolDown;         // 士兵生成冷却时间
    [SerializeField] private int soliderAmount;             // 基础兵营容量
    [SerializeField] private int soliderStack;              // 士兵额外容量
    [SerializeField] private int currentSoliderAmount;      // 当前士兵数量
    
    [Header("运行时状态")]
    [SerializeField] private int ActiveSoliderAmount;       // 场上的活跃士兵数量
    [SerializeField] private bool CanCreateSolider;         // 是否允许创建士兵
    
    private Dictionary<Transform, Solider> soliderDict;     // 路径点与士兵的映射字典
    private List<Transform> targets;                        // 目标路径点列表
    private float Timer;                                    // 士兵生成计时器
    private int NormalLimited;                              // 当前容量限制

    /// <summary>
    /// 初始化士兵数量
    /// </summary>
    private void Start()
    {
        currentSoliderAmount = soliderAmount;
    }

    /// <summary>
    /// 每帧更新士兵生成逻辑
    /// </summary>
    private void Update()
    {
        UpdateSoliderGeneration();
        UpdateSoliderCreation();
    }

    /// <summary>
    /// 更新士兵自动生成逻辑
    /// </summary>
    private void UpdateSoliderGeneration()
    {
        // 当士兵数量在合理范围内时，进行自动生成
        if (currentSoliderAmount >= 0 && currentSoliderAmount < NormalLimited)
        {
            Timer += Time.deltaTime;
            if (Timer >= soliderCoolDown)
            {
                currentSoliderAmount++;
                Timer = 0;
            }
        }
    }

    /// <summary>
    /// 更新士兵创建逻辑
    /// </summary>
    private void UpdateSoliderCreation()
    {
        if (CanCreateSolider)
        {
            // 工作状态下使用扩展容量
            NormalLimited = soliderStack;
            
            // 当场上士兵少于3个且有可用士兵时，创建士兵
            if (ActiveSoliderAmount < 3 && currentSoliderAmount > 0)
                CreateSolider(1);
        }
        else
        {
            // 非工作状态下使用基础容量
            NormalLimited = soliderAmount;
        }
    }

    /// <summary>
    /// 创建指定数量的士兵
    /// </summary>
    /// <param name="number">要创建的士兵数量</param>
    public void CreateSolider(int number)
    {
        for (int i = 0; i < number; i++)
        {
            // 检查是否有足够的士兵可以创建
            if (currentSoliderAmount <= 0) break;
            
            ActiveSoliderAmount++;
            currentSoliderAmount--;
            SetSolider();
        }
    }

    /// <summary>
    /// 创建单个士兵并分配到路径点
    /// </summary>
    private void SetSolider()
    {
        // 实例化士兵对象
        Solider _solider = Instantiate(
            solider, 
            transform.position, 
            Quaternion.identity, 
            CardManager.Instance.Entity
        ).GetComponent<Solider>();

        // 寻找空闲位置并分配士兵
        foreach (KeyValuePair<Transform, Solider> d in soliderDict)
        {
            if (d.Value == null)
            {
                // 分配士兵到路径点
                soliderDict[d.Key] = _solider;
                
                // 注册死亡回调函数
                _solider.DeadCallback += SoliderCallBack;
                
                // 设置士兵目标路径点
                _solider.SetUp(d.Key);
                break; // 重要：只分配一个位置后就退出
            }
        }
    }

    #region Work类重写方法

    /// <summary>
    /// 鼠标移入事件（当前未实现具体功能）
    /// </summary>
    public override void OnMouseEnter()
    {
        // 可在此处添加鼠标悬停效果
    }

    /// <summary>
    /// 鼠标移出事件（当前未实现具体功能）
    /// </summary>
    public override void OnMouseExit()
    {
        // 可在此处取消鼠标悬停效果
    }

    /// <summary>
    /// 开始工作，初始化士兵系统
    /// </summary>
    public override void DoWork()
    {
        CanCreateSolider = true;
        InitializationDic();
    }

    /// <summary>
    /// 停止工作，清理所有士兵
    /// </summary>
    public override void StopWork()
    {
        ClearAllSoliders();
        ResetSystem();
    }

    #endregion

    #region 系统初始化和清理

    /// <summary>
    /// 初始化路径点字典
    /// </summary>
    private void InitializationDic()
    {
        // 从父级建筑卡牌获取所有目标路径点
        targets = GetComponentInParent<BuildingCard>().buildingArea?.GetAllTransformTarget();
        
        if (targets != null)
        {
            // 创建路径点到士兵的映射字典，初始值为null
            soliderDict = targets.ToDictionary(
                wayPoint => wayPoint, 
                wayPoint => (Solider)null
            );
        }
        else
        {
            // 如果没有路径点，创建空字典
            soliderDict = new Dictionary<Transform, Solider>();
        }
    }

    /// <summary>
    /// 清理所有士兵并重置系统状态
    /// </summary>
    private void ClearAllSoliders()
    {
        if (soliderDict != null)
        {
            ActiveSoliderAmount = 0;
            
            // 遍历所有士兵并触发死亡状态
            foreach (KeyValuePair<Transform, Solider> d in soliderDict)
            {
                if (d.Value != null)
                {
                    d.Value.SoldierStateMachine.ChangeState(d.Value.DieState);
                }
            }
        }
    }

    /// <summary>
    /// 重置系统状态
    /// </summary>
    private void ResetSystem()
    {
        targets = null;
        soliderDict = null;
        CanCreateSolider = false;
    }

    #endregion

    #region 回调函数和公共方法

    /// <summary>
    /// 士兵死亡回调函数
    /// </summary>
    /// <param name="solider">死亡的士兵对象</param>
    public void SoliderCallBack(Solider solider)
    {
        // 遍历字典找到对应的士兵并清理
        foreach (var kvp in soliderDict)
        {
            if (kvp.Value == solider)
            {
                ActiveSoliderAmount--;
                
                // 注销回调函数避免内存泄漏
                kvp.Value.DeadCallback -= SoliderCallBack;
                
                // 清空字典中的引用
                soliderDict[kvp.Key] = null;
                break; // 如果每个士兵只在一个位置，找到后可以跳出循环
            }
        }
    }

    /// <summary>
    /// 获取士兵预制体
    /// </summary>
    /// <returns>士兵游戏对象</returns>
    public GameObject GetSolider()
    {
        return solider;
    }

    /// <summary>
    /// 获取士兵生成冷却时间
    /// </summary>
    /// <returns>冷却时间（秒）</returns>
    public float GetSoliderCoolDown()
    {
        return soliderCoolDown;
    }

    #endregion
}