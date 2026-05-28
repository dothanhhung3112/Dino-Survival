using UnityEngine;
using UnityEditor;

public class FindMissingMaterials : EditorWindow
{
    [MenuItem("Tools/Find Missing Materials")]
    public static void ShowWindow()
    {
        GetWindow(typeof(FindMissingMaterials));
    }

    private void OnGUI()
    {
        if (GUILayout.Button("Select Objects with Missing Materials"))
        {
            FindObjectsWithMissingMaterials();
        }
    }

    private static void FindObjectsWithMissingMaterials()
    {
        var renderers = GameObject.FindObjectsOfType<Renderer>();
        var missing = new System.Collections.Generic.List<GameObject>();

        foreach (var renderer in renderers)
        {
            foreach (var mat in renderer.sharedMaterials)
            {
                if (mat == null)
                {
                    missing.Add(renderer.gameObject);
                    break;
                }
            }
        }

        if (missing.Count > 0)
        {
            Selection.objects = missing.ToArray();
            Debug.Log($"Found {missing.Count} objects with missing materials.");
        }
        else
        {
            Debug.Log("No missing materials found.");
        }
    }
}
