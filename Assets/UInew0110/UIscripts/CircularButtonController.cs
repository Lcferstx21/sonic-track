using UnityEngine;

public class CircularButtonController : MonoBehaviour
{
    public RectTransform[] buttons; // 四个按钮的RectTransform
    public float radius = 200f;     // 圆弧半径
    public float animationSpeed = 2f; // 按钮移动动画速度
    public float startAngle = -50f; // 圆弧起始角度
    public float endAngle = 10f;    // 圆弧结束角度

    private int selectedIndex = 0; // 当前选中的按钮索引

    void Start()
    {
        UpdateButtonPositions();
    }

    /// <summary>
    /// 更新所有按钮的位置
    /// </summary>
    void UpdateButtonPositions()
    {
        int buttonCount = buttons.Length;
        float angleStep = (endAngle - startAngle) / (buttonCount - 1); // 每个按钮的角度间隔

        for (int i = 0; i < buttonCount; i++)
        {
            // 顺时针排列按钮
            float angle = startAngle + (i * angleStep); // 当前按钮的角度

            // 将角度转换为弧度
            float radian = angle * Mathf.Deg2Rad;

            // 计算按钮的新位置
            float x = radius * Mathf.Cos(radian);
            float y = radius * Mathf.Sin(radian);

            // 更新按钮位置
            buttons[i].anchoredPosition = new Vector2(x, y);
        }
    }

    /// <summary>
    /// 选择某个按钮，触发重新排列动画
    /// </summary>
    /// <param name="index">选中的按钮索引</param>
    public void SelectButton(int index)
    {
        if (index == selectedIndex) return;

        selectedIndex = index;
        StopAllCoroutines(); // 停止其他动画
        StartCoroutine(AnimateButtons());
    }

    /// <summary>
    /// 按钮重新排列的动画
    /// </summary>
    System.Collections.IEnumerator AnimateButtons()
    {
        float elapsedTime = 0f;
        Vector2[] startPositions = new Vector2[buttons.Length];
        Vector2[] targetPositions = new Vector2[buttons.Length];

        // 记录每个按钮的起始位置
        for (int i = 0; i < buttons.Length; i++)
        {
            startPositions[i] = buttons[i].anchoredPosition;

            // 顺时针排列按钮
            int relativeIndex = (i + selectedIndex) % buttons.Length;
            float angleStep = (endAngle - startAngle) / (buttons.Length - 1);
            float angle = startAngle + (relativeIndex * angleStep);
            float radian = angle * Mathf.Deg2Rad;

            // 计算目标位置
            float x = radius * Mathf.Cos(radian);
            float y = radius * Mathf.Sin(radian);
            targetPositions[i] = new Vector2(x, y);
        }

        // 动画过渡
        while (elapsedTime < 1f)
        {
            elapsedTime += Time.deltaTime * animationSpeed;

            for (int i = 0; i < buttons.Length; i++)
            {
                // 平滑过渡到目标位置
                buttons[i].anchoredPosition = Vector2.Lerp(startPositions[i], targetPositions[i], elapsedTime);
            }

            yield return null;
        }

        // 最终设置到目标位置
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].anchoredPosition = targetPositions[i];
        }
    }
}