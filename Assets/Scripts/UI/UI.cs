using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI : Singleton<UI>
{
    [SerializeField] private GameObject plan;
    public SynthesisPlan _plan { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        _plan = Instantiate(plan,transform).GetComponent<SynthesisPlan>();
        _plan.gameObject.SetActive(false);
        _plan.Setup();
    }

    private void Start() 
    {
        
    }
}
