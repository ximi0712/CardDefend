using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Skill", menuName = "CardData/Skill")]
public class SkillData : CardData
{
    [field: SerializeField] public int Damage{ get; private set; }
    [field:SerializeField] public DamageType DamageType{ get; private set; }
    [field: SerializeField] public GameObject skillPrefab { get; private set; }
}
