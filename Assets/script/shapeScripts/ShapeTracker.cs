using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ShapeTracker : MonoBehaviour
{
    public static ShapeTracker Instance;

    public Text textA;
    public Text textB;
    public Text textC;

    private string[] shapes = new string[3];
    private int nextShapeIndex = 0; // 用于控制下一个要填充的位置

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void UpdateShapes(List<string> detectedShapes)
    {
        if (detectedShapes.Count == 0)
            return;

        // 循环更新 shapes 数组中的元素
        foreach (var detectedShape in detectedShapes)
        {
            shapes[nextShapeIndex] = detectedShape;
            nextShapeIndex = (nextShapeIndex + 1) % shapes.Length; // 使 index 在 0-2 之间循环
        }

        // 更新UI文本
        UpdateUIText();
    }

    private void UpdateUIText()
    {
        if (textA != null)
            textA.text = $"A: {(shapes[0] != null ? shapes[0] : "None")}";
        if (textB != null)
            textB.text = $"B: {(shapes[1] != null ? shapes[1] : "None")}";
        if (textC != null)
            textC.text = $"C: {(shapes[2] != null ? shapes[2] : "None")}";
    }

    public string[] GetShapes()
    {
        return shapes;
    }

    public string GetSingleShape()
    {
        // 如果只有一个位置有形状，返回该形状
        if (shapes.Count(s => s != null) == 1)
        {
            return shapes.First(s => s != null);
        }
        return null;
    }
}