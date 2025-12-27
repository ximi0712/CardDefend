using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class SynthesisArea : Function
{
    [Header("UI")] 
    [SerializeField] private Slider ProgressBar; // 合成进度条
    
    [Header("Card Menu")]
    [SerializeField] List<GameObject> cardsGameObject = new List<GameObject>();
    
    Dictionary<Dictionary<CardData, int>, GameObject> Synthesis = new Dictionary<Dictionary<CardData, int>, GameObject>(new CardDataDictionaryComparer()); // 合成表
    [SerializeField] private float workingSpeed;
    
    private GameObject WillSynthesisCard; // 将要合成的卡牌
    private bool isWroking;
    private float speed;
    private readonly float MaxValue = 100;
    private readonly float MinValue = 0;
    
    private GameObject cachedSynthesisResult; // 缓存合成结果
    private float lastProgressUpdate = 0f; // 添加进度更新计时器

    /// <summary>
    /// 初始化合成区域
    /// </summary>
    private void Start()
    {
        InitializeProgressBar();
        InitializeSynthesisDictionary();
    }

    protected override void Update()
    {
        if (Time.unscaledTime - lastUpdateTime >= UPDATE_INTERVAL)
        {
            ProcessUpdate();
            lastUpdateTime = Time.unscaledTime;
        }

        ProcessContinueUpdate();
    }

    /// <summary>
    /// 初始化进度条
    /// </summary>
    private void InitializeProgressBar()
    {
        ProgressBar.maxValue = MaxValue;
        ProgressBar.minValue = MinValue;
        ProgressBar.gameObject.SetActive(false); // 关闭合成进度条
    }
    
    
    protected override void ProcessUpdate()
    {
        HandleCardPlacement();
        if (!CanDrop && WillSynthesisCard != null)
        {
            HandleSynthesisProcess();
        }
    }

    protected override void ProcessContinueUpdate()
    {
        UpdateSynthesisProgress();
    }

    /// <summary>
    /// 处理合成过程
    /// </summary>
    private void HandleSynthesisProcess()
    {
        // 限频更新：每33ms更新一次（约30FPS）
        if (Time.time - lastProgressUpdate < 0.033f) return;
        
        lastProgressUpdate = Time.time;
        
        if (IsSynthesisComplete())
        {
            CompleteSynthesis();
        }
    }

    /// <summary>
    /// 处理卡牌放置逻辑
    /// </summary>
    /// <summary>
    /// 处理卡牌放置逻辑 - 只在有卡牌时执行
    /// </summary>
    private void HandleCardPlacement()
    {
        if (sonCard != null && CanDrop)
        {
            // 缓存结果，避免重复计算
            if (cachedSynthesisResult == null)
            {
                SonAmount = sonCard.GetStacking();
                workingSpeed = sonCard.GetAllWorkingSpeed();
            
                if (TryGetSynthesisResult(out GameObject synthesis))
                {
                    cachedSynthesisResult = synthesis;
                    StartCoroutine(DestroySon(SonAmount)); // 摧毁子卡牌
                    StartSynthesisProcess(synthesis);
                }
                else
                {
                    RemoveInvalidCard();
                }
            }
        }
        else
        {
            cachedSynthesisResult = null; // 重置缓存
        }
    }

    /// <summary>
    /// 尝试获取合成结果
    /// </summary>
    /// <param name="synthesis">合成结果卡牌</param>
    /// <returns>是否找到合成配方</returns>
    private bool TryGetSynthesisResult(out GameObject synthesis)
    {
        return Synthesis.TryGetValue(sonCard.GetAllCardDataCount(), out synthesis);
    }

    /// <summary>
    /// 开始合成过程
    /// </summary>
    /// <param name="synthesis">要合成的卡牌</param>
    private void StartSynthesisProcess(GameObject synthesis)
    {
        WillSynthesisCard = synthesis; // 引用合成目标卡
        CanDrop = false; // 不可放置 
        ShowProgressBar();
        CalculateSynthesisSpeed();
    }

    /// <summary>
    /// 显示进度条
    /// </summary>
    private void ShowProgressBar()
    {
        ProgressBar.gameObject.SetActive(true); // 打开合成进度条
        ProgressBar.value = MinValue;
    }

    /// <summary>
    /// 计算合成速度
    /// </summary>
    private void CalculateSynthesisSpeed()
    {
        speed = Math.Max(100-workingSpeed,10); 
    }

    /// <summary>
    /// 移除无效卡牌
    /// </summary>
    private void RemoveInvalidCard()
    {
        sonCard.GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, .9f, 1.9f), .2f); // 移开卡牌
    }
    

    /// <summary>
    /// 更新合成进度
    /// </summary>
    private void UpdateSynthesisProgress()
    {
        ProgressBar.value += speed * Time.deltaTime; // 更新进度条
    }

    protected new IEnumerator DestroySon(int amount)
    {
        for (int j = 0; j < amount; j++)
        {
            if (sonCard != null)
            {
                sonCard.DestroySon();
                yield return new WaitForSecondsRealtime(0.07f);
            }
        }
    }

    /// <summary>
    /// 检查合成是否完成
    /// </summary>
    /// <returns>合成是否完成</returns>
    private bool IsSynthesisComplete()
    {
        return ProgressBar.value >= MaxValue;
    }

    /// <summary>
    /// 完成合成
    /// </summary>
    private void CompleteSynthesis()
    {
        ProgressBar.gameObject.SetActive(false);
        CreateGameObject(WillSynthesisCard); // 创建卡牌
        ResetSynthesisState();
    }

    /// <summary>
    /// 重置合成状态
    /// </summary>
    private void ResetSynthesisState()
    {
        WillSynthesisCard = null; // 置空引用
        CanDrop = true;
        CanCheck = true;
    }

    /// <summary>
    /// 初始化合成字典
    /// </summary>
    private void InitializeSynthesisDictionary()
    {
        Synthesis.Clear();
        
        foreach (var item in cardsGameObject)
        {
            CardData cardData = item.GetComponent<CardView>().cardData;
            Dictionary<CardData, int> cardDataCount = CreateCardDataCount(cardData);
        
            // 检查是否已存在相同的材料组合
            if (!Synthesis.ContainsKey(cardDataCount))
            {
                Synthesis.Add(cardDataCount, item);
            }
            else
            {
                Debug.LogWarning($"重复的合成配方，已存在相同材料组合的卡牌: {item.name}");
            }
        }
        
        TestSynthesisDictionary();
    }

    /// <summary>
    /// 创建卡牌数据计数字典
    /// </summary>
    /// <param name="cardData">卡牌数据</param>
    /// <returns>材料计数字典</returns>
    private Dictionary<CardData, int> CreateCardDataCount(CardData cardData)
    {
        Dictionary<CardData, int> cardDataCount = new Dictionary<CardData, int>();
        
        foreach (var cardDataSynthesis in cardData.Synthesis)
        {
            if (!cardDataCount.ContainsKey(cardDataSynthesis))
            {
                cardDataCount.Add(cardDataSynthesis, 1);
            }
            else
            {
                cardDataCount[cardDataSynthesis]++;
            }
        }
        
        return cardDataCount;
    }

    /// <summary>
    /// 测试合成字典
    /// </summary>
    private void TestSynthesisDictionary()
    {
        // 方法1：检查字典数量
        Debug.Log($"合成表共有 {Synthesis.Count} 个配方");
    
        if (Synthesis.Count == 0)
        {
            Debug.LogWarning("合成表为空！请检查cardsGameObject列表和CardData配置");
            return;
        }
    
        // 方法2：遍历打印所有内容
        Debug.Log("=== 合成表内容 ===");
        int index = 0;
        foreach (var synthesis in Synthesis)
        {
            Dictionary<CardData, int> materials = synthesis.Key;
            GameObject resultCard = synthesis.Value;
        
            string cardName = resultCard.GetComponent<CardView>()?.cardData?.cardName ?? "未知卡牌";
            string materialInfo = "材料: ";
        
            foreach (var material in materials)
            {
                materialInfo += $"{material.Key.cardName}×{material.Value} ";
            }
        
            Debug.Log($"[{index}] {cardName} -> {materialInfo}");
            index++;
        }
    }
}

/// <summary>
/// 卡牌数据字典比较器
/// </summary>
public class CardDataDictionaryComparer : IEqualityComparer<Dictionary<CardData, int>>
{
    /// <summary>
    /// 比较两个字典是否相等
    /// </summary>
    public bool Equals(Dictionary<CardData, int> x, Dictionary<CardData, int> y)
    {
        if (x == null || y == null) return false;
        if (x.Count != y.Count) return false;
        
        foreach (var pair in x)
        {
            if (!y.TryGetValue(pair.Key, out int value) || value != pair.Value)
                return false;
        }
        return true;
    }
    
    /// <summary>
    /// 获取字典的哈希码
    /// </summary>
    public int GetHashCode(Dictionary<CardData, int> obj)
    {
        if (obj == null) return 0;
        
        int hash = 17;
        foreach (var pair in obj.OrderBy(p => p.Key.GetHashCode()))
        {
            hash = hash * 31 + pair.Key.GetHashCode();
            hash = hash * 31 + pair.Value.GetHashCode();
        }
        return hash;
    }
}