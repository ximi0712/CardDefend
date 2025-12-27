using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class EnemyCastleManager : MonoBehaviour
{
    [Header("波次配置")]
    [Tooltip("所有波次的敌人数据列表，按顺序执行")]
    [SerializeField] private List<EnemyPackData> waveDataList;
    
    [Tooltip("波次之间的等待时间（秒）")]
    [SerializeField] private float timeBetweenWaves = 5f;
    
    private float spawnInterval = 1.3f;
    
    [Tooltip("游戏开始后的初始延迟时间（秒）")]
    [SerializeField] private float initialDelay = 3f;
    
    [Header("UI引用")]
    [Tooltip("波次进度条Slider组件，显示下一波开始的倒计时")]
    [SerializeField] private Slider waveProgressSlider;
    
    [Tooltip("波次数显示文本组件，格式：当前波次/总波次")]
    [SerializeField] private TextMeshProUGUI waveCountText;
    
    [Tooltip("进度条填充速度（单位/秒）")]
    [SerializeField] private float progressBarSpeed = 20f;
    
    [Header("路径点")]
    [Tooltip("敌人移动的路径点列表，敌人按顺序经过这些点")]
    [SerializeField] private List<WayPoint> wayPoints;
    
    [Tooltip("敌人城堡动画控制器，用于播放生成敌人时的动画")]
    [SerializeField] private EnemyCastleAnimation enemyCastle;
    
    // 事件定义
    /// <summary>
    /// 波次开始事件：参数为(当前波次, 总波次数)
    /// </summary>
    public event Action<int, int> OnWaveStarted;
    
    /// <summary>
    /// 波次完成事件：参数为(已完成的波次, 总波次数)
    /// </summary>
    public event Action<int, int> OnWaveCompleted;
    
    /// <summary>
    /// 所有波次完成事件
    /// </summary>
    public event Action OnAllWavesCompleted;
    [Header("Test")]
    // 运行时变量
    private readonly List<Enemy> currentWaveEnemies = new List<Enemy>(); // 当前波次的所有敌人引用
    [SerializeField]private int currentWaveIndex = 0;          // 当前波次索引（从0开始）
    [SerializeField]private int wayPointIndex = 0;             // 当前使用的路径点索引
    [SerializeField]private bool isWaveActive = false;         // 当前是否有活跃的波次（敌人还在场上）
    [SerializeField]private bool isSpawning = false;           // 是否正在生成敌人
    [SerializeField]private bool isInitialDelayComplete = false; // 初始延迟是否完成（新增）
    
    // 属性封装
    /// <summary>
    /// 总波次数
    /// </summary>
    private int TotalWaves => waveDataList.Count;

    public int totalWaves;
    
    /// <summary>
    /// 当前波次数（从1开始，用于显示）
    /// </summary>
    private int CurrentWaveNumber => currentWaveIndex+1;

    private void Start()
    {
        totalWaves = TotalWaves;
        InitializeUI();
        waveCountText.text = $"{0}/{TotalWaves}";
        StartCoroutine(GameStartRoutine());
    }

    private void Update()
    {
        UpdateProgressBar();
    }

    /// <summary>
    /// 初始化UI组件
    /// </summary>
    private void InitializeUI()
    {
        waveProgressSlider.minValue = 0;
        waveProgressSlider.maxValue = 100;
        waveProgressSlider.value = 0;
    }

    /// <summary>
    /// 更新波次进度条显示
    /// </summary>
    private void UpdateProgressBar()
    {
        // 只有在初始延迟完成、非活跃状态、非生成状态且还有波次时才更新进度条
        if (isInitialDelayComplete && !isWaveActive && !isSpawning && currentWaveIndex < TotalWaves)
        {
            waveProgressSlider.value += progressBarSpeed * Time.deltaTime;
            if (waveProgressSlider.value >= 100)
            {
                StartNextWave();
            }
        }
    }

    /// <summary>
    /// 游戏开始协程，包含初始延迟
    /// </summary>
    private IEnumerator GameStartRoutine()
    {
        // 初始延迟期间不填充进度条
        isInitialDelayComplete = false;
        waveProgressSlider.value = 0;
        
        yield return new WaitForSeconds(initialDelay);
        
        // 初始延迟完成，允许进度条填充
        isInitialDelayComplete = true;
        waveProgressSlider.value = 0; // 重置进度条
        
        // 注意：这里不直接调用 StartNextWave()，让进度条自然填充
    }

    /// <summary>
    /// 开始下一波敌人
    /// </summary>
    public void StartNextWave()
    {
        if (isSpawning || currentWaveIndex >= TotalWaves || !isInitialDelayComplete) return;
        StartCoroutine(WaveRoutine());
        ParticleManager.Instance?.AddParticleAmount();
    }

    /// <summary>
    /// 单波敌人生成协程
    /// </summary>
    private IEnumerator WaveRoutine()
    {
        isSpawning = true;
        waveProgressSlider.value = 0;
        UpdateWaveText();
        // 触发波次开始事件
        OnWaveStarted?.Invoke(CurrentWaveNumber, TotalWaves);
        
        var currentWaveData = waveDataList[currentWaveIndex];
        spawnInterval = currentWaveData.SpawnInterval;
        
        // 生成所有敌人
        yield return StartCoroutine(SpawnEnemiesRoutine(currentWaveData));
        
        isSpawning = false;
        isWaveActive = true;
    }

    /// <summary>
    /// 生成单个波次的所有敌人
    /// </summary>
    /// <param name="waveData">波次数据，包含敌人预设列表</param>
    private IEnumerator SpawnEnemiesRoutine(EnemyPackData waveData)
    {
        int i = 0;
        AudioManager.Instance.PlaySFX(Random.Range(11,14));
        foreach (var enemyPrefab in waveData.enemies)
        {
            yield return new WaitForSeconds(spawnInterval);
            // 播放城堡生成动画
            enemyCastle.BeBigger();
            
            // 创建敌人实例
            var enemy = CreateEnemy(enemyPrefab);
            currentWaveEnemies.Add(enemy);
            
            // 设置敌人路径和行为
            var waypoint = GetNextWayPoint();
            enemy.Setup(waypoint, OnEnemyDefeated,i);
            i = (i+1) %5;
            enemy.transform.position = enemyCastle.transform.position;
        }
    }

    /// <summary>
    /// 创建敌人实例
    /// </summary>
    /// <param name="enemyPrefab">敌人预设体</param>
    /// <returns>敌人的Enemy组件引用</returns>
    private Enemy CreateEnemy(GameObject enemyPrefab)
    {
        var enemyObj = Instantiate(enemyPrefab, CardManager.Instance.Entity);
        return enemyObj.GetComponent<Enemy>();
    }

    /// <summary>
    /// 获取下一个路径点（循环使用）
    /// </summary>
    /// <returns>下一个路径点的WayPoint组件</returns>
    private WayPoint GetNextWayPoint()
    {
        var waypoint = wayPoints[wayPointIndex];
        wayPointIndex = (wayPointIndex + 1) % wayPoints.Count; // 循环索引
        return waypoint;
    }

    /// <summary>
    /// 敌人死亡回调函数
    /// </summary>
    /// <param name="enemy">死亡的敌人实例</param>
    private void OnEnemyDefeated(Enemy enemy)
    {
        if (enemy.IsDie)
        {
            currentWaveEnemies.Remove(enemy);
            // 检查当前波次是否所有敌人都被消灭
            if (currentWaveEnemies.Count == 0 && !isSpawning)
            {
                StartCoroutine(CompleteCurrentWave());
            }
        }
    }

    /// <summary>
    /// 完成当前波次并准备下一波
    /// </summary>
    IEnumerator CompleteCurrentWave()
    {
        // 检查是否所有波次都已完成
        if (currentWaveIndex+1 >= TotalWaves)
        {
            yield return new WaitForSeconds(2);
            OnAllWavesCompleted?.Invoke();
            WinGame();
            // 这里可以调用游戏胜利逻辑
        }
        
        yield return new WaitForSeconds(timeBetweenWaves);
        isWaveActive = false;
        currentWaveIndex++;
        
        // 触发波次完成事件
        OnWaveCompleted?.Invoke(CurrentWaveNumber - 1, TotalWaves);
    }

    /// <summary>
    /// 更新波次显示文本
    /// </summary>
    private void UpdateWaveText()
    {
        waveCountText.text = $"{CurrentWaveNumber}/{TotalWaves}";
    }

    private void WinGame()
    {
        PlayerCastleManager.Instance.WinGame();
    }
    

}