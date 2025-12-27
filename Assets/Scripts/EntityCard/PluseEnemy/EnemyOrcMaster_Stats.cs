using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyOrcMaster_Stats :Enemy_Stats
{
    [SerializeField] private List<GameObject> Enemys;
    [SerializeField] private float generateCooldown;
    private float currentCooldown;
    protected override void Start()
    {
        base.Start();
        currentCooldown=Time.time;
    }

    private void Update()
    {
        if (Time.time - currentCooldown >= generateCooldown)
        {
            currentCooldown = Time.time;
            StartCoroutine(GenerateEnemy());
        }
    }

    IEnumerator GenerateEnemy()
    {
        enemy.ReduceMoveSpeed(ValueType.Normal,5,3f);
        yield return new WaitForSeconds(0.3f);
        CreatEnemy();
    }

    private void CreatEnemy()
    {
        Enemy s = Instantiate(Enemys[Random.Range(0, Enemys.Count)], transform.position, Quaternion.identity).GetComponent<Enemy>();
        s.Setup(enemy.WayPointTarget,null,Random.Range(0,5));
    }
}
