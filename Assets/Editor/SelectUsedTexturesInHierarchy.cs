using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class SelectUsedTexturesInHierarchy
{
    [MenuItem("Tools/Select Texture2D Used In Selected GameObject Hierarchy")]
    static void SelectTexturesInSelection()
    {
        GameObject[] selectedObjects = Selection.gameObjects;
        if (selectedObjects.Length == 0)
        {
            Debug.LogWarning("❗️ Chọn ít nhất một GameObject trước.");
            return;
        }

        HashSet<Texture2D> textures = new HashSet<Texture2D>();

        foreach (GameObject root in selectedObjects)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer renderer in renderers)
            {
                foreach (var mat in renderer.sharedMaterials)
                {
                    if (mat == null)
                        continue;

                    Shader shader = mat.shader;
                    int count = ShaderUtil.GetPropertyCount(shader);

                    for (int i = 0; i < count; i++)
                    {
                        if (ShaderUtil.GetPropertyType(shader, i) == ShaderUtil.ShaderPropertyType.TexEnv)
                        {
                            string propName = ShaderUtil.GetPropertyName(shader, i);
                            Texture tex = mat.GetTexture(propName);
                            if (tex is Texture2D tex2D)
                                textures.Add(tex2D);
                        }
                    }
                }
            }
        }

        if (textures.Count > 0)
        {
            Selection.objects = new List<Object>(textures).ToArray();
            Debug.Log($"🎯 Đã chọn {textures.Count} Texture2D đang được sử dụng trong GameObject và các con.");
        }
        else
        {
            Debug.LogWarning("❌ Không tìm thấy Texture2D nào trong object đã chọn.");
        }
    }
}