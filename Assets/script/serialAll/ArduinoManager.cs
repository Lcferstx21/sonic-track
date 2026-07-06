using UnityEngine;

public class ArduinoManager : MonoBehaviour
{
    private static ArduinoManager instance; // 单例实例
    public SerialController serialController; // Ardity 提供的 SerialController

    void Awake()
    {
        // 如果实例为空，则设置为当前实例并确保不被销毁
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 场景切换时保持存活
        }
        else
        {
            Destroy(gameObject); // 如果实例已存在，则销毁新创建的对象
        }
    }

    void Start()
    {
        // 获取 SerialController
        serialController = FindObjectOfType<SerialController>();
        if (serialController == null)
        {
            Debug.LogError("SerialController not found in the scene!");
        }
    }

    public string ReadMessage()
    {
        // 从串口读取 Arduino 的消息
        if (serialController != null)
        {
            return serialController.ReadSerialMessage();
        }
        return null;
    }

    public void SendMessage(string message)
    {
        // 向 Arduino 发送消息
        if (serialController != null)
        {
            serialController.SendSerialMessage(message);
        }
    }
}