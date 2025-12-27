using System;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;
using Random = UnityEngine.Random;
using System.Collections;

public class CollectionArea : Function
{
    [Header("采集设置")]
    [SerializeField] private float takeSpeed; // 采集速度
    [SerializeField] private string MaterialPoolKey; // 资源池键值
    [SerializeField] private float otherMcChance; // 副资源出现几率
    [SerializeField] private GameObject otherMaterialCard; // 副资源卡牌
    
    
    [Header("UI设置")]
    [SerializeField] private Slider slider; // 进度条
    [SerializeField] private GameObject obscuration; // 提示遮罩
    [SerializeField] private int Amount; // 资源总数量
    [SerializeField] private TextMeshProUGUI AmountText; // 数量文本UI
    [SerializeField] private TextMeshProUGUI SpeedText;
    
    private float workingSpeed; // 当前工作速度
    private ItemManager _itemManager; // 物品管理器
    private int currentAmount; // 当前资源数量
    private float currentValue; // 当前进度值
    
    private const float MaxValue = 100; // 进度条最大值
    private const float MinValue = 0; // 进度条最小值
    
    private float _lastUIUpdateTime;
    private const float UI_UPDATE_INTERVAL = 0.1f; // 每0.1秒更新一次UI
    private float _lastSliderValue;

    /// <summary>
    /// 初始化采集区域
    /// </summary>
    private void Start()
    {
        InitializeUI();
        _itemManager = ItemManager.GetManager(MaterialPoolKey);
    }

    /// <summary>
    /// 初始化UI组件
    /// </summary>
    private void InitializeUI()
    {
        obscuration.SetActive(false);
        currentValue = MinValue;
        slider.gameObject.SetActive(false);
        slider.maxValue = MaxValue;
        slider.minValue = MinValue;
        slider.value = currentValue;
        currentAmount = Amount;
        UpdateAmountText();
    }

    protected override void ProcessUpdate()
    {
        if (HasValidToolCard())
        {
            ProcessCollection();
            
            // 限频UI更新
            if (Time.time - _lastUIUpdateTime >= UI_UPDATE_INTERVAL)
            {
                UpdateSliderValueOptimized();
                _lastUIUpdateTime = Time.time;
            }
        }
        else
        {
            slider.gameObject.SetActive(false);
        }
    }

    protected override void ProcessContinueUpdate()
    {
        UpdateCollectionProgress();
    }


    private void UpdateSliderValueOptimized()
    {
        slider.value = currentValue;
        _lastSliderValue = currentValue;
    }
    

    /// <summary>
    /// 检查是否有有效的工具卡牌
    /// </summary>
    private bool HasValidToolCard()
    {
        return sonCard != null && sonCard is ToolCard;
    }

    /// <summary>
    /// 处理采集逻辑
    /// </summary>
    private void ProcessCollection()
    {
        ShowProgressBar();
        
        if (currentValue >= MaxValue)
        {
            CreateCollectionResult();
        }
    }
    

    /// <summary>
    /// 显示进度条
    /// </summary>
    private void ShowProgressBar()
    {
        slider.gameObject.SetActive(true);
        SonAmount = sonCard.GetStacking();
        workingSpeed = sonCard.GetAllWorkingSpeed()-SonAmount*0.6f+0.6f;
    }

    /// <summary>
    /// 更新采集进度
    /// </summary>
    private void UpdateCollectionProgress()
    {
        if (sonCard == null)
        {
            SpeedText.text="";
            return;
        }
        float delta = takeSpeed * workingSpeed * Time.deltaTime;
        currentValue += delta;
        SpeedText.text=(workingSpeed*10f).ToString();
    }

    /// <summary>
    /// 创建采集结果
    /// </summary>
    private void CreateCollectionResult()
    {
        if (ShouldCreateOtherMaterial())
        {
            CreateGameObject(otherMaterialCard);
        }
        else
        {
            CreateGameObject();
        }
    }

