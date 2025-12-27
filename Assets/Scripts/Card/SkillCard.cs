using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class SkillCard : Card
{
    [SerializeField] private float radius = 5f; // 检测范围半径
    [SerializeField] private LayerMask enemyLayer; // 敌人层级
    private SkillData skillData;
    private bool canUseSkill = false;
    protected override void Start()
    {
        base.Start();
        skillData=view.cardData as SkillData;
    }

    protected override void OnMouseUp()
    {
        if (sonCard == null)
        {
            // 检测最近的敌人
            Enemy nearestEnemy = FindNearestEnemy();

            if (nearestEnemy != null)
            {
                canUseSkill=true;
                DestroyMe();
                return;
            }
        }

        base.OnMouseUp();
    }

    /// <summary>
    /// 查找范围内最近的敌人
    /// </summary>
    private Enemy FindNearestEnemy()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, radius, enemyLayer);
        
        if (hitColliders.Length == 0)
            return null;

        Enemy nearestEnemy = null;
        float nearestDistance = float.MaxValue;
        Vector2 currentPosition = transform.position;

        foreach (Collider2D collider in hitColliders)
        {
            Enemy enemy = collider.GetComponent<Enemy>();
            if (enemy == null) continue;

            float distance = Vector2.Distance(currentPosition, collider.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    private void UseSkill()
    {
        if(!canUseSkill)return;
        SkillData skillData=view.cardData as SkillData;
        GameObject skillItem=Instantiate(skillData.skillPrefab, new Vector3(transform.position.x,transform.position.y-0.7f,10), Quaternion.identity,CardManager.Instance.SkillItem);
        skillItem.GetComponent<SkillController>().SetUp(skillData.Damage, skillData.DamageType);
    }

    protected override IEnumerator DeathAnimation()
    {
        col.enabled = false;
        Transform targetTransform = transform;
    
        Sequence deathSequence = DOTween.Sequence().SetUpdate(true);
    
        deathSequence.Append(targetTransform.DOScale(targetTransform.localScale * 1.3f, 0.05f)
            .SetEase(Ease.OutBack));
    
        deathSequence.Append(targetTransform.DOScale(Vector3.zero, 0.25f)
            .SetEase(Ease.InBack));
    
        deathSequence.Join(targetTransform.DOShakePosition(0.2f, 0.3f, 20, 90f, false, true));

        yield return deathSequence.WaitForCompletion(true);
        
        UseSkill();
    
        if (HomeManager == null)
        {
            Destroy(gameObject);
        }
        else
        {
            HomeManager.ReturnItem(gameObject);
        }
    }
}
