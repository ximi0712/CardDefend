using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    #region Singleton
    private static Dictionary<string, ObjectPool> _instances = new Dictionary<string, ObjectPool>();
    
    public static ObjectPool GetInstance(string poolKey)
    {
        if (_instances.ContainsKey(poolKey))
        {
            return _instances[poolKey];
        }
        return null;
    }
    
    public static ObjectPool CreateInstance(string poolKey, GameObject prefab, Transform parent, int maxCapacity)
    {
        if (_instances.ContainsKey(poolKey))
        {
            Debug.LogWarning($"对象池 {poolKey} 已存在，返回现有实例！");
            return _instances[poolKey];
        }
        
        // 创建新的对象池GameObject
        GameObject poolObject = new GameObject($"{poolKey}_ObjectPool");
        poolObject.transform.SetParent(parent);
        
        // 添加ObjectPool组件
        ObjectPool pool = poolObject.AddComponent<ObjectPool>();
        pool.Initialize(prefab, parent, maxCapacity, poolKey);
        
        _instances.Add(poolKey, pool);
        return pool;
    }
    
    public static void DestroyInstance(string poolKey)
    {
        if (_instances.ContainsKey(poolKey))
        {
            if (_instances[poolKey] != null)
            {
                Destroy(_instances[poolKey].gameObject);
            }
            _instances.Remove(poolKey);
        }
    }
    #endregion

    // 移除序列化字段，改为私有字段
    private string _poolKey;
    private GameObject _prefab;
    private Transform _parent;
    private int _maxCapacity;
    
    private Queue<GameObject> _pool = new Queue<GameObject>();
    private int _currentCount = 0;

    public string PoolKey => _poolKey;
    public GameObject Prefab => _prefab;
    public int MaxCapacity => _maxCapacity;
    public int CurrentCount => _currentCount;
    public int AvailableCount => _pool.Count;

    /// <summary>
    /// 初始化对象池
    /// </summary>
    private void Initialize(GameObject prefab, Transform parent, int maxCapacity, string poolKey)
    {
        _prefab = prefab;
        _parent = parent;
        _maxCapacity = maxCapacity;
        _poolKey = poolKey;
        
        // 初始化时装满池子
        PrewarmPool();
    }

    /// <summary>
    /// 预热对象池，创建初始对象
    /// </summary>
    private void PrewarmPool()
    {
        for (int i = 0; i < _maxCapacity; i++)
        {
            CreateNewObject();
        }
        Debug.Log($"对象池 {_poolKey} 预热完成，创建了 {_maxCapacity} 个对象");
    }

    /// <summary>
    /// 创建新对象并加入池中
    /// </summary>
    private void CreateNewObject()
    {
        if (_currentCount >= _maxCapacity) return;

        GameObject obj = Instantiate(_prefab, _parent);
        obj.name = $"{_prefab.name}_{_currentCount:000}";
        obj.SetActive(false);
        
        _pool.Enqueue(obj);
        _currentCount++;
    }

    /// <summary>
    /// 从对象池获取对象
    /// </summary>
    /// <param name="position">位置</param>
    /// <param name="rotation">旋转</param>
    /// <returns>对象实例</returns>
    public GameObject Get(ItemManager homeManager,Vector3 position, Quaternion rotation)
    {
        GameObject obj;
        
        if (_pool.Count > 0)
        {
            obj = _pool.Dequeue();
        }
        else
        {
            // 如果池子为空但未达到最大容量，创建新对象
            if (_currentCount < _maxCapacity)
            {
                CreateNewObject();
                obj = _pool.Dequeue();
            }
            else
            {
                obj = Instantiate(_prefab,_parent);
            }
        }

        // 设置对象位置和旋转
        obj.transform.SetPositionAndRotation(position, rotation);
        
        // 调用接口方法
        IObjectPoolItem poolItem = obj.GetComponent<IObjectPoolItem>();
        if (poolItem != null)
        {
            poolItem.HomeManager=homeManager;
            poolItem.OnGetFromPool();
        }
        
        obj.SetActive(true);
        return obj;
    }

    /// <summary>
    /// 返回对象到对象池
    /// </summary>
    /// <param name="obj">要返回的对象</param>
    public void Return(GameObject obj)
    {
        if (obj == null) return;

        // 如果池子已满，销毁对象
        if (_pool.Count >= _maxCapacity)
        {
            Debug.LogWarning($"对象池 {_poolKey} 已满，销毁对象: {obj.name}");
            Destroy(obj);
            _currentCount--;
            return;
        }

        // 调用接口方法
        IObjectPoolItem poolItem = obj.GetComponent<IObjectPoolItem>();
        if (poolItem != null)
        {
            poolItem.OnReturnToPool();
        }

        obj.SetActive(false);
        obj.transform.SetParent(_parent);
        _pool.Enqueue(obj);
    }

    /// <summary>
    /// 清空对象池
    /// </summary>
    public void Clear()
    {
        while (_pool.Count > 0)
        {
            GameObject obj = _pool.Dequeue();
            if (obj != null)
            {
                Destroy(obj);
            }
        }
        _currentCount = 0;
    }

    /// <summary>
    /// 扩展对象池容量
    /// </summary>
    /// <param name="additionalCapacity">额外容量</param>
    public void ExpandCapacity(int additionalCapacity)
    {
        _maxCapacity += additionalCapacity;
        for (int i = 0; i < additionalCapacity; i++)
        {
            CreateNewObject();
        }
    }

    /// <summary>
    /// 获取对象池状态信息
    /// </summary>
    public string GetPoolStatus()
    {
        return $"对象池 '{_poolKey}': 总容量 {_maxCapacity}, 当前对象 {_currentCount}, 可用对象 {_pool.Count}";
    }

    private void OnDestroy()
    {
        // 从单例字典中移除
        if (_instances.ContainsKey(_poolKey))
        {
            _instances.Remove(_poolKey);
        }
        
        // 清空对象池
        Clear();
    }
}