    /// <summary>
    /// 判断是否应该创建副资源
    /// </summary>
    private bool ShouldCreateOtherMaterial()
    {
        return Random.Range(0, 100) < otherMcChance && otherMaterialCard != null;
    }

    /// <summary>
    /// 创建指定游戏对象
    /// </summary>
    /// <param name="gameObject">要创建的游戏对象</param>
    protected virtual void CreateGameObject(GameObject gameObject)
    {
        AudioManager.Instance.PlaySFX(3);
        ChangeAmount(-1);
        GameObject newObject = Instantiate(gameObject, transform.position, Quaternion.identity, CardManager.Instance.Card);
        MoveObjectToRandomPosition(newObject);
    }
    

    /// <summary>
    /// 创建默认资源对象
    /// </summary>
    protected virtual void CreateGameObject()
    {
        AudioManager.Instance.PlaySFX(3);
        ChangeAmount(-1);
        GameObject newObject = _itemManager.GetItem(transform.position, Quaternion.identity);
        MoveObjectToRandomPosition(newObject);
    }

    /// <summary>
    /// 移动对象到随机位置
    /// </summary>
    /// <param name="targetObject">目标对象</param>
    private void MoveObjectToRandomPosition(GameObject targetObject)
    {
        targetObject.transform.DOMove(TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.9f, 1.9f), 0.2f).SetUpdate(true);
    }

    /// <summary>
    /// 改变资源数量
    /// </summary>
    /// <param name="amount">变化数量</param>
    private void ChangeAmount(int amount)
    {
        ResetProgress();
        UpdateCurrentAmount(amount);
        UpdateAmountText();
        HandleEmptyResources();
        HandleResourceAddition(amount);
    }

    /// <summary>
    /// 重置采集进度
    /// </summary>
    private void ResetProgress()
    {
        currentValue = MinValue;
    }

    /// <summary>
    /// 更新当前资源数量
    /// </summary>
    /// <param name="amount">变化数量</param>
    private void UpdateCurrentAmount(int amount)
    {
        currentAmount = Math.Max(0, currentAmount + amount);
    }
    

    /// <summary>
    /// 更新数量文本显示
    /// </summary>
    private void UpdateAmountText()
    {
        AmountText.text = $"{currentAmount}/{Amount}";
    }

    /// <summary>
    /// 处理资源耗尽的情况
    /// </summary>
    private void HandleEmptyResources()
    {
        if (currentAmount <= 0)
        {
            slider.gameObject.SetActive(false);
            obscuration.SetActive(true);
            RemoveCurrentCard();
        }
        else
        {
            obscuration.SetActive(false);
        }
    }

    /// <summary>
    /// 处理资源增加的情况
    /// </summary>
    /// <param name="amount">变化数量</param>
    private void HandleResourceAddition(int amount)
    {
        if (amount > 0)
        {
            slider.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 移除当前卡牌
    /// </summary>
    private void RemoveCurrentCard()
    {
        sonCard?.GetOut(TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.9f, 1.9f), 0.2f);
    }

    /// <summary>
    /// 当卡牌放置到采集区域时触发
    /// </summary>
    /// <param name="card">被放置的卡牌</param>
    public override void OnCardDrop(Card card)
    {
        base.OnCardDrop(card);
        
        HandleToolCardPlacement();
        HandleMaterialCardPlacement();
    }

    /// <summary>
    /// 处理工具卡牌放置
    /// </summary>
    private void HandleToolCardPlacement()
    {
        if (sonCard is ToolCard && currentAmount <= 0)
        {
            RemoveCurrentCard();
        }
    }

    /// <summary>
    /// 处理材料卡牌放置
    /// </summary>
    private void HandleMaterialCardPlacement()
    {
        if (sonCard is MaterialCard)
        {
            int amount = (int)sonCard.GetAllWorkingSpeed();
            StartCoroutine(DestroySon(amount));
            ChangeAmount(amount * 3 + Random.Range(-3, 5));
        }
    }
}