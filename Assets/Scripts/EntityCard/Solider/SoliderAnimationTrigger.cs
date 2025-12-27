using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoliderAnimationTrigger : MonoBehaviour
{
    private Solider solider => GetComponentInParent<Solider>();
    private float atkRedius=>solider.AttackRedius+0.2f;

    private void AnimationFinishedTrigger()
    {
        solider.AnimationFinishedTrigger();
    }
    private void AttackTrigger()
    {
        if (solider.TargetEntity != null)
        {
            solider.Stats.DoDamage(solider.TargetEntity.Stats,solider.Stats.Attack);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, atkRedius);
    }
}
