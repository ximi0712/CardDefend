using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPlan : MonoBehaviour
{
    [SerializeField] private GameObject itemSlot;
    [SerializeField]private List<CardData> _cardData;
    

    private void Start()
    {
        foreach (var cardData in _cardData)
        {
            ItemSlot _itemSlot = Instantiate(itemSlot, transform).GetComponent<ItemSlot>();
            _itemSlot.Setup(UI.Instance._plan, cardData);
        }
    }
}
