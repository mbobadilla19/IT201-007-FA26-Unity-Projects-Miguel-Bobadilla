using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class VillageTextureRepair
{
    private const string PackRoot = "Assets/_ThirdParty/HorrorVillagePack";

    [MenuItem("Tools/Watched/Fix Village Textures")]
    private static void Repair()
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null || !AssetDatabase.IsValidFolder(PackRoot))
        {
            Debug.LogError("Village texture repair could not find the pack folder or URP/Lit shader.");
            return;
        }

        var textures = AssetDatabase.FindAssets("t:Texture2D", new[] { PackRoot })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(path => path.Contains("/textures/"))
            .GroupBy(Path.GetFileNameWithoutExtension, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.ToArray(), StringComparer.OrdinalIgnoreCase);
        var models = AssetDatabase.FindAssets("t:Model", new[] { PackRoot })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(path => path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
            .ToArray();
        var changedMaterials = new HashSet<string>();
        var unmatched = new HashSet<string>();
        int changedModels = 0;

        try
        {
            for (int index = 0; index < models.Length; index++)
            {
                string modelPath = models[index];
                EditorUtility.DisplayProgressBar("Connecting village textures",
                    Path.GetFileName(modelPath), (float)index / models.Length);
                var importer = AssetImporter.GetAtPath(modelPath) as ModelImporter;
                if (importer == null)
                    continue;

                // Include both embedded materials and materials already extracted by the user.
                var sources = AssetDatabase.LoadAllAssetsAtPath(modelPath)
                    .OfType<Material>().ToDictionary(material => material.name, material => material);
                foreach (var remap in importer.GetExternalObjectMap())
                {
                    if (remap.Key.type == typeof(Material) && remap.Value is Material material)
                        sources[remap.Key.name] = material;
                }

                bool modelChanged = false;
                foreach (var source in sources)
                {
                    if (HasBaseTexture(source.Value))
                        continue;

                    string texturePath = FindTexture(source.Key, modelPath, textures);
                    if (texturePath == null)
                    {
                        unmatched.Add(source.Key);
                        continue;
                    }

                    string materialPath = AssetDatabase.GetAssetPath(source.Value);
                    Material target = source.Value;
                    if (!materialPath.EndsWith(".mat", StringComparison.OrdinalIgnoreCase))
                    {
                        materialPath = Path.ChangeExtension(texturePath, ".mat").Replace('\\', '/');
                        target = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                        if (target == null)
                        {
                            target = new Material(source.Value) { name = source.Key };
                            target.shader = shader;
                            AssetDatabase.CreateAsset(target, materialPath);
                        }
                    }

                    if (!HasBaseTexture(target))
                    {
                        Undo.RecordObject(target, "Connect village texture");
                        if (!target.HasProperty("_BaseMap"))
                            target.shader = shader;
                        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
                        target.SetTexture("_BaseMap", texture);
                        if (target.HasProperty("_MainTex"))
                            target.SetTexture("_MainTex", texture);
                        EditorUtility.SetDirty(target);
                        changedMaterials.Add(materialPath);
                    }

                    var identifier = new AssetImporter.SourceAssetIdentifier(typeof(Material), source.Key);
                    if (source.Value != target)
                    {
                        importer.AddRemap(identifier, target);
                        modelChanged = true;
                    }
                }

                if (modelChanged)
                {
                    importer.SaveAndReimport();
                    changedModels++;
                }
            }
            AssetDatabase.SaveAssets();
            string message = "Village textures connected. Updated " + changedMaterials.Count +
                " materials and " + changedModels + " models. Unmatched material names: " + unmatched.Count + ".";
            Debug.Log(message);
            if (unmatched.Count > 0)
                Debug.LogWarning("No unique matching texture found for: " +
                    string.Join(", ", unmatched.OrderBy(name => name)));
            EditorUtility.DisplayDialog("Village texture repair", message, "OK");
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    private static bool HasBaseTexture(Material material)
    {
        return (material.HasProperty("_BaseMap") && material.GetTexture("_BaseMap") != null) ||
            (material.HasProperty("_MainTex") && material.GetTexture("_MainTex") != null);
    }

    private static string FindTexture(string name, string modelPath,
        Dictionary<string, string[]> textures)
    {
        if (!textures.TryGetValue(name, out var candidates))
            return null;
        string localFolder = Path.GetDirectoryName(modelPath).Replace('\\', '/') + "/textures/";
        var localMatches = candidates.Where(path => path.StartsWith(localFolder, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (localMatches.Length == 1)
            return localMatches[0];
        return candidates.Length == 1 ? candidates[0] : null;
    }
}