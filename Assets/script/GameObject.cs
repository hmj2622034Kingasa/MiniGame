using UnityEngine;
using TMPro;

public class LogViewer : MonoBehaviour
{
    public TMP_Text logText;

    private string logs = "";

    void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
    }

    void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
    }

    void HandleLog(string logString, string stackTrace, LogType type)
    {
        logs += logString + "\n";
        logText.text = logs;
    }
}