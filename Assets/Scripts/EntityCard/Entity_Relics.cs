using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Entity_Relics : MonoBehaviour
{
    [SerializeField] private int generatedChance;//掉落几率
    [SerializeField] private int relicsAmount;//掉落卡牌数量
    [SerializeField] private List<GameObject> relics;//掉落物列表

    public void GenerateRelics()
    {
        if(relicsAmount <= 0)return;
        if(relics.Count <= 0)return;
        
        for (int i = 0; i < relicsAmount; i++)
        {
            if(Random.Range(0,100)>generatedChance) continue;
            GameObject relic = Instantiate(relics[Random.Range(0, relics.Count)],transform.position, Quaternion.identity,CardManager.Instance.Card);
            relic.transform.DOMove(TrueRandom.GetRandomPointBetweenRadii(transform.position, 0.9f, 1.9f), 0.2f)
                .SetUpdate(true);
        }
    }
}
