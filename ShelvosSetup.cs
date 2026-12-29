// Menu: Shelvos > Build Lobby. Works with the URP and Built-in render pipelines.
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class ShelvosSetup
{
    static string root;
    static bool urp;

    [MenuItem("Shelvos/Build Lobby")]
    static void Build()
    {
        var found = AssetDatabase.FindAssets("ShelvosLobby t:Model");
        if (found.Length == 0) { Debug.LogError("ShelvosLobby.fbx not found. Drag the whole Shelvos folder into Assets."); return; }
        string lobbyPath = AssetDatabase.GUIDToAssetPath(found[0]);
        root = Path.GetDirectoryName(Path.GetDirectoryName(lobbyPath)).Replace('\\', '/');
        urp = GraphicsSettings.currentRenderPipeline != null;

        SetNormalMap("floor_n");
        SetNormalMap("block_n");
        SetNormalMap("fur_n");
        if (!AssetDatabase.IsValidFolder(root + "/Materials"))
            AssetDatabase.CreateFolder(root, "Materials");

        // Lobby
        var old = GameObject.Find("ShelvosLobby");
        if (old != null) Undo.DestroyObjectImmediate(old);
        var lobby = Spawn(lobbyPath, "ShelvosLobby");

        foreach (var r in lobby.GetComponentsInChildren<MeshRenderer>())
            if (r.name.StartsWith("Solid_") && r.GetComponent<MeshCollider>() == null)
                r.gameObject.AddComponent<MeshCollider>();

        foreach (var t in lobby.GetComponentsInChildren<Transform>())
        {
            if (!t.name.StartsWith("LIGHT_")) continue;
            var light = t.gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(0.62f, 0.28f, 1f);
            float power = t.name.Contains("Lamp") ? 220f : t.name.Contains("Sign") ? 70f : t.name.Contains("Wall") ? 45f : 30f;
            light.intensity = power * (urp ? 0.12f : 0.01f);
            light.range = t.name.Contains("Lamp") ? 13f : 7f;
            light.shadows = LightShadows.None;
            light.renderMode = LightRenderMode.ForcePixel;
        }

        // Player model
        var monkeyPath = root + "/Models/ShelvosMonkey.fbx";
        var oldMonkey = GameObject.Find("ShelvosMonkey");
        if (oldMonkey != null) Undo.DestroyObjectImmediate(oldMonkey);
        var monkey = Spawn(monkeyPath, "ShelvosMonkey");
        monkey.transform.position = new Vector3(0f, 0f, -4f);
        PrefabUtility.SaveAsPrefabAsset(monkey, root + "/ShelvosMonkey.prefab");

        // Mood: dim purple ambient light and a little haze
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.16f, 0.11f, 0.24f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.05f, 0.02f, 0.1f);
        RenderSettings.fogDensity = 0.025f;
        QualitySettings.pixelLightCount = 8;

        foreach (var go in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (var l in go.GetComponentsInChildren<Light>())
                if (l.type == LightType.Directional)
                {
                    Undo.RecordObject(l, "Turn off sun");
                    l.enabled = false;
                }

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Shelvos lobby built. The sun (Directional Light) is turned off." +
                  (urp ? " In your URP Asset, set Additional Lights > Per Object Limit to 8." : ""));
    }

    static GameObject Spawn(string path, string name)
    {
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        go.name = name;
        Undo.RegisterCreatedObjectUndo(go, "Build " + name);
        foreach (var r in go.GetComponentsInChildren<Renderer>())
        {
            var mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
                if (mats[i] != null) mats[i] = GetMaterial(mats[i].name);
            r.sharedMaterials = mats;
        }
        return go;
    }

    static Texture2D Tex(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Texture2D>(root + "/Textures/" + name + ".png");
    }

    static void SetNormalMap(string name)
    {
        var importer = AssetImporter.GetAtPath(root + "/Textures/" + name + ".png") as TextureImporter;
        if (importer != null && importer.textureType != TextureImporterType.NormalMap)
        {
            importer.textureType = TextureImporterType.NormalMap;
            importer.SaveAndReimport();
        }
    }

    static Material GetMaterial(string name)
    {
        string path = root + "/Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;

        m = new Material(Shader.Find(urp ? "Universal Render Pipeline/Lit" : "Standard"));
        float smooth = 0.3f, metal = 0f;
        switch (name)
        {
            case "floor": smooth = 0.65f; break;
            case "sheet": case "steel": smooth = 0.5f; metal = 0.5f; break;
            case "blue": case "orange": case "dark": smooth = 0.45f; metal = 0.35f; break;
            case "fur": case "belly": smooth = 0.05f; break;
            case "eye": smooth = 0.9f; break;
        }
        m.SetFloat(urp ? "_Smoothness" : "_Glossiness", smooth);
        m.SetFloat("_Metallic", metal);

        if (name == "neon" || name == "lamp")
        {
            var glow = name == "neon" ? new Color(0.6f, 0.15f, 1f) : new Color(0.75f, 0.45f, 1f);
            m.SetColor(urp ? "_BaseColor" : "_Color", glow);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", glow * 2.5f);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
        }
        else
        {
            m.SetTexture(urp ? "_BaseMap" : "_MainTex", Tex(name));
            var normal = Tex(name + "_n");
            if (normal != null)
            {
                m.SetTexture("_BumpMap", normal);
                m.EnableKeyword("_NORMALMAP");
            }
        }
        AssetDatabase.CreateAsset(m, path);
        return m;
    }
}
