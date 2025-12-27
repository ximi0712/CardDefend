using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ViewController : MonoBehaviour
{
    // 摄像机引用
    Camera mainCamera => Camera.main;
    
    // 摄像机Z轴范围设置
    [SerializeField] private float z_Max;  // 最大Z轴值
    [SerializeField] private float z_Min;  // 最小Z轴值
    
    // 滚轮灵敏度
    [SerializeField, Range(1, 10)] private int RollerSensitivity;
    
    // 当前Z轴值
    private float zValue;
    
    // 移动限制范围
    private Vector2 moveLimited = new Vector2(1f, 0.6f);
    
    // 鼠标偏移量
    private float Xoffset; // x轴偏移--鼠标
    private float Yoffset; // y轴偏移

    /// <summary>
    /// 初始化
    /// </summary>
    private void Start()
    {
        zValue = mainCamera.transform.position.z;
        ChangeTargetZ(mainCamera.transform, -35);
    }

    /// <summary>
    /// 每帧更新
    /// </summary>
    private void Update()
    {
        // 空格键暂停/恢复游戏
        if (Input.GetKeyDown(KeyCode.Space))
        {
            return;
            if (Time.timeScale == 0) Time.timeScale = 1;
            else Time.timeScale = 0;
        }
        
        HandleMouseWheel();
        
        // 右键按下时设置偏移量
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            Vector3 MousePos = MouseUtil.GetMousePositionInWorldSpace(9.5f); // 获取鼠标投影位置，z-9.5f
            SetOffset(MousePos); // 设置偏差值
        }

        // 右键按住时跟随鼠标移动
        if (Input.GetKey(KeyCode.Mouse1))
        {
            FollowMouse();
        }
    }

    /// <summary>
    /// 改变目标Z轴位置
    /// </summary>
    /// <param name="transform">目标变换</param>
    /// <param name="Value">Z轴值</param>
    private void ChangeTargetZ(Transform transform, float Value)
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, Value);
    }

    /// <summary>
    /// 改变移动限制范围
    /// </summary>
    /// <param name="value">限制值</param>
    private void ChangeMoveLimited(float value)
    {
        moveLimited = new Vector2(value, 0.6f * value);
    }

    /// <summary>
    /// 处理鼠标滚轮输入
    /// </summary>
    private void HandleMouseWheel()
    {
        // 如果鼠标在UI上则返回
        if (EventSystem.current.IsPointerOverGameObject()) return;
        
        // 获取鼠标滚轮输入
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        
        // 如果滚轮有滚动
        if (scroll != 0)
        {
            // 根据滚动方向和灵敏度改变zValue
            zValue = Mathf.Clamp(zValue + scroll * RollerSensitivity, z_Min, z_Max);
            
            ChangeTargetZ(mainCamera.transform, zValue);
            float value = Mathf.Max(0, mainCamera.transform.position.z + 35);
            ChangeMoveLimited(value * 2);
            
            // 滚轮向下滚动时重置位置
            if (scroll < 0)
            {
                transform.DOMove(new Vector3(0, 0, 0), 0.1f);
            }
        }
    }

    /// <summary>
    /// 设置偏移量
    /// </summary>
    /// <param name="targetPos">目标位置</param>
    protected virtual void SetOffset(Vector3 targetPos)
    {
        // 设置距起点偏差值
        Xoffset = targetPos.x - transform.position.x;
        Yoffset = targetPos.y - transform.position.y;
    }

    /// <summary>
    /// 跟随鼠标移动
    /// </summary>
    private void FollowMouse()
    {
        // 跟随鼠标
        Vector3 MousePos = MouseUtil.GetMousePositionInWorldSpace(9.5f);
        float newXoffset = MousePos.x - transform.position.x;
        float newYoffset = MousePos.y - transform.position.y;
        
        if (Xoffset != newXoffset || Yoffset != newYoffset)
        {
            float x = MousePos.x - Xoffset;
            float y = MousePos.y - Yoffset;
            x = Mathf.Clamp(x, moveLimited.x * -0.5f, moveLimited.x * 0.5f);
            y = Mathf.Clamp(y, moveLimited.y * -0.5f, moveLimited.y * 0.5f);
            transform.position = new Vector2(x, y);
        }
    }

    /// <summary>
    /// 绘制Gizmos用于调试
    /// </summary>
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, moveLimited);
    }
}