using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public static class UpgradeTreePrefabs
{
    [MenuItem("Tools/Upgrade Tree Prefabs")]
    public static void Upgrade()
    {
        string folder = "Assets/ThirdParty/Trees";

        string[] guids = AssetDatabase.FindAssets(
            "t:Prefab",
            new[] { folder }
        );

        List<string> paths = new List<string>();

        foreach (string guid in guids)
        {
            paths.Add(AssetDatabase.GUIDToAssetPath(guid));
        }

        Debug.Log($"Prefabs encontrados: {paths.Count}");

        AssetDatabase.ForceReserializeAssets(paths);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Actualización de prefabs completada.");
    }
}