using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SynthesisPlan : MonoBehaviour
{
    [SerializeField] private GameObject materialSlotPrefab;//预制体

    private RectTransform rectTransform=>GetComponent<RectTransform>();
    private Dictionary<CardData, int> _synthesisRequirements = new Dictionary<CardData, int>();//合成表字典
    private List<MaterialSlot> _materialSlots = new List<MaterialSlot>();//材料槽位列表
    
    

    public void Setup()
    {
        for (int i = 0; i < 5; i++)
        {
            MaterialSlot material=  Instantiate(materialSlotPrefab, transform).GetComponent<MaterialSlot>();
            material.gameObject.SetActive(false);
            _materialSlots.Add(material);
        }
        gameObject.SetActive(false);
    }


    /// <summary>
    /// 外部接口，显示合成材料板块
    /// </summary>
    /// <param name="synthesisRequirements">合成表字典</param>
    /// <param name="position">位置 </param>
    public void ShowPlan(Dictionary<CardData, int> synthesisRequirements, Vector3 position)
    {
        if (synthesisRequirements.Count == 0)
        {
            return;
        }
        gameObject.SetActive(true);
        _synthesisRequirements = synthesisRequirements;
        transform.position = new Vector3(400, position.y);
        
        Debug.unityLogger.Log("No Requirements Found");
        foreach (var requirement in _synthesisRequirements)
        {
            MaterialSlot materialSlot = GetMaterialSlot();
            if (materialSlot != null)
            {
                materialSlot.Setup(
                    requirement.Key.cardIcon,
                    requirement.Key.cardName,
                    requirement.Value
                );
                _materialSlots.Add(materialSlot);
            }
        }
    }
    /// <summary>
    /// 隐藏合成材料板块
    /// </summary>
    public void HidePlan()
    {
        ClearMaterialSlots();
        gameObject.SetActive(false);
    }

    private void ClearMaterialSlots()
    {
        foreach (var materialSlot in _materialSlots)
        {
            if (materialSlot != null)
            {
                materialSlot.gameObject.SetActive(false);
            }
        }
    }

    private MaterialSlot GetMaterialSlot()
    {
        foreach (var materialSlot in _materialSlots)
        {
            if(!materialSlot.gameObject.activeInHierarchy)
                return materialSlot;
        }
        return null;
    }

    private void OnDestroy()
    {
        _materialSlots.Clear();
    }
}
