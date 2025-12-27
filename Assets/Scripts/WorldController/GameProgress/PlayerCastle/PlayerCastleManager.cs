using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerCastleManager : Singleton<PlayerCastleManager>
{
    [Header("生命值设置")]
    [SerializeField] private int MaxHealth;           // 最大生命值
    [SerializeField] private int CurrentHealth;       // 当前生命值
    [SerializeField] private TextMeshProUGUI HealthText; // 生命值文本显示
    
    /// <summary>
    /// 游戏开始时初始化生命值
    /// </summary>
    private void Start()
    {
        // 初始化生命值为最大值
        CurrentHealth = MaxHealth;
        // 更新UI显示
        UpdateText(CurrentHealth.ToString());
    }
    
    /// <summary>
    /// 城堡受到伤害
    /// </summary>
    /// <param name="damage">伤害值</param>
    public void TakeDamage(int damage)
    {
        if (CurrentHealth <= 0)return;
        // 扣除生命值
        CurrentHealth -= damage;
        // 更新UI显示
        UpdateText(CurrentHealth.ToString());
        
        // 检查是否死亡
        if (CurrentHealth <= 0)
        {
            StartCoroutine(LoseGame());
        }
        else
        {
            GameManager.Instance.UseRedAnimation();
            AudioManager.Instance.PlaySFX(21);
        }
    }
    
    /// <summary>
    /// 游戏失败处理
    /// </summary>
    IEnumerator LoseGame()
    {
        yield return new WaitForSeconds(2.3f);
        // 通知游戏管理器游戏结束
        GameManager.Instance.GameOver();
    }

    /// <summary>
    /// 游戏胜利处理
    /// </summary>
    public void WinGame()
    {
        // 根据当前生命值计算星级并通知游戏管理器
        GameManager.Instance.GameVictory(GetStars());
    }
    
    /// <summary>
    /// 根据当前生命值计算获得星级
    /// </summary>
    /// <returns>星级数量（1-3星）</returns>
    private int GetStars()
    {
        // 根据生命值范围返回对应星级
        switch (CurrentHealth)
        {
            case <= 9:  return 1;   // 9点生命值以下获得1星
            case <= 17: return 2;   // 10-17点生命值获得2星
            case <= 20: return 3;   // 18-20点生命值获得3星
            default:    return 0;   // 默认返回0星
        }
    }
    
    /// <summary>
    /// 更新生命值文本显示
    /// </summary>
    /// <param name="text">要显示的文本</param>
    private void UpdateText(string text)
    {
        // 更新UI文本内容
        HealthText.text = text;
    }
}