using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public static class TrueRandom
{
    /// <summary>
    /// 生成真正的随机整数
    /// </summary>
    public static int Range(int min, int max)
    {
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
        {
            byte[] randomNumber = new byte[4];
            rng.GetBytes(randomNumber);
            int value = System.BitConverter.ToInt32(randomNumber, 0);
            
            // 确保值为正数并映射到范围
            return min + (Math.Abs(value) % (max - min));
        }
    }
    
    /// <summary>
    /// 生成真正的随机浮点数
    /// </summary>
    public static float Range(float min, float max)
    {
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
        {
            byte[] randomNumber = new byte[4];
            rng.GetBytes(randomNumber);
            uint value = System.BitConverter.ToUInt32(randomNumber, 0);
            
            // 转换为0-1之间的浮点数
            float normalized = value / (float)uint.MaxValue;
            return min + (normalized * (max - min));
        }
    }
    
    /// <summary>
    /// 在指定区间生成随机数，并根据第三个参数调整正负值
    /// </summary>
    public static float GetAdjustedRandom(float min, float max, float adjustment)
    {
        // 生成真正的随机数
        float randomValue = Range(min, max);
        
        // 根据正负进行调整
        if (randomValue >= 0)
        {
            // 正数：加上调整值
            return randomValue + adjustment;
        }
        else
        {
            // 负数：减去调整值
            return randomValue - adjustment;
        }
    }
    public static Vector3 GetRandomPointOnCircle(Vector3 center, float radius)
    {
        float randomAngle = Range(0f, 360f);
        float radian = randomAngle * Mathf.Deg2Rad;
    
        float x = center.x + Mathf.Cos(radian) * radius;
        float y = center.y + Mathf.Sin(radian) * radius;
    
        return new Vector3(x, y, 9.9f);
    }
    public static Vector3 GetRandomPointBetweenRadii(Vector3 center, float minRadius, float maxRadius)
    {
        float randomAngle = TrueRandom.GetAdjustedRandom(0f, 360f, 180f);
        float randomDistance = TrueRandom.GetAdjustedRandom(minRadius, maxRadius, (minRadius + maxRadius) / 2);
        float radian = randomAngle * Mathf.Deg2Rad;
    
        float x = center.x + Mathf.Cos(radian) * randomDistance;
        float y = center.y + Mathf.Sin(radian) * randomDistance;
    
        return new Vector3(x, y, 9.9f);
    }
    public static Vector3 GetRandomPointBetweenRadii(Vector3 center, float minRadius, float maxRadius,float z)
    {
        float randomAngle = TrueRandom.GetAdjustedRandom(0f, 360f, 180f);
        float randomDistance = TrueRandom.GetAdjustedRandom(minRadius, maxRadius, (minRadius + maxRadius) / 2);
        float radian = randomAngle * Mathf.Deg2Rad;
    
        float x = center.x + Mathf.Cos(radian) * randomDistance;
        float y = center.y + Mathf.Sin(radian) * randomDistance;
    
        return new Vector3(x, y,z);
    }
}
