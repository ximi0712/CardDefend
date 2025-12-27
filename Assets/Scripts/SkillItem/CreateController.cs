using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateController : SkillController
{
    [SerializeField]private GameObject Prefab;

    private void AnimationTrigger()
    {
        Instantiate(Prefab, new Vector3(transform.position.x,transform.position.y+0.6f,transform.position.z), Quaternion.identity,CardManager.Instance.Entity);
    }
    private void EndAnimationTrigger()
    {
        Destroy(gameObject);
    }
}
