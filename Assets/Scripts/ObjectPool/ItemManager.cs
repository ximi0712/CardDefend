using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    [Header("对象池配置")]
    [SerializeField] private string _poolKey = "BulletPool";
    [SerializeField] private GameObject _prefab;
    [SerializeField] private int _maxCapacity = 20;

    private ObjectPool _objectPool;
    private static Dictionary<string, ItemManager> _managerInstances = new Dictionary<string, ItemManager>();
    private void Awake()
    {
        // 注册自己到静态字典
        if (!_managerInstances.ContainsKey(_poolKey))
        {
            _managerInstances.Add(_poolKey, this);
        }
        else
        {
            Debug.LogWarning($"物品管理器 {_poolKey} 已存在，销毁重复实例");
            Destroy(gameObject);
            return;
        }
    }
    private void Start()
    {
        // 创建对象池单例，通过参数初始化
        _objectPool = ObjectPool.CreateInstance(_poolKey, _prefab, transform, _maxCapacity);
    }
    /// <summary>
    /// 静态方法获取管理器
    /// </summary>
    public static ItemManager GetManager(string poolKey)
    {
        _managerInstances.TryGetValue(poolKey, out ItemManager manager);
        return manager;
    }

    /// <summary>
    /// 获取对象
    /// </summary>
    /// <param name="position">位置</param>
    /// <param name="rotation">旋转</param>
    /// <returns>对象实例</returns>
    public GameObject GetItem(Vector3 position, Quaternion rotation)
    {
        if (_objectPool != null)
        {
            return _objectPool.Get(this,position, rotation);
        }
        return null;
    }

    /// <summary>
    /// 返回对象
    /// </summary>
    /// <param name="item">要返回的对象</param>
    public void ReturnItem(GameObject item)
    {
        if (_objectPool != null)
        {
            _objectPool.Return(item);
        }
    }

    /// <summary>
    /// 获取对象池状态
    /// </summary>
    public string GetPoolStatus()
    {
        return _objectPool != null ? _objectPool.GetPoolStatus() : "对象池未初始化";
    }

    /// <summary>
    /// 扩展对象池容量
    /// </summary>
    /// <param name="additionalCapacity">额外容量</param>
    public void ExpandPool(int additionalCapacity)
    {
        if (_objectPool != null)
        {
            _objectPool.ExpandCapacity(additionalCapacity);
        }
    }

    private void OnDestroy()
    {
        // 从静态字典中注销
        if (_managerInstances.ContainsKey(_poolKey) && _managerInstances[_poolKey] == this)
        {
            _managerInstances.Remove(_poolKey);
        }
        
        if (_objectPool != null)
        {
            ObjectPool.DestroyInstance(_poolKey);
        }
    }
    
}
