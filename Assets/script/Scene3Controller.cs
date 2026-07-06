using UnityEngine;
using UnityEngine.UI;

public class Scene3Controller : MonoBehaviour
{

    public GameObject p1;
    public GameObject p2;
    public GameObject p3;

    public Text countdownText; // 显示倒计时的 UI 文本
    public AudioClip[] optionSounds; // 存储选项对应的声音
    private AudioSource audioSource; // 用于播放声音
    public GameObject[] optionPanels; // 存储选项对应的 UI 面板

    private ArduinoManager arduinoManager; // 全局的 ArduinoManager
    private int currentOption = 1; // 当前选中的选项索引（0-2）
    private const int totalOptions = 3; // 选项总数
    private float countdownTime = 3f; // 倒计时总时间
    private bool isCountingDown = true; // 是否正在倒计时

    void Start()
    {
        // 获取全局的 ArduinoManager
        arduinoManager = FindObjectOfType<ArduinoManager>();
        if (arduinoManager == null)
        {
            Debug.LogError("ArduinoManager not found! Make sure it's in the main scene and not destroyed.");
        }

        // 初始化音频组件
        audioSource = gameObject.AddComponent<AudioSource>();

        // 开始倒计时
        ResetCountdown();
        arduinoManager.SendMessage("a");


        // 初始化选项 UI 面板
        UpdateOptionPanels();
    }

    void Update()
    {
        // 读取 Arduino 的消息并处理
        string message;
        while ((message = arduinoManager.ReadMessage()) != null)
        {
            HandleArduinoMessage(message);
        }

        // 更新倒计时
        UpdateCountdown();
    }

    private void HandleArduinoMessage(string message)
    {
        // 修剪消息，去除多余的空格或换行符
        string trimmedMessage = message.Trim();

        // 如果接收到按钮按下的消息
        if (trimmedMessage == "123" && isCountingDown)
        {
            SwitchOption(); // 切换选项
        }
        else
        {
            Debug.Log($"Unhandled message: {trimmedMessage}");
        }
    }

    private void SwitchOption()
    {
        // 切换到下一个选项
        currentOption = (currentOption + 1) % totalOptions;

        // 播放对应选项的声音
        if (optionSounds != null && optionSounds.Length > currentOption)
        {
            audioSource.PlayOneShot(optionSounds[currentOption]);
        }

        // 更新选项 UI 面板
        UpdateOptionPanels();

        // 在控制台打印当前选项（用于调试）
        Debug.Log($"Switched to option {currentOption + 1}");
    }

    private void UpdateOptionPanels()
    {
        // 遍历所有面板，隐藏非当前选项的面板，仅显示当前选项面板
        for (int i = 0; i < optionPanels.Length; i++)
        {
            if (optionPanels[i] != null)
            {
                optionPanels[i].SetActive(i == currentOption);
            }
        }
    }

    private void UpdateCountdown()
    {
        if (!isCountingDown) return;

        // 减少倒计时时间
        countdownTime -= Time.deltaTime;

        // 更新倒计时 UI
        if (countdownText != null)
        {
            countdownText.text = $"Time Left: {Mathf.Ceil(countdownTime)}s";
        }

        // 如果倒计时结束
        if (countdownTime <= 0)
        {
            isCountingDown = false;
            ConfirmSelection();
        }
    }

    private void ConfirmSelection()
    {
        p1.SetActive(false);
        p2.SetActive(true);
        p3.SetActive(false);
        // arduinoManager.SendMessage("a");
        Debug.Log($"Final selection is option {currentOption + 1}");
        // 在这里添加确认选项后的逻辑，比如锁定选项、保存结果等
    }

    private void ResetCountdown()
    {
        countdownTime = 10f;
        isCountingDown = true;
    }
}