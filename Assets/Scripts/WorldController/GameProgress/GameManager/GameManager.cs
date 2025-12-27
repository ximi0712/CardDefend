using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    [Header("游戏配置")]
    [SerializeField] private GameObject cardPrefab;           // 卡牌预制体
    [SerializeField] private CardPackData cardPackData;       // 卡包数据
    [SerializeField] private Animator blackAnim;              // 黑色遮罩动画控制器
    [SerializeField] private Animator redAnim;
    
    
    [SerializeField] private WinPanel_UI winPanel;
    [SerializeField] private LosePanel_UI losePanel;
    
    private CardPack cardPack;                                // 卡包实例
    private bool isGameEnd = false;                           // 游戏是否结束标志
    
    private int stars;
    
    // 游戏状态事件
    public System.Action OnGameStop;                          // 游戏暂停事件
    public System.Action OnGamePlay;                          // 游戏开始/继续事件

    /// <summary>
    /// 初始化单例和组件
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        // 设置动画不受时间缩放影响
        if (blackAnim != null)
        {
            blackAnim.updateMode = AnimatorUpdateMode.UnscaledTime;
        }
    }

    /// <summary>
    /// 游戏初始化
    /// </summary>
    private void Start()
    {
        InitializeGame();
        StartCoroutine(FadeInWithDelay(0.3f));
        ParticleManager.Instance?.PlayParticle();
        AudioManager.Instance.PlayBGM(0);
    }

    /// <summary>
    /// 每帧检测输入
    /// </summary>
    private void Update()
    {
        CheckSpaceInput();
    }

    /// <summary>
    /// 初始化游戏状态
    /// </summary>
    private void InitializeGame()
    {
        // 创建卡包实例
        cardPack = new CardPack(cardPackData);
        
        // 初始状态为暂停
        PauseGame();
        
        // 生成卡包
        GenerateCardPack(cardPrefab);
    }

    /// <summary>
    /// 检测空格键输入用于暂停/继续游戏
    /// </summary>
    private void CheckSpaceInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            AudioManager.Instance.PlaySFX(16);
            ToggleGamePause();
        }
    }

    /// <summary>
    /// 切换游戏暂停状态
    /// </summary>
    public void ToggleGamePause()
    {
        if (isGameEnd) return;
        
        if (Time.timeScale == 0)
        {
            UnpauseGame();
        }
        else
        {
            PauseGame();
        }
    }

    /// <summary>
    /// 暂停游戏
    /// </summary>
    public void PauseGame()
    {
        if (Time.timeScale == 0) return;
        
        Time.timeScale = 0;
        OnGameStop?.Invoke();
    }

    /// <summary>
    /// 继续游戏
    /// </summary>
    public void UnpauseGame()
    {
        if (Time.timeScale == 1) return;
        
        Time.timeScale = 1;
        OnGamePlay?.Invoke();
    }

    /// <summary>
    /// 重新开始当前游戏
    /// </summary>
    public void RestartGame()
    {
        AudioManager.Instance.PlaySFX(18);
        FadeOut();
        LoadSceneAsync(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// 退出到主菜单
    /// </summary>
    public void ExitToMainMenu()
    {
        AudioManager.Instance.PlaySFX(18);
        FadeOut();
        LoadSceneAsync("MainScene");
    }

    public void ExitWithSave()
    {
        AudioManager.Instance.PlaySFX(18);
        SaveManager.Instance.SaveLevel(stars);
        ExitToMainMenu();
    }

    /// <summary>
    /// 游戏胜利逻辑
    /// </summary>
    public void GameVictory(int _stars)
    {
        stars = _stars;
        PauseGame();
        winPanel.Show(_stars);
        isGameEnd = true;
        Debug.Log(stars);
    }

    /// <summary>
    /// 游戏失败逻辑
    /// </summary>
    public void GameOver()
    {
        PauseGame();
        losePanel.Show();
        isGameEnd = true;
    }

    /// <summary>
    /// 延迟执行淡入效果的协程
    /// </summary>
    /// <param name="delayDuration">延迟时间（秒）</param>
    /// <returns></returns>
    private IEnumerator FadeInWithDelay(float delayDuration)
    {
        yield return new WaitForSecondsRealtime(delayDuration);
        FadeIn();
    }

    /// <summary>
    /// 场景淡入效果
    /// </summary>
    private void FadeIn()=>blackAnim?.SetTrigger("FadeIn");


    /// <summary>
    /// 场景淡出效果
    /// </summary>
    private void FadeOut()=>blackAnim?.SetTrigger("FadeOut");


    /// <summary>
    /// 生成卡包
    /// </summary>
    /// <param name="cardPrefab">卡牌预制体</param>
    private void GenerateCardPack(GameObject cardPrefab)
    {
        if (cardPrefab == null || CardManager.Instance == null) return;
        
        // 实例化卡包视图
        CardPackView cardPackView = Instantiate(
            cardPrefab, 
            Vector3.zero, 
            Quaternion.identity, 
            CardManager.Instance.Card
        ).GetComponent<CardPackView>();
        
        // 初始化卡包
        if (cardPackView != null)
        {
            cardPackView.SetUp(cardPack);
            
            // 设置卡包位置并添加移动动画
            cardPackView.transform.position = Vector3.zero;
            cardPackView.transform.DOMove(
                TrueRandom.GetRandomPointBetweenRadii(Vector3.zero, 0.7f, 1.7f), 
                0.5f
            ).SetUpdate(true); // 不受时间缩放影响
        }
    }

    /// <summary>
    /// 异步加载场景
    /// </summary>
    /// <param name="sceneName">场景名称</param>
    public void LoadSceneAsync(string sceneName)
    {
        FadeOut();
        StartCoroutine(LoadSceneCoroutine(sceneName));
    }

    /// <summary>
    /// 场景加载协程
    /// </summary>
    /// <param name="sceneName">场景名称</param>
    private IEnumerator LoadSceneCoroutine(string sceneName)
    {
        yield return new WaitForSecondsRealtime(1.5f);
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;
        
        // 等待场景加载完成
        while (!operation.isDone)
        {
            if (operation.progress >= 0.9f)
            {
                operation.allowSceneActivation = true;
            }
            yield return null;
        }
    }

    /// <summary>
    /// 清理事件引用
    /// </summary>
    private void OnDestroy()
    {
        OnGameStop = null;
        OnGamePlay = null;
    }

    public void UseRedAnimation()
    {
        redAnim.SetTrigger("Damage");
    }
}