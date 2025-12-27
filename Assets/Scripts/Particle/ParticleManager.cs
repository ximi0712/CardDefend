using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleManager : Singleton<ParticleManager>
{
    [SerializeField]private ParticleSystem particle;
    private ParticleSystem.EmissionModule  emission;

    private void Start()
    {
        particle.Stop();
        emission = particle.emission;
    }

    public void PlayParticle(int amount=3)
    {
        particle.Play();
        
        emission.rateOverTime = amount;
    }
    
    public void StopParticle()
    {
        particle.Stop();
    }
    
    public void AddParticleAmount(int amount = 1)
    {
        if (!particle.isStopped)
        emission.rateOverTime=emission.rateOverTime.constant+amount;
    }

    

}
