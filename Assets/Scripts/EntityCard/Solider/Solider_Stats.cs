using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Solider_Stats : Entity_Stats
{
    protected override void HurtAudio()
    {
        base.HurtAudio();
        AudioManager.Instance.PlaySFX(Random.Range(4,7));
    }

    protected override void DeathAudio()
    {
        base.DeathAudio();
        AudioManager.Instance.PlaySFX(7);
    }
}
