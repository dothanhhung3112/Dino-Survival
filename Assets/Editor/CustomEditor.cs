using UnityEditor;
using UnityEngine;

public class CustomEditor
{
    [MenuItem("Tools/CustomEditor/ClearData")]
    static void ClearData()
    {
        SaveManager.RemoveData(StaticConstants.PlayerSaveDataPath);
        SaveManager.RemoveData(StaticConstants.SubscriptionLocalDataPath);
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
