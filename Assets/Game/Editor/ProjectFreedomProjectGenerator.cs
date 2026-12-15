using System.Collections.Generic;
using System.IO;
using ProjectFreedom.AI;
using ProjectFreedom.CameraSystem;
using ProjectFreedom.Combat;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using ProjectFreedom.Missions;
using ProjectFreedom.Player;
using ProjectFreedom.Racing;
using ProjectFreedom.UI;
using ProjectFreedom.Vehicles;
using ProjectFreedom.World;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace ProjectFreedom.Editor
{
    public static class ProjectFreedomProjectGenerator
    {
        private const string MaterialsDir = "Assets/Game/Art/Materials";
        private const string PrefabsDir = "Assets/Game/Prefabs";
        private const string ScenesDir = "Assets/Game/Scenes";
        private const string DataDir = "Assets/Game/Data";

        [MenuItem("Tools/Project Freedom/Validate & Generate All Content")]
        public static void GenerateAllMenu()
        {
            GenerateAllInternal();
            Debug.Log("[ProjectFreedomGenerator] All scenes, prefabs, materials, URP assets, and build settings generated successfully.");
        }

        public static void GenerateAllFromBatchmode()
        {
            GenerateAllInternal();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(0);
            }
        }

        private static void GenerateAllInternal()
        {
            EnsureDirectories();
            ConfigureProjectAndPlayerSettings();
            ConfigureUrpAndQualityPresets();

            var mats = CreateMaterials();
            var playerPrefab = CreatePlayerPrefab(mats);
            var botPrefab = CreateBotPrefab(mats);
            var targetPrefab = CreateTargetPrefab(mats);
            var sedanPrefab = CreateVehiclePrefab("HorizonSedan", VehicleArchetype.Sedan, new Color(0.16f, 0.48f, 0.88f), mats);
            var sportsPrefab = CreateVehiclePrefab("VortexSports", VehicleArchetype.SportsCoupe, new Color(0.84f, 0.18f, 0.22f), mats);
            var buggyPrefab = CreateVehiclePrefab("DuneBuggy", VehicleArchetype.OffroadBuggy, new Color(0.94f, 0.62f, 0.12f), mats);

            CreateBootstrapScene();
            CreateMainMenuScene(sportsPrefab);
            CreateOpenWorldScene(mats, playerPrefab, sedanPrefab, sportsPrefab, buggyPrefab, targetPrefab);
            CreateRacingArenaScene(mats, sedanPrefab);
            CreateCombatArenaScene(mats, playerPrefab, botPrefab, targetPrefab);
            CreateGarageScene(mats, sedanPrefab, playerPrefab);

            RegisterScenesInBuildSettings();
            AssetDatabase.SaveAssets();
        }

        private static void EnsureDirectories()
        {
            string[] dirs =
            {
                MaterialsDir,
                DataDir,
                ScenesDir,
                $"{PrefabsDir}/Characters",
                $"{PrefabsDir}/Vehicles",
                $"{PrefabsDir}/AI",
                $"{PrefabsDir}/Missions"
            };
            foreach (var d in dirs)
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
        }

        private static void ConfigureProjectAndPlayerSettings()
        {
            EditorSettings.serializationMode = SerializationMode.ForceText;
            PlayerSettings.companyName = "ProjectFreedomStudio";
            PlayerSettings.productName = "Project Freedom";
            PlayerSettings.bundleVersion = "0.13.0";
            PlayerSettings.Android.bundleVersionCode = 6;
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, "com.projectfreedom.game");
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.projectfreedom.game");
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS, "com.projectfreedom.game");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.iOS.targetOSVersionString = "14.0";

            // Ensure Tag "Player" exists
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var tagsProp = tagManager.FindProperty("tags");
            bool hasPlayerTag = false;
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == "Player") { hasPlayerTag = true; break; }
            }
            if (!hasPlayerTag)
            {
                tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
                tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = "Player";
            }
            tagManager.ApplyModifiedProperties();
        }

        private static void ConfigureUrpAndQualityPresets()
        {
            var renderer = EnsureRendererData();
            var low = CreateUrpAsset("URP_Low", renderer, 0.7f, false, 25f, 1);
            var med = CreateUrpAsset("URP_Medium", renderer, 0.85f, true, 55f, 2);
            var high = CreateUrpAsset("URP_High", renderer, 1.0f, true, 90f, 4);
            GraphicsSettings.defaultRenderPipeline = med;

            int count = QualitySettings.names.Length;
            for (int i = 0; i < count; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = i == 0 ? low : (i == 1 ? med : high);
            }
            QualitySettings.SetQualityLevel(0, true);
        }

        private static ScriptableRendererData EnsureRendererData()
        {
            string rendererPath = $"{DataDir}/URP_Renderer.asset";
            var existing = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (existing != null) return existing;

            var temp = UniversalRenderPipelineAsset.Create();
            var data = temp.LoadBuiltinRendererData(RendererType.UniversalRenderer);
            if (File.Exists("Assets/UniversalRenderer.asset"))
            {
                AssetDatabase.MoveAsset("Assets/UniversalRenderer.asset", rendererPath);
            }
            else if (data != null && string.IsNullOrEmpty(AssetDatabase.GetAssetPath(data)))
            {
                AssetDatabase.CreateAsset(data, rendererPath);
            }
            Object.DestroyImmediate(temp);
            AssetDatabase.SaveAssets();
            return AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(rendererPath);
        }

        private static UniversalRenderPipelineAsset CreateUrpAsset(string name, ScriptableRendererData renderer, float renderScale, bool shadows, float shadowDist, int msaa)
        {
            string path = $"{DataDir}/{name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            if (existing != null && existing.rendererDataList.Length > 0 && existing.rendererDataList[0] == null)
            {
                AssetDatabase.DeleteAsset(path);
                existing = null;
            }
            if (existing == null)
            {
                existing = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(existing, path);
            }
            existing.renderScale = renderScale;
            existing.shadowDistance = shadows ? shadowDist : 0f;
            existing.msaaSampleCount = msaa;
            EditorUtility.SetDirty(existing);
            return existing;
        }

        private static Dictionary<string, Material> CreateMaterials()
        {
            var dict = new Dictionary<string, Material>();
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            Material Make(string key, Color color, float smoothness = 0.25f)
            {
                string path = $"{MaterialsDir}/{key}.mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null)
                {
                    mat = new Material(shader);
                    AssetDatabase.CreateAsset(mat, path);
                }
                mat.color = color;
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
                if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
                EditorUtility.SetDirty(mat);
                dict[key] = mat;
                return mat;
            }

            Make("Ground", new Color(0.26f, 0.32f, 0.24f), 0.1f);
            Make("Road", new Color(0.18f, 0.20f, 0.23f), 0.2f);
            Make("Urban", new Color(0.48f, 0.54f, 0.62f), 0.35f);
            Make("Industrial", new Color(0.45f, 0.38f, 0.32f), 0.3f);
            Make("Countryside", new Color(0.24f, 0.46f, 0.22f), 0.15f);
            Make("Desert", new Color(0.76f, 0.56f, 0.34f), 0.15f);
            Make("Hub", new Color(0.28f, 0.42f, 0.55f), 0.3f);
            Make("PlayerBody", new Color(0.18f, 0.46f, 0.82f), 0.35f);
            Make("PlayerAccent", new Color(0.95f, 0.65f, 0.15f), 0.5f);
            Make("Bot", new Color(0.78f, 0.22f, 0.22f), 0.45f);
            Make("Wheel", new Color(0.10f, 0.10f, 0.12f), 0.25f);
            Make("Beacon", new Color(0.20f, 0.88f, 0.95f), 0.6f);
            Make("Shard", new Color(0.98f, 0.82f, 0.20f), 0.7f);
            Make("Target", new Color(0.95f, 0.35f, 0.18f), 0.3f);
            return dict;
        }

        private static GameObject CreatePlayerPrefab(Dictionary<string, Material> mats)
        {
            string path = $"{PrefabsDir}/Characters/Player.prefab";
            var root = new GameObject("Player");
            root.tag = "Player";
            var cc = root.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);

            var visual = new GameObject("VisualRoot");
            visual.transform.SetParent(root.transform, false);

            var torso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            torso.name = "Torso";
            Object.DestroyImmediate(torso.GetComponent<Collider>());
            torso.transform.SetParent(visual.transform, false);
            torso.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            torso.transform.localScale = new Vector3(0.48f, 0.62f, 0.28f);
            torso.GetComponent<Renderer>().sharedMaterial = mats["PlayerBody"];

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            Object.DestroyImmediate(head.GetComponent<Collider>());
            head.transform.SetParent(visual.transform, false);
            head.transform.localPosition = new Vector3(0f, 1.56f, 0f);
            head.transform.localScale = new Vector3(0.32f, 0.34f, 0.32f);
            head.GetComponent<Renderer>().sharedMaterial = mats["PlayerAccent"];

            var visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visor.name = "Visor";
            Object.DestroyImmediate(visor.GetComponent<Collider>());
            visor.transform.SetParent(head.transform, false);
            visor.transform.localPosition = new Vector3(0f, 0.08f, 0.42f);
            visor.transform.localScale = new Vector3(0.68f, 0.24f, 0.32f);
            visor.GetComponent<Renderer>().sharedMaterial = mats["Beacon"];

            var pack = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pack.name = "BackpackCore";
            Object.DestroyImmediate(pack.GetComponent<Collider>());
            pack.transform.SetParent(visual.transform, false);
            pack.transform.localPosition = new Vector3(0f, 1.12f, -0.22f);
            pack.transform.localScale = new Vector3(0.32f, 0.42f, 0.16f);
            pack.GetComponent<Renderer>().sharedMaterial = mats["PlayerAccent"];

            GameObject MakeLimb(string name, Vector3 pos, Vector3 scale, Material m)
            {
                var pivot = new GameObject(name);
                pivot.transform.SetParent(visual.transform, false);
                pivot.transform.localPosition = pos;
                var mesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(mesh.GetComponent<Collider>());
                mesh.transform.SetParent(pivot.transform, false);
                mesh.transform.localPosition = new Vector3(0f, -scale.y * 0.5f, 0f);
                mesh.transform.localScale = scale;
                mesh.GetComponent<Renderer>().sharedMaterial = m;
                return pivot;
            }

            var lLeg = MakeLimb("LeftLeg", new Vector3(-0.14f, 0.72f, 0f), new Vector3(0.16f, 0.68f, 0.16f), mats["PlayerBody"]);
            var rLeg = MakeLimb("RightLeg", new Vector3(0.14f, 0.72f, 0f), new Vector3(0.16f, 0.68f, 0.16f), mats["PlayerBody"]);
            var lArm = MakeLimb("LeftArm", new Vector3(-0.34f, 1.30f, 0f), new Vector3(0.14f, 0.54f, 0.14f), mats["PlayerAccent"]);
            var rArm = MakeLimb("RightArm", new Vector3(0.34f, 1.30f, 0f), new Vector3(0.14f, 0.54f, 0.14f), mats["PlayerAccent"]);

            var muzzle = new GameObject("MuzzlePoint");
            muzzle.transform.SetParent(rArm.transform, false);
            muzzle.transform.localPosition = new Vector3(0f, -0.5f, 0.38f);

            var blaster = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blaster.name = "BlasterProp";
            Object.DestroyImmediate(blaster.GetComponent<Collider>());
            blaster.transform.SetParent(rArm.transform, false);
            blaster.transform.localPosition = new Vector3(0f, -0.50f, 0.18f);
            blaster.transform.localScale = new Vector3(0.10f, 0.14f, 0.36f);
            blaster.GetComponent<Renderer>().sharedMaterial = mats["Wheel"];

            var pc = root.AddComponent<PlayerController>();
            SetSerializedField(pc, "visualRoot", visual.transform);
            SetSerializedField(pc, "leftLeg", lLeg.transform);
            SetSerializedField(pc, "rightLeg", rLeg.transform);
            SetSerializedField(pc, "leftArm", lArm.transform);
            SetSerializedField(pc, "rightArm", rArm.transform);
            SetSerializedField(pc, "bodyRenderer", torso.GetComponent<Renderer>());
            SetSerializedField(pc, "accentRenderer", head.GetComponent<Renderer>());

            var combat = root.AddComponent<CombatActor>();
            SetSerializedField(combat, "isPlayer", true);
            SetSerializedField(combat, "muzzlePoint", muzzle.transform);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateBotPrefab(Dictionary<string, Material> mats)
        {
            string path = $"{PrefabsDir}/AI/CombatBot.prefab";
            var root = new GameObject("CombatBot");
            var col = root.AddComponent<CapsuleCollider>();
            col.height = 1.8f;
            col.radius = 0.38f;
            col.center = new Vector3(0f, 0.9f, 0f);

            var agent = root.AddComponent<NavMeshAgent>();
            agent.height = 1.8f;
            agent.radius = 0.4f;

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.95f, 0f);
            body.GetComponent<Renderer>().sharedMaterial = mats["Bot"];

            var visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(visor.GetComponent<Collider>());
            visor.transform.SetParent(root.transform, false);
            visor.transform.localPosition = new Vector3(0f, 1.48f, 0.35f);
            visor.transform.localScale = new Vector3(0.45f, 0.14f, 0.22f);
            visor.GetComponent<Renderer>().sharedMaterial = mats["Beacon"];

            var chest = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(chest.GetComponent<Collider>());
            chest.transform.SetParent(root.transform, false);
            chest.transform.localPosition = new Vector3(0f, 1.10f, 0.04f);
            chest.transform.localScale = new Vector3(0.62f, 0.52f, 0.44f);
            chest.GetComponent<Renderer>().sharedMaterial = mats["Industrial"];

            var shoulders = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(shoulders.GetComponent<Collider>());
            shoulders.transform.SetParent(root.transform, false);
            shoulders.transform.localPosition = new Vector3(0f, 1.32f, 0f);
            shoulders.transform.localScale = new Vector3(0.92f, 0.18f, 0.36f);
            shoulders.GetComponent<Renderer>().sharedMaterial = mats["Wheel"];

            root.AddComponent<CombatActor>();
            root.AddComponent<EnemyAIController>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateTargetPrefab(Dictionary<string, Material> mats)
        {
            string path = $"{PrefabsDir}/Missions/TargetDummy.prefab";
            var root = new GameObject("TargetDummy");
            var stand = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stand.transform.SetParent(root.transform, false);
            stand.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            stand.transform.localScale = new Vector3(0.25f, 0.55f, 0.25f);
            stand.GetComponent<Renderer>().sharedMaterial = mats["Industrial"];

            var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.transform.SetParent(root.transform, false);
            board.transform.localPosition = new Vector3(0f, 1.45f, 0f);
            board.transform.localScale = new Vector3(1.1f, 1.1f, 0.22f);
            board.GetComponent<Renderer>().sharedMaterial = mats["Target"];

            var td = root.AddComponent<TargetDummy>();
            SetSerializedField(td, "targetRenderer", board.GetComponent<Renderer>());

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateVehiclePrefab(string name, VehicleArchetype archetype, Color defaultColor, Dictionary<string, Material> mats)
        {
            string path = $"{PrefabsDir}/Vehicles/{name}.prefab";
            var root = new GameObject(name);
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 1200f;

            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.65f, 0f);
            col.size = new Vector3(1.9f, 0.95f, 4.1f);

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.65f, 0f);
            body.transform.localScale = archetype == VehicleArchetype.OffroadBuggy
                ? new Vector3(1.85f, 0.55f, 3.7f)
                : new Vector3(1.90f, 0.62f, 4.1f);
            body.GetComponent<Renderer>().sharedMaterial = mats["Hub"];

            var cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(cabin.GetComponent<Collider>());
            cabin.transform.SetParent(root.transform, false);
            cabin.transform.localPosition = new Vector3(0f, 1.18f, -0.15f);
            cabin.transform.localScale = archetype == VehicleArchetype.SportsCoupe
                ? new Vector3(1.55f, 0.48f, 1.9f)
                : new Vector3(1.62f, 0.56f, 2.2f);
            cabin.GetComponent<Renderer>().sharedMaterial = mats["Urban"];

            var wheelOffsets = new[]
            {
                new Vector3(-0.92f, 0.36f, 1.32f),
                new Vector3(0.92f, 0.36f, 1.32f),
                new Vector3(-0.92f, 0.36f, -1.32f),
                new Vector3(0.92f, 0.36f, -1.32f)
            };
            var wheels = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                var wPivot = new GameObject($"Wheel_{i}");
                wPivot.transform.SetParent(root.transform, false);
                wPivot.transform.localPosition = wheelOffsets[i];
                var cyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Object.DestroyImmediate(cyl.GetComponent<Collider>());
                cyl.transform.SetParent(wPivot.transform, false);
                cyl.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                cyl.transform.localScale = new Vector3(0.68f, 0.18f, 0.68f);
                cyl.GetComponent<Renderer>().sharedMaterial = mats["Wheel"];
                wheels[i] = wPivot.transform;
            }

            var brakeLights = new Renderer[2];
            for (int i = 0; i < 2; i++)
            {
                var bl = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(bl.GetComponent<Collider>());
                bl.transform.SetParent(root.transform, false);
                bl.transform.localPosition = new Vector3(i == 0 ? -0.68f : 0.68f, 0.68f, -2.06f);
                bl.transform.localScale = new Vector3(0.32f, 0.14f, 0.08f);
                brakeLights[i] = bl.GetComponent<Renderer>();

                var hl = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(hl.GetComponent<Collider>());
                hl.transform.SetParent(root.transform, false);
                hl.transform.localPosition = new Vector3(i == 0 ? -0.68f : 0.68f, 0.66f, 2.04f);
                hl.transform.localScale = new Vector3(0.28f, 0.14f, 0.08f);
                hl.GetComponent<Renderer>().sharedMaterial = mats["Shard"];
            }

            if (archetype == VehicleArchetype.SportsCoupe)
            {
                var wing = MakeBlock(root.transform, "RearWing", Vector3.zero, new Vector3(1.85f, 0.10f, 0.42f), mats["Wheel"]);
                Object.DestroyImmediate(wing.GetComponent<Collider>());
                wing.transform.localPosition = new Vector3(0f, 1.18f, -1.88f);
            }
            else if (archetype == VehicleArchetype.OffroadBuggy)
            {
                var rack = MakeBlock(root.transform, "LightBar", Vector3.zero, new Vector3(1.30f, 0.14f, 0.24f), mats["Shard"]);
                Object.DestroyImmediate(rack.GetComponent<Collider>());
                rack.transform.localPosition = new Vector3(0f, 1.52f, 0.25f);
            }

            var vc = root.AddComponent<VehicleController>();
            string vid = archetype switch
            {
                VehicleArchetype.SportsCoupe => "veh_sports",
                VehicleArchetype.OffroadBuggy => "veh_buggy",
                _ => "veh_sedan"
            };
            SetSerializedField(vc, "vehicleId", vid);
            SetSerializedField(vc, "wheelVisuals", wheels);
            SetSerializedField(vc, "bodyRenderer", body.GetComponent<Renderer>());
            SetSerializedField(vc, "brakeLightRenderers", brakeLights);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static void CreateBootstrapScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var boot = new GameObject("BootstrapEntry");
            boot.AddComponent<BootstrapEntry>();
            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/Bootstrap.unity");
        }

        private static void CreateMainMenuScene(GameObject displayVehiclePrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            new GameObject("InputManager").AddComponent<InputManager>();
            new GameObject("MainMenuUI").AddComponent<MainMenuUI>();

            var pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pad.name = "MenuShowcasePad";
            pad.transform.position = new Vector3(2.8f, -0.05f, 6.5f);
            pad.transform.localScale = new Vector3(5.6f, 0.12f, 5.6f);

            var showcase = (GameObject)PrefabUtility.InstantiatePrefab(displayVehiclePrefab);
            showcase.transform.position = new Vector3(2.8f, 0.12f, 6.5f);
            showcase.transform.rotation = Quaternion.Euler(0f, -145f, 0f);
            Object.DestroyImmediate(showcase.GetComponent<VehicleController>());
            Object.DestroyImmediate(showcase.GetComponent<Rigidbody>());

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/MainMenu.unity");
        }

        private static void CreateOpenWorldScene(
            Dictionary<string, Material> mats,
            GameObject playerPrefab,
            GameObject sedanPrefab,
            GameObject sportsPrefab,
            GameObject buggyPrefab,
            GameObject targetPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // 500x500m Ground Plane (-250..250)
            var worldRoot = new GameObject("OpenWorld_Environment");
            var navSurface = worldRoot.AddComponent<NavMeshSurface>();

            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground_500x500";
            ground.transform.SetParent(worldRoot.transform);
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(500f, 1f, 500f);
            ground.GetComponent<Renderer>().sharedMaterial = mats["Ground"];

            // Perimeter safety walls
            MakeBlock(worldRoot.transform, "Wall_N", new Vector3(0f, 3f, 252f), new Vector3(508f, 8f, 4f), mats["Industrial"]);
            MakeBlock(worldRoot.transform, "Wall_S", new Vector3(0f, 3f, -252f), new Vector3(508f, 8f, 4f), mats["Industrial"]);
            MakeBlock(worldRoot.transform, "Wall_E", new Vector3(252f, 3f, 0f), new Vector3(4f, 8f, 508f), mats["Industrial"]);
            MakeBlock(worldRoot.transform, "Wall_W", new Vector3(-252f, 3f, 0f), new Vector3(4f, 8f, 508f), mats["Industrial"]);

            // Main cross-valley road network + dashed center stripes
            MakeBlock(worldRoot.transform, "Road_NS", new Vector3(0f, 0.02f, 0f), new Vector3(14f, 0.05f, 480f), mats["Road"]);
            MakeBlock(worldRoot.transform, "Road_EW", new Vector3(0f, 0.02f, 0f), new Vector3(480f, 0.05f, 14f), mats["Road"]);
            for (int s = -220; s <= 220; s += 20)
            {
                if (Mathf.Abs(s) < 25) continue;
                var stN = MakeBlock(worldRoot.transform, $"Stripe_NS_{s}", new Vector3(0f, 0.05f, s), new Vector3(0.4f, 0.02f, 8f), mats["Shard"]);
                Object.DestroyImmediate(stN.GetComponent<Collider>());
                var stE = MakeBlock(worldRoot.transform, $"Stripe_EW_{s}", new Vector3(s, 0.05f, 0f), new Vector3(8f, 0.02f, 0.4f), mats["Shard"]);
                Object.DestroyImmediate(stE.GetComponent<Collider>());
            }

            // District Sky Landmarks
            MakeBlock(worldRoot.transform, "Landmark_Urban", new Vector3(-130f, 16f, 120f), new Vector3(4f, 32f, 4f), mats["Beacon"]);
            MakeBlock(worldRoot.transform, "Landmark_Industrial", new Vector3(130f, 14f, 120f), new Vector3(4f, 28f, 4f), mats["Target"]);
            MakeBlock(worldRoot.transform, "Landmark_Countryside", new Vector3(-130f, 12f, -120f), new Vector3(4f, 24f, 4f), mats["Countryside"]);
            MakeBlock(worldRoot.transform, "Landmark_Desert", new Vector3(130f, 14f, -120f), new Vector3(4f, 28f, 4f), mats["Shard"]);

            // 1. Recreational Hub (Center)
            MakeBlock(worldRoot.transform, "Hub_Pad", new Vector3(0f, 0.03f, 0f), new Vector3(54f, 0.06f, 54f), mats["Hub"]);
            var garagePad = MakeBlock(worldRoot.transform, "Hub_GaragePortal", new Vector3(18f, 0.8f, -14f), new Vector3(4.5f, 1.6f, 4.5f), mats["Shard"]);
            garagePad.GetComponent<Collider>().isTrigger = true;
            garagePad.AddComponent<GaragePortalTrigger>();
            for (int i = 0; i < 4; i++)
            {
                var td = (GameObject)PrefabUtility.InstantiatePrefab(targetPrefab);
                td.transform.SetParent(worldRoot.transform);
                td.transform.position = new Vector3(-16f + i * 2f, 0.05f, -22f);
            }

            // 2. Urban District (NW: -130, 120)
            MakeBlock(worldRoot.transform, "Urban_ZonePad", new Vector3(-130f, 0.02f, 120f), new Vector3(130f, 0.04f, 130f), mats["Road"]);
            for (int i = 0; i < 8; i++)
            {
                float bx = -180f + (i % 4) * 34f;
                float bz = 75f + (i / 4) * 58f;
                MakeBlock(worldRoot.transform, $"UrbanBldg_{i}", new Vector3(bx, 7f + (i % 3) * 3f, bz),
                    new Vector3(18f, 14f + (i % 3) * 6f, 18f), mats["Urban"]);
                MakeBlock(worldRoot.transform, $"StreetLight_{i}", new Vector3(bx + 11f, 3.2f, bz - 11f),
                    new Vector3(0.35f, 6.4f, 0.35f), mats["Beacon"]);
            }

            // 3. Industrial District (NE: 130, 120)
            MakeBlock(worldRoot.transform, "Industrial_ZonePad", new Vector3(130f, 0.02f, 120f), new Vector3(130f, 0.04f, 130f), mats["Industrial"]);
            for (int i = 0; i < 6; i++)
            {
                float ix = 85f + (i % 3) * 42f;
                float iz = 85f + (i / 3) * 52f;
                MakeBlock(worldRoot.transform, $"Warehouse_{i}", new Vector3(ix, 4.5f, iz), new Vector3(24f, 9f, 16f), mats["Industrial"]);
                MakeBlock(worldRoot.transform, $"Container_{i}", new Vector3(ix - 14f, 1.4f, iz + 14f), new Vector3(6f, 2.8f, 2.6f), mats[i % 2 == 0 ? "Bot" : "Hub"]);
            }

            // 4. Countryside (SW: -130, -120)
            MakeBlock(worldRoot.transform, "Countryside_Meadow", new Vector3(-130f, 0.02f, -120f), new Vector3(140f, 0.04f, 140f), mats["Countryside"]);
            MakeBlock(worldRoot.transform, "RuralBridge", new Vector3(-95f, 1.0f, -95f), new Vector3(10f, 0.8f, 24f), mats["Industrial"]);
            for (int i = 0; i < 14; i++)
            {
                float tx = -195f + (i % 5) * 32f;
                float tz = -185f + (i / 5) * 42f;
                MakeBlock(worldRoot.transform, $"TreeTrunk_{i}", new Vector3(tx, 2.2f, tz), new Vector3(1.1f, 4.4f, 1.1f), mats["Industrial"]);
                MakeBlock(worldRoot.transform, $"TreeTop_{i}", new Vector3(tx, 5.8f, tz), new Vector3(4.5f, 3.8f, 4.5f), mats["Countryside"]);
            }

            // 5. Rocky Desert (SE: 130, -120) + Stunt Ramps
            MakeBlock(worldRoot.transform, "Desert_ZonePad", new Vector3(130f, 0.02f, -120f), new Vector3(140f, 0.04f, 140f), mats["Desert"]);
            for (int i = 0; i < 4; i++)
            {
                var ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ramp.name = $"StuntRamp_{i}";
                ramp.transform.SetParent(worldRoot.transform);
                ramp.transform.position = new Vector3(95f + i * 32f, 1.3f, -110f);
                ramp.transform.rotation = Quaternion.Euler(-16f, 0f, 0f);
                ramp.transform.localScale = new Vector3(8f, 0.6f, 12f);
                ramp.GetComponent<Renderer>().sharedMaterial = mats["Desert"];
                MakeBlock(worldRoot.transform, $"CanyonRock_{i}", new Vector3(85f + i * 38f, 4f, -165f), new Vector3(11f, 8f + i * 2f, 10f), mats["Industrial"]);
            }

            // Bake NavMesh on OpenWorld
            navSurface.collectObjects = CollectObjects.Children;
            navSurface.BuildNavMesh();

            // Spawn Vehicles
            var v1 = (GameObject)PrefabUtility.InstantiatePrefab(sedanPrefab);
            v1.transform.position = new Vector3(6f, 0.2f, 8f);
            var v2 = (GameObject)PrefabUtility.InstantiatePrefab(sportsPrefab);
            v2.transform.position = new Vector3(-110f, 0.2f, 100f);
            var v3 = (GameObject)PrefabUtility.InstantiatePrefab(buggyPrefab);
            v3.transform.position = new Vector3(105f, 0.2f, -95f);

            // Spawn Mission Beacons & Collectible Shards
            var missions = MissionCatalog.CreateDefaultMissions();
            for (int i = 0; i < missions.Count; i++)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                b.name = $"MissionBeacon_{missions[i].id}";
                b.GetComponent<Collider>().isTrigger = true;
                b.GetComponent<Renderer>().enabled = false; // MissionBeacon creates the overhead sign.
                float angle = (i / (float)missions.Count) * Mathf.PI * 2f;
                float radius = i < 3 ? 22f : 115f;
                b.transform.position = new Vector3(Mathf.Cos(angle) * radius, 1.5f, Mathf.Sin(angle) * radius);
                b.transform.localScale = new Vector3(1.8f, 1.5f, 1.8f);
                var mb = b.AddComponent<MissionBeacon>();
                mb.missionId = missions[i].id;
                mb.label = missions[i].title;
            }

            for (int i = 0; i < 6; i++)
            {
                var shard = GameObject.CreatePrimitive(PrimitiveType.Cube);
                shard.name = $"CollectibleShard_{i}";
                shard.GetComponent<Collider>().isTrigger = true;
                shard.GetComponent<Renderer>().sharedMaterial = mats["Shard"];
                float ang = i * Mathf.PI / 3f;
                shard.transform.position = new Vector3(Mathf.Cos(ang) * 85f, 1.4f, Mathf.Sin(ang) * 85f);
                shard.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
                shard.AddComponent<CollectibleShard>().shardId = $"shard_{i}";
            }

            // Spawn ObjectiveGates for OpenWorld missions
            SpawnObjectiveGateLine(worldRoot.transform, "mis_01_drive_tutorial", new Vector3(0f, 2f, 28f), new Vector3(0f, 0f, 18f), 4, mats["Beacon"]);
            SpawnObjectiveGateLine(worldRoot.transform, "mis_05_timed_delivery", new Vector3(-115f, 2f, 95f), Vector3.zero, 1, mats["Shard"]);
            SpawnObjectiveGateLine(worldRoot.transform, "mis_06_precision_park", new Vector3(95f, 2f, 65f), new Vector3(14f, 0f, 0f), 3, mats["Beacon"]);
            SpawnObjectiveGateLine(worldRoot.transform, "mis_07_stunt_ramps", new Vector3(95f, 4f, -104f), new Vector3(32f, 0f, 0f), 4, mats["Shard"]);
            SpawnObjectiveGateLine(worldRoot.transform, "mis_08_checkpoint_rush", new Vector3(-150f, 2f, -60f), new Vector3(14f, 0f, -14f), 8, mats["Beacon"]);
            SpawnObjectiveGateLine(worldRoot.transform, "mis_13_obstacle_course", new Vector3(-24f, 2f, 18f), new Vector3(0f, 0f, 10f), 6, mats["Shard"]);
            SpawnObjectiveGateLine(worldRoot.transform, "mis_14_combined_ops", new Vector3(110f, 2f, 110f), new Vector3(-55f, 0f, -55f), 3, mats["Beacon"]);

            // Player, Camera, Managers, HUD
            var spawn = new GameObject("SafePlayerSpawn");
            spawn.transform.position = new Vector3(0f, 1.2f, 0f);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.transform.position = spawn.transform.position;

            var cam = UnityEngine.Camera.main.gameObject.AddComponent<CameraController>();
            new GameObject("InputManager").AddComponent<InputManager>();
            new GameObject("VehicleInteraction").AddComponent<VehicleInteraction>();
            new GameObject("MissionManager").AddComponent<MissionManager>();
            var director = new GameObject("WorldDistrictDirector").AddComponent<WorldDistrictDirector>();
            SetSerializedField(director, "safePlayerSpawn", spawn.transform);
            SetSerializedField(director, "player", player.GetComponent<PlayerController>());
            SetSerializedField(director, "camController", cam);
            new GameObject("GameplayHUD").AddComponent<GameplayHUD>();

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/OpenWorld.unity");
        }

        private static void CreateRacingArenaScene(Dictionary<string, Material> mats, GameObject vehiclePrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "ArenaGround";
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(450f, 1f, 450f);
            ground.GetComponent<Renderer>().sharedMaterial = mats["Ground"];

            var raceMgrGo = new GameObject("RaceManager");
            var rm = raceMgrGo.AddComponent<RaceManager>();

            var trackDefs = new TrackDefinition[3];
            trackDefs[0] = BuildTrack("Track_CityCircuit", "Metro District Circuit", RaceModeType.Circuit, 2, new Vector3(0f, 0f, 0f), 75f, mats["Road"], mats["Beacon"]);
            trackDefs[1] = BuildTrack("Track_HighwaySprint", "Coastal Highway Sprint", RaceModeType.Sprint, 1, new Vector3(0f, 0f, 0f), 95f, mats["Urban"], mats["Shard"]);
            trackDefs[2] = BuildTrack("Track_RedrockOffroad", "Redrock Off-Road Rally", RaceModeType.OffRoad, 2, new Vector3(0f, 0f, 0f), 65f, mats["Desert"], mats["Beacon"]);

            SetSerializedField(rm, "tracks", trackDefs);
            SetSerializedField(rm, "vehiclePrefab", vehiclePrefab);

            UnityEngine.Camera.main.gameObject.AddComponent<CameraController>();
            new GameObject("InputManager").AddComponent<InputManager>();
            new GameObject("GameplayHUD").AddComponent<GameplayHUD>();

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/RacingArena.unity");
        }

        private static TrackDefinition BuildTrack(string goName, string trackName, RaceModeType mode, int laps, Vector3 center, float radius, Material roadMat, Material cpMat)
        {
            var root = new GameObject(goName);
            var td = root.AddComponent<TrackDefinition>();
            td.trackId = goName.ToLowerInvariant();
            td.trackName = trackName;
            td.defaultMode = mode;
            td.totalLaps = laps;

            int cpCount = 8;
            td.checkpoints = new CheckpointTrigger[cpCount];
            td.aiWaypoints = new Transform[cpCount];
            var points = new Vector3[cpCount];
            for (int i = 0; i < cpCount; i++)
            {
                if (mode == RaceModeType.Sprint)
                {
                    float t = i / (float)(cpCount - 1);
                    float x = Mathf.Lerp(-140f, 140f, t);
                    float z = Mathf.Sin(t * Mathf.PI * 2f) * 55f;
                    points[i] = center + new Vector3(x, 1.5f, z);
                }
                else
                {
                    float ang = (i / (float)cpCount) * Mathf.PI * 2f;
                    float rMod = mode == RaceModeType.OffRoad ? radius + Mathf.Sin(ang * 3f) * 14f : radius;
                    points[i] = center + new Vector3(Mathf.Cos(ang) * rMod, 1.5f, Mathf.Sin(ang) * rMod);
                }
            }

            for (int i = 0; i < cpCount; i++)
            {
                Vector3 pos = points[i];
                Vector3 nextPos = (mode == RaceModeType.Sprint && i == cpCount - 1)
                    ? pos + (pos - points[i - 1])
                    : points[(i + 1) % cpCount];
                Quaternion rot = Quaternion.LookRotation((nextPos - pos).normalized);

                var cpGo = new GameObject($"CP_{i}");
                cpGo.transform.SetParent(root.transform);
                cpGo.transform.SetPositionAndRotation(pos, rot);
                var box = cpGo.AddComponent<BoxCollider>();
                box.size = new Vector3(16f, 5f, 2.5f);
                box.isTrigger = true;
                td.checkpoints[i] = cpGo.AddComponent<CheckpointTrigger>();

                // Visual open checkpoint arch (pillars + overhead beam)
                var pL = MakeBlock(cpGo.transform, "PillarL", Vector3.zero, new Vector3(0.8f, 5f, 0.8f), cpMat);
                Object.DestroyImmediate(pL.GetComponent<Collider>());
                pL.transform.localPosition = new Vector3(-7.6f, 1f, 0f);
                var pR = MakeBlock(cpGo.transform, "PillarR", Vector3.zero, new Vector3(0.8f, 5f, 0.8f), cpMat);
                Object.DestroyImmediate(pR.GetComponent<Collider>());
                pR.transform.localPosition = new Vector3(7.6f, 1f, 0f);
                var beam = MakeBlock(cpGo.transform, "ArchTop", Vector3.zero, new Vector3(16f, 0.7f, 0.8f), cpMat);
                Object.DestroyImmediate(beam.GetComponent<Collider>());
                beam.transform.localPosition = new Vector3(0f, 3.6f, 0f);

                var wpGo = new GameObject($"WP_{i}");
                wpGo.transform.SetParent(root.transform);
                wpGo.transform.position = pos;
                td.aiWaypoints[i] = wpGo.transform;

                if (mode != RaceModeType.Sprint || i < cpCount - 1)
                {
                    var seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    seg.name = $"RoadSeg_{i}";
                    seg.transform.SetParent(root.transform);
                    seg.transform.SetPositionAndRotation((pos + nextPos) * 0.5f - Vector3.up * 1.48f, rot);
                    seg.transform.localScale = new Vector3(14f, 0.1f, Vector3.Distance(pos, nextPos) + 5f);
                    seg.GetComponent<Renderer>().sharedMaterial = roadMat;
                }
            }

            td.gridSpawns = new Transform[5];
            Vector3 startPos = td.aiWaypoints[0].position - Vector3.up * 1.1f;
            Quaternion startRot = td.checkpoints[0].transform.rotation;
            for (int i = 0; i < 5; i++)
            {
                var sp = new GameObject($"Grid_{i}");
                sp.transform.SetParent(root.transform);
                float side = (i % 2 == 0) ? -3f : 3f;
                float back = -(i / 2) * 7f - 6f;
                sp.transform.SetPositionAndRotation(startPos + startRot * new Vector3(side, 0f, back), startRot);
                td.gridSpawns[i] = sp.transform;
            }

            return td;
        }

        private static void CreateCombatArenaScene(Dictionary<string, Material> mats, GameObject playerPrefab, GameObject botPrefab, GameObject targetPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var env = new GameObject("CombatArena_Env");
            var nav = env.AddComponent<NavMeshSurface>();

            MakeBlock(env.transform, "Floor", new Vector3(0f, -0.5f, 0f), new Vector3(90f, 1f, 90f), mats["Industrial"]);
            MakeBlock(env.transform, "Wall_N", new Vector3(0f, 2.5f, 45f), new Vector3(92f, 5f, 2f), mats["Urban"]);
            MakeBlock(env.transform, "Wall_S", new Vector3(0f, 2.5f, -45f), new Vector3(92f, 5f, 2f), mats["Urban"]);
            MakeBlock(env.transform, "Wall_E", new Vector3(45f, 2.5f, 0f), new Vector3(2f, 5f, 92f), mats["Urban"]);
            MakeBlock(env.transform, "Wall_W", new Vector3(-45f, 2.5f, 0f), new Vector3(2f, 5f, 92f), mats["Urban"]);

            for (int i = 0; i < 6; i++)
            {
                float ang = (i / 6f) * Mathf.PI * 2f;
                MakeBlock(env.transform, $"Cover_{i}", new Vector3(Mathf.Cos(ang) * 16f, 1.2f, Mathf.Sin(ang) * 16f),
                    new Vector3(4.5f, 2.4f, 2.2f), mats["Hub"]);
            }

            nav.collectObjects = CollectObjects.Children;
            nav.BuildNavMesh();

            var pSpawn = new GameObject("PlayerSpawn");
            pSpawn.transform.position = new Vector3(0f, 1.2f, -30f);

            var botSpawns = new Transform[4];
            var patrols = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                var bs = new GameObject($"BotSpawn_{i}");
                bs.transform.position = new Vector3(-24f + i * 16f, 1.0f, 28f);
                botSpawns[i] = bs.transform;

                var pt = new GameObject($"Patrol_{i}");
                pt.transform.position = new Vector3(i % 2 == 0 ? -18f : 18f, 1.0f, i < 2 ? -12f : 12f);
                patrols[i] = pt.transform;
            }

            var dummies = new TargetDummy[6];
            for (int i = 0; i < 6; i++)
            {
                var d = (GameObject)PrefabUtility.InstantiatePrefab(targetPrefab);
                d.transform.position = new Vector3(-18f + i * 7f, 0f, 18f);
                dummies[i] = d.GetComponent<TargetDummy>();
            }

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.transform.position = pSpawn.transform.position;

            var mgrGo = new GameObject("CombatArenaManager");
            var cm = mgrGo.AddComponent<CombatArenaManager>();
            SetSerializedField(cm, "player", player.GetComponent<PlayerController>());
            SetSerializedField(cm, "playerCombat", player.GetComponent<CombatActor>());
            SetSerializedField(cm, "playerSpawn", pSpawn.transform);
            SetSerializedField(cm, "botSpawns", botSpawns);
            SetSerializedField(cm, "patrolPoints", patrols);
            SetSerializedField(cm, "targetDummies", dummies);
            SetSerializedField(cm, "botPrefab", botPrefab);

            UnityEngine.Camera.main.gameObject.AddComponent<CameraController>();
            new GameObject("InputManager").AddComponent<InputManager>();
            new GameObject("GameplayHUD").AddComponent<GameplayHUD>();

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/CombatArena.unity");
        }

        private static void CreateGarageScene(Dictionary<string, Material> mats, GameObject vehiclePrefab, GameObject playerPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            MakeBlock(null, "GarageFloor", new Vector3(0f, -0.5f, 0f), new Vector3(24f, 1f, 24f), mats["Industrial"]);
            var turntable = new GameObject("Turntable");
            turntable.transform.position = new Vector3(1.8f, 0.1f, 0f);

            var veh = (GameObject)PrefabUtility.InstantiatePrefab(vehiclePrefab);
            veh.transform.SetParent(turntable.transform, false);
            var rb = veh.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            var charPreview = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            charPreview.transform.position = new Vector3(-1.4f, 0.05f, -0.8f);
            charPreview.transform.rotation = Quaternion.Euler(0f, 165f, 0f);
            Object.DestroyImmediate(charPreview.GetComponent<PlayerController>());
            Object.DestroyImmediate(charPreview.GetComponent<CombatActor>());

            UnityEngine.Camera.main.transform.SetPositionAndRotation(new Vector3(0.8f, 2.2f, -6.2f), Quaternion.Euler(10f, 8f, 0f));
            new GameObject("InputManager").AddComponent<InputManager>();
            var gUi = new GameObject("GarageUI").AddComponent<GarageUI>();
            SetSerializedField(gUi, "vehiclePreviewPivot", turntable.transform);
            SetSerializedField(gUi, "previewVehicle", veh.GetComponent<VehicleController>());
            SetSerializedField(gUi, "characterPreviewRenderer", charPreview.transform.Find("VisualRoot/Torso")?.GetComponent<Renderer>());

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/Garage.unity");
        }

        private static void RegisterScenesInBuildSettings()
        {
            string[] sceneNames = { "Bootstrap", "MainMenu", "OpenWorld", "RacingArena", "CombatArena", "Garage" };
            var list = new List<EditorBuildSettingsScene>();
            foreach (var s in sceneNames)
            {
                list.Add(new EditorBuildSettingsScene($"{ScenesDir}/{s}.unity", true));
            }
            EditorBuildSettings.scenes = list.ToArray();
        }

        private static void SpawnObjectiveGateLine(Transform parent, string missionId, Vector3 start, Vector3 step, int count, Material mat)
        {
            for (int i = 0; i < count; i++)
            {
                var gate = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                gate.name = $"Gate_{missionId}_{i}";
                if (parent != null) gate.transform.SetParent(parent, false);
                gate.transform.position = start + step * i;
                gate.transform.localScale = new Vector3(4.5f, 2.5f, 4.5f);
                gate.GetComponent<Collider>().isTrigger = true;
                gate.GetComponent<Renderer>().sharedMaterial = mat;
                gate.AddComponent<ObjectiveGate>().targetMissionId = missionId;
            }
        }

        private static GameObject MakeBlock(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static void SetSerializedField(Object target, string fieldName, object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(fieldName);
            if (prop == null) return;

            if (value is Object objVal) prop.objectReferenceValue = objVal;
            else if (value is bool bVal) prop.boolValue = bVal;
            else if (value is string sVal) prop.stringValue = sVal;
            else if (value is Object[] arr)
            {
                prop.arraySize = arr.Length;
                for (int i = 0; i < arr.Length; i++)
                {
                    prop.GetArrayElementAtIndex(i).objectReferenceValue = arr[i];
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
