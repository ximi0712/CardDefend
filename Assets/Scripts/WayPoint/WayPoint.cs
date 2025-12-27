using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WayPoint : MonoBehaviour
{
    [SerializeField]private WayPoint NextPoint;
    SpriteRenderer _sprite;

    private void Start()
    {
        _sprite = GetComponent<SpriteRenderer>();
        _sprite.enabled = false;
    }

    public WayPoint GetNextWayTarget()
    {
        return NextPoint;
    }
}
