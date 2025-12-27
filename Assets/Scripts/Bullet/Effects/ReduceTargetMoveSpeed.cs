using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "ReduceMoveSpeed", menuName = "BulletEffect/ReduceMoveSpeed")]
public class ReduceTargetMoveSpeed : EffectData
{
    [SerializeField]private int value;
    [SerializeField]private float duration;
    [SerializeField]private ValueType valueType;
    public override void UseEffect(Entity target)
    {
        target.ReduceMoveSpeed(valueType,value,duration);
    }
}

public enum ValueType
{
    Normal,
    Percentage
}