using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : PersistentSingleton<AudioManager>
{
    [SerializeField] private AudioSource[] sfx;
    [SerializeField] private AudioSource[] bgm;

    [SerializeField]private bool playBgm;
    private int bgmindex;
//
    private void Update()
    {
        if (!playBgm)
        {
            StopAllBGM();
        }
        else
        {
            if (!bgm[bgmindex].isPlaying)
            {
                PlayBGM(bgmindex);
            }
        }
    }

    public void PlaySFX(int sfxIndex)
    {
        if(sfx[sfxIndex].isPlaying)
            return;
        if (sfxIndex < sfx.Length)
        {
            sfx[sfxIndex].Play();
        }
    }
    

    public void StopSFX(int sfxIndex)
    {
        sfx[sfxIndex].Stop();
    }

    public void PlayBGM(int bgmIndex)
    {
        this.bgmindex = bgmIndex;
        StopAllBGM();
        bgm[bgmIndex].Play();
    }

    public void StopAllBGM()
    {
        for (int i = 0; i < bgm.Length; i++)
        {
            bgm[i].Stop();
        }
    }
}
