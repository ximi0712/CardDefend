using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;
using DG.Tweening;
using TMPro;


public class SaleArea : Function
{
    
    //售卖区类
    [Header("PackSetting")]
    [SerializeField]private string PackName;
    [SerializeField]private int Price = 5;
    [SerializeField] private List<CardPackData> PackList;//卡包数据类列表
    [SerializeField] private GameObject CardPackView;//卡包视图类
    [SerializeField] private SaleArea FatherSale;
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI PriceUI;

    public bool Saled { get; private set; } = false;
    private int lastSonAmount = 0;//上一次堆叠数量
    private CardPack cardPack;//卡包类

    private System.Action HaveSaled;

    private void Start()
    {
        ChangePriceUI(PackName,Price.ToString());
        if (FatherSale != null)
        {
            FatherSale.HaveSaled += UpdateUI;
            CanDrop = false;
            ChangePriceUI("???","??");
        }
    }

    private void ChangePriceUI(string Name,string price)
    {
        PriceUI.text =Name+$"\n{price}￥";
    }
    private void UpdateUI()
    {
        CanDrop = true;
        ChangePriceUI(PackName,Price.ToString());
        if (FatherSale != null)
        {
            FatherSale.HaveSaled -= UpdateUI;
            FatherSale = null;
        }
    }

    private void Update()
    {
        if (sonCard != null)//判空
        {
            // 更新堆叠数量
            SonAmount = sonCard.GetStacking();
            // 高效检查数值变化并调用对应方法
            CheckValueChanges(ref SonAmount);
        }
    }

    protected override void CreateGameObject(GameObject g)
    {
        HaveSaled?.Invoke();
        AudioManager.Instance.PlaySFX(3);
        //引用卡包物体的视图类
        CardPackView a=Instantiate(g, transform.position, Quaternion.identity,CardManager.Instance.Card).GetComponent<CardPackView>();
        //初始化
        a.SetUp(cardPack);
        //移动
        a.transform.DOMove(TrueRandom.GetRandomPointBetweenRadii(transform.position,.7f,1.7f), .2f).SetUpdate(true);
    }
    
    /// <summary>
    /// 高效检查数值变化并触发对应方法
    /// </summary>
    private void CheckValueChanges(ref int currentValue)
    {
        // 只有数值发生变化并且可以检查时时才检查
        if (currentValue == lastSonAmount||!CanCheck) return;
        lastSonAmount = currentValue;//更新上次的堆叠
        
        // 检查 >5 条件
        if (currentValue >= Price)
        {
            currentValue -= Price;
            cardPack = MakePack();
            StartCoroutine(DestroySon(Price));
            CreateGameObject(CardPackView);
            lastSonAmount =0;
        }
        
    }

    public CardPack MakePack()//根据金币数量返回对应池的卡包
    {
        Saled=true;
        CardPackData a=PackList.OrderBy(x => Random.value).FirstOrDefault();
        if(a==null) return null;
        return new CardPack(a);
    }

    public List<CardPackData> GetPackList()
    {
        return PackList;
    }

    public SaleArea GetFatherSaleArea()
    {
        return FatherSale;
    }
    private void OnDestroy()
    {
        if (FatherSale != null)
            FatherSale.HaveSaled-= UpdateUI;
    }


}
