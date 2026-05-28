using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR 
public class CombineEditor
{
    [MenuItem("Tools/Combine Selected Meshes")]
    static void CombineSelectedMeshes()
    {
        GameObject[] selection = Selection.gameObjects;
        if (selection.Length == 0)
            return;

        MeshFilter[] meshFilters = Selection.activeGameObject.GetComponentsInChildren<MeshFilter>();
        CombineInstance[] combine = new CombineInstance[meshFilters.Length];

        for (int i = 0; i < meshFilters.Length; i++)
        {
            combine[i].mesh = meshFilters[i].sharedMesh;
            combine[i].transform = meshFilters[i].transform.localToWorldMatrix;
        }

        Mesh combinedMesh = new Mesh();
        combinedMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        combinedMesh.CombineMeshes(combine);

        GameObject combinedObject = new GameObject("Combined Mesh");
        MeshFilter meshFilter = combinedObject.AddComponent<MeshFilter>();
        meshFilter.mesh = combinedMesh;

        MeshRenderer meshRenderer = combinedObject.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = meshFilters[0].GetComponent<MeshRenderer>().sharedMaterial;

        AssetDatabase.CreateAsset(combinedMesh, "Assets/CombinedMesh.asset");

        foreach (var item in selection)
        {
            item.gameObject.SetActive(false);
        }
    }

    [MenuItem("Tools/Combine Multi-materials Meshes")]
    static void CombineMultiMaterialsMeshes()
    {
        GameObject[] selection = Selection.gameObjects;
        if (selection.Length == 0)
            return;

        List<CombineInstance> combines = new List<CombineInstance>();
        List<Material> materials = new List<Material>();
        Dictionary<Material, List<CombineInstance>> materialToCombines = new Dictionary<Material, List<CombineInstance>>();

        foreach (var go in selection)
        {
            MeshFilter[] meshFilters = go.GetComponentsInChildren<MeshFilter>();
            foreach (MeshFilter mf in meshFilters)
            {
                MeshRenderer mr = mf.GetComponent<MeshRenderer>();
                if (mr == null || mf.sharedMesh == null) continue;

                for (int i = 0; i < mr.sharedMaterials.Length; i++)
                {
                    Material mat = mr.sharedMaterials[i];
                    if (!materialToCombines.ContainsKey(mat))
                        materialToCombines[mat] = new List<CombineInstance>();

                    CombineInstance ci = new CombineInstance
                    {
                        mesh = mf.sharedMesh,
                        transform = mf.transform.localToWorldMatrix,
                        subMeshIndex = i
                    };

                    materialToCombines[mat].Add(ci);
                }
            }
        }

        Mesh combinedMesh = new Mesh();
        combinedMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        List<CombineInstance> finalCombines = new List<CombineInstance>();
        foreach (var kv in materialToCombines)
        {
            Mesh subMesh = new Mesh();
            subMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            subMesh.CombineMeshes(kv.Value.ToArray(), true, true);
            CombineInstance ci = new CombineInstance
            {
                mesh = subMesh,
                transform = Matrix4x4.identity
            };
            finalCombines.Add(ci);
            materials.Add(kv.Key);
        }

        combinedMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        combinedMesh.CombineMeshes(finalCombines.ToArray(), false, false); // false = multiple submeshes

        GameObject combinedObject = new GameObject("Combined Mesh");
        MeshFilter meshFilter = combinedObject.AddComponent<MeshFilter>();
        meshFilter.mesh = combinedMesh;

        MeshRenderer meshRenderer = combinedObject.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterials = materials.ToArray();

        int index = 0;
        foreach (var kv in materialToCombines)
        {
            Material mat = kv.Key;
            List<CombineInstance> combineList = kv.Value;

            // Tạo mesh mới
            Mesh mesh = new Mesh();
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.CombineMeshes(combineList.ToArray(), true, true);

            // Tạo asset mới
            string path = $"Assets/CombinedMesh_{index}.asset";
            AssetDatabase.CreateAsset(mesh, path);
            Debug.Log($"Created mesh asset: {path}");

            index++;
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        foreach (var item in selection)
        {
            item.SetActive(false);
        }

        Debug.Log("Combined mesh created with " + materials.Count + " materials.");
    }
}
#endif