using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public class ScreenshotCapture
{
    //プロジェクト直下に生成
    private const string screenshotFolder = "Screenshots";
    
    [MenuItem("Tools/Capture Screenshot %#k")] // Cmd + Shift + K (Mac)
    private static void CaptureScreenshot()
    {
        if (!Directory.Exists(screenshotFolder))
        {
            Directory.CreateDirectory(screenshotFolder);
        }
        
        string timeStamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string fileName = $"{screenshotFolder}/screenshot_{timeStamp}.png";
        
        ScreenCapture.CaptureScreenshot(fileName);

        Debug.Log($"[Screenshot] Saved : {fileName}");
    }
}
