using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IObjectPoolItem
{
    public ItemManager HomeManager { get; set; }

    /// <summary>
    /// 当对象被返回到对象池时调用
    /// </summary>
    void OnReturnToPool();
    
    /// <summary>
    /// 当对象从对象池中取出时调用
    /// </summary>
    void OnGetFromPool();
}
