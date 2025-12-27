using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Stats : Entity_Stats
{
    protected Enemy enemy => GetComponent<Enemy>();
    protected override void HurtAudio()
    {
        base.HurtAudio();
        AudioManager.Instance.PlaySFX(Random.Range(8,10));
    }

    protected override void DeathAudio()
    {
        base.DeathAudio();
        AudioManager.Instance.PlaySFX(10);
    }
}
