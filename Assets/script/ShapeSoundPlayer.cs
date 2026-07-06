using System.Collections.Generic;
using UnityEngine;

public class ShapeSoundPlayer : MonoBehaviour
{
    public AudioSource triangleSound;
    public AudioSource squareSound;
    public AudioSource circleSound;
    public AudioSource triangleVariantSound;
    public AudioSource squareVariantSound;
    public AudioSource circleVariantSound;
    public AudioSource triangleVariantSound2;  // 新增三角形变体2声音
    public AudioSource squareVariantSound2;    // 新增正方形变体2声音
    public AudioSource circleVariantSound2;    // 新增圆形变体2声音
    public ShapeTracker shapeTracker;  // 形状追踪器引用

    public void OnOKButtonClick()
    {
        // 停止形状检测
        ShapeDetector.Instance.enabled = false;

        // 获取当前ABC的形状
        string[] shapes = shapeTracker.GetShapes();

        // 播放声音
        PlayShapeSounds(shapes);
    }

    private void PlayShapeSounds(string[] shapes)
    {
        List<AudioSource> soundsToPlay = new List<AudioSource>();

        // 检查ABC三个形状是否一样
        if (shapes.Length == 3 && shapes[0] == shapes[1] && shapes[1] == shapes[2])
        {
            // 如果ABC三个形状都一样，播放变体2系列的声音
            if (shapes[0] == "Triangle")
            {
                soundsToPlay.Add(triangleVariantSound2);
            }
            else if (shapes[0] == "Quadrilateral")
            {
                soundsToPlay.Add(squareVariantSound2);
            }
            else if (shapes[0] == "Circle")
            {
                soundsToPlay.Add(circleVariantSound2);
            }
        }
        else
        {
            // 如果不全是相同的形状，按原逻辑播放声音
            for (int i = 0; i < shapes.Length; i++)
            {
                if (i < shapes.Length - 1 && shapes[i] == shapes[i + 1])
                {
                    // 如果当前形状与下一个形状相同，播放变体声音，并跳过下一个形状
                    if (shapes[i] == "Triangle")
                    {
                        soundsToPlay.Add(triangleVariantSound);
                    }
                    else if (shapes[i] == "Quadrilateral")
                    {
                        soundsToPlay.Add(squareVariantSound);
                    }
                    else if (shapes[i] == "Circle")
                    {
                        soundsToPlay.Add(circleVariantSound);
                    }
                    i++;  // 跳过下一个形状
                }
                else
                {
                    // 否则，播放常规声音
                    if (shapes[i] == "Triangle")
                    {
                        soundsToPlay.Add(triangleSound);
                    }
                    else if (shapes[i] == "Quadrilateral")
                    {
                        soundsToPlay.Add(squareSound);
                    }
                    else if (shapes[i] == "Circle")
                    {
                        soundsToPlay.Add(circleSound);
                    }
                }
            }
        }

        StartCoroutine(PlaySoundsInSequence(soundsToPlay));
    }

    private System.Collections.IEnumerator PlaySoundsInSequence(List<AudioSource> soundsToPlay)
    {
        foreach (var sound in soundsToPlay)
        {
            sound.Play();
            yield return new WaitWhile(() => sound.isPlaying);
        }
    }
}