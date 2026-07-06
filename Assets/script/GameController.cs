using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public Button button; // 用于模拟按钮点击的 UI 按钮
    private ArduinoManager arduinoManager; // 全局的 ArduinoManager

    private float lastButtonPressTime = 0f; // 记录上次按钮按下的时间
    private const float buttonCooldown = 3f; // 按钮触发冷却时间（单位：秒）

    void Start()
    {
        // 获取全局的 ArduinoManager
        arduinoManager = FindObjectOfType<ArduinoManager>();
        if (arduinoManager == null)
        {
            Debug.LogError("ArduinoManager not found! Make sure it's in the main scene and not destroyed.");
        }
    }

    void Update()
    {
        // 读取 Arduino 的消息并打印到控制台
        string message;
        while ((message = arduinoManager.ReadMessage()) != null)
        {
            Debug.Log($"Received message: {message}");

            // 处理接收到的消息
            HandleArduinoMessage(message);
        }

        // 处理键盘输入
        HandleKeyboardInput();
    }

    private void HandleArduinoMessage(string message)
    {
        // 修剪消息，去除多余的空格或换行符
        string trimmedMessage = message.Trim();

        // 检查消息内容是否为 "123" 且是否满足冷却时间
        if (trimmedMessage == "123" && Time.time - lastButtonPressTime >= buttonCooldown)
        {
            Debug.Log("Arduino Button Pressed - Simulating Enter Key");
            HandleEnterKey(); // 触发按钮逻辑
            lastButtonPressTime = Time.time; // 更新上次触发时间
        }
        else if (trimmedMessage == "123")
        {
            Debug.Log("Button press ignored due to cooldown."); // 冷却时间未到
        }
        else
        {
            Debug.Log($"Unhandled message: {trimmedMessage}");
        }
    }

    private void HandleKeyboardInput()
    {
        // 使用键盘输入控制 Arduino 消息发送
        if (Input.GetKeyDown(KeyCode.Q)) arduinoManager.SendMessage("q");
        if (Input.GetKeyDown(KeyCode.W)) arduinoManager.SendMessage("w");
        if (Input.GetKeyDown(KeyCode.E)) arduinoManager.SendMessage("e");
        if (Input.GetKeyDown(KeyCode.R)) arduinoManager.SendMessage("r");
        if (Input.GetKeyDown(KeyCode.T)) arduinoManager.SendMessage("t");

        if (Input.GetKeyDown(KeyCode.Z)) arduinoManager.SendMessage("z");
        if (Input.GetKeyDown(KeyCode.X)) arduinoManager.SendMessage("x");
        if (Input.GetKeyDown(KeyCode.C)) arduinoManager.SendMessage("c");
        if (Input.GetKeyDown(KeyCode.V)) arduinoManager.SendMessage("v");
        if (Input.GetKeyDown(KeyCode.B)) arduinoManager.SendMessage("b");

        if (Input.GetKeyDown(KeyCode.A)) arduinoManager.SendMessage("a");
        if (Input.GetKeyDown(KeyCode.S)) arduinoManager.SendMessage("s");
        if (Input.GetKeyDown(KeyCode.D)) arduinoManager.SendMessage("d");
        if (Input.GetKeyDown(KeyCode.F)) arduinoManager.SendMessage("f");
        if (Input.GetKeyDown(KeyCode.G)) arduinoManager.SendMessage("g");
    }

    private void HandleEnterKey()
    {
        Debug.Log("Enter Key Logic Triggered");
        // 模拟按钮点击的逻辑
        button.onClick.Invoke();
    }
}