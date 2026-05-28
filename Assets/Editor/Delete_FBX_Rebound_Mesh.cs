using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class DuplicateSharedMeshesOnce
{
    [MenuItem("Tools/Mesh/Duplicate Shared Meshes Once %#d")] // Ctrl/Cmd + Shift + D
    public static void DuplicateMeshes()
    {
        var selected = Selection.gameObjects;
        if (selected == null || selected.Length == 0)
        {
            EditorUtility.DisplayDialog("Duplicate Mesh", "Hãy chọn ít nhất 1 GameObject.", "OK");
            return;
        }

        const string folder = "Assets/DuplicatedMeshes";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets", "DuplicatedMeshes");

        // map mesh gốc -> mesh clone
        var meshMap = new Dictionary<Mesh, Mesh>();
        int affectedCount = 0;

        foreach (var go in selected)
        {
            // xử lý tất cả mesh filter trong cây con
            var filters = go.GetComponentsInChildren<MeshFilter>(true);
            foreach (var mf in filters)
            {
                if (mf.sharedMesh == null) continue;
                var src = mf.sharedMesh;

                if (!meshMap.TryGetValue(src, out var dup))
                {
                    // tạo clone một lần
                    dup = Object.Instantiate(src);
                    dup.name = $"{src.name}_dup";

                    string savePath = AssetDatabase.GenerateUniqueAssetPath(
                        Path.Combine(folder, dup.name + ".asset"));
                    AssetDatabase.CreateAsset(dup, savePath);
                    meshMap[src] = dup;
                }

                Undo.RecordObject(mf, "Assign duplicated mesh");
                mf.sharedMesh = dup;
                EditorUtility.SetDirty(mf);
                affectedCount++;

                // xử lý MeshCollider nếu có
                var mc = mf.GetComponent<MeshCollider>();
                if (mc && mc.sharedMesh == src)
                {
                    Undo.RecordObject(mc, "Assign duplicated collider mesh");
                    mc.sharedMesh = dup;
                    EditorUtility.SetDirty(mc);
                }
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "Duplicate Mesh",
            $"Đã duplicate {meshMap.Count} mesh gốc.\nTổng số MeshFilter được gán lại: {affectedCount}.",
            "OK"
        );
    }
}
