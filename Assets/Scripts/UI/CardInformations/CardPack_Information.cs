using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardPack_Information : CardInformation
{
    private CardPackView view;
    private string _name;
    string description;
    
    protected override void Start()
    {
        view = gameObject.GetComponent<CardPackView>();
        base.Start();
    }

    protected override void InitializeCardData()
    {
        _name = view.CardPack.Name;
        description = "点点点...";
    }

    protected override void RefreshCardDisplay()
    {
        Title=_name;
        Description=description;
        base.RefreshCardDisplay();
    }
}
