using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class MouseUtil 
{
    /// <summary>
    /// 获取鼠标在世界空间中的坐标位置
    /// </summary>
    /// <param name="zValue">在世界空间中的Z坐标值，默认为0</param>
    /// <returns>鼠标在世界空间中的三维坐标</returns>
    public static Vector3 GetMousePositionInWorldSpace(float zValue = 0f)
    {
        // 获取主摄像机引用
        Camera camera = Camera.main;
    
        // 创建一个平面，用于与鼠标射线进行相交检测
        // 平面的法线方向与摄像机的前方向一致，平面位于指定的Z坐标位置
        Plane dragPlane = new Plane(camera.transform.forward, new Vector3(0, 0, zValue));
    
        // 从摄像机发射一条射线，射线方向从屏幕鼠标位置指向世界空间
        Ray ray = camera.ScreenPointToRay(Input.mousePosition);
    
        // 检测射线与平面的交点
        // 如果射线与平面相交，返回交点坐标；否则返回Vector3.zero
        if (dragPlane.Raycast(ray, out float distance))
        {
            // 获取射线与平面相交的点
            return ray.GetPoint(distance);
        }
    
        // 如果没有相交，返回零向量
        return Vector3.zero;
    }
}
