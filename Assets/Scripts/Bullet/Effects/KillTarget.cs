using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "KillTarget", menuName = "BulletEffect/KillTarget")]
public class KillTarget : EffectData
{
    [SerializeField] public int Percentage;

    public override void UseEffect(Entity target)
    {
        // 概率判定
        if (Random.Range(0, 100) >= Percentage)
            return;
    
        // BOSS免疫检查
        if (target is Enemy enemy && enemy.isBoss)
            return;
    
        // 执行即死
        target.Stats.TakeDamage(99999);
    }
}
