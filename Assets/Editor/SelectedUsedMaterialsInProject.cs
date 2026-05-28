using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class SelectUsedMaterialsInProject : MonoBehaviour
{
    [ContextMenu("Select Used Materials In Project")]
    void SelectMaterials()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        HashSet<Material> materialSet = new HashSet<Material>();

        foreach (Renderer renderer in renderers)
        {
            foreach (Material mat in renderer.sharedMaterials)
            {
                if (mat != null)
                    materialSet.Add(mat);
            }
        }

        Material[] materialsArray = new Material[materialSet.Count];
        materialSet.CopyTo(materialsArray);

        if (materialsArray.Length > 0)
        {
            Selection.objects = materialsArray;
            Debug.Log($"🎯 Đã chọn {materialsArray.Length} material(s) trong Project view.");
        }
        else
        {
            Debug.LogWarning("❌ Không tìm thấy material nào.");
        }
    }
}