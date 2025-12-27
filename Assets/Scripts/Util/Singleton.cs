using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T:MonoBehaviour
{
    //单例
    public static T Instance { get; private set; }

    protected virtual void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            Instance = this as T;
        }
    }

    //退出程序时销毁对象
    protected void OnApplicationQuit()
    {
        Instance = null;
        Destroy(gameObject);
    }
}


public abstract class PersistentSingleton<T> : Singleton<T> where T : MonoBehaviour
{
    //持久化单例
    protected  override void Awake()
    {
        base.Awake();
        //切换场景时不销毁对象
        DontDestroyOnLoad(gameObject);
    }
}