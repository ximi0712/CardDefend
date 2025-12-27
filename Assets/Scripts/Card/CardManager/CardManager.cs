using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardManager : Singleton<CardManager>
{
    [field:SerializeField] public Transform Card { private set; get; }
    [field:SerializeField] public Transform Entity { private set; get; }
    [field:SerializeField] public Transform SkillItem { private set; get; }
}
