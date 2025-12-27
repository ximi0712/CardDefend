using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillController : MonoBehaviour
{
    protected int damage;
    protected DamageType damageType;
    [Header("伤害范围设置")]
    [SerializeField] protected Vector2 rectangleCenterOffset = Vector2.zero;
    [SerializeField] protected Vector2 rectangleSize = new Vector2(5f, 3f);
    [SerializeField] protected float rectangleAngle = 0f;
    [SerializeField] protected LayerMask enemyLayerMask = 1 << 0;
    

    protected Animator anim;
    protected Collider2D col;
    
    public virtual void SetUp(int _damage, DamageType _damageType)
    {
        damage = _damage;
        damageType = _damageType;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
    
        // 计算矩形中心位置
        Vector2 rectangleCenter = (Vector2)transform.position + rectangleCenterOffset;
    
        // 直接绘制矩形（无旋转）
        Gizmos.DrawWireCube(rectangleCenter, new Vector3(rectangleSize.x, rectangleSize.y, 0));
    }
}
