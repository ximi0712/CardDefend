using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSlot : MonoBehaviour
{
    private LevelData levelData;          // 关卡数据
    [SerializeField]private int currentStars = 0;         // 当前获得的星星数量
    [SerializeField]private bool unlock = false;          // 关卡是否解锁
    
    [SerializeField] private Button Btn;                   // 关卡按钮
    [SerializeField] private TextMeshProUGUI LevelName;
    [SerializeField] private List<GameObject> stars;      // 星星显示对象列表
    [SerializeField]private LevelSlot parentSlot;          // 子关卡插槽（解锁链式关卡）

    /// <summary>
    /// 设置关卡数据并初始化
    /// </summary>
    /// <param name="levelData">关卡数据</param>
    public void setLevelData(LevelData _levelData)
    {
        levelData = _levelData;
        LevelName.text = levelData.LevelName;
        
        Load();  // 加载保存的数据
        if (levelData.DefaultLevel) Unlock();// 如果是默认关卡（第一关），自动解锁
        Btn.onClick.AddListener(LoadScene);  // 绑定按钮点击事件
    }

    public void SetParentSlot(LevelSlot _parentSlot=null)
    {
        parentSlot = _parentSlot;
        if(parentSlot!=null&&parentSlot.unlock&&parentSlot.currentStars>0) Unlock();
    }

    /// <summary>
    /// 加载对应关卡场景
    /// </summary>
    private void LoadScene()
    {
        AudioManager.Instance.PlaySFX(18);
        // 将当前关卡的星星信息传递给SaveManager
        SaveManager.Instance.SetLevelInfo(levelData.LevelName + "Stars", currentStars);
        // 加载关卡场景
        MainMenu_UI.Instance.LoadSceneAsync(levelData.LevelName);
    }
    
    /// <summary>
    /// 设置星星显示数量
    /// </summary>
    /// <param name="amount">星星数量</param>
    private void SetStars(int amount)
    {
        if(amount <= 0) return;
        
        currentStars = amount;
        
        // 激活对应数量的星星显示
        for (int i = 0; i < amount; i++)
        {
            stars[i].SetActive(true);
        }
    }

    /// <summary>
    /// 保存关卡数据
    /// </summary>
    private void Save()
    {
        PlayerPrefs.SetInt(levelData.LevelName + "Stars", currentStars);      // 保存星星数量
        PlayerPrefs.SetInt(levelData.LevelName + "Unlock", unlock ? 1 : 0);   // 保存解锁状态（bool转int）
    }

    /// <summary>
    /// 加载关卡数据
    /// </summary>
    private void Load()
    {
        // 加载星星数量并更新显示
        SetStars(PlayerPrefs.GetInt(levelData.LevelName + "Stars", 0));

        if (!unlock)
        {
            // 加载解锁状态（int转bool）
            unlock = !(PlayerPrefs.GetInt(levelData.LevelName + "Unlock", 0) == 0);

            // 根据解锁状态设置按钮交互性
            Btn.interactable = unlock;
        }
    }

    /// <summary>
    /// 解锁关卡
    /// </summary>
    private void Unlock()
    {
        unlock = true;
        Btn.interactable = true;  // 启用按钮交互
    }

    /// <summary>
    /// 对象销毁时自动保存数据
    /// </summary>
    private void OnDestroy()
    {
        Save();
    }
    
}