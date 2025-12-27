using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PackData")]
public class CardPackData:ScriptableObject
{
    //卡包数据类
    [field:SerializeField] public int RarityCardChance;
    [field:SerializeField] public bool UseAllCards;
    [field: SerializeField] public string Name {get;private set;  }//卡包名
    [field: SerializeField] public int Amount {get;private set;  }//卡包容量 
    [field: SerializeField] public Sprite Icon { get; private set; }//卡包图标
    [field: SerializeField] public List<GameObject> NormalCardList {get;private set;}//普通卡牌列表
    [field: SerializeField] public List<GameObject> RarityCardList {get;private set;}//稀有卡牌列表
    
}
