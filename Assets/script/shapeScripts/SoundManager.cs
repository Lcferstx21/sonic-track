using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioClip triangleSound;
    public AudioClip quadrilateralSound;
    public AudioClip circleSound;
    public AudioClip catMeowSound;
    public AudioClip boxCollisionSound;
    public AudioClip rollingSound;

    private Dictionary<string, AudioSource> audioSources; // 用于存储各个形状对应的AudioSource
    private bool isPlaying = false; // 标识是否正在播放声音

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // 初始化音频字典和AudioSource
            audioSources = new Dictionary<string, AudioSource>
            {
                { "Triangle", CreateAudioSource(triangleSound) },
                { "Quadrilateral", CreateAudioSource(quadrilateralSound) },
                { "Circle", CreateAudioSource(circleSound) },
                { "CatMeow", CreateAudioSource(catMeowSound) },
                { "BoxCollision", CreateAudioSource(boxCollisionSound) },
                { "Rolling", CreateAudioSource(rollingSound) }
            };
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private AudioSource CreateAudioSource(AudioClip clip)
    {
        GameObject audioObject = new GameObject(clip.name + "_AudioSource");
        audioObject.transform.SetParent(this.transform);
        AudioSource audioSource = audioObject.AddComponent<AudioSource>();
        audioSource.clip = clip;
        return audioSource;
    }

    public void PlaySound(string shape)
    {
        if (isPlaying || !audioSources.ContainsKey(shape))
            return;

        StartCoroutine(PlaySoundCoroutine(audioSources[shape]));
    }

    private IEnumerator PlaySoundCoroutine(AudioSource audioSource)
    {
        isPlaying = true;
        audioSource.Play();
        yield return new WaitForSeconds(audioSource.clip.length);
        isPlaying = false;
    }

    public void PlaySpecialSound(string shape)
    {
        string specialSoundKey = null;

        switch (shape)
        {
            case "Triangle":
                specialSoundKey = "CatMeow";
                break;
            case "Quadrilateral":
                specialSoundKey = "BoxCollision";
                break;
            case "Circle":
                specialSoundKey = "Rolling";
                break;
        }

        if (specialSoundKey != null && audioSources.ContainsKey(specialSoundKey))
        {
            PlaySound(specialSoundKey);
        }
    }
}