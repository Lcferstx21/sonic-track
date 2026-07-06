using UnityEngine;

public class PlaySoundOnStart : MonoBehaviour
{
    public AudioClip audioClip; // 拖入你的音频文件
    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource.playOnAwake = false;
        audioSource.Play(); // 场景开始时播放音频
    }
}