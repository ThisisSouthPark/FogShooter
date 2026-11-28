using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace FogDefense
{
    public static class FogDefenseBuilder
    {
        private const string Root = "Assets/FogDefenseFPS";
        private const string Scenes = Root + "/Scenes";
        private const string Data = Root + "/Data";
        private const string ArenaPath = Scenes + "/" + GameManager.ArenaName + ".unity";
        private const string ManagerPath = Scenes + "/FogDefenseGameManager.unity";
        private const string StarterArenaPath = Scenes + "/WorkshopArena.unity";
        private const string StarterManagerPath = Scenes + "/WorkshopManager.unity";
        private static readonly Color Fog = new(0.18f, 0.26f, 0.30f);

        [MenuItem("Tools/Fog Defense FPS/Set Up and Open GameManager")]
        public static void Setup()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            EnsureTextResources();
            foreach (string folder in new[] { "Scenes", "Data", "Materials", "Prefabs", "Textures" })
                if (!AssetDatabase.IsValidFolder($"{Root}/{folder}"))
                    AssetDatabase.CreateFolder(Root, folder);

            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(ArenaPath)) BuildArena();
            var baseline = AssetDatabase.LoadAssetAtPath<SessionData>(Data + "/Outpost Session.asset");
            var practicePistol = Asset<WeaponData>("Practice Pistol", asset =>
                EditorUtility.CopySerialized(baseline.weapons[0], asset));
            Asset<SessionData>("Practice Session", asset =>
            {
                EditorUtility.CopySerialized(baseline, asset);
                asset.weapons = (WeaponData[])baseline.weapons.Clone();
                asset.weapons[0] = practicePistol;
            });

            Asset<SessionData>("Fog Practice", asset => EditorUtility.CopySerialized(baseline, asset));
            Asset<SessionData>("Track Practice", asset => EditorUtility.CopySerialized(baseline, asset));
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(ManagerPath))
            {
                Scene manager = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                new GameObject("GameManager").AddComponent<GameManager>();
                if (!EditorSceneManager.SaveScene(manager, ManagerPath))
                    throw new IOException("Could not save the finished GameManager scene.");
            }
            BuildWorkshop();
            BuildFlareSample("Soft Halo", false);
            BuildFlareSample("Ring Halo", true);
            var scenePaths = new[] { ManagerPath, ArenaPath, StarterManagerPath, StarterArenaPath };
            var retiredPaths = new[] { "Fog", "Track", "Fps", "DamageVolume", "ScriptableObjects" }
                .Select(stage => $"{Scenes}/Tutorial{stage}.unity");
            var existing = EditorBuildSettings.scenes.Where(scene => !scenePaths.Contains(scene.path) && !retiredPaths.Contains(scene.path)
                && !scene.path.StartsWith("Assets/FogDefense/Generated/", StringComparison.Ordinal)
                && !scene.path.StartsWith(Root + "/Generated/", StringComparison.Ordinal)
                && !scene.path.EndsWith("/FogDefenseBootstrap.unity", StringComparison.Ordinal));
            EditorBuildSettings.scenes = scenePaths.Select(path => new EditorBuildSettingsScene(path, true))
                .Concat(existing).ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ManagerPath, OpenSceneMode.Single);
            EditorSceneManager.OpenScene(ArenaPath, OpenSceneMode.Additive);
        }

        [MenuItem("Tools/Fog Defense FPS/Open Workshop Starter")]
        private static void OpenWorkshop()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(StarterArenaPath))
                throw new InvalidOperationException("Run Set Up and Open GameManager first.");

            EditorSceneManager.OpenScene(StarterManagerPath, OpenSceneMode.Single);
            EditorSceneManager.OpenScene(StarterArenaPath, OpenSceneMode.Additive);
        }

        private static void BuildFlareSample(string name, bool ring)
        {
            string path = $"{Root}/Textures/{name}.asset";
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (!texture)
            {
                const int size = 128;
                texture = new Texture2D(size, size, TextureFormat.RGBA32, false, true)
                {
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear
                };
                var pixels = new Color[size * size];
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    var uv = new Vector2((x + 0.5f) / size, (y + 0.5f) / size);
                    float radius = (uv - Vector2.one * 0.5f).magnitude * 2;
                    float intensity = ring
                        ? 1 - Mathf.SmoothStep(0, 1, Mathf.Abs(radius - 0.55f) / 0.25f)
                        : Mathf.Pow(1 - Mathf.Clamp01(radius), 2);
                    pixels[y * size + x] = new Color(intensity, intensity, intensity, intensity);
                }
                texture.SetPixels(pixels);
                texture.Apply();
                AssetDatabase.CreateAsset(texture, path);
            }

            Asset<LensFlareDataSRP>(name + " Flare", asset =>
            {
                asset.elements = new[]
                {
                    new LensFlareDataElementSRP
                    {
                        flareType = SRPLensFlareType.Image,
                        blendMode = SRPLensFlareBlendMode.Additive,
                        lensFlareTexture = texture,
                        preserveAspectRatio = true,
                        uniformScale = 1
                    }
                };
            });
        }

        private static void BuildWorkshop()
        {
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(StarterManagerPath))
            {
                Scene manager = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                new GameObject("GameManager");
                if (!EditorSceneManager.SaveScene(manager, StarterManagerPath))
                    throw new IOException("Could not save the workshop manager.");
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(StarterArenaPath)) return;
            if (!AssetDatabase.CopyAsset(ArenaPath, StarterArenaPath))
                throw new IOException("Could not copy the arena layout for the workshop.");

            Scene arena = EditorSceneManager.OpenScene(StarterArenaPath, OpenSceneMode.Single);
            GameObject[] roots = arena.GetRootGameObjects();
            var runtime = roots.Select(root => root.GetComponent<FogDefenseGame>()).First(component => component);
            UnityEngine.Object.DestroyImmediate(runtime);
            new GameObject("Combat Feedback");
            Transform scenery = roots.First(root => root.name == "Outpost Environment").transform;
            Transform basin = scenery.Find("Basin");
            basin.localPosition = new Vector3(0, -0.55f, 24);
            basin.localScale = new Vector3(156, 1, 48);
            RenderSettings.fog = false;
            if (!EditorSceneManager.SaveScene(arena, StarterArenaPath))
                throw new IOException("Could not save the workshop arena.");
        }

        [MenuItem("Tools/Fog Defense FPS/Export Unity Package")]
        private static void ExportPackage()
        {
            string path = EditorUtility.SaveFilePanel("Export FogDefenseFPS", "", "FogDefenseFPS", "unitypackage");
            if (string.IsNullOrEmpty(path)) return;
            AssetDatabase.SaveAssets();
            AssetDatabase.ExportPackage(Root, path, ExportPackageOptions.Recurse);
        }

        private static void EnsureTextResources()
        {
            if (AssetDatabase.FindAssets("TMP Settings t:TMP_Settings").Length != 0) return;
            var package = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.ugui");
            if (package == null) throw new InvalidOperationException("Unity UI package is required.");
            string essentials = Path.Combine(package.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
            AssetDatabase.ImportPackage(essentials, false);
        }

        private static T Asset<T>(string name, Action<T> initialize) where T : ScriptableObject
        {
            string path = $"{Data}/{name}.asset";
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing) return existing;
            T asset = ScriptableObject.CreateInstance<T>();
            initialize(asset);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static Material Surface(string name, Color color, float metallic = 0)
        {
            string path = $"{Root}/Materials/{name}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing) return existing;
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", 0.33f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static GameObject Part(Transform parent, string name, PrimitiveType primitive, Material material,
            Vector3 position, Vector3 scale)
        {
            GameObject part = GameObject.CreatePrimitive(primitive);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = material;
            UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());
            return part;
        }

        private static GameObject Prefab(GameObject root)
        {
            string path = $"{Root}/Prefabs/{root.name}.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!prefab) prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            if (!prefab) throw new IOException($"Could not save {path}.");
            return prefab;
        }

        private static WeaponData Weapon(string label, int magazine, float damage, float interval, float reload,
            float equip, float spread, float blast, bool automatic, Material steel, Material accent)
        {
            var root = new GameObject(label + " Model");
            root.transform.localPosition = new Vector3(0.24f, -0.22f, 0.45f);
            float length = blast > 0 ? 0.88f : automatic ? 0.65f : 0.30f;
            float width = blast > 0 ? 0.16f : 0.10f;
            Part(root.transform, "Receiver", PrimitiveType.Cube, steel, Vector3.forward * length * 0.25f,
                new Vector3(width, width, length * 0.56f));
            var barrel = Part(root.transform, "Barrel", PrimitiveType.Cylinder, steel, Vector3.forward * length * 0.62f,
                new Vector3(width * 0.78f, length * 0.34f, width * 0.78f));
            barrel.transform.localRotation = Quaternion.Euler(90, 0, 0);
            Part(root.transform, "Grip", PrimitiveType.Cube, accent, new Vector3(0, -0.08f, 0.035f),
                new Vector3(width * 0.72f, 0.14f, 0.079f)).transform.localRotation = Quaternion.Euler(-18, 0, 0);
            Part(root.transform, "Front Sight", PrimitiveType.Cube, accent, new Vector3(0, width * 0.55f, length * 0.77f),
                new Vector3(0.023f, 0.025f, 0.045f));
            if (automatic)
                Part(root.transform, "Magazine", PrimitiveType.Cube, steel, new Vector3(0, -0.09f, 0.21f),
                    new Vector3(0.065f, 0.13f, 0.07f));
            if (blast > 0)
                Part(root.transform, "Muzzle Collar", PrimitiveType.Cylinder, accent, Vector3.forward * 0.77f,
                    new Vector3(0.20f, 0.04f, 0.20f)).transform.localRotation = Quaternion.Euler(90, 0, 0);

            GameObject model = Prefab(root);
            return Asset<WeaponData>(label, asset =>
            {
                asset.label = label;
                asset.viewModel = model;
                asset.magazine = magazine;
                asset.damage = damage;
                asset.shotInterval = interval;
                asset.reloadSeconds = reload;
                asset.equipSeconds = equip;
                asset.spread = spread;
                asset.blastRadius = blast;
                asset.automatic = automatic;
            });
        }

        private static ThreatData Threat(string name, float radius, float hp, float speed, int damage,
            PrimitiveType primitive, Material shell, Material core)
        {
            var root = new GameObject(name + " Model");
            Part(root.transform, "Hull", primitive, shell, Vector3.zero, Vector3.one * radius * 1.35f);
            Part(root.transform, "Core", PrimitiveType.Sphere, core, Vector3.zero, Vector3.one * radius * 1.7f);
            for (int i = 0; i < 4; i++)
            {
                Quaternion turn = Quaternion.Euler(0, 90 * i, 0);
                Part(root.transform, $"Fin {i + 1}", PrimitiveType.Cube, shell, turn * Vector3.forward * radius * 0.72f,
                    new Vector3(radius * 0.24f, radius * 0.49f, radius * 0.49f)).transform.localRotation = turn;
            }

            GameObject prefab = Prefab(root);
            return Asset<ThreatData>(name, asset =>
            {
                asset.prefab = prefab;
                asset.hitRadius = radius;
                asset.health = hp;
                asset.speed = speed;
                asset.impactDamage = damage;
            });
        }

        private static TextMeshProUGUI Text(Canvas canvas, string name, Vector2 anchor, Vector2 offset,
            Vector2 size, float fontSize, TextAlignmentOptions alignment)
        {
            var text = new GameObject(name, typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            text.transform.SetParent(canvas.transform, false);
            text.rectTransform.anchorMin = text.rectTransform.anchorMax = anchor;
            text.rectTransform.pivot = anchor;
            text.rectTransform.anchoredPosition = offset;
            text.rectTransform.sizeDelta = size;
            text.fontSize = fontSize;
            text.color = new Color(0.87f, 0.96f, 1f);
            text.alignment = alignment;
            text.raycastTarget = false;
            return text;
        }

        private static void BuildArena()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var steel = Surface("Gunmetal", new Color(0.14f, 0.18f, 0.2f), 0.48f);
            var amber = Surface("Amber", new Color(1f, 0.40f, 0.09f));
            var jade = Surface("Jade", new Color(0.16f, 0.76f, 0.66f));
            var stone = Surface("Concrete", new Color(0.26f, 0.33f, 0.34f));
            var ground = Surface("Basalt", new Color(0.13f, 0.19f, 0.21f));

            var pistol = Weapon("Pistol", 9, 38, 0.24f, 0.95f, 0, 0.004f, 0, false, steel, amber);
            var rifle = Weapon("Rifle", 26, 16, 0.095f, 1.5f, 0.35f, 0.009f, 0, true, steel, jade);
            var bazooka = Weapon("Bazooka", 1, 120, 0.5f, 3.4f, 0.6f, 0, 6.5f, false, steel, amber);
            var scout = Threat("Scout", 0.68f, 34, 7.4f, 9, PrimitiveType.Cube, steel, jade);
            var heavy = Threat("Heavy", 1.12f, 104, 5.6f, 20, PrimitiveType.Capsule, stone, amber);
            var dart = Threat("Dart", 0.51f, 27, 11.4f, 12, PrimitiveType.Sphere, steel, amber);

            var session = Asset<SessionData>("Outpost Session", asset =>
            {
                asset.fogColor = Fog;
                asset.weapons = new[] { pistol, rifle, bazooka };
                asset.waves = new[]
                {
                    new SessionData.Wave { threats = new[] { scout }, count = 8, interval = 1.6f },
                    new SessionData.Wave { threats = new[] { scout, heavy, dart }, count = 13, interval = 1.12f },
                    new SessionData.Wave { threats = new[] { dart, heavy, scout, dart }, count = 18, interval = 0.85f },
                    new SessionData.Wave { threats = new[] { heavy, dart, scout, heavy, dart }, count = 24, interval = 0.66f }
                };
            });

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = session.fogColor;
            RenderSettings.fogStartDistance = session.initialVisibility * 0.22f;
            RenderSettings.fogEndDistance = session.initialVisibility * 0.86f;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.49f, 0.60f, 0.66f);

            var sun = new GameObject("Overcast Key").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.45f;
            sun.color = new Color(0.76f, 0.87f, 1f);
            sun.transform.rotation = Quaternion.Euler(42, -27, 0);
            sun.shadows = LightShadows.Soft;

            Transform scenery = new GameObject("Outpost Environment").transform;
            Part(scenery, "Basin", PrimitiveType.Cube, ground, new Vector3(0, -0.55f, 25), new Vector3(156, 1, 155)).layer = 29;
            Part(scenery, "Defense Platform", PrimitiveType.Cylinder, stone, new Vector3(0, 0.05f, 0), new Vector3(8, 0.1f, 8));
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 8; i++)
                {
                    float z = 5 + 5.2f * i;
                    float x = side * (5 + 1.8f * i);
                    float height = 1.5f + 0.48f * (i % 4);
                    Part(scenery, "Concrete Pillar", PrimitiveType.Cube, stone,
                        new Vector3(x, height / 2, z), new Vector3(1.3f, height, 1.35f));
                    Part(scenery, "Marker", PrimitiveType.Cube, amber,
                        new Vector3(x, height + 0.13f, z), new Vector3(0.65f, 0.26f, 0.65f));
                }
            }

            var profile = Asset<VolumeProfile>("Outpost Volume", asset =>
            {
                var grading = asset.Add<ColorAdjustments>(true);
                grading.contrast.value = 12;
                grading.saturation.value = -16;

            });
            foreach (VolumeComponent component in profile.components)
                if (!AssetDatabase.Contains(component)) AssetDatabase.AddObjectToAsset(component, profile);
            EditorUtility.SetDirty(profile);
            var volume = new GameObject("Environment Volume").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;

            var camera = new GameObject("World Camera", typeof(AudioListener)).AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0, 1.65f, 0);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = session.fogColor;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 115;
            camera.fieldOfView = 70;
            camera.cullingMask = (1 << 0) | (1 << 29);
            var baseCamera = camera.GetUniversalAdditionalCameraData();
            baseCamera.renderPostProcessing = true;
            var view = new GameObject("Weapon Camera").AddComponent<Camera>();
            view.transform.SetParent(camera.transform, false);
            view.nearClipPlane = 0.025f;
            view.farClipPlane = 4;
            view.fieldOfView = 63;
            view.cullingMask = 1 << FogDefenseGame.WeaponLayer;
            var overlay = view.GetUniversalAdditionalCameraData();
            overlay.renderType = CameraRenderType.Overlay;
            baseCamera.cameraStack.Add(view);

            var canvas = new GameObject("HUD").AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            var game = new GameObject("Fog Defense Session").AddComponent<FogDefenseGame>();
            game.data = session;
            game.worldCamera = camera;
            game.status = Text(canvas, "Status", new Vector2(0, 1), new Vector2(24, -20),
                new Vector2(760, 110), 21, TextAlignmentOptions.TopLeft);
            game.center = Text(canvas, "Reticle and Session Message", new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(600, 130), 28, TextAlignmentOptions.Center);
            game.center.text = "+";
            if (!EditorSceneManager.SaveScene(scene, ArenaPath))
                throw new IOException("Could not save Fog Defense Arena.");
        }
    }
}











