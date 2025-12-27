using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyPackData", menuName = "EnemyPackData")]
public class EnemyPackData : ScriptableObject
{
    [Tooltip("生成每个敌人之间的时间间隔（秒）")]
    [field:SerializeField]
    public float SpawnInterval { private set; get; }
    [Space]
    public List<GameObject> enemies = new List<GameObject>();
}
