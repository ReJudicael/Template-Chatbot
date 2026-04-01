// http://answers.unity.com/answers/927240/view.html

using UnityEngine;

public class ConsoleToGUI : MonoBehaviour
{
    private static string myLog = "";
    private string output;

    private void OnEnable()
    {
        Application.logMessageReceived += Log;
    }

    private void OnDisable()
    {
        Application.logMessageReceived -= Log;
    }

    private void OnGUI()
    {
        GUI.color = Color.red;
        GUI.Label(new Rect(10, 10, Screen.width - 10, Screen.height - 10), myLog);
    }

    private void Log(string logString, string stackTrace, LogType type)
    {
        output = logString;
        myLog = output + "\n" + myLog;

        if (myLog.Length > 5000)
            myLog = myLog[..4000];
    }
}