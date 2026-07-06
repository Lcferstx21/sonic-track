
using UnityEngine;
using System.Collections;

public class SerialToArduino : MonoBehaviour
{
    public SerialController serialController;

    // Initialization
    void Start()
    {
        serialController = GameObject.Find("SerialController").GetComponent<SerialController>();

        Debug.Log("Press A or Z to execute some actions");
    }

    // Executed each frame
    void Update()
    {
        //---------------------------------------------------------------------
        // Send data
        //---------------------------------------------------------------------

        // If you press one of these keys send it to the serial device. A
        // sample serial device that accepts this input is given in the README.
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("Sending Q");
            serialController.SendSerialMessage("q");
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            Debug.Log("Sending W");
            serialController.SendSerialMessage("w");
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Sending E");
            serialController.SendSerialMessage("e");
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("Sending R");
            serialController.SendSerialMessage("r");
        }

        //---------------------------------------------------------------------
        // Receive data
        //---------------------------------------------------------------------

        string message = serialController.ReadSerialMessage();

        if (message == null)
            return;

        // Check if the message is plain data or a connect/disconnect event.
        if (ReferenceEquals(message, SerialController.SERIAL_DEVICE_CONNECTED))
            Debug.Log("Connection established");
        else if (ReferenceEquals(message, SerialController.SERIAL_DEVICE_DISCONNECTED))
            Debug.Log("Connection attempt failed or disconnection detected");
        else
            Debug.Log("Message arrived: " + message);
    }
}
