using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Level", menuName = "LevelData")]
public class LevelData : ScriptableObject
{
    public string LevelName;
    public bool DefaultLevel = false;
}
