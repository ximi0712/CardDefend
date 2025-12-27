using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CreatSoliderTarget", menuName = "BulletEffect/CreatSoliderTarget")]
public class CreatSoliderFromEnemy : EffectData
{
    [SerializeField]private GameObject soliderPrefab;
    public override void UseEffect(Entity target)
    {//
        if (Random.Range(0, 100) < 35)
        {
            if (target.Stats.GetCurrentHealth() <=0)
            {
                    Instantiate(soliderPrefab, TrueRandom.GetRandomPointBetweenRadii(
                        target.transform.position, .1f, 1f, target.transform.position.z), Quaternion.identity,CardManager.Instance.Entity);
            }
        }
    }
}
