using UnityEngine;

public class SaveManager : PersistentSingleton<SaveManager>
{
    private static string LevelName_Stars;
    private static int Stars;  // 记录点击关卡时的星星数量

    // 点击关卡按钮时调用
    public void SetLevelInfo(string levelName, int stars)
    {
        LevelName_Stars = levelName;
        Stars = stars;  // 保存当前slot的星星数量
    }

    // 通关结算时调用
    public void SaveLevel(int stars)
    {
        if(stars <= Stars) return;  // 新星星不超过原星星，不保存
        PlayerPrefs.SetInt(LevelName_Stars, stars);  // 只保存更高的星星
    }
}