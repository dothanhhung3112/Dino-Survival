using UnityEditor;
using UnityEngine;

public class SelectParticlesInSelection
{
    [MenuItem("Tools/Select All Particles In Selected %#p")] // Ctrl+Shift+P
    static void SelectParticlesInSelected()
    {
        if (Selection.activeGameObject == null)
        {
            Debug.LogWarning("❗ Hãy chọn 1 GameObject trong Hierarchy trước.");
            return;
        }

        GameObject selected = Selection.activeGameObject;
        ParticleSystem[] particles = selected.GetComponentsInChildren<ParticleSystem>(true);

        if (particles.Length == 0)
        {
            Debug.Log($"Không tìm thấy ParticleSystem nào trong '{selected.name}'.");
            return;
        }

        GameObject[] objs = new GameObject[particles.Length];
        for (int i = 0; i < particles.Length; i++)
            objs[i] = particles[i].gameObject;

        Selection.objects = objs;
        Debug.Log($"✅ Đã chọn {objs.Length} ParticleSystem(s) trong '{selected.name}'.");
    }
}
