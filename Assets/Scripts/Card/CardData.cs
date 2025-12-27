using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


public class CardDate :ScriptableObject
{
    [field:SerializeField]public CardType type {private set; get; }
    [field:SerializeField]public string name {private set; get;}
    [field:SerializeField]public Sprite icon {private set; get;}
    
}
