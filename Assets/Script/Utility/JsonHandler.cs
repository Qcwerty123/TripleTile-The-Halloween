using System.IO;
using UnityEngine;

public class JsonHandler
{
    public static string folderPath;
    public static string[] myLevels;

    public static void Init()
    {
        #if UNITY_EDITOR
        folderPath = Application.dataPath + "/Levels";
        #else
        folderPath = Application.persistentDataPath + "/Levels";
        #endif

        GetAllLevelExits();
        // Debug.Log(myLevels.Length);
        
    }

    private static void GetAllLevelExits()
    {
        EnsureDirectoryExists();
        myLevels = Directory.GetFiles(folderPath, "Level*.json");
    }

    private static void EnsureDirectoryExists()
    {
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }
    }
}
