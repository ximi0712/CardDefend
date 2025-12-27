using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevesManager : MonoBehaviour
{
    public List<LevelData>  levels;
    public GameObject LevelSlotprefab;
    private LevelSlot lastSlot;

    private void Start()
    {
        foreach (LevelData level in levels)
        {
            LevelSlot slot = Instantiate(LevelSlotprefab, transform).GetComponent<LevelSlot>();
            slot.SetParentSlot(lastSlot);
            slot.setLevelData(level);
            lastSlot=slot;
        }
    }
    [ContextMenu("清除所有存档数据")]
    public void ClearAllPlayerPrefs()
    {
        // 清除所有PlayerPrefs数据
        PlayerPrefs.DeleteAll();
        // 立即保存更改
        PlayerPrefs.Save();
        
        Debug.Log("✅ 所有存档数据已清除！");
        Debug.Log("🔄 请重新启动游戏以应用更改");
    }
}
