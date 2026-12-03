using UnityEditor;
using UnityEngine;

namespace Omnilatent.Utils.EditorNS
{
    /// <summary>
    /// Project-side DebugTools assets, so a project customizes them without editing this package.
    /// The config is created automatically in <see cref="ResourcesFolder"/> whenever the project has none.
    /// Prefab variants are only created on demand, from the Tools menu.
    /// </summary>
    [InitializeOnLoad]
    public static class DebugMenuProjectSetup
    {
        public const string ResourcesFolder = "Assets/Omnilatent/Extra/Resources";
        public const string PrefabFolder = ResourcesFolder + "/DebugMenu";

        // GUIDs of the package's base prefabs, so this works wherever the package is installed.
        const string MenuPrefabGuid = "b84b92fbf65ab01f88beca6682003044";
        const string WindowPrefabGuid = "19a501d83d9000d30b7a59ac19259d17";

        static DebugMenuProjectSetup()
        {
            if (Application.isBatchMode) return;
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                if (AssetDatabase.FindAssets("t:" + nameof(OmniDebugConfig)).Length > 0) return;
                CreateConfig();
                AssetDatabase.SaveAssets();
            };
        }

        /// <summary>The project's config; creates it in <see cref="ResourcesFolder"/> when the project has none.</summary>
        public static OmniDebugConfig CreateConfig()
        {
            var existing = AssetDatabase.FindAssets("t:" + nameof(OmniDebugConfig));
            if (existing.Length > 0) return AssetDatabase.LoadAssetAtPath<OmniDebugConfig>(AssetDatabase.GUIDToAssetPath(existing[0]));

            CreateFolder(ResourcesFolder);
            var config = ScriptableObject.CreateInstance<OmniDebugConfig>();
            AssetDatabase.CreateAsset(config, ResourcesFolder + "/" + OmniDebugConfig.ResourcePath + ".asset");
            Debug.Log($"[DebugMenu] Created {AssetDatabase.GetAssetPath(config)}.", config);
            return config;
        }

        [MenuItem("Tools/Omnilatent/Debug Menu/Create Prefab Variants")]
        public static void CreatePrefabVariants()
        {
            var baseMenu = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(MenuPrefabGuid));
            var baseWindow = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(WindowPrefabGuid));
            if (baseMenu == null || baseWindow == null)
            {
                Debug.LogWarning("[DebugMenu] Base prefabs not found; variants not created.");
                return;
            }

            CreateFolder(PrefabFolder);

            string windowPath = PrefabFolder + "/DebugMenuWindow Variant.prefab";
            var windowVariant = AssetDatabase.LoadAssetAtPath<GameObject>(windowPath);
            if (windowVariant == null) windowVariant = SaveVariant(baseWindow, windowPath, null);

            string menuPath = PrefabFolder + "/OmniDebugMenu Variant.prefab";
            var menuVariant = AssetDatabase.LoadAssetAtPath<GameObject>(menuPath);
            if (menuVariant == null) menuVariant = SaveVariant(baseMenu, menuPath, windowVariant);
            else RelinkWindowIfMissing(menuPath, windowVariant);

            // Use the variant unless the config already names another menu.
            var config = CreateConfig();
            if (config.debugMenu.menuPrefab == null)
            {
                config.debugMenu.menuPrefab = menuVariant.GetComponent<DebugMenu>();
                UnityEditor.EditorUtility.SetDirty(config);
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[DebugMenu] Prefab variants ready in {PrefabFolder}. Customize them there, not in the package.", menuVariant);
            Selection.activeObject = menuVariant;
        }

        // Saving an instance of a prefab as a new asset makes a variant of it.
        static GameObject SaveVariant(GameObject basePrefab, string path, GameObject windowVariant)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab);
            try
            {
                // The menu variant creates the project's window variant, so restyling the window variant shows up.
                if (windowVariant != null && instance.TryGetComponent(out DebugMenu menu))
                {
                    var so = new SerializedObject(menu);
                    so.FindProperty("windowPrefab").objectReferenceValue = windowVariant.GetComponent<DebugMenuWindow>();
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                return PrefabUtility.SaveAsPrefabAsset(instance, path);
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }

        // The window variant may have been deleted and recreated, leaving the menu variant pointing at nothing.
        static void RelinkWindowIfMissing(string menuPath, GameObject windowVariant)
        {
            var root = PrefabUtility.LoadPrefabContents(menuPath);
            try
            {
                if (!root.TryGetComponent(out DebugMenu menu)) return;
                var property = new SerializedObject(menu).FindProperty("windowPrefab");
                if (property.objectReferenceValue != null) return;

                property.objectReferenceValue = windowVariant.GetComponent<DebugMenuWindow>();
                property.serializedObject.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, menuPath);
                Debug.Log($"[DebugMenu] Relinked the window of {menuPath}.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        static void CreateFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash = path.LastIndexOf('/');
            CreateFolder(path.Substring(0, slash));
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
        }
    }
}
