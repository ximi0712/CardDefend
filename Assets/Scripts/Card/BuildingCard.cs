using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BuildingCard : Card
{
    public BuildingArea buildingArea { private set; get; }

    [Header("功能区引用")]
    [SerializeField]private Work work;


    private void OnMouseEnter()
    {
        work.OnMouseEnter();
    }

    private void OnMouseExit()
    {
        work.OnMouseExit();
    }

    protected override void OnMouseDown()
    {
        base.OnMouseDown();
        work.StopWork();
    }

    protected override void OnMouseUp()
    {
        base.OnMouseUp();
        buildingArea = fatherArea as BuildingArea;
        if (buildingArea != null)
        {
            work.DoWork();
            CanDrop = false;
        }
        else
        {
            CanDrop = true;
        }
    }
    
}
