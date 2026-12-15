using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using ViceOpenWorld;

public static class BuildScript
{
    private const string ScenePath = "Assets/Scenes/MainCity.unity";

    [MenuItem("Vice City/Build Scene & Android APK")]
    public static void BuildAndroidApk()
    {
        BuildAndroid(false, "Builds/ViceOpenWorld.apk");
    }

    [MenuItem("Vice City/Build Signed Play Store AAB")]
    public static void BuildAndroidAab()
    {
        BuildAndroid(true, "Builds/ViceOpenWorld.aab");
    }

    static void BuildAndroid(bool isAab, string outputPath)
    {
        EnsureUrpPipeline();
        CreateMainCityScene();

        PlayerSettings.productName = "Vice Open World";
        PlayerSettings.bundleVersion = "2.0.6";
        PlayerSettings.Android.bundleVersionCode = 9;
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "gtasix.openworld.game");
        PlayerSettings.SplashScreen.show = false;
        PlayerSettings.SplashScreen.showUnityLogo = false;
        PlayerSettings.Android.minifyRelease = isAab;
        PlayerSettings.Android.minifyDebug = false;
        var iconImp = AssetImporter.GetAtPath("Assets/Textures/app_icon_512.png") as TextureImporter;
        if (iconImp != null)
        {
            iconImp.textureType = TextureImporterType.GUI;
            iconImp.npotScale = TextureImporterNPOTScale.None;
            iconImp.mipmapEnabled = false;
            iconImp.isReadable = true;
            iconImp.SaveAndReimport();
        }
        var appIcon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/app_icon_512.png");
        if (appIcon != null)
        {
            PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Android, new[] { appIcon }, IconKind.Application);
            PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Android, new[] { appIcon }, IconKind.Any);
        }
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.stripEngineCode = false;
        EditorUserBuildSettings.buildAppBundle = isAab;

        if (isAab)
        {
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = Path.GetFullPath("../app/release-keystore.jks");
            PlayerSettings.Android.keystorePass = "ViceCity2026!";
            PlayerSettings.Android.keyaliasName = "vice_release";
            PlayerSettings.Android.keyaliasPass = "ViceCity2026!";
        }
        else
        {
            PlayerSettings.Android.useCustomKeystore = false;
        }

        Directory.CreateDirectory("Builds");
        var opts = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = outputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(opts);
        Debug.Log($"[BuildScript] Build Result ({outputPath}): {report.summary.result}, Size: {report.summary.totalSize} bytes, Errors: {report.summary.totalErrors}");
        if (report.summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }

    static void EnsureUrpPipeline()
    {
        Directory.CreateDirectory("Assets/Settings");
        var existing = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/ViceURP.asset");
        if (existing == null)
        {
            var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(rendererData, "Assets/Settings/ViceURPRenderer.asset");
            TryAddSsaoFeature(rendererData);
            existing = UniversalRenderPipelineAsset.Create(rendererData);
            AssetDatabase.CreateAsset(existing, "Assets/Settings/ViceURP.asset");
        }
        else
        {
            var rd = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/ViceURPRenderer.asset");
            TryAddSsaoFeature(rd);
        }
        existing.supportsHDR = true;
        existing.shadowDistance = 140f;
        existing.shadowCascadeCount = 2;
        existing.mainLightShadowmapResolution = (int)UnityEngine.Rendering.Universal.ShadowResolution._2048;
        EditorUtility.SetDirty(existing);
        AssetDatabase.SaveAssets();
        GraphicsSettings.defaultRenderPipeline = existing;
        QualitySettings.renderPipeline = existing;
    }

    static void TryAddSsaoFeature(UniversalRendererData rendererData)
    {
        if (rendererData == null) return;
        foreach (var f in rendererData.rendererFeatures)
            if (f != null && f.GetType().Name.Contains("AmbientOcclusion")) return;
        var ssaoType = System.Type.GetType("UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion, Unity.RenderPipelines.Universal.Runtime");
        if (ssaoType != null)
        {
            var feature = ScriptableObject.CreateInstance(ssaoType) as ScriptableRendererFeature;
            if (feature != null)
            {
                feature.name = "ScreenSpaceAmbientOcclusion";
                AssetDatabase.AddObjectToAsset(feature, rendererData);
                rendererData.rendererFeatures.Add(feature);
                rendererData.SetDirty();
            }
        }
    }

    private const string DemoScenePath = "Assets/ithappy/Cartoon_City_Free/Scenes/URP_Scenes/Demonstration.unity";

    public static void CreateMainCityScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        UnityEngine.SceneManagement.Scene scene;
        bool hasDemo = File.Exists(DemoScenePath);
        if (hasDemo)
        {
            scene = EditorSceneManager.OpenScene(DemoScenePath, OpenSceneMode.Single);
        }
        else
        {
            scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        Camera cam = Object.FindAnyObjectByType<Camera>();
        if (cam == null)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }
        cam.farClipPlane = 900f;
        cam.allowHDR = true;
        var camData = cam.gameObject.GetComponent<UniversalAdditionalCameraData>() ?? cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
        camData.renderPostProcessing = true;

        Light sun = Object.FindAnyObjectByType<Light>();
        if (sun == null)
        {
            var sunGo = new GameObject("Directional Light");
            sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
        }

        // Compute geometric center of Cartoon City buildings/roads inside Demonstration.unity
        Vector3 spawnPos = new Vector3(0f, 0.2f, 0f);
        if (hasDemo)
        {
            Bounds cityBounds = new Bounds();
            bool hasCityBounds = false;
            float roadY = 0.05f;
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                string rn = r.gameObject.name.ToLowerInvariant();
                if (rn.Contains("building") || rn.Contains("road"))
                {
                    if (!hasCityBounds) { cityBounds = r.bounds; hasCityBounds = true; }
                    else cityBounds.Encapsulate(r.bounds);
                    if (rn.Contains("road")) roadY = r.bounds.max.y;
                }
            }
            if (hasCityBounds)
            {
                float bestDist = float.MaxValue;
                foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                {
                    if (r.gameObject.name.ToLowerInvariant().Contains("road"))
                    {
                        float d = Vector2.Distance(new Vector2(r.bounds.center.x, r.bounds.center.z), new Vector2(cityBounds.center.x, cityBounds.center.z));
                        if (d < bestDist)
                        {
                            bestDist = d;
                            spawnPos = new Vector3(r.bounds.center.x, r.bounds.max.y + 0.1f, r.bounds.center.z);
                        }
                    }
                }
            }
        }

        var volGo = new GameObject("PostProcessVolume");
        var vol = volGo.AddComponent<Volume>();
        vol.isGlobal = true;
        var profile = ScriptableObject.CreateInstance<VolumeProfile>();
        var bloom = profile.Add<Bloom>(true);
        bloom.threshold.Override(0.85f);
        bloom.intensity.Override(1.45f);
        bloom.scatter.Override(0.72f);
        var tone = profile.Add<Tonemapping>(true);
        tone.mode.Override(TonemappingMode.ACES);
        var vignette = profile.Add<Vignette>(true);
        vignette.intensity.Override(0.28f);
        vignette.smoothness.Override(0.45f);
        var colorAdj = profile.Add<ColorAdjustments>(true);
        colorAdj.contrast.Override(16f);
        colorAdj.saturation.Override(14f);
        var chrom = profile.Add<ChromaticAberration>(true);
        chrom.intensity.Override(0.08f);
        AssetDatabase.CreateAsset(profile, "Assets/Settings/VicePostProfile.asset");
        vol.sharedProfile = profile;

        var gm = new GameObject("ViceCityGameManager");
        var rt = gm.AddComponent<ViceCityRuntime>();
        rt.useExistingCartoonCity = hasDemo;
        rt.playerSpawnPos = spawnPos;
        rt.isNight = false; // Bright sunny Cartoon City daylight matching Asset Store page!
        rt.mainCam = cam;
        rt.sunLight = sun;
        rt.asphaltTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/asphalt_road.png");
        rt.sandTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/beach_sand.png");
        rt.grassTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/city_grass.png");
        rt.waterTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/ocean_water.png");
        rt.glassTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/skyscraper_glass.png");
        rt.brickTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/brick_apartment.png");
        rt.supercarBodyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/supercar_body.obj");
        rt.supercarCabinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/supercar_cabin.obj");
        rt.sportsCarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/sports_car.obj");
        rt.jacksonPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Adventure_Character/Prefabs/Man_Full.prefab");
        rt.luciaPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Michelle.glb");
        rt.soldierPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Soldier.glb");
        rt.ferrariPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/ferrari.glb");
        rt.hypercarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Car_2026_Hypercar/Car_2026_Hypercar.fbx")
            ?? AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Hypercar Celestia/Prefab/Hypercar Celestia col.prefab");
        rt.classicCarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1950s Classic Car #6 Variant/URP/Prefabs/1950sClassicCar#6.prefab");
        rt.heliPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low Poly Helicopters Pack Free/Prefabs/Heli_1.prefab");
        rt.heli2Prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Air_VIP_Luxury_Helicopter/Air_VIP_Luxury_Helicopter.fbx")
            ?? AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low Poly Helicopters Pack Free/Prefabs/Heli_2.prefab");
        rt.motoPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MotorcyclePack_/MotorcyclePack_SRP_Build_/Prefab/SuperMotors_1_.prefab");
        rt.allBikePrefabs = new[]
        {
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MotorcyclePack_/MotorcyclePack_SRP_Build_/Prefab/SuperMotors_1_.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MotorcyclePack_/MotorcyclePack_SRP_Build_/Prefab/SuperMotors_2_.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MotorcyclePack_/MotorcyclePack_SRP_Build_/Prefab/SuperMotors_3_.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MotorcyclePack_/MotorcyclePack_SRP_Build_/Prefab/SuperMotors_4_.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MotorcyclePack_/MotorcyclePack_SRP_Build_/Prefab/SuperMotors_5_.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MotorcyclePack_/MotorcyclePack_SRP_Build_/Prefab/SuperMotors_6_.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MotorcyclePack_/MotorcyclePack_SRP_Build_/Prefab/SuperMotors_7_.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MotorcyclePack_/MotorcyclePack_SRP_Build_/Prefab/SuperMotors_8_.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MotorcyclePack_/MotorcyclePack_SRP_Build_/Prefab/SuperMotors_9_.prefab")
        };
        rt.futuristicCarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Cartoon_City_Free/Prefabs/Cars/Futuristic_Car_1.prefab");
        rt.cityCarPrefabs = new[]
        {
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Car_2026_Convertible_GT/Car_2026_Convertible_GT.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Car_2026_Cyber_Pickup/Car_2026_Cyber_Pickup.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Car_2026_JDM_Drift_Coupe/Car_2026_JDM_Drift_Coupe.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Car_2026_Modern_Muscle/Car_2026_Modern_Muscle.fbx")
        };
        rt.cityBuildingPrefabs = new[]
        {
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Cartoon_City_Free/Prefabs/Buildings/Eco_Building_Grid.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Cartoon_City_Free/Prefabs/Buildings/Eco_Building_Slope.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Cartoon_City_Free/Prefabs/Buildings/Eco_Building_Terrace.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Cartoon_City_Free/Prefabs/Buildings/Regular_Building_TwistedTower_Large.prefab")
        };
        rt.cityPalmPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Cartoon_City_Free/Prefabs/Vegetation/Palm_03.prefab");
        rt.cityPropPrefabs = new[]
        {
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Cartoon_City_Free/Prefabs/Props/traffic_light_001.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Cartoon_City_Free/Prefabs/Props/Bus_Stop_02.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Cartoon_City_Free/Prefabs/Props/Fountain_03.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Cartoon_City_Free/Prefabs/Billboards/Billboard_4x1_03.prefab")
        };
        rt.npcPrefabs = new[]
        {
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Adventure_Character/Prefabs/Man_01.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Adventure_Character/Prefabs/Man_02.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Adventure_Character/Prefabs/Man_03.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Adventure_Character/Prefabs/Man_04.prefab")
        };
        rt.humanHeadPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/human_head.obj");
        rt.humanTorsoPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/human_torso.obj");
        rt.humanArmPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/human_arm.obj");
        rt.humanLegPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/human_leg.obj");
        rt.unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
        rt.particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        rt.daySkybox = AssetDatabase.LoadAssetAtPath<Material>("Assets/ZRNAssets/Skyboxes/Sunny1 Skybox.mat");
        rt.nightSkybox = AssetDatabase.LoadAssetAtPath<Material>("Assets/ZRNAssets/Skyboxes/StarryNight Skybox.mat");
        rt.fireVfxPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Vefects/Free Fire VFX URP/Particles/VFX_Fire_01_Big.prefab");
        rt.otakuTaxiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Car_2026_City_Taxi/Car_2026_City_Taxi.fbx")
            ?? AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ZRNAssets/Cars/Models/Car_TAXI_01.fbx");
        rt.otakuSedanPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ZRNAssets/Cars/Models/Car_Sedan_01.fbx");
        rt.akihabaraPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ZRNAssets/005339_08932_25_14/Models/PQ_Remake_AKIHABARA.fbx");
        rt.rickshawPrefabs = new[]
        {
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/XR_Interactive/Low_Poly_Auto_Rickshaws/Prefab/Low_Poly_Auto_Rickshaw_Yellow.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/XR_Interactive/Low_Poly_Auto_Rickshaws/Prefab/Low_Poly_Auto_Rickshaw_Blue.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/XR_Interactive/Low_Poly_Auto_Rickshaws/Prefab/Low_Poly_Auto_Rickshaw_Pink.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/XR_Interactive/Low_Poly_Auto_Rickshaws/Prefab/Low_Poly_Auto_Rickshaw_Purple.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/XR_Interactive/Low_Poly_Auto_Rickshaws/Prefab/Low_Poly_Auto_Rickshaw_Red.prefab")
        };
        rt.trainPrefabs = new[]
        {
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Polyeler/Simple Train Pack/Prefabs/Train/Train_Type A.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Polyeler/Simple Train Pack/Prefabs/Train/Train_Type B.prefab")
        };
        rt.policeCarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Gov_Police_Interceptor_2026/Gov_Police_Interceptor_2026.fbx")
            ?? AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Police Car & Helicopter/Prefabs/Interceptor.prefab");
        rt.policeHeliPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Air_Police_Helicopter_2026/Air_Police_Helicopter_2026.fbx")
            ?? AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Police Car & Helicopter/Prefabs/Helicopter.prefab");
        rt.viceSeaplanePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Air_Vice_Seaplane_2026/Air_Vice_Seaplane_2026.fbx");
        rt.viceBusPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part2/Vehicle_City_Bus_Electric_2026/Vehicle_City_Bus_Electric_2026.fbx");
        rt.viceBoatPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part2/Water_Speedboat_Racing/Water_Speedboat_Racing.fbx");
        rt.gunPrefabs = new[]
        {
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low Poly Guns/Models/Guns/pistol1/pistol1.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low Poly Guns/Models/Guns/smg1/smg1.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low Poly Guns/Models/Guns/shotgun1/shotgun1.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low Poly Guns/Models/Guns/assault1/assault1.fbx")
        };
        rt.uiButtonSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Battle Royale UI - V1.2/UI Sprites/Sprite_DefaultRectangle.png");
        rt.uiRingSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Battle Royale UI - V1.2/UI Sprites/Sprite_White_Circle_Hollow.png");
        rt.uiJoyBgSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Joystick Pack/Sprites/All Axis Backgrounds/AllAxis_Outline_Arrows.png");
        rt.uiJoyKnobSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Joystick Pack/Sprites/Handles/Handle_Ridged.png");
        rt.armourVestSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Battle Royale UI - V1.2/UI Sprites/Sprite_Armour_Vest.png");
        rt.armourPlatePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Battle Royale UI - V1.2/Prefabs/Pickups/ArmourPlate_Pickup.prefab");
        rt.entryHousePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ALP_Assets/country house01/Prefabs/House_Prefab.prefab");
        rt.entryDoorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ALP_Assets/country house01/Prefabs/Door01_pr.prefab");
        rt.destructibleAssetPrefabs = new[]
        {
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part2/Trash_Dumpster_Alley/Trash_Dumpster_Alley.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Fire_Hydrant_Bollard_Set/Fire_Hydrant_Bollard_Set.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OccaSoftware/Low Poly Fantasy Village/Meshes/crate.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/DhivehiHouse01/Exterior/Prefabs/10_detached_corrugated_storage_shed.prefab")
        };

        if (hasDemo)
        {
            BuildConnectedSurroundings(rt, spawnPos);
        }
        else
        {
            BuildEditorPreviewCity(rt);
        }

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
    }

    static Material GetOrCreateSavedMat(string fileName, Texture2D tex, Color col, float smoothness, Vector2 tiling)
    {
        Directory.CreateDirectory("Assets/Settings/Materials");
        string path = $"Assets/Settings/Materials/{fileName}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (mat == null)
        {
            mat = new Material(urpLit);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.shader = urpLit;
        if (tex != null)
        {
            mat.SetTexture("_BaseMap", tex);
            mat.mainTextureScale = tiling;
        }
        mat.SetColor("_BaseColor", col);
        mat.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static void BuildConnectedSurroundings(ViceCityRuntime rt, Vector3 center)
    {
        var world = new GameObject("ConnectedViceWorld");
        float baseY = center.y - 0.12f;

        Material grassMat = GetOrCreateSavedMat("CityGrass", rt.grassTex, new Color(0.28f, 0.56f, 0.24f), 0.08f, new Vector2(45, 45));
        Material roadMat = GetOrCreateSavedMat("CityAsphalt", rt.asphaltTex, new Color(0.16f, 0.17f, 0.19f), 0.03f, new Vector2(2, 40));
        Material potholeMat = GetOrCreateSavedMat("RoadPothole", null, new Color(0.06f, 0.06f, 0.07f), 0.02f, Vector2.one);
        Material sandMat = GetOrCreateSavedMat("BeachSand", rt.sandTex, new Color(0.94f, 0.85f, 0.64f), 0.15f, new Vector2(8, 50));
        Material waterMat = GetOrCreateSavedMat("OceanWater", rt.waterTex, new Color(0.08f, 0.52f, 0.88f), 0.88f, new Vector2(20, 50));
        Material jpBrickMat = GetOrCreateSavedMat("JapaneseBrick", rt.brickTex, new Color(0.76f, 0.42f, 0.34f), 0.25f, new Vector2(3, 5));
        Material railSteelMat = GetOrCreateSavedMat("MumbaiRailSteel", null, new Color(0.55f, 0.58f, 0.62f), 0.85f, Vector2.one);
        Material sleeperMat = GetOrCreateSavedMat("MumbaiRailSleeper", null, new Color(0.32f, 0.25f, 0.2f), 0.15f, Vector2.one);
        Material stationMat = GetOrCreateSavedMat("MumbaiStationRoof", null, new Color(0.18f, 0.32f, 0.58f), 0.45f, Vector2.one);
        Material seaLinkMat = GetOrCreateSavedMat("SeaLinkConcrete", null, new Color(0.88f, 0.89f, 0.92f), 0.35f, Vector2.one);

        void MakeBox(string n, Vector3 p, Vector3 s, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = n; g.transform.SetParent(world.transform, false);
            g.transform.position = p; g.transform.localScale = s;
            g.GetComponent<Renderer>().sharedMaterial = m;
        }

        // Solid 1200x1200 base land underneath & surrounding Demonstration.unity so nothing ever floats!
        MakeBox("MainLandBase", new Vector3(center.x - 100f, baseY - 0.5f, center.z), new Vector3(900f, 1f, 1100f), grassMat);
        // Vice Beach & Shimmering Ocean to the East
        MakeBox("ViceBeachLand", new Vector3(center.x + 260f, baseY - 0.45f, center.z), new Vector3(120f, 1f, 1100f), sandMat);
        MakeBox("ViceOceanWater", new Vector3(center.x + 520f, baseY - 0.7f, center.z), new Vector3(420f, 1f, 1150f), waterMat);
        // Vice Beach Waves along shoreline (X = +318)
        Material waveMat = GetOrCreateSavedMat("BeachWaveFoam", null, new Color(0.86f, 0.95f, 1f, 0.92f), 0.7f, Vector2.one);
        for (int w = 0; w < 8; w++)
        {
            var wv = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wv.name = "BeachWave_" + w;
            wv.transform.SetParent(world.transform, false);
            wv.transform.position = new Vector3(center.x + 318f, baseY + 0.08f, center.z - 220f + w * 64f);
            wv.transform.localScale = new Vector3(5.5f, 0.12f, 56f);
            Object.DestroyImmediate(wv.GetComponent<Collider>());
            wv.GetComponent<Renderer>().sharedMaterial = waveMat;
        }
        // Vice River & Highway Bridge
        MakeBox("ViceRiverWater", new Vector3(center.x + 170f, baseY - 0.65f, center.z), new Vector3(55f, 1f, 1100f), waterMat);

        // Connected 5x5 Boulevard Grid extending outward from Demonstration.unity + Road Markers
        Material whiteLineMat = GetOrCreateSavedMat("RoadStripeWhite", null, Color.white, 0.4f, Vector2.one);
        Material yellowLineMat = GetOrCreateSavedMat("RoadStripeYellow", null, new Color(0.98f, 0.8f, 0.12f), 0.4f, Vector2.one);
        float[] offsets = { -240f, -120f, 0f, 120f, 240f };
        foreach (float o in offsets)
        {
            MakeBox("ExtRoad_NS_" + o, new Vector3(center.x + o, baseY + 0.02f, center.z), new Vector3(16f, 0.1f, 880f), roadMat);
            MakeBox("ExtRoad_EW_" + o, new Vector3(center.x + 40f, baseY + 0.02f, center.z + o), new Vector3(680f, 0.1f, 16f), roadMat);
            for (float s = -280f; s <= 280f; s += 22f)
            {
                var dNS = GameObject.CreatePrimitive(PrimitiveType.Cube);
                dNS.name = "MarkerNS"; dNS.transform.SetParent(world.transform, false);
                dNS.transform.position = new Vector3(center.x + o, baseY + 0.08f, center.z + s);
                dNS.transform.localScale = new Vector3(0.35f, 0.02f, 9f);
                Object.DestroyImmediate(dNS.GetComponent<Collider>());
                dNS.GetComponent<Renderer>().sharedMaterial = yellowLineMat;

                var dEW = GameObject.CreatePrimitive(PrimitiveType.Cube);
                dEW.name = "MarkerEW"; dEW.transform.SetParent(world.transform, false);
                dEW.transform.position = new Vector3(center.x + s, baseY + 0.08f, center.z + o);
                dEW.transform.localScale = new Vector3(9f, 0.02f, 0.35f);
                Object.DestroyImmediate(dEW.GetComponent<Collider>());
                dEW.GetComponent<Renderer>().sharedMaterial = whiteLineMat;
            }
        }

        // Japanese Otaku City (Akihabara District) placed right beside Downtown with URP materials
        if (rt.akihabaraPrefab != null)
        {
            var aki = (GameObject)PrefabUtility.InstantiatePrefab(rt.akihabaraPrefab, world.transform);
            aki.name = "JapaneseOtakuCity_Akihabara";
            aki.transform.position = new Vector3(center.x - 95f, baseY + 0.05f, center.z + 55f);
            aki.transform.localScale = Vector3.one * 0.9f;
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit != null)
            {
                foreach (var r in aki.GetComponentsInChildren<Renderer>(true))
                {
                    foreach (var m in r.sharedMaterials)
                    {
                        if (m != null && !m.shader.name.Contains("Universal Render Pipeline"))
                        {
                            Texture t = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
                            Color c = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
                            m.shader = urpLit;
                            if (t != null && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", t);
                            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
                            EditorUtility.SetDirty(m);
                        }
                    }
                }
            }
        }

        // Brick-Type Japanese District Buildings along Akihabara (clear of -42 railway!)
        for (int jb = 0; jb < 6; jb++)
        {
            float jx = center.x - 82f - (jb % 2) * 32f;
            float jz = center.z + 28f + (jb / 2) * 28f;
            float jh = 16f + (jb % 3) * 8f;
            var jBldg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            jBldg.name = "JapaneseBrickBuilding_" + jb;
            jBldg.transform.SetParent(world.transform, false);
            jBldg.transform.position = new Vector3(jx, baseY + jh * 0.5f, jz);
            jBldg.transform.localScale = new Vector3(16f, jh, 18f);
            jBldg.GetComponent<Renderer>().sharedMaterial = jpBrickMat;
        }

        // Densely populate ALL green areas with Cartoon City FREE buildings & palms
        if (rt.cityBuildingPrefabs != null && rt.cityBuildingPrefabs.Length > 0)
        {
            int bi = 0;
            float[] bx = { -280f, -200f, -155f, -85f, -35f, 35f, 85f, 145f };
            float[] bz = { -260f, -180f, -90f, -45f, 45f, 90f, 180f, 260f };
            foreach (float dx in bx)
            {
                foreach (float dz in bz)
                {
                    if (Mathf.Abs(dx) < 55f && Mathf.Abs(dz) < 55f) continue; // keep Demonstration.unity core clear
                    if (Mathf.Abs(dx + 42f) < 26f) continue; // keep Mumbai Western Railway tracks 100% clear of buildings!
                    if (Mathf.Abs(dx + 175f) < 45f && Mathf.Abs(dz - 115f) < 45f) continue; // keep Akihabara clear
                    var prefab = rt.cityBuildingPrefabs[bi % rt.cityBuildingPrefabs.Length];
                    if (prefab != null)
                    {
                        var b = (GameObject)PrefabUtility.InstantiatePrefab(prefab, world.transform);
                        b.transform.position = new Vector3(center.x + dx, baseY + 0.05f, center.z + dz);
                        b.transform.rotation = Quaternion.Euler(0f, (bi % 4) * 90f, 0f);
                        b.transform.localScale = Vector3.one * 1.35f;
                    }
                    if (rt.cityPalmPrefab != null && bi % 2 == 0)
                    {
                        var p = (GameObject)PrefabUtility.InstantiatePrefab(rt.cityPalmPrefab, world.transform);
                        p.transform.position = new Vector3(center.x + dx + 16f, baseY + 0.05f, center.z + dz + 14f);
                        p.transform.localScale = Vector3.one * 1.45f;
                    }
                    bi++;
                }
            }
        }

        // Palms along Vice Beach / Juhu & Marine Drive
        if (rt.cityPalmPrefab != null)
        {
            for (float dz = -240f; dz <= 240f; dz += 45f)
            {
                var p = (GameObject)PrefabUtility.InstantiatePrefab(rt.cityPalmPrefab, world.transform);
                p.transform.position = new Vector3(center.x + 225f, baseY + 0.05f, center.z + dz);
                p.transform.localScale = Vector3.one * 1.6f;
            }
        }

        // ==================== MUMBAI WESTERN RAILWAY (BORIVALI TO CHURCHGATE) ====================
        float railX = center.x - 42f;
        MakeBox("Mumbai_Rail_Ballast", new Vector3(railX, baseY + 0.06f, center.z), new Vector3(12f, 0.18f, 820f), sleeperMat);
        // 4 Steel Rails (Northbound + Southbound tracks)
        float[] trackOffsets = { -3.5f, -1.8f, 1.8f, 3.5f };
        foreach (float tx in trackOffsets)
            MakeBox("Mumbai_Rail_" + tx, new Vector3(railX + tx, baseY + 0.22f, center.z), new Vector3(0.22f, 0.14f, 820f), railSteelMat);
        // Cross sleepers
        for (float sz = -380f; sz <= 380f; sz += 6f)
        {
            var slp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slp.name = "Sleeper"; slp.transform.SetParent(world.transform, false);
            slp.transform.position = new Vector3(railX, baseY + 0.16f, center.z + sz);
            slp.transform.localScale = new Vector3(10.5f, 0.08f, 0.45f);
            Object.DestroyImmediate(slp.GetComponent<Collider>());
            slp.GetComponent<Renderer>().sharedMaterial = sleeperMat;
        }

        // 5 Mumbai Western Line Stations: Borivali (+340), Andheri (+170), Bandra (+45), Dadar (-150), Churchgate (-340)
        // 5 Mumbai Western Line Stations upgraded with Japanese_Station prefabs
        var stPlatformPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/Station_Platform.prefab");
        var stShelterPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Wooden_Shelter_Flat_01.prefab");
        var stSignFramePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Overhead_Sign_Frame.prefab");
        var stBenchPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Bench_01.prefab");
        var stTicketPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Ticket_Machine.prefab");
        var stClockPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Clock_01.prefab");
        var stSignalPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Rail_signal_01.prefab");
        var stLampPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Lamp_01.prefab");

        Shader urpLitShader = Shader.Find("Universal Render Pipeline/Lit");
        void PlaceAsset(GameObject prefab, Transform parent, Vector3 localPos, Quaternion localRot, Vector3 scale)
        {
            if (prefab == null) return;
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
            go.transform.localScale = scale;
            if (urpLitShader != null)
            {
                foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                {
                    foreach (var m in r.sharedMaterials)
                    {
                        if (m == null) continue;
                        if (!m.shader.name.Contains("Universal Render Pipeline"))
                        {
                            Texture t = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
                            Color c = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
                            m.shader = urpLitShader;
                            if (t != null && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", t);
                            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
                            EditorUtility.SetDirty(m);
                        }
                        if (m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap") == null && m.HasProperty("_BaseColor"))
                        {
                            Color bc = m.GetColor("_BaseColor");
                            if (bc.r > 0.88f && bc.g > 0.88f && bc.b > 0.88f)
                            {
                                string ln = (go.name + "_" + r.name).ToLowerInvariant();
                                Color nat = (ln.Contains("shrub") || ln.Contains("tree") || ln.Contains("grass") || ln.Contains("bush"))
                                    ? new Color(0.18f, 0.48f, 0.16f)
                                    : (ln.Contains("rock") || ln.Contains("stone") ? new Color(0.45f, 0.46f, 0.48f)
                                    : (ln.Contains("flower") || ln.Contains("poppy") ? new Color(0.92f, 0.25f, 0.35f)
                                    : new Color(0.78f, 0.72f, 0.62f)));
                                m.SetColor("_BaseColor", nat);
                                EditorUtility.SetDirty(m);
                            }
                        }
                    }
                }
            }
        }

        string[] stNames = { "BORIVALI", "ANDHERI", "BANDRA", "DADAR", "CHURCHGATE" };
        float[] stZ = { 340f, 170f, 45f, -150f, -340f };
        for (int si = 0; si < stNames.Length; si++)
        {
            var st = new GameObject("Station_" + stNames[si]);
            st.transform.SetParent(world.transform, false);
            st.transform.position = new Vector3(railX, baseY, center.z + stZ[si]);

            if (stPlatformPrefab != null)
            {
                PlaceAsset(stPlatformPrefab, st.transform, new Vector3(-7.8f, 0f, 0f), Quaternion.identity, new Vector3(1.2f, 1f, 2.2f));
                PlaceAsset(stPlatformPrefab, st.transform, new Vector3(7.8f, 0f, 0f), Quaternion.Euler(0, 180f, 0), new Vector3(1.2f, 1f, 2.2f));
                PlaceAsset(stShelterPrefab, st.transform, new Vector3(-8.5f, 1.05f, 0f), Quaternion.identity, Vector3.one * 1.3f);
                PlaceAsset(stShelterPrefab, st.transform, new Vector3(8.5f, 1.05f, 0f), Quaternion.Euler(0, 180f, 0), Vector3.one * 1.3f);
                PlaceAsset(stSignFramePrefab, st.transform, new Vector3(0f, 1.1f, -12f), Quaternion.identity, Vector3.one * 1.4f);
                PlaceAsset(stBenchPrefab, st.transform, new Vector3(-8.2f, 1.05f, -5f), Quaternion.Euler(0, 90f, 0), Vector3.one * 1.2f);
                PlaceAsset(stBenchPrefab, st.transform, new Vector3(8.2f, 1.05f, 5f), Quaternion.Euler(0, -90f, 0), Vector3.one * 1.2f);
                PlaceAsset(stTicketPrefab, st.transform, new Vector3(-9.5f, 1.05f, 9f), Quaternion.Euler(0, 90f, 0), Vector3.one * 1.2f);
                PlaceAsset(stClockPrefab, st.transform, new Vector3(-7.5f, 4.2f, 0f), Quaternion.identity, Vector3.one * 1.3f);
                PlaceAsset(stSignalPrefab, st.transform, new Vector3(4.8f, 0.2f, -19f), Quaternion.identity, Vector3.one * 1.3f);
                PlaceAsset(stLampPrefab, st.transform, new Vector3(-7.5f, 1.05f, 14f), Quaternion.identity, Vector3.one * 1.2f);
            }
            else
            {
                var platL = GameObject.CreatePrimitive(PrimitiveType.Cube);
                platL.transform.SetParent(st.transform, false);
                platL.transform.localPosition = new Vector3(-8.5f, 0.55f, 0);
                platL.transform.localScale = new Vector3(4.8f, 1.1f, 36f);
                platL.GetComponent<Renderer>().sharedMaterial = seaLinkMat;
            }

            var signGo = new GameObject("Sign_" + stNames[si]);
            signGo.transform.SetParent(st.transform, false);
            signGo.transform.localPosition = new Vector3(0, 6.8f, -18.2f);
            var tm = signGo.AddComponent<TextMesh>();
            tm.text = stNames[si];
            tm.fontSize = 48; tm.characterSize = 0.38f; tm.anchor = TextAnchor.MiddleCenter;
            tm.color = new Color(1f, 0.85f, 0.15f);
        }

        // New Country Houses (ALP_Assets), Island Coastal Houses (DhivehiHouse01), Fantasy Village (OccaSoftware), & Polytope Studio Trees/Rocks
        var alpHouse1 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ALP_Assets/country house01/Prefabs/House_Prefab.prefab");
        var alpHouse2 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ALP_Assets/country house01/Prefabs/House_Green_Prefab.prefab");
        var dhivehiHouse = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/DhivehiHouse01/IslandCourtyards/Prefabs/House and veranda.prefab");
        var occaHouse1 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OccaSoftware/Low Poly Fantasy Village/Meshes/House1.fbx");
        var occaHouse2 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OccaSoftware/Low Poly Fantasy Village/Meshes/House2.fbx");
        var occaHouse3 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OccaSoftware/Low Poly Fantasy Village/Meshes/House3.fbx");
        var occaBoat = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OccaSoftware/Low Poly Fantasy Village/Meshes/boat.fbx");
        var ptFruitTree = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Fruit_Tree_01_green.prefab");
        var ptPineTree = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Trees/PT_Pine_Tree_03_green.prefab");
        var ptShrub = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Shrubs/PT_Generic_Shrub_01_green.prefab");
        var ptFlower = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Flowers/PT_Poppy_02.prefab");
        var ptRock = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Rocks/PT_Generic_Rock_01.prefab");

        // Coastal Juhu/Bandra villas, Dense Suburban Housing with Varied Real-World Heights & District Colors
        Color[] realHouseTints = {
            new Color(0.95f, 0.89f, 0.78f), // Mumbai sandstone cream
            new Color(0.88f, 0.68f, 0.54f), // Terracotta coral
            new Color(0.84f, 0.87f, 0.92f), // Coastal concrete white-blue
            new Color(0.92f, 0.81f, 0.58f), // Colonial ochre
            new Color(0.76f, 0.84f, 0.76f)  // Bandra pastel sage
        };
        for (int i = 0; i < 10; i++)
        {
            float zOff = -240f + i * 58f;
            float h1 = 1.05f + (i % 4) * 0.25f;
            float h2 = 1.15f + ((i + 2) % 4) * 0.22f;
            Color tint = realHouseTints[i % realHouseTints.Length];
            var mpb = new MaterialPropertyBlock();
            mpb.SetColor("_BaseColor", tint);

            void PlaceTintedHouse(GameObject prefab, Vector3 pos, Quaternion rot, Vector3 scl)
            {
                if (prefab == null) return;
                PlaceAsset(prefab, world.transform, pos, rot, scl);
                var last = world.transform.GetChild(world.transform.childCount - 1);
                foreach (var r in last.GetComponentsInChildren<Renderer>(true))
                    r.SetPropertyBlock(mpb);
            }

            PlaceTintedHouse(dhivehiHouse, new Vector3(center.x + 215f, baseY + 0.05f, center.z + zOff), Quaternion.Euler(0, -90f, 0), new Vector3(1.15f, 1.15f * h1, 1.15f));
            PlaceTintedHouse(i % 2 == 0 ? alpHouse1 : alpHouse2, new Vector3(center.x - 165f, baseY + 0.05f, center.z + zOff), Quaternion.Euler(0, 90f, 0), new Vector3(1.3f, 1.3f * h2, 1.3f));
            PlaceTintedHouse(i % 2 == 0 ? alpHouse2 : alpHouse1, new Vector3(center.x + 75f, baseY + 0.05f, center.z + zOff + 18f), Quaternion.Euler(0, 180f, 0), new Vector3(1.25f, 1.25f * h1, 1.25f));
            PlaceTintedHouse(i % 3 == 0 ? occaHouse1 : (i % 3 == 1 ? occaHouse2 : occaHouse3), new Vector3(center.x - 210f, baseY + 0.05f, center.z + zOff + 25f), Quaternion.Euler(0, 90f, 0), new Vector3(1.85f, 1.85f * h2, 1.85f));
            PlaceTintedHouse(occaHouse2, new Vector3(center.x - 82f, baseY + 0.05f, center.z + zOff - 14f), Quaternion.Euler(0, -90f, 0), new Vector3(1.75f, 1.75f * h1, 1.75f));
            // Boats placed strictly in deep blue Ocean Water (X > +330) and River Water (X = +170), NEVER on Sand!
            PlaceAsset(occaBoat, world.transform, new Vector3(center.x + 375f, baseY - 0.15f, center.z + zOff + 15f), Quaternion.Euler(0, 25f, 0), Vector3.one * 1.6f);
            PlaceAsset(ptFruitTree, world.transform, new Vector3(center.x - 140f, baseY + 0.05f, center.z + zOff + 20f), Quaternion.identity, Vector3.one * 1.4f);
            PlaceAsset(ptPineTree, world.transform, new Vector3(center.x - 70f, baseY + 0.05f, center.z + zOff + 15f), Quaternion.identity, Vector3.one * 1.5f);
            PlaceAsset(ptShrub, world.transform, new Vector3(center.x - 24f, baseY + 0.05f, center.z + zOff + 8f), Quaternion.identity, Vector3.one * 1.3f);
            PlaceAsset(ptFlower, world.transform, new Vector3(center.x + 28f, baseY + 0.05f, center.z + zOff - 10f), Quaternion.identity, Vector3.one * 1.5f);
            PlaceAsset(ptRock, world.transform, new Vector3(center.x + 235f, baseY + 0.05f, center.z + zOff - 12f), Quaternion.identity, Vector3.one * 1.4f);
            if (rt.cityPropPrefabs != null && rt.cityPropPrefabs.Length > 0)
                PlaceAsset(rt.cityPropPrefabs[i % rt.cityPropPrefabs.Length], world.transform, new Vector3(center.x + 14f, baseY + 0.05f, center.z + zOff), Quaternion.identity, Vector3.one * 1.2f);
        }

        // ViceCity2026 Landmarks, Skyscrapers, Hotels, Villas, Beach Towers, Yachts & Palm/Jacaranda Trees
        var vcBank = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Gov_Vice_Central_Bank/Gov_Vice_Central_Bank.fbx");
        var vcPoliceHQ = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Gov_Police_HQ_2026/Gov_Police_HQ_2026.fbx");
        var vcTowerPink = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part2/Skyscraper_Neo_Deco_Pink/Skyscraper_Neo_Deco_Pink.fbx");
        var vcTowerCyber = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part2/Skyscraper_Vice_Cyber_Tower/Skyscraper_Vice_Cyber_Tower.fbx");
        var vcHotel = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part2/Hotel_Ocean_Drive_2026/Hotel_Ocean_Drive_2026.fbx");
        var vcNightclub = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Biz_Beach_Nightclub/Biz_Beach_Nightclub.fbx");
        var vcCasino = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Biz_Neon_Cinema_Casino/Biz_Neon_Cinema_Casino.fbx");
        var vcMansion = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part2/Villa_Pool_Mansion/Villa_Pool_Mansion.fbx");
        var vcLifeguard = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Beach_Lifeguard_Tower_2026/Beach_Lifeguard_Tower_2026.fbx");
        var vcTikiBar = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Beach_Tiki_Juice_Bar/Beach_Tiki_Juice_Bar.fbx");
        var vcYacht = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part2/Water_Luxury_Yacht_2026/Water_Luxury_Yacht_2026.fbx");
        var vcPalm = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part2/Tree_Miami_Palm_Tall/Tree_Miami_Palm_Tall.fbx");
        var vcJacaranda = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part2/Tree_Jacaranda_Purple/Tree_Jacaranda_Purple.fbx");

        PlaceAsset(vcBank, world.transform, new Vector3(center.x + 28f, baseY + 0.05f, center.z + 24f), Quaternion.Euler(0, -90f, 0), Vector3.one);
        PlaceAsset(vcPoliceHQ, world.transform, new Vector3(center.x - 108f, baseY + 0.05f, center.z - 55f), Quaternion.Euler(0, 90f, 0), Vector3.one);
        PlaceAsset(vcTowerPink, world.transform, new Vector3(center.x + 65f, baseY + 0.05f, center.z - 65f), Quaternion.identity, Vector3.one);
        PlaceAsset(vcTowerCyber, world.transform, new Vector3(center.x + 65f, baseY + 0.05f, center.z + 75f), Quaternion.identity, Vector3.one);
        PlaceAsset(vcHotel, world.transform, new Vector3(center.x + 195f, baseY + 0.05f, center.z - 55f), Quaternion.Euler(0, -90f, 0), Vector3.one);
        PlaceAsset(vcNightclub, world.transform, new Vector3(center.x + 195f, baseY + 0.05f, center.z + 65f), Quaternion.Euler(0, -90f, 0), Vector3.one);
        PlaceAsset(vcCasino, world.transform, new Vector3(center.x - 105f, baseY + 0.05f, center.z + 110f), Quaternion.Euler(0, 90f, 0), Vector3.one);
        PlaceAsset(vcMansion, world.transform, new Vector3(center.x - 155f, baseY + 0.05f, center.z - 125f), Quaternion.identity, Vector3.one);
        PlaceAsset(vcLifeguard, world.transform, new Vector3(center.x + 265f, baseY + 0.05f, center.z + 15f), Quaternion.Euler(0, -90f, 0), Vector3.one);
        PlaceAsset(vcTikiBar, world.transform, new Vector3(center.x + 250f, baseY + 0.05f, center.z - 35f), Quaternion.Euler(0, -90f, 0), Vector3.one);
        PlaceAsset(vcYacht, world.transform, new Vector3(center.x + 395f, baseY - 0.1f, center.z + 40f), Quaternion.Euler(0, 20f, 0), Vector3.one);
        for (int pt = 0; pt < 6; pt++)
        {
            PlaceAsset(pt % 2 == 0 ? vcPalm : vcJacaranda, world.transform, new Vector3(center.x + 15f, baseY + 0.05f, center.z - 120f + pt * 52f), Quaternion.identity, Vector3.one);
        }

        // Potholes scattered along Mumbai roads + Zebra Crosswalks
        for (int ph = 0; ph < 18; ph++)
        {
            float px = center.x + ((ph % 3) - 1) * 120f + ((ph * 37 % 7) - 3) * 0.9f;
            float pz = center.z - 220f + ph * 26f;
            var hole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hole.name = "RoadPothole_" + ph; hole.transform.SetParent(world.transform, false);
            hole.transform.position = new Vector3(px, baseY + 0.075f, pz);
            hole.transform.localScale = new Vector3(1.6f + (ph % 3) * 0.45f, 0.02f, 1.3f + (ph % 2) * 0.5f);
            Object.DestroyImmediate(hole.GetComponent<Collider>());
            hole.GetComponent<Renderer>().sharedMaterial = potholeMat;
        }

        // Bandra-Worli Sea Link Cable-Stayed Bridge over ViceRiverWater (X = +170)
        var seaLink = new GameObject("Bandra_Worli_SeaLink");
        seaLink.transform.SetParent(world.transform, false);
        seaLink.transform.position = new Vector3(center.x + 170f, baseY + 1.2f, center.z + 20f);
        var deck = GameObject.CreatePrimitive(PrimitiveType.Cube);
        deck.transform.SetParent(seaLink.transform, false);
        deck.transform.localScale = new Vector3(110f, 0.9f, 18f);
        deck.GetComponent<Renderer>().sharedMaterial = roadMat;
        for (int p = -1; p <= 1; p += 2)
        {
            var pylon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pylon.transform.SetParent(seaLink.transform, false);
            pylon.transform.localPosition = new Vector3(p * 22f, 18f, 0);
            pylon.transform.localScale = new Vector3(2.6f, 36f, 16f);
            pylon.GetComponent<Renderer>().sharedMaterial = seaLinkMat;
        }

        // Western Express Highway Elevated Flyover (avoids road crossings between Andheri & Bandra!)
        var flyover = new GameObject("Mumbai_Highway_Flyover");
        flyover.transform.SetParent(world.transform, false);
        flyover.transform.position = new Vector3(center.x + 120f, baseY + 7.2f, center.z + 60f);
        var flyDeck = GameObject.CreatePrimitive(PrimitiveType.Cube);
        flyDeck.transform.SetParent(flyover.transform, false);
        flyDeck.transform.localScale = new Vector3(14f, 0.9f, 160f);
        flyDeck.GetComponent<Renderer>().sharedMaterial = roadMat;
        for (int side = -1; side <= 1; side += 2)
        {
            var ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ramp.transform.SetParent(flyover.transform, false);
            ramp.transform.localPosition = new Vector3(0f, -3.6f, side * 102f);
            ramp.transform.localRotation = Quaternion.Euler(side * 9.5f, 0f, 0f);
            ramp.transform.localScale = new Vector3(14f, 0.9f, 46f);
            ramp.GetComponent<Renderer>().sharedMaterial = roadMat;

            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillar.transform.SetParent(flyover.transform, false);
            pillar.transform.localPosition = new Vector3(0f, -3.6f, side * 45f);
            pillar.transform.localScale = new Vector3(3.2f, 7.2f, 3.2f);
            pillar.GetComponent<Renderer>().sharedMaterial = seaLinkMat;
        }

        // Gateway of India Landmark at Colaba / Churchgate (South)
        var gateway = new GameObject("Gateway_Of_India_Colaba");
        gateway.transform.SetParent(world.transform, false);
        gateway.transform.position = new Vector3(center.x + 215f, baseY, center.z - 335f);
        Material gatewayMat = GetOrCreateSavedMat("GatewayBasalt", null, new Color(0.84f, 0.72f, 0.52f), 0.15f, Vector2.one);
        for (int gp = -1; gp <= 1; gp += 2)
        {
            var pier = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pier.transform.SetParent(gateway.transform, false);
            pier.transform.localPosition = new Vector3(gp * 6.5f, 9f, 0f);
            pier.transform.localScale = new Vector3(4.5f, 18f, 6f);
            pier.GetComponent<Renderer>().sharedMaterial = gatewayMat;
        }
        var archTop = GameObject.CreatePrimitive(PrimitiveType.Cube);
        archTop.transform.SetParent(gateway.transform, false);
        archTop.transform.localPosition = new Vector3(0f, 16.5f, 0f);
        archTop.transform.localScale = new Vector3(18f, 5.5f, 6.2f);
        archTop.GetComponent<Renderer>().sharedMaterial = gatewayMat;
    }

    static void BuildEditorPreviewCity(ViceCityRuntime rt)
    {
        var envRoot = new GameObject("ViceCity_Environment");

        // Populate blocks with Cartoon City FREE prefabs (all use saved .mat assets) visible in Unity Editor!
        if (rt.cityBuildingPrefabs != null)
        {
            int bi = 0;
            float[] bx = { -165f, -55f, 55f, 165f };
            float[] bz = { -165f, -55f, 55f, 165f };
            foreach (float x in bx)
            {
                foreach (float z in bz)
                {
                    var prefab = rt.cityBuildingPrefabs[bi % rt.cityBuildingPrefabs.Length];
                    if (prefab != null)
                    {
                        var b = (GameObject)PrefabUtility.InstantiatePrefab(prefab, envRoot.transform);
                        b.transform.position = new Vector3(x, 0f, z);
                        b.transform.rotation = Quaternion.Euler(0f, (bi % 4) * 90f, 0f);
                        b.transform.localScale = Vector3.one * 1.45f;
                    }
                    if (rt.cityPalmPrefab != null)
                    {
                        var p = (GameObject)PrefabUtility.InstantiatePrefab(rt.cityPalmPrefab, envRoot.transform);
                        p.transform.position = new Vector3(x + 22f, 0f, z + 18f);
                        p.transform.localScale = Vector3.one * 1.5f;
                    }
                    bi++;
                }
            }
        }
    }
}
