using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu_UI : Singleton<MainMenu_UI>
{
    [SerializeField] private Button startBtn;
    [SerializeField] private Button quitBtn;
    
    [SerializeField]private GameObject optionPanel_UI;
    [SerializeField] private Animator BlackAnim;

    protected override void Awake()
    {
        base.Awake();
        BlackAnim.updateMode = AnimatorUpdateMode.UnscaledTime;
    }

    private void Start()
    { 
        quitBtn.onClick.AddListener(ExitGame);
        StartCoroutine(FadeInWithDelay(.3f));
    }

    private void ExitGame()
    {
        Application.Quit();
    }
    private void FadeIn()=>BlackAnim.SetTrigger("FadeIn");
    private void FadeOut()=>BlackAnim.SetTrigger("FadeOut");
    public void LoadSceneAsync(string Name)
    {
        FadeOut();
        StartCoroutine(LoadSceneIEnumerator(Name));
    }
    
    /// <summary>
    /// 延迟执行淡入效果的协程
    /// </summary>
    /// <param name="delayDuration">延迟时间（秒）</param>
    /// <returns></returns>
    private IEnumerator FadeInWithDelay(float delayDuration)
    {
        yield return new WaitForSecondsRealtime(delayDuration);
        AudioManager.Instance.PlayBGM(1);
        FadeIn();
    }

    IEnumerator LoadSceneIEnumerator(string Name)
    {
        yield return new WaitForSecondsRealtime(1.5f);
        AsyncOperation operation=SceneManager.LoadSceneAsync(Name);
        operation.allowSceneActivation=false;
        while (!operation.isDone)
        {
            if (operation.progress >= 0.9f)
            {
                operation.allowSceneActivation=true;
            }

            yield return null;
        }

        
    }
    
}
