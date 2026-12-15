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
        PlayerSettings.bundleVersion = "2.0.7";
        PlayerSettings.Android.bundleVersionCode = 10;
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
        var splashImp = AssetImporter.GetAtPath("Assets/Textures/splash_screen.png") as TextureImporter;
        if (splashImp != null)
        {
            splashImp.textureType = TextureImporterType.GUI;
            splashImp.npotScale = TextureImporterNPOTScale.None;
            splashImp.mipmapEnabled = false;
            splashImp.isReadable = true;
            splashImp.SaveAndReimport();
        }
        var splashTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/splash_screen.png");
        if (splashTex != null)
        {
            var psObj = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (psObj != null && psObj.Length > 0)
            {
                var so = new SerializedObject(psObj[0]);
                var prop = so.FindProperty("androidSplashScreen");
                if (prop != null) prop.objectReferenceValue = splashTex;
                var scaleProp = so.FindProperty("AndroidSplashScreenScale");
                if (scaleProp != null) scaleProp.intValue = 2; // ScaleToFill
                so.ApplyModifiedPropertiesWithoutUndo();
            }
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

    public static void CreateMainCityScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        // Pure Vice City 2026 Map (Cartoon City Demonstration.unity & Japan City excluded!)
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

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

        Vector3 spawnPos = new Vector3(0.5f, 0.1f, -9f);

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
        rt.useExistingCartoonCity = true;
        rt.playerSpawnPos = spawnPos;
        rt.isNight = false;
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
        rt.hypercarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Hypercar Celestia/Prefab/Hypercar Celestia col.prefab");
        rt.classicCarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1950s Classic Car #6 Variant/URP/Prefabs/1950sClassicCar#6.prefab");
        rt.heliPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low Poly Helicopters Pack Free/Prefabs/Heli_1.prefab");
        rt.heli2Prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low Poly Helicopters Pack Free/Prefabs/Heli_2.prefab");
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
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ZRNAssets/Cars/Models/Car_Hatchback_01.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ZRNAssets/Cars/Models/Car_Kei_01.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ZRNAssets/Cars/Models/Car_Sedan_02.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ZRNAssets/Cars/Models/Car_TAXI_02.fbx")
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
        rt.otakuTaxiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ZRNAssets/Cars/Models/Car_TAXI_01.fbx");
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
        rt.policeCarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Police Car & Helicopter/Prefabs/Interceptor.prefab");
        rt.policeHeliPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Police Car & Helicopter/Prefabs/Helicopter.prefab");
        rt.viceSeaplanePrefab = null;
        rt.viceBusPrefab = null;
        rt.viceBoatPrefab = null;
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
        rt.splashScreenTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/splash_screen.png");
        rt.destructibleAssetPrefabs = new[]
        {
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part2/Trash_Dumpster_Alley/Trash_Dumpster_Alley.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ViceCity2026/Part1/Fire_Hydrant_Bollard_Set/Fire_Hydrant_Bollard_Set.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OccaSoftware/Low Poly Fantasy Village/Meshes/crate.fbx"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/DhivehiHouse01/Exterior/Prefabs/10_detached_corrugated_storage_shed.prefab")
        };

        BuildConnectedSurroundings(rt, spawnPos);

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
        Material roadMat = GetOrCreateSavedMat("CityAsphalt", rt.asphaltTex, new Color(0.24f, 0.25f, 0.28f), 0.0f, new Vector2(1, 20));
        Material urbanGroundMat = GetOrCreateSavedMat("UrbanMatteGround", null, new Color(0.30f, 0.32f, 0.35f), 0.0f, Vector2.one);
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

        // Matte non-reflective urban ground base (library assets used for all roads, bridges, rails, houses & buildings!)
        MakeBox("MainLandBase", new Vector3(center.x - 140f, baseY - 0.5f, center.z), new Vector3(760f, 1f, 920f), urbanGroundMat);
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

        // Roads come exclusively from Japan City (PQ_Remake_AKIHABARA.fbx) â€” no custom cube roads!

        // Cover ENTIRE green land with dense 95m-spaced Japan City (PQ_Remake_AKIHABARA) roads, buildings, bridges & props!
        Shader urpLitShader = Shader.Find("Universal Render Pipeline/Lit");
        void PlaceAsset(GameObject prefab, Transform parent, Vector3 localPos, Quaternion localRot, Vector3 scale)
        {
            if (prefab == null) return;
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
            go.transform.localScale = scale;
            go.isStatic = true;
            // Enforce realistic real-world height ratios for houses & street props
            if (go.name.Contains("House") || go.name.Contains("Dhivehi"))
            {
                var rends = go.GetComponentsInChildren<Renderer>(true);
                if (rends.Length > 0)
                {
                    Bounds hb = rends[0].bounds;
                    for (int ri = 1; ri < rends.Length; ri++) hb.Encapsulate(rends[ri].bounds);
                    if (hb.size.y > 0.1f && hb.size.y < 7.5f)
                        go.transform.localScale *= (7.5f / hb.size.y);
                    else if (hb.size.y > 16f)
                        go.transform.localScale *= (15.0f / hb.size.y);
                }
            }
            else if (go.name.Contains("SM_Lamp") || go.name.Contains("SM_Bench") || go.name.Contains("SM_TrashCan"))
            {
                var rends = go.GetComponentsInChildren<Renderer>(true);
                if (rends.Length > 0)
                {
                    Bounds pb = rends[0].bounds;
                    for (int ri = 1; ri < rends.Length; ri++) pb.Encapsulate(rends[ri].bounds);
                    float tgtH = go.name.Contains("Lamp") ? 4.8f : (go.name.Contains("Bench") ? 0.95f : 1.05f);
                    if (pb.size.y > 0.05f) go.transform.localScale *= (tgtH / pb.size.y);
                }
            }
            if (go.name.Contains("AKIHABARA") || go.name.Contains("bridge") || go.name.Contains("Platform"))
            {
                foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (mf.sharedMesh != null && mf.gameObject.GetComponent<Collider>() == null)
                    {
                        var r = mf.GetComponent<Renderer>();
                        if (r != null && r.bounds.size.sqrMagnitude > 12f)
                            mf.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
                    }
                }
            }
            else if (go.name.Contains("House") || go.name.Contains("Dhivehi") || go.name.Contains("Building"))
            {
                if (go.GetComponentInChildren<Collider>() == null)
                {
                    var rends = go.GetComponentsInChildren<Renderer>(true);
                    if (rends.Length > 0)
                    {
                        Bounds b = rends[0].bounds;
                        for (int ri = 1; ri < rends.Length; ri++) b.Encapsulate(rends[ri].bounds);
                        var bc = go.AddComponent<BoxCollider>();
                        bc.center = go.transform.InverseTransformPoint(b.center);
                        bc.size = new Vector3(b.size.x / Mathf.Max(0.1f, go.transform.lossyScale.x), b.size.y / Mathf.Max(0.1f, go.transform.lossyScale.y), b.size.z / Mathf.Max(0.1f, go.transform.lossyScale.z));
                    }
                }
            }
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
                        if (go.name.Contains("House_1") || go.name.Contains("House_2") || go.name.Contains("House_3"))
                        {
                            Color bc = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : Color.white;
                            if (bc.r > 0.78f && bc.g > 0.75f && bc.b > 0.68f)
                            {
                                string mn = m.name.ToLowerInvariant();
                                Color fixedCol = mn.Contains("roof") ? new Color(0.56f, 0.28f, 0.22f) : new Color(0.66f, 0.58f, 0.48f);
                                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", fixedCol);
                                if (m.HasProperty("_Color")) m.SetColor("_Color", fixedCol);
                                if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.05f);
                                EditorUtility.SetDirty(m);
                            }
                        }
                    }
                }
            }
        }

        if (rt.akihabaraPrefab != null)
        {
            // Connected Grey Asset Road Grid (Cartoon City road_001 + road_009 intersections tinted clean grey)
            var assetRoadPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Cartoon_City_Free/Prefabs/Roads/road_001.prefab");
            var assetCrossPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Cartoon_City_Free/Prefabs/Roads/road_009.prefab") ?? assetRoadPrefab;
            void TintGreyRoad(GameObject rGo)
            {
                if (rGo == null) return;
                foreach (var rend in rGo.GetComponentsInChildren<Renderer>(true))
                {
                    foreach (var m in rend.sharedMaterials)
                    {
                        if (m == null) continue;
                        string mn = m.name.ToLowerInvariant();
                        if (mn.Contains("road") || mn.Contains("asphalt") || mn.Contains("dark") || mn.Contains("street"))
                        {
                            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", new Color(0.58f, 0.60f, 0.64f));
                            if (m.HasProperty("_Color")) m.SetColor("_Color", new Color(0.58f, 0.60f, 0.64f));
                            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.02f);
                            EditorUtility.SetDirty(m);
                        }
                    }
                }
            }
            if (assetRoadPrefab != null)
            {
                TintGreyRoad(assetRoadPrefab);
                TintGreyRoad(assetCrossPrefab);
                for (float rz = -260f; rz <= 260f; rz += 20f)
                {
                    bool isCross = Mathf.Abs(rz - 20f) < 1f || Mathf.Abs(rz - 140f) < 1f || Mathf.Abs(rz + 140f) < 1f;
                    PlaceAsset(isCross ? assetCrossPrefab : assetRoadPrefab, world.transform, new Vector3(center.x, baseY + 0.14f, center.z + rz), Quaternion.identity, new Vector3(2.0f, 1.0f, 2.0f));
                }
                foreach (float cz in new[] { -140f, 20f, 140f })
                {
                    for (float rx = -200f; rx <= 120f; rx += 20f)
                    {
                        if (Mathf.Abs(rx) < 5f || Mathf.Abs(rx + 42f) < 18f) continue; // keep intersection & railway overpass gap clear
                        PlaceAsset(assetRoadPrefab, world.transform, new Vector3(center.x + rx, baseY + 0.14f, center.z + cz), Quaternion.Euler(0, 90f, 0), new Vector3(2.0f, 1.0f, 2.0f));
                    }
                }
            }
            // Well-spaced, towering Japanese city blocks keeping railway corridor (X = -65..-19) completely clear!
            float[] jx = { -405f, -265f, 130f };
            float[] jz = { -290f, -155f, 0f, 155f, 290f };
            float[] yaws = { 0f, 90f, 180f, 270f };
            float[] scls = { 3.2f, 3.6f, 4.0f, 3.4f };
            int ji = 0;
            foreach (float x in jx)
            {
                foreach (float z in jz)
                {
                    if (Mathf.Abs(x) < 280f && Mathf.Abs(z) < 180f) continue;
                    PlaceAsset(rt.akihabaraPrefab, world.transform, center + new Vector3(x, 0.02f, z), Quaternion.Euler(0f, yaws[ji % yaws.Length], 0f), Vector3.one * scls[ji % scls.Length]);
                    ji++;
                }
            }
        }

        // Realistic-Scale Japan Street Objects (Lamps, Benches, TrashCans) — Bridges placed ONLY at road crossings (<= 20)
        var jpBridge = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OccaSoftware/Low Poly Fantasy Village/Meshes/bridge.fbx");
        var jpLamp = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Lamp_01.prefab");
        var jpBench = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Bench_01.prefab");
        var jpTrash = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_TrashCan_01.prefab");
        for (int br = -3; br <= 3; br++)
        {
            PlaceAsset(jpLamp, world.transform, new Vector3(center.x - 10.5f, baseY + 0.05f, center.z + br * 36f), Quaternion.identity, Vector3.one * 1.15f);
            PlaceAsset(jpBench, world.transform, new Vector3(center.x + 11.2f, baseY + 0.05f, center.z + br * 36f + 6f), Quaternion.Euler(0, -90f, 0), Vector3.one * 1.0f);
            PlaceAsset(jpTrash, world.transform, new Vector3(center.x + 11.2f, baseY + 0.05f, center.z + br * 36f + 10f), Quaternion.identity, Vector3.one * 0.95f);
        }

        // Populate blank grey areas with random Village Houses & Japanese City Assets only (no custom cubes!)
        var fillPrefabs = new[]
        {
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OccaSoftware/Low Poly Fantasy Village/Prefabs/House_1.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OccaSoftware/Low Poly Fantasy Village/Prefabs/House_2.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OccaSoftware/Low Poly Fantasy Village/Prefabs/House_3.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ALP_Assets/country house01/Prefabs/House_Prefab.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ALP_Assets/country house01/Prefabs/House_Green_Prefab.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/DhivehiHouse01/Prefabs/Dhivehi_House_01.prefab"),
            rt.akihabaraPrefab
        };
        float[] fillX = { -115f, -82f, 48f, 78f, 108f, 134f, 214f };
        float[] fillZ = { -240f, -200f, -172f, -100f, -64f, -24f, 56f, 92f, 172f, 212f, 250f };
        int fi = 0;
        foreach (float fx in fillX)
        {
            foreach (float fz in fillZ)
            {
                if (fx > 15f && fx < 45f && fz > 10f && fz < 60f) continue;
                if (Mathf.Abs(fz - 20f) < 18f || Mathf.Abs(fz - 140f) < 18f || Mathf.Abs(fz + 140f) < 18f) continue;
                var fp = fillPrefabs[(fi * 7 + (int)Mathf.Abs(fx + fz)) % fillPrefabs.Length];
                if (fp != null)
                {
                    if (fp == rt.akihabaraPrefab && (Mathf.Abs(fx) < 95f || fx > 130f))
                        fp = fillPrefabs[fi % 6];
                    float sc = (fp == rt.akihabaraPrefab) ? 2.15f : (1.55f + (fi % 3) * 0.15f);
                    PlaceAsset(fp, world.transform, new Vector3(center.x + fx, baseY + 0.05f, center.z + fz), Quaternion.Euler(0f, (fi % 4) * 90f, 0f), Vector3.one * sc);
                }
                fi++;
            }
        }

        // ==================== RAILWAY TRACKS, OVERPASS BRIDGES & JAPANESE STATION PREFABS ====================
        float railX = center.x - 42f;
        var jpRailPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Train_Rail_01.prefab");
        if (jpRailPrefab != null)
        {
            for (float sz = -360f; sz <= 360f; sz += 6f)
            {
                // Rotate 90 deg around Y so rails run North-South (parallel to trains) instead of sideways!
                PlaceAsset(jpRailPrefab, world.transform, new Vector3(railX - 2.6f, baseY + 0.12f, center.z + sz), Quaternion.Euler(0f, 90f, 0f), new Vector3(1.6f, 1.2f, 1.15f));
                PlaceAsset(jpRailPrefab, world.transform, new Vector3(railX + 2.6f, baseY + 0.12f, center.z + sz), Quaternion.Euler(0f, 90f, 0f), new Vector3(1.6f, 1.2f, 1.15f));
            }
        }
        // End-to-end sloped Overpass Bridges at road crossings ONLY (matte light-grey, clear of Dadar station)
        Material bridgeDeckMat = GetOrCreateSavedMat("BridgeMatteConcrete", null, new Color(0.56f, 0.58f, 0.62f), 0.0f, Vector2.one);
        void BuildSlopedRoadBridge(string bName, Vector3 bPos, float deckLen, float deckH)
        {
            var bg = new GameObject(bName);
            bg.transform.SetParent(world.transform, false);
            bg.transform.position = bPos;
            var deck = GameObject.CreatePrimitive(PrimitiveType.Cube);
            deck.name = bName + "_Deck"; deck.transform.SetParent(bg.transform, false);
            deck.transform.localPosition = new Vector3(0f, deckH, 0f);
            deck.transform.localScale = new Vector3(deckLen, 0.7f, 14f);
            deck.GetComponent<Renderer>().sharedMaterial = bridgeDeckMat;
            float slopeLen = 22f;
            float slopeAng = Mathf.Asin(Mathf.Clamp01(deckH / slopeLen)) * Mathf.Rad2Deg;
            for (int side = -1; side <= 1; side += 2)
            {
                var slope = GameObject.CreatePrimitive(PrimitiveType.Cube);
                slope.name = bName + "_Slope_" + side; slope.transform.SetParent(bg.transform, false);
                slope.transform.localPosition = new Vector3(side * (deckLen * 0.5f + slopeLen * 0.45f), deckH * 0.5f, 0f);
                slope.transform.localRotation = Quaternion.Euler(0f, 0f, -side * slopeAng);
                slope.transform.localScale = new Vector3(slopeLen, 0.7f, 14f);
                slope.GetComponent<Renderer>().sharedMaterial = bridgeDeckMat;
            }
        }
        foreach (float cz in new[] { -95f, 20f, 140f })
        {
            BuildSlopedRoadBridge("RailOverpass_" + cz, new Vector3(railX, baseY + 0.14f, center.z + cz), 24f, 5.6f);
            BuildSlopedRoadBridge("RiverBridge_" + cz, new Vector3(center.x + 170f, baseY + 0.14f, center.z + cz), 58f, 4.6f);
        }

        var stPlatformPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/Station_Platform.prefab");
        var stShelterPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Wooden_Shelter_Flat_01.prefab");
        var stSignFramePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Overhead_Sign_Frame.prefab");
        var stBenchPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Bench_01.prefab");
        var stTicketPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Ticket_Machine.prefab");
        var stClockPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Clock_01.prefab");
        var stSignalPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Rail_signal_01.prefab");
        var stLampPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Lamp_01.prefab");
        var stGabledPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/Wooden_Shelter_Gabled_02.prefab");
        var stFencePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Fence.prefab");
        var stWallPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_TWall.prefab");
        var stSignHorizPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Sign_Horizontal.prefab");
        var stSignVertPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Japanese_Station/Prefabs/SM_Sign_Vertical.prefab");

        string[] stNames = { "BORIVALI", "ANDHERI", "BANDRA", "DADAR", "CHURCHGATE" };
        float[] stZ = { 340f, 170f, 45f, -150f, -340f };
        Material stationBrownMat = GetOrCreateSavedMat("StationBoardZoneBrown", null, new Color(0.76f, 0.58f, 0.38f), 0.05f, Vector2.one);
        for (int si = 0; si < stNames.Length; si++)
        {
            var st = new GameObject("Station_" + stNames[si]);
            st.transform.SetParent(world.transform, false);
            st.transform.position = new Vector3(railX, baseY, center.z + stZ[si]);
            if (stPlatformPrefab != null)
            {
                PlaceAsset(stPlatformPrefab, st.transform, new Vector3(-14.8f, -0.35f, 0f), Quaternion.identity, new Vector3(2.2f, 0.65f, 4.6f));
                PlaceAsset(stPlatformPrefab, st.transform, new Vector3(14.8f, -0.35f, 0f), Quaternion.Euler(0, 180f, 0), new Vector3(2.2f, 0.65f, 4.6f));
                PlaceAsset(stShelterPrefab, st.transform, new Vector3(-15.5f, 0.55f, 0f), Quaternion.identity, Vector3.one * 3.8f);
                PlaceAsset(stShelterPrefab, st.transform, new Vector3(15.5f, 0.55f, 0f), Quaternion.Euler(0, 180f, 0), Vector3.one * 3.8f);
                PlaceAsset(stSignFramePrefab, st.transform, new Vector3(0f, 0.55f, -24f), Quaternion.identity, Vector3.one * 4.0f);
                PlaceAsset(stBenchPrefab, st.transform, new Vector3(-14.5f, 0.55f, -8f), Quaternion.Euler(0, 90f, 0), Vector3.one * 1.4f);
                PlaceAsset(stBenchPrefab, st.transform, new Vector3(14.5f, 0.55f, 8f), Quaternion.Euler(0, -90f, 0), Vector3.one * 1.4f);
                PlaceAsset(stTicketPrefab, st.transform, new Vector3(-15.5f, 0.55f, 12f), Quaternion.Euler(0, 90f, 0), Vector3.one * 2.0f);
                PlaceAsset(stClockPrefab, st.transform, new Vector3(-14.0f, 5.2f, 0f), Quaternion.identity, Vector3.one * 2.8f);
                PlaceAsset(stSignalPrefab, st.transform, new Vector3(6.2f, 0.25f, -28f), Quaternion.identity, Vector3.one * 3.0f);
                PlaceAsset(stLampPrefab, st.transform, new Vector3(-14.0f, 0.55f, 20f), Quaternion.identity, Vector3.one * 2.2f);
                PlaceAsset(stGabledPrefab, st.transform, new Vector3(15.5f, 0.55f, 16f), Quaternion.Euler(0, 180f, 0), Vector3.one * 3.2f);
                PlaceAsset(stGabledPrefab, st.transform, new Vector3(-15.5f, 0.55f, -16f), Quaternion.identity, Vector3.one * 3.2f);
                PlaceAsset(stWallPrefab, st.transform, new Vector3(-18.5f, 0.55f, 0f), Quaternion.Euler(0, 90f, 0), new Vector3(4.5f, 3.0f, 2.0f));
                PlaceAsset(stSignHorizPrefab, st.transform, new Vector3(14.0f, 4.4f, 0f), Quaternion.Euler(0, -90f, 0), Vector3.one * 2.2f);
                PlaceAsset(stSignVertPrefab, st.transform, new Vector3(-14.0f, 3.8f, -10f), Quaternion.Euler(0, 90f, 0), Vector3.one * 2.2f);
            }
            var boardZone = GameObject.CreatePrimitive(PrimitiveType.Cube);
            boardZone.name = "BoardZone_" + stNames[si];
            boardZone.transform.SetParent(st.transform, false);
            boardZone.transform.localPosition = new Vector3(8.5f, 0.08f, 0f);
            boardZone.transform.localScale = new Vector3(4.5f, 0.06f, 22f);
            Object.DestroyImmediate(boardZone.GetComponent<Collider>());
            boardZone.GetComponent<Renderer>().sharedMaterial = stationBrownMat;

            // Wide walkable exit ramp from East station platform down to ground/road
            var exitRamp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            exitRamp.name = "StationExitRamp_" + stNames[si];
            exitRamp.transform.SetParent(st.transform, false);
            exitRamp.transform.localPosition = new Vector3(17.5f, 0.75f, 0f);
            exitRamp.transform.localRotation = Quaternion.Euler(0f, 0f, -12f);
            exitRamp.transform.localScale = new Vector3(10f, 0.45f, 12f);
            exitRamp.GetComponent<Renderer>().sharedMaterial = bridgeDeckMat;

            var signGo = new GameObject("Sign_" + stNames[si]);
            signGo.transform.SetParent(st.transform, false);
            signGo.transform.localPosition = new Vector3(0, 8.2f, -20.0f);
            var tm = signGo.AddComponent<TextMesh>();
            tm.text = stNames[si] + " STATION (BOARD TRAIN)"; tm.fontSize = 52; tm.characterSize = 0.42f; tm.anchor = TextAnchor.MiddleCenter;
            tm.color = new Color(1f, 0.88f, 0.18f);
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

        // End-to-end sloped SeaLink Bridge at Z = +20 (counted within 8 road-crossing bridges <= 20)
        var seaLink = new GameObject("Bandra_Worli_SeaLink");
        seaLink.transform.SetParent(world.transform, false);
        seaLink.transform.position = new Vector3(center.x + 170f, baseY + 4.1f, center.z + 20f);
        for (int p = -1; p <= 1; p += 2)
        {
            var pylon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pylon.transform.SetParent(seaLink.transform, false);
            pylon.transform.localPosition = new Vector3(p * 22f, 10f, 0);
            pylon.transform.localScale = new Vector3(2.4f, 20f, 14f);
            pylon.GetComponent<Renderer>().sharedMaterial = seaLinkMat;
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
