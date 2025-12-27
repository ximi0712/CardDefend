using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimationTrigger : MonoBehaviour
{
    private Enemy enemy => GetComponentInParent<Enemy>();
    private float atkRedius=>enemy.AttackRedius+0.2f;
    
    private void AnimationFinishedTrigger()
    {
        enemy.AnimationFinishedTrigger();
    }

    private void AttackTrigger()
    {
        if (enemy.TargetEntity != null)
        {
            enemy.Stats.DoDamage(enemy.TargetEntity.Stats,enemy.Stats.Attack);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, atkRedius);
    }
}
