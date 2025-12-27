using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EffectData :ScriptableObject
{
    public abstract void UseEffect(Entity target);
}
