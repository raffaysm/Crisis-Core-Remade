using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfx;
    public AudioSource sys;

    [Header("Audio Clips")]
    public AudioClip bgm;
    public AudioClip start;
    public AudioClip end;
    public AudioClip dead;
    public AudioClip gongaga;
    public AudioClip metalPipe;
    public AudioClip wellx3;
    public AudioClip sephiWin;
    public AudioClip limitFill;
    public AudioClip limitFill2;
    public AudioClip victory;
    public AudioClip youLose;
    public bool limitFillPlayed = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        PlayBGM(true, true);
        PlaySFX(start, 0.5f);
    }
    public void PlayBGM(bool loop, bool play)
    {
        bgmSource.clip = bgm;
        bgmSource.loop = loop;
        if (play)
        {
            bgmSource.Play();
        }
        else
        {
            bgmSource.Stop();
        }
    }

    public void PlaySFX(AudioClip clip, float vol)
    {
        sfx.PlayOneShot(clip, vol);
    }

    public void PlaySystem(AudioClip clip, float vol)
    {
        sfx.PlayOneShot(clip, vol);
    }
}
