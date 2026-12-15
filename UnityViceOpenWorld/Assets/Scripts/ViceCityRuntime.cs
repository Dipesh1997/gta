using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ViceOpenWorld
{
    public partial class ViceCityRuntime : MonoBehaviour
    {
        public Transform player;
        public Camera mainCam;
        public Light sunLight;

        [Header("City Assets")]
        public Texture2D asphaltTex;
        public Texture2D sandTex;
        public Texture2D grassTex;
        public Texture2D waterTex;
        public Texture2D glassTex;
        public Texture2D brickTex;
        public GameObject supercarBodyPrefab;
        public GameObject supercarCabinPrefab;
        public GameObject sportsCarPrefab;
        public GameObject jacksonPrefab;
        public GameObject luciaPrefab;
        public GameObject soldierPrefab;
        public GameObject ferrariPrefab;
        public GameObject hypercarPrefab;
        public GameObject classicCarPrefab;
        public GameObject heliPrefab;
        public GameObject heli2Prefab;
        public GameObject motoPrefab;
        public GameObject[] allBikePrefabs;
        private int bikeCycleIdx = 0;
        public GameObject futuristicCarPrefab;
        public GameObject[] cityCarPrefabs;
        public GameObject[] cityBuildingPrefabs;
        public GameObject cityPalmPrefab;
        public GameObject[] cityPropPrefabs;
        public GameObject[] npcPrefabs;
        public GameObject humanHeadPrefab;
        public GameObject humanTorsoPrefab;
        public GameObject humanArmPrefab;
        public GameObject humanLegPrefab;
        public Shader unlitShader;
        public Shader particleShader;
        public Material daySkybox;
        public Material nightSkybox;
        public GameObject fireVfxPrefab;
        public GameObject otakuTaxiPrefab;
        public GameObject otakuSedanPrefab;
        public GameObject akihabaraPrefab;
        public GameObject[] rickshawPrefabs;
        public GameObject[] trainPrefabs;
        public GameObject policeCarPrefab;
        public GameObject policeHeliPrefab;
        public GameObject[] gunPrefabs;
        public Sprite uiButtonSprite;
        public Sprite uiRingSprite;
        public Sprite uiJoyBgSprite;
        public Sprite uiJoyKnobSprite;
        public Sprite armourVestSprite;
        public GameObject armourPlatePrefab;
        public GameObject entryHousePrefab;
        public GameObject entryDoorPrefab;
        public GameObject[] destructibleAssetPrefabs;
        public GameObject viceSeaplanePrefab;
        public GameObject viceBusPrefab;
        public GameObject viceBoatPrefab;
        public Texture2D splashScreenTex;
        private GameObject splashOverlayPanel;
        private float splashTimer = 2.6f;
        private int rickshawCycleIdx = 0;
        private GameObject circularRadarGo;
        private bool hasDoneDestruction = false;
        private float policeSpawnDelayTimer = -1f;
        private float chaseTotalTimer = 0f;
        private float lastEscapeTime = 0f;
        private float adaptivePoliceSpeed = 3.8f;
        private float adaptiveMilitarySpeed = 2.4f;
        private float manualCamTimer = 0f;
        private float fallTimer = 0f;
        private Vector3 fallKnockDir;
        private float trafficStopTimer = 0f;
        private Transform introDoorTransform;
        private float introDoorTimer = 2.4f;
        private List<GameObject> armorPickups = new List<GameObject>();
        private bool gunEquipped = false;
        private GameObject homePagePanel;
        private int guidedStep = 0; // 0: exit house, 1: destroy 2 objects, 2: wait 10s police/military, 3: defeat police/military, 4: done
        private int policeDefeatedCount = 0;
        private int militaryKilledCount = 0;
        private float policeOrbitRadius = 18f;
        private Vector3 lastPlayerCheckPos;
        private GameObject wastedPanel;
        private Text wastedSubText;
        private bool isWasted = false;
        private List<Transform> beachWaves = new List<Transform>();
        private float wavePhase = 0f;
        private class MilitaryUnit
        {
            public GameObject root;
            public int hp = 3;
            public PedAnim anim;
            public float attackTimer;
            public float punchVisualTimer;
            public float surroundAngle;
        }
        private List<MilitaryUnit> militaryUnits = new List<MilitaryUnit>();
        private GameObject mapPanel;
        private RectTransform fullMapPlayerDot;
        private GameObject weaponsPanel;
        private GameObject heldGunObj;
        private List<Transform> petDogs = new List<Transform>();
        private class NpcDriverCar
        {
            public Transform root;
            public GameObject driverNpc;
            public string kind;
            public bool hijacked;
            public float speed;
            public float stopTimer;
        }
        private List<NpcDriverCar> npcCars = new List<NpcDriverCar>();
        private GameObject policeHeliRoot;
        private float policeHeliFireTimer;
        private float aimHoldTimer = 0f;
        private float recoilTimer = 0f;
        private RectTransform crosshairRect;
        private Image[] crosshairTicks;
        private class BulletProj
        {
            public GameObject go;
            public Vector3 dir;
            public float speed;
            public float life;
            public WeaponKind kind;
            public float blastScale;
        }
        private List<BulletProj> activeBullets = new List<BulletProj>();

        [Header("Gameplay State")]
        public bool useExistingCartoonCity = false;
        public Vector3 playerSpawnPos = new Vector3(0.5f, 0.1f, -9f);
        public bool isNight = false;
        public int wantedStars = 0;
        public int cash = 12500;
        public float health = 100f;
        public float maxHealth = 100f;
        public float armor = 85f;
        public string missionText = "• ESCAPE THE VCPD";

        private CharacterController charCtrl;
        private Transform playerVisual;
        private Transform leftArm, rightArm, leftLeg, rightLeg;
        private Quaternion leftArmRest = Quaternion.identity, rightArmRest = Quaternion.identity;
        private Quaternion leftLegRest = Quaternion.identity, rightLegRest = Quaternion.identity;
        private float walkPhase;
        private VehicleEntry currentVehicle;
        private List<VehicleEntry> vehicles = new List<VehicleEntry>();
        private List<PoliceUnit> policeUnits = new List<PoliceUnit>();
        private List<NeonLightTag> nightLights = new List<NeonLightTag>();
        private List<Transform> trafficCars = new List<Transform>();
        private List<Transform> pedestrians = new List<Transform>();
        private List<PedAnim> pedAnims = new List<PedAnim>();
        private List<Transform> skyClouds = new List<Transform>();
        private bool steerLeftHeld;
        private bool steerRightHeld;

        private class PedAnim
        {
            public Transform root, leftArm, rightArm, leftLeg, rightLeg;
            public Quaternion laRest = Quaternion.identity, raRest = Quaternion.identity;
            public Quaternion llRest = Quaternion.identity, rlRest = Quaternion.identity;
            public float phase;
        }
        private static Texture2D proceduralBumpTex;
        private GameObject skyDome;

        // Cinematic low over-the-shoulder camera
        private float camYaw = 14f;
        private float camPitch = 10f;
        private float camDistance = 5.4f;

        // Touch / UI state
        private Vector2 joyInput;
        private bool sprintHeld;
        private bool gasHeld;
        private bool brakeHeld;
        private bool upHeld;
        private bool downHeld;
        private float fireCooldown;
        private float crimeTimer;
        private float roadSnapTimer;
        private bool doRoadSnap;

        // UI references
        private Text hudStatusText;
        private Text hudMissionText;
        private Text hudWantedText;
        private Text hudCashText;
        private Image healthFill;
        private Image armorFill;
        private RectTransform radarPlayerDot;
        private List<RectTransform> radarPoliceDots = new List<RectTransform>();
        private Sprite circleSprite;
        private Sprite ringSprite;
        private Texture2D softParticleTex;
        private GameObject onFootGroup;
        private GameObject vehicleGroup;
        private GameObject heliGroup;
        private GameObject garagePanel;
        private Button parachuteBtn;
        private GameObject parachuteCanopy;
        private bool isFreefalling;
        private bool isParachuting;
        private Button enterExitBtn;
        private Text enterExitLabel;
        private Button stationToggleBtn;
        private Text stationToggleLabel;
        private RectTransform joyHandle;
        private RectTransform joyBg;

        [System.Serializable]
        public class VehicleMarker : MonoBehaviour
        {
            public string kind = "Car";
        }

        private List<GameObject> waterRings = new List<GameObject>();
        private List<Transform> localTrains = new List<Transform>();
        private Transform ridingTrain;
        private readonly float[] stationZs = { 340f, 170f, 45f, -150f, -340f };
        private readonly string[] stationNames = { "BORIVALI", "ANDHERI", "BANDRA", "DADAR", "CHURCHGATE" };
        private float[] trainStopTimers = new float[4];
        private int[] trainLastStopIdx = new int[] { -1, -1, -1, -1 };
        private GameObject trainPromptPanel;
        private Text trainPromptText;
        private Transform promptedTrain;
        private bool trainPromptDismissed;
        private GameObject simulatePanel;
        private bool simActive;
        private int simStage;
        private float simTimer;
        private float simTotalTimer;
        private int simWpIdx;
        private bool inBridgeAir;

        [System.Serializable]
        public class VehicleEntry
        {
            public GameObject root;
            public string kind;
            public float baseY;
            public float speed;
            public float maxSpeed = 36f;
            public float turnSpeed = 90f;
            public float vehHealth = 100f;
            public Transform[] rotors;
        }

        private class PoliceUnit
        {
            public GameObject root;
            public int hp = 3;
            public bool spawnedTroops;
            public float orbitAngle;
            public float fireTimer;
            public Light sirenRed;
            public Light sirenBlue;
        }

        private class NeonLightTag : MonoBehaviour
        {
            public Light pointLight;
        }

        void Start()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            QualitySettings.shadowDistance = 55f;
            softParticleTex = CreateSoftParticleTexture();
            proceduralBumpTex = CreateProceduralNormalMap();
            if (mainCam == null) mainCam = Camera.main;
            if (mainCam != null) mainCam.farClipPlane = 360f;
            if (player == null) BuildCityWorld();
            if (player != null) charCtrl = player.GetComponent<CharacterController>();

            foreach (var marker in FindObjectsByType<VehicleMarker>())
            {
                var v = marker.gameObject;
                var entry = new VehicleEntry { root = v, kind = marker.kind, baseY = v.transform.position.y };
                if (entry.kind == "Heli") entry.maxSpeed = 30f;
                else if (entry.kind == "Plane") entry.maxSpeed = 54f;
                else if (entry.kind == "Bike") { entry.maxSpeed = 36f; entry.turnSpeed = 115f; }
                else if (entry.kind == "Boat") entry.maxSpeed = 28f;
                else entry.maxSpeed = 40f;

                var rotorList = new List<Transform>();
                foreach (Transform t in v.GetComponentsInChildren<Transform>())
                {
                    string tn = t.name.ToLowerInvariant();
                    if (tn.Contains("rotor") || tn.Contains("prop") || tn.Contains("blade")) rotorList.Add(t);
                }
                entry.rotors = rotorList.ToArray();
                vehicles.Add(entry);
            }

            foreach (var l in FindObjectsByType<Light>())
            {
                if (l.type == LightType.Point && !l.name.Contains("Siren"))
                {
                    var tag = l.gameObject.AddComponent<NeonLightTag>();
                    tag.pointLight = l;
                    nightLights.Add(tag);
                }
            }

            foreach (var go in FindObjectsByType<GameObject>())
            {
                if (go.name.StartsWith("BeachWave_")) beachWaves.Add(go.transform);
            }

            // Police & Military only appear 10s after destruction (no roaming police at startup!)
            InitMissionsAndProps();
            BuildMobileHUD();
            ApplyDayNight();
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (splashOverlayPanel != null && splashOverlayPanel.activeSelf)
            {
                splashTimer -= dt;
                if (splashTimer <= 0f)
                {
                    splashOverlayPanel.SetActive(false);
                    if (charSelectPanel != null) charSelectPanel.SetActive(true);
                }
            }
            if (fireCooldown > 0f) fireCooldown -= dt;
            if (aimHoldTimer > 0f) aimHoldTimer -= dt;
            if (recoilTimer > 0f) recoilTimer -= dt;
            if (manualCamTimer > 0f) manualCamTimer -= dt;
            if (trafficStopTimer > 0f) trafficStopTimer -= dt;
            roadSnapTimer -= dt;
            doRoadSnap = roadSnapTimer <= 0f;
            if (doRoadSnap) roadSnapTimer = 0.25f;

            if (introDoorTimer > 0f)
            {
                introDoorTimer -= dt;
                if (introDoorTransform != null)
                    introDoorTransform.localRotation = Quaternion.Slerp(introDoorTransform.localRotation, Quaternion.Euler(0f, 95f, 0f), 4f * dt);
                if (player != null && charCtrl != null && currentVehicle == null)
                    charCtrl.Move(Vector3.right * 2.2f * dt);
            }
            for (int ai = armorPickups.Count - 1; ai >= 0; ai--)
            {
                var ap = armorPickups[ai];
                if (ap == null) { armorPickups.RemoveAt(ai); continue; }
                ap.transform.Rotate(0f, 75f * dt, 0f);
                if (player != null && Vector3.Distance(player.position, ap.transform.position) < 2.6f)
                {
                    armor = Mathf.Min(100f, armor + 35f);
                    health = Mathf.Min(maxHealth, health + 25f);
                    Destroy(ap);
                    armorPickups.RemoveAt(ai);
                    missionText = "• ARMOR PLATE EQUIPPED! (+35 ARMOR)";
                }
            }

            UpdateAimAndBullets(dt);

            ReadKeyboardFallback();
            UpdatePlayerOrVehicle(dt);
            UpdateCamera(dt);
            UpdatePolice(dt);
            UpdateRotors(dt);
            UpdateAmbientLife(dt);
            UpdateMissionsAndWorld(dt);
            UpdateHUD();
        }

        void UpdateAmbientLife(float dt)
        {
            wavePhase += dt * 1.8f;
            for (int wi = 0; wi < beachWaves.Count; wi++)
            {
                var w = beachWaves[wi];
                if (w == null) continue;
                float roll = Mathf.Sin(wavePhase + wi * 0.7f) * 3.8f;
                w.position = new Vector3(playerSpawnPos.x + 318f + roll, w.position.y, w.position.z);
            }
            for (int i = 0; i < npcCars.Count; i++)
            {
                var nc = npcCars[i];
                if (nc.root == null || nc.hijacked) continue;
                // Cars stay parked unless Simulate mode is active (no automatic driving through buildings)
                if (currentVehicle == null && fallTimer <= 0f && player != null && Vector3.Distance(player.position, nc.root.position) < 2.0f)
                    TriggerPlayerFall(nc.root.position);
            }
            for (int i = 0; i < petDogs.Count; i++)
            {
                var dog = petDogs[i];
                if (dog == null) continue;
                dog.position += dog.forward * 1.4f * dt;
                var tail = dog.Find("DogTail");
                if (tail != null) tail.localRotation = Quaternion.Euler(25f, Mathf.Sin(Time.time * 12f + i) * 30f, 0f);
                if (Vector3.Distance(dog.position, playerSpawnPos) > 95f) dog.Rotate(0f, 145f, 0f);
            }
            for (int i = 0; i < trafficCars.Count; i++)
            {
                var c = trafficCars[i];
                if (c == null) continue;
                if (currentVehicle == null && fallTimer <= 0f && player != null && Vector3.Distance(player.position, c.position) < 2.0f)
                    TriggerPlayerFall(c.position);
            }
            if (currentVehicle == null && fallTimer <= 0f && player != null)
            {
                foreach (var pu in policeUnits)
                {
                    if (pu.root != null && Vector3.Distance(player.position, pu.root.transform.position) < 2.4f)
                    {
                        TriggerPlayerFall(pu.root.transform.position);
                        break;
                    }
                }
            }
            for (int i = 0; i < pedAnims.Count; i++)
            {
                var pa = pedAnims[i];
                if (pa.root == null) continue;
                pa.phase += dt * 5.5f;
                float sw = Mathf.Sin(pa.phase) * 28f;
                Vector3 ax = pa.root.right;
                if (pa.leftLeg != null) pa.leftLeg.localRotation = pa.llRest * Quaternion.AngleAxis(sw, pa.leftLeg.parent != null ? pa.leftLeg.parent.InverseTransformDirection(ax) : Vector3.right);
                if (pa.rightLeg != null) pa.rightLeg.localRotation = pa.rlRest * Quaternion.AngleAxis(-sw, pa.rightLeg.parent != null ? pa.rightLeg.parent.InverseTransformDirection(ax) : Vector3.right);
                if (pa.leftArm != null) pa.leftArm.localRotation = pa.laRest * Quaternion.AngleAxis(-sw * 0.7f, pa.leftArm.parent != null ? pa.leftArm.parent.InverseTransformDirection(ax) : Vector3.right);
                if (pa.rightArm != null) pa.rightArm.localRotation = pa.raRest * Quaternion.AngleAxis(sw * 0.7f, pa.rightArm.parent != null ? pa.rightArm.parent.InverseTransformDirection(ax) : Vector3.right);
            }
            for (int i = 0; i < pedestrians.Count; i++)
            {
                var p = pedestrians[i];
                if (p == null) continue;
                p.position += p.forward * 1.25f * dt;
                if (Vector3.Distance(p.position, playerSpawnPos) > 160f) p.Rotate(0f, 180f, 0f);
            }
            bool anyTrainStoppedNearPlayer = false;
            for (int i = 0; i < localTrains.Count && i < trainStopTimers.Length; i++)
            {
                var tr = localTrains[i];
                if (tr == null) continue;
                if (trainStopTimers[i] > 0f)
                {
                    trainStopTimers[i] -= dt;
                    if (ridingTrain == null && currentVehicle == null && player != null && Vector3.Distance(player.position, tr.position) < 38f)
                    {
                        anyTrainStoppedNearPlayer = true;
                        promptedTrain = tr;
                        if (trainPromptPanel != null && !trainPromptDismissed)
                        {
                            trainPromptPanel.SetActive(true);
                            int sIdx = Mathf.Clamp(trainLastStopIdx[i], 0, stationNames.Length - 1);
                            if (trainPromptText != null)
                                trainPromptText.text = $"TRAIN AT {stationNames[sIdx]} STATION\nBoard Train for Top-View City Ride? ({Mathf.CeilToInt(trainStopTimers[i])}s)";
                        }
                    }
                    continue;
                }
                tr.position += tr.forward * 26f * dt;
                for (int s = 0; s < stationZs.Length; s++)
                {
                    if (Mathf.Abs(tr.position.z - (playerSpawnPos.z + stationZs[s])) < 3.5f && trainLastStopIdx[i] != s)
                    {
                        trainStopTimers[i] = 10.0f;
                        trainLastStopIdx[i] = s;
                        trainPromptDismissed = false;
                        break;
                    }
                }
                float dz = tr.position.z - playerSpawnPos.z;
                if (dz > 260f) { tr.position = new Vector3(tr.position.x, tr.position.y, playerSpawnPos.z - 260f); trainLastStopIdx[i] = -1; }
                else if (dz < -260f) { tr.position = new Vector3(tr.position.x, tr.position.y, playerSpawnPos.z + 260f); trainLastStopIdx[i] = -1; }
            }
            if (!anyTrainStoppedNearPlayer)
            {
                trainPromptDismissed = false;
                if (trainPromptPanel != null && trainPromptPanel.activeSelf) trainPromptPanel.SetActive(false);
            }
            if (ridingTrain != null && player != null)
                player.position = ridingTrain.position + Vector3.up * 2.2f;
            if (stationToggleBtn != null)
            {
                bool showStBtn = false;
                if (player != null && currentVehicle == null && ridingTrain == null)
                {
                    float dxRail = Mathf.Abs(player.position.x - (playerSpawnPos.x - 42f));
                    bool nearAnyStZ = false;
                    foreach (float sz in stationZs)
                        if (Mathf.Abs(player.position.z - (playerSpawnPos.z + sz)) < 34f) { nearAnyStZ = true; break; }
                    if (nearAnyStZ && dxRail < 38f)
                    {
                        showStBtn = true;
                        if (stationToggleLabel != null)
                            stationToggleLabel.text = dxRail < 13f ? "EXIT STATION" : "ENTER STATION";
                    }
                }
                if (stationToggleBtn.gameObject.activeSelf != showStBtn)
                    stationToggleBtn.gameObject.SetActive(showStBtn);
            }
            if (simActive) UpdateSimulation(dt);
            for (int i = 0; i < skyClouds.Count; i++)
            {
                var cl = skyClouds[i];
                if (cl == null) continue;
                cl.position += Vector3.right * 1.4f * dt;
                if (cl.position.x > 260f) cl.position = new Vector3(-260f, cl.position.y, cl.position.z);
            }
        }

        void ReadKeyboardFallback()
        {
            float kx = Input.GetAxisRaw("Horizontal");
            float ky = Input.GetAxisRaw("Vertical");
            if (Mathf.Abs(kx) > 0.05f || Mathf.Abs(ky) > 0.05f)
                joyInput = new Vector2(kx, ky).normalized;
            if (Input.GetKeyDown(KeyCode.F)) ToggleEnterExitVehicle();
            if (Input.GetKeyDown(KeyCode.N)) { isNight = !isNight; ApplyDayNight(); }
            if (Input.GetKey(KeyCode.LeftShift)) sprintHeld = true;
            if (Input.GetMouseButton(1))
            {
                camYaw += Input.GetAxis("Mouse X") * 3.5f;
                camPitch = Mathf.Clamp(camPitch - Input.GetAxis("Mouse Y") * 2.5f, 4f, 60f);
                manualCamTimer = 4.5f;
            }
        }

        void UpdatePlayerOrVehicle(float dt)
        {
            if (currentVehicle != null)
            {
                var v = currentVehicle;
                float throttle = (gasHeld ? 1f : 0f) - (brakeHeld ? 1f : 0f);
                if (Mathf.Abs(joyInput.y) > 0.15f && Mathf.Abs(throttle) < 0.01f)
                    throttle = joyInput.y;

                // Vehicle Physics: acceleration, engine coast drag, braking & speed-sensitive steering
                if (Mathf.Abs(throttle) > 0.01f)
                {
                    float accel = (throttle > 0f && v.speed < 0f) || (throttle < 0f && v.speed > 0f) ? 42f : 22f;
                    v.speed = Mathf.MoveTowards(v.speed, throttle * v.maxSpeed, accel * dt);
                }
                else
                {
                    v.speed = Mathf.MoveTowards(v.speed, 0f, 9.5f * dt); // smooth coasting drag
                }

                float steer = (steerRightHeld ? 1f : 0f) - (steerLeftHeld ? 1f : 0f);
                if (Mathf.Abs(steer) < 0.05f) steer = joyInput.x;
                if (Mathf.Abs(v.speed) > 0.4f || v.kind == "Heli")
                {
                    float dirSign = v.speed >= -0.1f ? 1f : -1f;
                    float turnFactor = v.kind == "Heli" ? 1f : Mathf.Clamp01(Mathf.Abs(v.speed) / 8f);
                    v.root.transform.Rotate(0f, steer * v.turnSpeed * turnFactor * dirSign * dt, 0f);
                }

                Vector3 move = v.root.transform.forward * v.speed * dt;
                if (v.kind == "Heli" || v.kind == "Plane")
                {
                    float climb = (upHeld ? 1f : 0f) - (downHeld ? 1f : 0f);
                    if (v.kind == "Heli" && Mathf.Abs(throttle) > 0.1f && v.root.transform.position.y < 3.0f && climb >= 0f)
                        climb = Mathf.Max(climb, 0.35f); // auto hover-lift on throttle so heli takes off smoothly
                    move.y += climb * 18f * dt;
                    Vector3 pos = v.root.transform.position + move;
                    if (pos.y > 2.8f && Mathf.Abs(v.speed) > 2.5f)
                    {
                        Vector3 fwdDir = v.root.transform.forward * Mathf.Sign(v.speed);
                        if (Physics.Raycast(v.root.transform.position + Vector3.up * 1.4f, fwdDir, out RaycastHit airHit, Mathf.Abs(v.speed) * dt + 2.6f))
                        {
                            if (!airHit.collider.transform.IsChildOf(v.root.transform))
                            {
                                if (Mathf.Abs(v.speed) > 6f)
                                    ApplyVehicleCrash(v);
                                v.speed = -v.speed * 0.35f;
                                pos = new Vector3(v.root.transform.position.x, pos.y, v.root.transform.position.z);
                            }
                        }
                    }
                    float minHeliY = v.kind == "Heli" ? SnapHeliRoofOrGround(pos, v.root) + 0.05f : (SnapGround(pos).y + 0.02f);
                    pos.y = Mathf.Clamp(pos.y, minHeliY, 120f);
                    v.root.transform.position = pos;
                }
                else
                {
                    Vector3 pos = v.root.transform.position + move;
                    float groundY = (v.kind == "Car" || v.kind == "Bike") ? (SnapHeliRoofOrGround(pos, v.root) + 0.04f) : (v.baseY > 0.01f ? v.baseY : 0.2f);

                    // Bridge Slope & Mid-Bridge Air Stunt Physics (no static stunt ramps)
                    if (v.kind == "Car" || v.kind == "Bike")
                    {
                        if (pos.y > groundY + 1.1f && Mathf.Abs(v.speed) > 14f && !inBridgeAir)
                        {
                            inBridgeAir = true;
                            vehVelY = Mathf.Max(vehVelY, 5.5f);
                        }
                        if (vehVelY > 0f || pos.y > groundY + 0.08f)
                        {
                            vehVelY -= 22f * dt;
                            pos.y += vehVelY * dt;
                            if (pos.y <= groundY)
                            {
                                pos.y = groundY;
                                if (inBridgeAir)
                                {
                                    inBridgeAir = false;
                                    stuntsCompleted++;
                                    cash += 1500;
                                    missionText = "• BRIDGE AIR STUNT LANDING +$1,500!";
                                }
                                vehVelY = 0f;
                            }
                        }
                        else pos.y = groundY;

                        // Building / Object / Car Accident Collision Pushback + Health Loss
                        if (Physics.Raycast(v.root.transform.position + Vector3.up * 0.6f, move.normalized, out RaycastHit hit, move.magnitude + 2.3f))
                        {
                            if (!hit.collider.transform.IsChildOf(v.root.transform) && hit.collider.name != "StuntRamp")
                            {
                                if (Mathf.Abs(v.speed) > 6f)
                                    ApplyVehicleCrash(v);
                                v.speed = -v.speed * 0.35f;
                                pos = v.root.transform.position;
                            }
                        }
                    }
                    else
                    {
                        pos.y = groundY;
                    }
                    v.root.transform.position = pos;
                }

                if (player != null)
                {
                    if (v.kind == "Bike")
                    {
                        player.position = v.root.transform.position - v.root.transform.forward * 0.25f - v.root.transform.up * 0.24f;
                        player.rotation = v.root.transform.rotation;
                        if (leftLeg != null) leftLeg.localRotation = leftLegRest * Quaternion.AngleAxis(-42f, leftLeg.parent != null ? leftLeg.parent.InverseTransformDirection(player.right) : Vector3.right);
                        if (rightLeg != null) rightLeg.localRotation = rightLegRest * Quaternion.AngleAxis(-42f, rightLeg.parent != null ? rightLeg.parent.InverseTransformDirection(player.right) : Vector3.right);
                        if (leftArm != null) leftArm.localRotation = leftArmRest * Quaternion.AngleAxis(-52f, leftArm.parent != null ? leftArm.parent.InverseTransformDirection(player.right) : Vector3.right);
                        if (rightArm != null)
                        {
                            float rAngle = (gunEquipped || aimHoldTimer > 0f) ? -82f : -18f;
                            rightArm.localRotation = rightArmRest * Quaternion.AngleAxis(rAngle, rightArm.parent != null ? rightArm.parent.InverseTransformDirection(player.right) : Vector3.right);
                        }
                    }
                    else
                    {
                        player.position = v.root.transform.position + Vector3.up * 0.6f;
                        player.rotation = v.root.transform.rotation;
                    }
                }
                return;
            }

            if (player == null) return;

            if (fallTimer > 0f)
            {
                fallTimer -= dt;
                if (fallTimer > 1.15f && charCtrl != null)
                    charCtrl.Move(fallKnockDir * 7.5f * dt);
                if (playerVisual != null)
                {
                    playerVisual.localRotation = Quaternion.Slerp(playerVisual.localRotation, Quaternion.Euler(-85f, 0f, 0f), 10f * dt);
                    playerVisual.localPosition = new Vector3(0f, 0.16f, 0f);
                }
                return;
            }

            if (isFreefalling || isParachuting)
            {
                Vector3 fwd = mainCam != null ? mainCam.transform.forward : Vector3.forward;
                Vector3 right = mainCam != null ? mainCam.transform.right : Vector3.right;
                fwd.y = 0f; fwd.Normalize(); right.y = 0f; right.Normalize();
                Vector3 airMove = (fwd * joyInput.y + right * joyInput.x) * (isParachuting ? 12.5f : 7.5f);
                float fallSpd = isParachuting ? -4.2f : -16f;
                Vector3 step = (airMove + Vector3.up * fallSpd) * dt;
                if (charCtrl != null) charCtrl.Move(step);
                else player.position += step;
                if (airMove.sqrMagnitude > 0.05f)
                    player.rotation = Quaternion.Slerp(player.rotation, Quaternion.LookRotation(airMove.normalized, Vector3.up), 8f * dt);

                if (player.position.y <= 0.4f || (charCtrl != null && charCtrl.isGrounded))
                {
                    isFreefalling = false;
                    isParachuting = false;
                    if (parachuteCanopy != null) { Destroy(parachuteCanopy); parachuteCanopy = null; }
                    if (parachuteBtn != null) parachuteBtn.gameObject.SetActive(false);
                }
                return;
            }

            Vector3 camFwd = mainCam != null ? mainCam.transform.forward : Vector3.forward;
            Vector3 camRight = mainCam != null ? mainCam.transform.right : Vector3.right;
            camFwd.y = 0f; camFwd.Normalize();
            camRight.y = 0f; camRight.Normalize();

            bool inWater = useExistingCartoonCity
                ? ((player.position.x > playerSpawnPos.x + 142f && player.position.x < playerSpawnPos.x + 198f) || player.position.x > playerSpawnPos.x + 310f)
                : (player.position.x > 118f);

            // Water Ring Checkpoints (Boat or Swim)
            for (int wi = waterRings.Count - 1; wi >= 0; wi--)
            {
                if (waterRings[wi] != null && Vector3.Distance(player.position, waterRings[wi].transform.position) < 5.5f)
                {
                    Destroy(waterRings[wi]);
                    waterRings.RemoveAt(wi);
                    cash += 1000;
                    missionText = "• WATER RING BONUS +$1,000!";
                }
            }

            Vector3 moveDir = camFwd * joyInput.y + camRight * joyInput.x;
            bool isMoving = moveDir.sqrMagnitude > 0.01f;
            if (isMoving)
            {
                moveDir.Normalize();
                float spd = inWater ? 4.8f : (sprintHeld ? 11f : 6.2f);

                if (charCtrl != null)
                    charCtrl.Move((moveDir * spd + (inWater ? Vector3.zero : Vector3.down * 9.8f)) * dt);
                else
                    player.position += moveDir * spd * dt;

                player.rotation = Quaternion.Slerp(player.rotation, Quaternion.LookRotation(moveDir, Vector3.up), 12f * dt);

                walkPhase += dt * (inWater ? 9.5f : (sprintHeld ? 13f : 8.5f));
                float swing = Mathf.Sin(walkPhase) * (sprintHeld ? 40f : 28f);
                if (leftLeg != null) leftLeg.localRotation = leftLegRest * Quaternion.AngleAxis(swing, leftLeg.InverseTransformDirection(player.right));
                if (rightLeg != null) rightLeg.localRotation = rightLegRest * Quaternion.AngleAxis(-swing, rightLeg.InverseTransformDirection(player.right));
                if (leftArm != null) leftArm.localRotation = leftArmRest * Quaternion.AngleAxis(-swing * 0.75f, leftArm.InverseTransformDirection(player.right));
                if (rightArm != null) rightArm.localRotation = rightArmRest * Quaternion.AngleAxis(swing * 0.75f, rightArm.InverseTransformDirection(player.right));
                if (playerVisual != null)
                {
                    playerVisual.localRotation = Quaternion.Slerp(playerVisual.localRotation, inWater ? Quaternion.Euler(55f, 0f, 0f) : Quaternion.identity, 8f * dt);
                    playerVisual.localPosition = new Vector3(0, inWater ? -0.58f : Mathf.Abs(Mathf.Sin(walkPhase)) * 0.08f, 0);
                }
            }
            else
            {
                if (charCtrl != null && !charCtrl.isGrounded && !inWater)
                    charCtrl.Move(Vector3.down * 9.8f * dt);
                if (leftLeg != null) leftLeg.localRotation = Quaternion.Slerp(leftLeg.localRotation, leftLegRest, 10f * dt);
                if (rightLeg != null) rightLeg.localRotation = Quaternion.Slerp(rightLeg.localRotation, rightLegRest, 10f * dt);
                if (leftArm != null) leftArm.localRotation = Quaternion.Slerp(leftArm.localRotation, leftArmRest, 10f * dt);
                if (rightArm != null)
                {
                    if (aimHoldTimer > 0f)
                    {
                        float kick = recoilTimer > 0f ? (currentWeapon == WeaponKind.SMG ? Mathf.Sin(Time.time * 45f) * 10f : (currentWeapon == WeaponKind.Shotgun || currentWeapon == WeaponKind.RPG ? 28f : 16f)) : 0f;
                        rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation, rightArmRest * Quaternion.Euler(-85f - kick, 0f, 0f), 18f * dt);
                    }
                    else
                    {
                        rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation, rightArmRest, 10f * dt);
                    }
                }
                if (playerVisual != null)
                {
                    playerVisual.localRotation = Quaternion.Slerp(playerVisual.localRotation, inWater ? Quaternion.Euler(8f, 0f, 0f) : Quaternion.identity, 8f * dt);
                    playerVisual.localPosition = Vector3.Lerp(playerVisual.localPosition, new Vector3(0f, inWater ? -0.68f : 0f, 0f), 10f * dt);
                }
            }
        }

        void UpdateCamera(float dt)
        {
            if (mainCam == null || player == null) return;
            if (ridingTrain != null)
            {
                camYaw = Mathf.LerpAngle(camYaw, ridingTrain.eulerAngles.y + 18f, 3.5f * dt);
                camPitch = Mathf.Lerp(camPitch, 68f, 4.0f * dt);
                Vector3 tPivot = ridingTrain.position + Vector3.up * 2.0f - ridingTrain.forward * 12f;
                Quaternion tRot = Quaternion.Euler(camPitch, camYaw, 0f);
                Vector3 tDes = tPivot - (tRot * Vector3.forward) * 44f;
                mainCam.transform.position = Vector3.Lerp(mainCam.transform.position, tDes, 8f * dt);
                mainCam.transform.LookAt(tPivot);
                if (skyDome != null) skyDome.transform.position = mainCam.transform.position;
                return;
            }
            if (currentVehicle != null && manualCamTimer <= 0f)
            {
                camYaw = Mathf.LerpAngle(camYaw, currentVehicle.root.transform.eulerAngles.y, 4.5f * dt);
                camPitch = Mathf.Lerp(camPitch, 14f, 4.5f * dt);
            }
            Transform target = currentVehicle != null ? currentVehicle.root.transform : player;
            float dist = currentVehicle != null ? (currentVehicle.kind == "Heli" || currentVehicle.kind == "Plane" ? 15f : 8.5f) : camDistance;
            Vector3 rightOffset = mainCam.transform.right * (currentVehicle != null ? 0f : 0.45f);
            Vector3 pivot = target.position + Vector3.up * (currentVehicle != null ? 1.8f : 1.5f) + rightOffset;

            Quaternion rot = Quaternion.Euler(camPitch, camYaw, 0f);
            Vector3 desiredPos = pivot - (rot * Vector3.forward) * dist;

            if (Physics.Linecast(pivot, desiredPos, out RaycastHit hit))
                desiredPos = hit.point + hit.normal * 0.35f;
            if (desiredPos.y < 1.15f) desiredPos.y = 1.15f;

            mainCam.transform.position = Vector3.Lerp(mainCam.transform.position, desiredPos, 10f * dt);
            mainCam.transform.LookAt(pivot + Vector3.up * 0.15f);

            if (skyDome != null)
                skyDome.transform.position = mainCam.transform.position;
        }

        void UpdateRotors(float dt)
        {
            foreach (var v in vehicles)
            {
                if (v.rotors == null) continue;
                float spin = (v == currentVehicle) ? 1050f : 180f;
                foreach (var r in v.rotors)
                {
                    if (r != null)
                    {
                        if (r.name.Contains("TailRotor")) r.Rotate(spin * dt, 0f, 0f, Space.Self);
                        else r.Rotate(0f, spin * dt, 0f, Space.Self);
                    }
                }
            }
        }

        void UpdatePolice(float dt)
        {
            if (isWasted) return;
            if (wantedStars <= 0) return;

            crimeTimer += dt;
            chaseTotalTimer += dt;
            Vector3 pPos = player != null ? player.position : Vector3.zero;
            if (policeSpawnDelayTimer <= 0f && Vector3.Distance(pPos, lastPlayerCheckPos) < 0.9f)
                policeOrbitRadius = Mathf.Max(4.2f, policeOrbitRadius - 0.42f * dt);
            else if (Vector3.Distance(pPos, lastPlayerCheckPos) >= 1.5f)
            {
                policeOrbitRadius = 18f;
                lastPlayerCheckPos = pPos;
            }
            bool anyClose = false;

            if (policeSpawnDelayTimer > 0f)
            {
                policeSpawnDelayTimer -= dt;
                missionText = $"• DESTRUCTION! POLICE & MILITARY IN {Mathf.CeilToInt(policeSpawnDelayTimer)}s";
                if (policeSpawnDelayTimer <= 0f)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float angle = i * 2.05f;
                        Vector3 sp = pPos + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 32f;
                        SpawnPoliceCruiser(policeUnits.Count, sp, 0f);
                        SpawnMilitaryUnit(militaryUnits.Count, sp + Vector3.right * 2.6f);
                    }
                    missionText = lastEscapeTime > 0.5f
                        ? $"• ESCAPE FASTER! TARGET: {Mathf.Max(3f, lastEscapeTime - 1f):F1}s"
                        : "• 3 VCPD & 3 MILITARY! FIGHT OR ESCAPE";
                }
                return;
            }

            foreach (var p in policeUnits)
            {
                if (p.root == null) continue;
                float d = Vector3.Distance(p.root.transform.position, pPos);
                if (d < 90f) anyClose = true;

                bool drivingCar = currentVehicle != null && (currentVehicle.kind == "Car" || currentVehicle.kind == "Bike");
                bool ramming = drivingCar && d < 16f;
                p.orbitAngle += 0.38f * dt;
                Vector3 desired = ramming
                    ? pPos
                    : pPos + new Vector3(Mathf.Cos(p.orbitAngle), 0f, Mathf.Sin(p.orbitAngle)) * policeOrbitRadius;
                desired.y = 0.55f;
                Vector3 toTarget = desired - p.root.transform.position;
                float chaseSpd = ramming ? adaptivePoliceSpeed * 1.32f : adaptivePoliceSpeed;
                if (toTarget.sqrMagnitude > 0.3f)
                {
                    Vector3 baseDir = toTarget.normalized;
                    Vector3 moveDir = Vector3.zero;
                    float[] angles = { 0f, 65f, -65f, 120f, -120f };
                    foreach (float ang in angles)
                    {
                        Vector3 cand = Quaternion.Euler(0f, ang, 0f) * baseDir;
                        if (!Physics.SphereCast(p.root.transform.position + Vector3.up * 1.1f, 1.35f, cand, out RaycastHit obsHit, chaseSpd * dt + 3.2f)
                            || obsHit.collider.transform.IsChildOf(p.root.transform)
                            || (player != null && obsHit.collider.transform.IsChildOf(player)))
                        {
                            moveDir = cand;
                            break;
                        }
                    }
                    if (moveDir.sqrMagnitude > 0.01f)
                    {
                        p.root.transform.position += moveDir * Mathf.Min(chaseSpd * dt, toTarget.magnitude);
                        p.root.transform.rotation = Quaternion.Slerp(
                            p.root.transform.rotation,
                            Quaternion.LookRotation(moveDir, Vector3.up),
                            5f * dt);
                    }
                }
                // Military emerges from the police car once close
                if (d < 28f && !p.spawnedTroops)
                {
                    p.spawnedTroops = true;
                    SpawnMilitaryUnit(militaryUnits.Count, p.root.transform.position + p.root.transform.right * 2.6f);
                }
                // Police dashes/rams player's car and slows it
                if (drivingCar && d < 4.8f && currentVehicle != null)
                {
                    currentVehicle.speed *= 0.92f;
                    health = Mathf.Max(10f, health - 4f * dt);
                }

                bool redOn = Mathf.Sin(Time.time * 12f) > 0f;
                if (p.sirenRed != null) p.sirenRed.enabled = redOn;
                if (p.sirenBlue != null) p.sirenBlue.enabled = !redOn;

                if (crimeTimer > 12f && d < 28f)
                {
                    p.fireTimer += dt;
                    if (p.fireTimer >= 5.5f)
                    {
                        p.fireTimer = 0f;
                        health = Mathf.Max(10f, health - 2f);
                    }
                }
            }

            // Trigger Arrest & WASTED popup only after at least 30s of struggle if radius shrinks too small
            if (crimeTimer >= 30.0f && policeOrbitRadius <= 4.6f && policeUnits.Count > 0)
            {
                if (militaryUnits.Count < 2 && policeUnits[0].root != null)
                    SpawnMilitaryUnit(militaryUnits.Count, policeUnits[0].root.transform.position + policeUnits[0].root.transform.right * 2.2f);
                TriggerWasted("ARRESTED BY POLICE & MILITARY!");
                return;
            }

            // Military Officers surround player from all angles & punch every 5s (-5% HP)
            for (int mi = 0; mi < militaryUnits.Count; mi++)
            {
                var mu = militaryUnits[mi];
                if (mu.root == null) continue;
                Vector3 surroundSpot = pPos + new Vector3(Mathf.Cos(mu.surroundAngle), 0f, Mathf.Sin(mu.surroundAngle)) * 1.95f;
                float md = Vector3.Distance(mu.root.transform.position, pPos);
                if (md < 95f) anyClose = true;
                Vector3 toSpot = surroundSpot - mu.root.transform.position;
                toSpot.y = 0f;
                if (toSpot.magnitude > 0.65f && md > 2.0f)
                {
                    Vector3 mDir = toSpot.normalized;
                    if (Physics.Raycast(mu.root.transform.position + Vector3.up * 0.9f, mDir, out RaycastHit mObs, adaptiveMilitarySpeed * dt + 1.6f))
                    {
                        if (!mObs.collider.transform.IsChildOf(mu.root.transform) && (player == null || !mObs.collider.transform.IsChildOf(player)))
                            mDir = Vector3.Cross(Vector3.up, mDir).normalized;
                    }
                    mu.root.transform.position += mDir * adaptiveMilitarySpeed * dt;
                    mu.root.transform.rotation = Quaternion.Slerp(mu.root.transform.rotation, Quaternion.LookRotation(mDir, Vector3.up), 8f * dt);
                    if (mu.anim != null)
                    {
                        mu.anim.phase += dt * 8f;
                        float sw = Mathf.Sin(mu.anim.phase) * 32f;
                        Vector3 ax = mu.root.transform.right;
                        if (mu.anim.leftLeg != null) mu.anim.leftLeg.localRotation = mu.anim.llRest * Quaternion.AngleAxis(-sw, mu.anim.leftLeg.parent != null ? mu.anim.leftLeg.parent.InverseTransformDirection(ax) : Vector3.right);
                        if (mu.anim.rightLeg != null) mu.anim.rightLeg.localRotation = mu.anim.rlRest * Quaternion.AngleAxis(sw, mu.anim.rightLeg.parent != null ? mu.anim.rightLeg.parent.InverseTransformDirection(ax) : Vector3.right);
                    }
                }
                else
                {
                    Vector3 faceP = (pPos - mu.root.transform.position); faceP.y = 0f;
                    if (faceP.sqrMagnitude > 0.01f)
                        mu.root.transform.rotation = Quaternion.Slerp(mu.root.transform.rotation, Quaternion.LookRotation(faceP.normalized, Vector3.up), 8f * dt);
                }

                if (mu.punchVisualTimer > 0f)
                {
                    mu.punchVisualTimer -= dt;
                    if (mu.anim != null && mu.anim.rightArm != null)
                        mu.anim.rightArm.localRotation = mu.anim.raRest * Quaternion.Euler(-82f, 0f, 0f);
                }
                if (md <= 3.2f)
                {
                    mu.attackTimer += dt;
                    if (mu.attackTimer >= 5.0f)
                    {
                        mu.attackTimer = 0f;
                        mu.punchVisualTimer = 0.45f;
                        health = Mathf.Max(0f, health - maxHealth * 0.05f);
                        missionText = health <= 0f ? "• WASTED!" : "• MILITARY PUNCHED YOU! -5% HP";
                        if (health <= 0f) TriggerWasted("KNOCKED OUT BY MILITARY!");
                    }
                }
            }

            // Police Helicopter Chase when player is in Helicopter/Plane or Wanted >= 3
            bool flying = currentVehicle != null && (currentVehicle.kind == "Heli" || currentVehicle.kind == "Plane");
            if ((flying || wantedStars >= 3) && policeHeliRoot == null)
            {
                policeHeliRoot = SpawnHeliVariant("Police_Chase_Heli", pPos + new Vector3(38f, 22f, 38f), policeHeliPrefab ?? heli2Prefab ?? heliPrefab);
                var vm = policeHeliRoot.GetComponent<VehicleMarker>();
                if (vm != null) Destroy(vm); // AI police chopper
            }
            if (policeHeliRoot != null)
            {
                anyClose = true;
                Vector3 chaseTarget = pPos + new Vector3(Mathf.Sin(Time.time * 0.45f) * 24f, Mathf.Max(14f, (currentVehicle != null ? currentVehicle.root.transform.position.y : pPos.y) + 7f), Mathf.Cos(Time.time * 0.45f) * 24f);
                policeHeliRoot.transform.position = Vector3.MoveTowards(policeHeliRoot.transform.position, chaseTarget, 16f * dt);
                Vector3 lookDir = pPos - policeHeliRoot.transform.position;
                lookDir.y = 0f;
                if (lookDir.sqrMagnitude > 0.5f)
                    policeHeliRoot.transform.rotation = Quaternion.Slerp(policeHeliRoot.transform.rotation, Quaternion.LookRotation(lookDir.normalized, Vector3.up), 4f * dt);
                policeHeliFireTimer += dt;
                if (crimeTimer > 7f && policeHeliFireTimer >= 4.5f && Vector3.Distance(policeHeliRoot.transform.position, pPos) < 42f)
                {
                    policeHeliFireTimer = 0f;
                    health = Mathf.Max(10f, health - 4f);
                }
            }

            if (!anyClose && crimeTimer > 12f)
            {
                wantedStars = 0;
                policeOrbitRadius = 18f;
                policeSpawnDelayTimer = -1f;
                foreach (var pu in policeUnits) if (pu.root != null) Destroy(pu.root);
                policeUnits.Clear();
                foreach (var mu in militaryUnits) if (mu.root != null) Destroy(mu.root);
                militaryUnits.Clear();
                lastEscapeTime = chaseTotalTimer;
                adaptivePoliceSpeed = Mathf.Min(22f, adaptivePoliceSpeed + 1.6f);
                adaptiveMilitarySpeed = Mathf.Min(11f, adaptiveMilitarySpeed + 0.85f);
                float nextTarget = Mathf.Max(3f, lastEscapeTime - 1f);
                missionText = $"• ESCAPED IN {lastEscapeTime:F1}s! DO ANOTHER CRIME OR ROAM (+$1,500)";
                cash += 1500;
                if (policeHeliRoot != null) { Destroy(policeHeliRoot); policeHeliRoot = null; }
            }
        }

        public void TriggerHeistOrShoot()
        {
            if (!gunEquipped) { gunEquipped = true; EquipWeapon(currentWeapon); }
            if (fireCooldown > 0f) return;
            fireCooldown = currentWeapon == WeaponKind.SMG ? 0.09f : (currentWeapon == WeaponKind.RPG ? 0.72f : (currentWeapon == WeaponKind.Shotgun ? 0.42f : 0.24f));
            aimHoldTimer = 1.8f;
            recoilTimer = (currentWeapon == WeaponKind.Shotgun || currentWeapon == WeaponKind.RPG) ? 0.32f : 0.16f;

            // Face player toward camera aim direction when on foot
            if (currentVehicle == null && player != null && mainCam != null)
            {
                Vector3 aimFlat = mainCam.transform.forward; aimFlat.y = 0f;
                if (aimFlat.sqrMagnitude > 0.01f) player.rotation = Quaternion.LookRotation(aimFlat.normalized, Vector3.up);
            }

            Vector3 baseOrigin = currentVehicle != null
                ? currentVehicle.root.transform.position + currentVehicle.root.transform.forward * 2.5f + Vector3.up * 1.4f
                : (player != null ? player.position + Vector3.up * 1.45f : Vector3.zero);

            // Center-screen aim ray
            Vector3 aimPoint = baseOrigin + (mainCam != null ? mainCam.transform.forward * 70f : Vector3.forward * 70f);
            if (mainCam != null)
            {
                Ray camRay = mainCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
                if (Physics.Raycast(camRay, out RaycastHit camHit, 120f)) aimPoint = camHit.point;
                else aimPoint = camRay.origin + camRay.direction * 90f;
            }
            Vector3 baseDir = (aimPoint - baseOrigin).normalized;
            Vector3 muzzle = baseOrigin + baseDir * 0.95f;
            float blastScale = currentWeapon == WeaponKind.RPG ? 5.8f : (currentWeapon == WeaponKind.Shotgun ? 2.8f : (currentWeapon == WeaponKind.SMG ? 1.1f : 1.4f));
            int pellets = currentWeapon == WeaponKind.Shotgun ? 5 : 1;

            // Brief gun-specific muzzle flash
            Color flashCol = currentWeapon == WeaponKind.SMG ? new Color(0.25f, 0.9f, 1f) : (currentWeapon == WeaponKind.RPG ? new Color(1f, 0.35f, 0.05f) : new Color(1f, 0.85f, 0.2f));
            var flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flash.transform.position = muzzle;
            flash.transform.localScale = Vector3.one * (currentWeapon == WeaponKind.Shotgun || currentWeapon == WeaponKind.RPG ? 0.38f : 0.2f);
            Destroy(flash.GetComponent<Collider>());
            flash.GetComponent<Renderer>().material = MakeWorldMat(null, flashCol, 0.95f);
            Destroy(flash, 0.07f);

            for (int shot = 0; shot < pellets; shot++)
            {
                Vector3 shotDir = baseDir;
                if (pellets > 1)
                    shotDir = (baseDir + new Vector3((shot - 2) * 0.045f, ((shot % 2) - 0.5f) * 0.03f, 0f)).normalized;
                else if (currentWeapon == WeaponKind.SMG)
                    shotDir = (baseDir + new Vector3(Random.Range(-0.015f, 0.015f), Random.Range(-0.015f, 0.015f), 0f)).normalized;

                SpawnBulletProjectile(muzzle, shotDir, currentWeapon, blastScale, flashCol);
            }

            if (Vector3.Distance(muzzle, new Vector3(14f, 0f, 18f)) < 35f && cash < 17500)
            {
                cash += 5000;
                missionText = "• VICE BANK HEIST! ESCAPE THE VCPD";
                AddCrime(3);
                SpawnExplosion(new Vector3(14f, 3.2f, 16f), 4.5f, new Color(1f, 0.4f, 0.05f));
            }
        }

        void SpawnBulletProjectile(Vector3 pos, Vector3 dir, WeaponKind kind, float blastScale, Color col)
        {
            var b = GameObject.CreatePrimitive(kind == WeaponKind.RPG ? PrimitiveType.Cylinder : PrimitiveType.Cube);
            b.name = "Bullet_" + kind;
            b.transform.position = pos;
            b.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
            if (kind == WeaponKind.RPG) b.transform.Rotate(90f, 0f, 0f);
            b.transform.localScale = kind == WeaponKind.RPG
                ? new Vector3(0.28f, 0.75f, 0.28f)
                : (kind == WeaponKind.Shotgun ? new Vector3(0.18f, 0.18f, 1.8f) : new Vector3(0.15f, 0.15f, 2.4f));
            Destroy(b.GetComponent<Collider>());
            Shader unlit = unlitShader ?? Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");
            var mat = new Material(unlit);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", col);
            b.GetComponent<Renderer>().material = mat;

            var tr = b.AddComponent<TrailRenderer>();
            tr.time = kind == WeaponKind.RPG ? 0.35f : 0.16f;
            tr.startWidth = kind == WeaponKind.RPG ? 0.28f : 0.14f;
            tr.endWidth = 0.02f;
            tr.material = mat;
            tr.startColor = col;
            tr.endColor = new Color(col.r, col.g, col.b, 0f);

            float spd = kind == WeaponKind.RPG ? 38f : (kind == WeaponKind.SMG ? 72f : (kind == WeaponKind.Shotgun ? 58f : 64f));
            activeBullets.Add(new BulletProj { go = b, dir = dir, speed = spd, life = 1.6f, kind = kind, blastScale = blastScale });
        }

        void UpdateAimAndBullets(float dt)
        {
            if (crosshairRect != null)
            {
                float sz = currentWeapon == WeaponKind.Shotgun ? 78f : (currentWeapon == WeaponKind.RPG ? 66f : (currentWeapon == WeaponKind.SMG ? 52f : 44f));
                crosshairRect.sizeDelta = Vector2.Lerp(crosshairRect.sizeDelta, new Vector2(sz, sz), 12f * dt);
                Color retCol = currentWeapon == WeaponKind.RPG ? new Color(1f, 0.35f, 0.25f, 0.92f)
                    : (currentWeapon == WeaponKind.Shotgun ? new Color(1f, 0.7f, 0.18f, 0.92f)
                    : (currentWeapon == WeaponKind.SMG ? new Color(0.25f, 0.95f, 1f, 0.92f)
                    : new Color(1f, 1f, 1f, 0.88f)));
                if (crosshairTicks != null)
                {
                    foreach (var img in crosshairTicks) if (img != null) img.color = retCol;
                }
            }

            for (int i = activeBullets.Count - 1; i >= 0; i--)
            {
                var bp = activeBullets[i];
                if (bp.go == null) { activeBullets.RemoveAt(i); continue; }
                bp.life -= dt;
                float step = bp.speed * dt;
                Vector3 curPos = bp.go.transform.position;
                bool exploded = false;

                if (Physics.Raycast(curPos, bp.dir, out RaycastHit hit, step + 0.5f))
                {
                    bool hitDestructible = false;
                    for (int bi = explosiveBarrels.Count - 1; bi >= 0; bi--)
                    {
                        if (explosiveBarrels[bi] != null && (hit.collider.gameObject == explosiveBarrels[bi] || Vector3.Distance(hit.point, explosiveBarrels[bi].transform.position) < bp.blastScale + 1.8f))
                        {
                            DetonateBarrel(explosiveBarrels[bi], bi);
                            hitDestructible = true;
                        }
                    }
                    for (int pi = policeUnits.Count - 1; pi >= 0; pi--)
                    {
                        if (policeUnits[pi].root != null && Vector3.Distance(hit.point, policeUnits[pi].root.transform.position) < bp.blastScale + 2.8f)
                        {
                            policeUnits[pi].hp--;
                            if (policeUnits[pi].hp <= 0)
                            {
                                SpawnExplosion(policeUnits[pi].root.transform.position, 4.2f, new Color(1f, 0.4f, 0.08f));
                                Destroy(policeUnits[pi].root);
                                policeUnits.RemoveAt(pi);
                                policeDefeatedCount++;
                                cash += 1000;
                                missionText = "• VCPD UNIT DESTROYED! +$1,000";
                            }
                            else
                            {
                                SpawnExplosion(policeUnits[pi].root.transform.position + Vector3.up * 1.1f, 1.3f, new Color(1f, 0.65f, 0.15f));
                                missionText = $"• POLICE DAMAGED ({3 - policeUnits[pi].hp}/3)!";
                            }
                            hitDestructible = true;
                        }
                    }
                    for (int mi = militaryUnits.Count - 1; mi >= 0; mi--)
                    {
                        if (militaryUnits[mi].root != null && Vector3.Distance(hit.point, militaryUnits[mi].root.transform.position) < bp.blastScale + 2.2f)
                        {
                            militaryUnits[mi].hp--;
                            if (militaryUnits[mi].hp <= 0)
                            {
                                SpawnExplosion(militaryUnits[mi].root.transform.position, 2.8f, new Color(1f, 0.4f, 0.08f));
                                Destroy(militaryUnits[mi].root);
                                militaryUnits.RemoveAt(mi);
                                policeDefeatedCount++;
                                militaryKilledCount++;
                                cash += 600;
                                missionText = "• MILITARY UNIT DEFEATED! +$600";
                                if (militaryKilledCount >= 3 && policeUnits.Count > 0 && policeUnits[0].root != null)
                                {
                                    militaryKilledCount = 0;
                                    for (int sm = 0; sm < 3; sm++)
                                        SpawnMilitaryUnit(militaryUnits.Count, policeUnits[0].root.transform.position + policeUnits[0].root.transform.right * (2.4f + sm * 1.4f));
                                    missionText = "• 3 MILITARY DEPLOYED FROM POLICE CAR!";
                                }
                            }
                            else
                            {
                                SpawnExplosion(militaryUnits[mi].root.transform.position + Vector3.up * 1.2f, 0.9f, new Color(1f, 0.7f, 0.2f));
                                missionText = $"• MILITARY HIT ({3 - militaryUnits[mi].hp}/3)!";
                            }
                            hitDestructible = true;
                        }
                    }
                    if (policeHeliRoot != null && Vector3.Distance(hit.point, policeHeliRoot.transform.position) < bp.blastScale + 4.5f)
                    {
                        SpawnExplosion(policeHeliRoot.transform.position, 6.0f, new Color(1f, 0.35f, 0.05f));
                        Destroy(policeHeliRoot);
                        policeHeliRoot = null;
                        cash += 2500;
                        missionText = "• POLICE CHOPPER DOWN! +$2,500";
                        hitDestructible = true;
                    }
                    for (int ni = npcCars.Count - 1; ni >= 0; ni--)
                    {
                        if (npcCars[ni].root != null && Vector3.Distance(hit.point, npcCars[ni].root.position) < bp.blastScale + 2.5f)
                        {
                            SpawnExplosion(npcCars[ni].root.position, bp.blastScale + 1.2f, new Color(1f, 0.42f, 0.06f));
                            if (npcCars[ni].driverNpc != null) Destroy(npcCars[ni].driverNpc);
                            Destroy(npcCars[ni].root.gameObject);
                            npcCars.RemoveAt(ni);
                            hitDestructible = true;
                        }
                    }
                    for (int vi = vehicles.Count - 1; vi >= 0; vi--)
                    {
                        var ve = vehicles[vi];
                        if (ve != null && ve != currentVehicle && ve.root != null && Vector3.Distance(hit.point, ve.root.transform.position) < bp.blastScale + 2.5f)
                        {
                            SpawnExplosion(ve.root.transform.position, bp.blastScale + 1.2f, new Color(1f, 0.42f, 0.06f));
                            Destroy(ve.root);
                            vehicles.RemoveAt(vi);
                            hitDestructible = true;
                        }
                    }
                    if (hitDestructible)
                        AddCrime(bp.kind == WeaponKind.RPG ? 2 : 1);
                    else if (bp.kind == WeaponKind.RPG)
                        SpawnExplosion(hit.point, bp.blastScale, new Color(1f, 0.38f, 0.05f));
                    exploded = true;
                }

                if (exploded || bp.life <= 0f)
                {
                    Destroy(bp.go);
                    activeBullets.RemoveAt(i);
                }
                else
                {
                    bp.go.transform.position = curPos + bp.dir * step;
                }
            }
        }

        void AddCrime(int stars)
        {
            int prev = wantedStars;
            hasDoneDestruction = true;
            if (circularRadarGo != null) circularRadarGo.SetActive(true);
            wantedStars = Mathf.Clamp(Mathf.Max(wantedStars, stars), 1, 5);
            if (prev == 0)
            {
                crimeTimer = 0f;
                chaseTotalTimer = 0f;
                policeSpawnDelayTimer = 10.0f;
                missionText = "• DESTRUCTION! POLICE & MILITARY IN 10s";
            }
        }

        void SpawnPoliceCruiser(int idx, Vector3 pos, float yaw)
        {
            pos.y = playerSpawnPos.y + 0.1f;
            var cruiser = new GameObject("VCPD_Cruiser_" + idx);
            cruiser.transform.position = pos;
            cruiser.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            if (policeCarPrefab != null)
            {
                var cm = Instantiate(policeCarPrefab, cruiser.transform, false);
                UpgradeMaterialsToUrp(cm);
                FitCarGltf(cm, 4.7f);
            }
            else if (cityCarPrefabs != null && cityCarPrefabs.Length > 2 && cityCarPrefabs[2] != null)
            {
                var cm = Instantiate(cityCarPrefabs[2], cruiser.transform, false);
                UpgradeMaterialsToUrp(cm);
                FitCarGltf(cm, 4.5f);
            }
            else
            {
                BuildDetailedCarMesh(cruiser.transform, Color.white, new Color(0.06f, 0.14f, 0.26f), true);
            }

            var redObj = new GameObject("SirenRed");
            redObj.transform.SetParent(cruiser.transform, false);
            redObj.transform.localPosition = new Vector3(-0.45f, 1.45f, 0f);
            var redL = redObj.AddComponent<Light>();
            redL.type = LightType.Point; redL.color = Color.red; redL.range = 16f; redL.intensity = 5f;

            var blueObj = new GameObject("SirenBlue");
            blueObj.transform.SetParent(cruiser.transform, false);
            blueObj.transform.localPosition = new Vector3(0.45f, 1.45f, 0f);
            var blueL = blueObj.AddComponent<Light>();
            blueL.type = LightType.Point; blueL.color = new Color(0.1f, 0.5f, 1f); blueL.range = 16f; blueL.intensity = 5f;

            policeUnits.Add(new PoliceUnit { root = cruiser, orbitAngle = idx * 1.6f, sirenRed = redL, sirenBlue = blueL });
        }

        void SpawnExplosion(Vector3 pos, float scale, Color col)
        {
            if (fireVfxPrefab != null)
            {
                var vfx = Instantiate(fireVfxPrefab, pos, Quaternion.identity);
                vfx.transform.localScale = Vector3.one * Mathf.Clamp(scale * 0.42f, 0.6f, 2.2f);
                foreach (var childPs in vfx.GetComponentsInChildren<ParticleSystem>(true))
                {
                    childPs.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    var m = childPs.main;
                    m.loop = false;
                    m.duration = 0.45f;
                    m.startLifetime = Mathf.Min(m.startLifetime.constantMax, 0.55f);
                    childPs.Play();
                }
                Destroy(vfx, 0.95f);
            }
            var go = new GameObject("ExplosionBurst");
            go.transform.position = pos;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.5f;
            main.loop = false;
            main.startLifetime = 0.65f;
            main.startSpeed = 6f * scale * 0.5f;
            main.startSize = 1.6f * scale;
            main.startColor = col;
            main.maxParticles = 32;
            var em = ps.emission;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, 25) });
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.material = MakeParticleMat(col);
            Destroy(go, 1.2f);
        }

        void TeleportPlayerSafe(Vector3 targetPos)
        {
            if (player == null) return;
            if (charCtrl != null) charCtrl.enabled = false;
            player.position = targetPos;
            if (charCtrl != null) charCtrl.enabled = true;
        }

        void StartStationTrainScene()
        {
            if (ridingTrain != null) ToggleEnterExitVehicle();
            if (currentVehicle != null) ToggleEnterExitVehicle();
            simActive = true;
            simStage = 2;
            simTimer = 0f;
            simTotalTimer = 40f;
            simWpIdx = 0;
            if (player != null)
            {
                player.gameObject.SetActive(true);
                TeleportPlayerSafe(SnapGround(playerSpawnPos + new Vector3(-20f, 0f, 45f)) + Vector3.up * 0.25f);
            }
            missionText = "• SCENE 1/5: WALKING TO BANDRA STATION";
        }

        void StartWholeMapSimulation()
        {
            if (ridingTrain != null) ToggleEnterExitVehicle();
            if (currentVehicle != null) ToggleEnterExitVehicle();
            simActive = true;
            simStage = 0;
            simTimer = 0f;
            simTotalTimer = 0f;
            simWpIdx = 0;
            CallVehicle("Heli");
            if (vehicles.Count > 0)
            {
                currentVehicle = vehicles[vehicles.Count - 1];
                if (player != null) player.gameObject.SetActive(false);
                UpdateControlGroups();
            }
            missionText = "• SIMULATE 1/4: SCENIC HELICOPTER TOUR (60s)";
        }

        void UpdateSimulation(float dt)
        {
            simTimer += dt;
            simTotalTimer += dt;
            Vector3 nearStationLanding = playerSpawnPos + new Vector3(0f, 0f, -30f);
            Vector3 carDropNearBandra = playerSpawnPos + new Vector3(-18f, 0f, 20f);
            Vector3 bandraPlatformSpot = playerSpawnPos + new Vector3(-34f, 0f, 45f);
            Transform southTrain = (localTrains.Count > 1 && localTrains[1] != null) ? localTrains[1] : (localTrains.Count > 0 ? localTrains[0] : null);

            if (simStage == 0)
            {
                if (currentVehicle == null || currentVehicle.kind != "Heli") { simActive = false; return; }
                Transform ht = currentVehicle.root.transform;
                Vector3[] heliWps = {
                    playerSpawnPos + new Vector3(210f, 38f, 60f),
                    playerSpawnPos + new Vector3(130f, 38f, -120f),
                    playerSpawnPos + new Vector3(-160f, 38f, -110f),
                    new Vector3(nearStationLanding.x, 34f, nearStationLanding.z)
                };
                Vector3 target = heliWps[Mathf.Clamp(simWpIdx, 0, heliWps.Length - 1)];
                Vector3 dir = target - ht.position;
                if (dir.magnitude > 6f && simTimer < 22f)
                {
                    Vector3 flat = new Vector3(dir.x, 0f, dir.z);
                    if (flat.sqrMagnitude > 0.1f)
                        ht.rotation = Quaternion.Slerp(ht.rotation, Quaternion.LookRotation(flat), 2.8f * dt);
                    ht.position += dir.normalized * 24f * dt;
                }
                else if (simWpIdx < heliWps.Length - 1 && simTimer < 22f)
                {
                    simWpIdx++;
                }
                else
                {
                    simStage = 1;
                    simTimer = 0f;
                    simWpIdx = 0;
                    missionText = "• SIMULATE: LANDING & DRIVING CAR TO STATION";
                }
            }
            else if (simStage == 1)
            {
                if (currentVehicle != null && currentVehicle.kind == "Heli")
                {
                    Transform ht = currentVehicle.root.transform;
                    float gY = SnapHeliRoofOrGround(ht.position, currentVehicle.root) + 0.05f;
                    if (ht.position.y > gY + 0.5f)
                        ht.position = Vector3.MoveTowards(ht.position, new Vector3(ht.position.x, gY, ht.position.z), 12f * dt);
                    else
                    {
                        ToggleEnterExitVehicle();
                        CallVehicle("OtakuSedan");
                        if (vehicles.Count > 0)
                        {
                            currentVehicle = vehicles[vehicles.Count - 1];
                            currentVehicle.root.transform.position = SnapGround(playerSpawnPos + new Vector3(0f, 0f, -20f)) + Vector3.up * 0.04f;
                            currentVehicle.root.transform.rotation = Quaternion.identity;
                            if (player != null) player.gameObject.SetActive(false);
                            UpdateControlGroups();
                        }
                    }
                }
                else if (currentVehicle != null)
                {
                    Transform ct = currentVehicle.root.transform;
                    Vector3[] carWps = {
                        playerSpawnPos + new Vector3(0f, 0f, 20f),
                        playerSpawnPos + new Vector3(0f, 0f, 140f),
                        playerSpawnPos + new Vector3(0f, 0f, 20f),
                        carDropNearBandra
                    };
                    Vector3 tgt = carWps[Mathf.Clamp(simWpIdx, 0, carWps.Length - 1)];
                    Vector3 toSt = tgt - ct.position;
                    toSt.y = 0f;
                    if (toSt.magnitude > 4.5f && simTimer < 20f)
                    {
                        Vector3 driveDir = toSt.normalized;
                        if (Physics.Raycast(ct.position + Vector3.up * 0.85f, driveDir, out RaycastHit obsHit, 5.5f))
                        {
                            if (!obsHit.collider.transform.IsChildOf(ct) && obsHit.normal.y < 0.65f)
                            {
                                Vector3 side = Vector3.Cross(Vector3.up, driveDir);
                                driveDir = (driveDir + side * 1.1f).normalized;
                            }
                        }
                        ct.rotation = Quaternion.Slerp(ct.rotation, Quaternion.LookRotation(driveDir), 5f * dt);
                        Vector3 np = ct.position + driveDir * 13f * dt;
                        np.y = SnapGround(np).y + 0.04f;
                        ct.position = np;
                    }
                    else if (simWpIdx < carWps.Length - 1 && simTimer < 20f)
                    {
                        simWpIdx++;
                    }
                    else
                    {
                        ToggleEnterExitVehicle(); // exit car some distance from station
                        simStage = 2;
                        simTimer = 0f;
                        missionText = "• SCENE 1/5: WALKING TO BANDRA STATION";
                    }
                }
            }
            else if (simStage == 2) // Person walking out some distance to Bandra station
            {
                if (player == null) { simActive = false; return; }
                Vector3 toPlat = bandraPlatformSpot - player.position;
                toPlat.y = 0f;
                if (toPlat.magnitude > 1.5f && simTimer < 6f)
                {
                    player.rotation = Quaternion.Slerp(player.rotation, Quaternion.LookRotation(toPlat), 8f * dt);
                    if (charCtrl != null) charCtrl.Move(toPlat.normalized * 3.8f * dt);
                    walkPhase += dt * 8f;
                    camYaw = Mathf.LerpAngle(camYaw, -90f, 3f * dt);
                    camPitch = Mathf.Lerp(camPitch, 14f, 3f * dt);
                }
                else
                {
                    // Place arriving train 52m to the Right (+Z) so it glides Right -> Left into Bandra
                    if (southTrain != null)
                        southTrain.position = new Vector3(playerSpawnPos.x - 42f - 2.65f, southTrain.position.y, playerSpawnPos.z + 45f + 52f);
                    simStage = 3;
                    simTimer = 0f;
                    missionText = "• SCENE 2/5: STANDING AT STATION — TRAIN ARRIVING R->L";
                }
            }
            else if (simStage == 3) // Standing at station watching train arrive Right-to-Left, then press Board
            {
                if (player != null) player.rotation = Quaternion.Slerp(player.rotation, Quaternion.LookRotation(Vector3.left), 6f * dt);
                camYaw = Mathf.LerpAngle(camYaw, -90f, 5f * dt);
                camPitch = Mathf.Lerp(camPitch, 14f, 5f * dt);
                if (southTrain != null)
                {
                    float stopZ = playerSpawnPos.z + 45f;
                    if (southTrain.position.z > stopZ + 1.5f)
                    {
                        for (int ti = 0; ti < trainStopTimers.Length; ti++) trainStopTimers[ti] = 0f;
                    }
                    else if (simTimer > 3.5f)
                    {
                        ridingTrain = southTrain;
                        if (player != null) player.gameObject.SetActive(false);
                        UpdateControlGroups();
                        simStage = 4;
                        simTimer = 0f;
                        missionText = "• SCENE 3/5: BOARDED TRAIN — TOP VIEW SCROLLING";
                    }
                }
            }
            else if (simStage == 4) // Train Top-View scrolling through city to Dadar Station (Z = -150)
            {
                if (ridingTrain == null) { simActive = false; return; }
                for (int ti = 0; ti < trainStopTimers.Length; ti++) trainStopTimers[ti] = 0f;
                if (ridingTrain.position.z <= playerSpawnPos.z - 150f || simTimer > 11f)
                {
                    // Exit at Dadar Station East platform edge (clear unobstructed R->L view of departing train)
                    ridingTrain = null;
                    if (player != null)
                    {
                        player.gameObject.SetActive(true);
                        TeleportPlayerSafe(SnapGround(playerSpawnPos + new Vector3(-34.5f, 0f, -150f)) + Vector3.up * 0.25f);
                        player.rotation = Quaternion.LookRotation(Vector3.left);
                    }
                    UpdateControlGroups();
                    camYaw = -90f;
                    camPitch = 12f;
                    camDistance = 6.2f;
                    simStage = 5;
                    simTimer = 0f;
                    missionText = "• SCENE 4/5: EXITED AT DADAR — TRAIN SLIDING R->L TO NEXT STATION";
                }
            }
            else if (simStage == 5) // Outside view watching train slide Right-to-Left further toward Churchgate
            {
                for (int ti = 0; ti < trainStopTimers.Length; ti++) trainStopTimers[ti] = 0f;
                camYaw = Mathf.LerpAngle(camYaw, -90f, 5f * dt);
                camPitch = Mathf.Lerp(camPitch, 12f, 5f * dt);
                if (simTimer > 4.5f)
                {
                    simActive = false;
                    simStage = 0;
                    ridingTrain = null;
                    currentVehicle = null;
                    joyInput = Vector2.zero;
                    sprintHeld = false; gasHeld = false; brakeHeld = false; upHeld = false; downHeld = false;
                    camPitch = 16f;
                    camDistance = 5.4f;
                    manualCamTimer = 0f;
                    if (player != null)
                    {
                        player.gameObject.SetActive(true);
                        TeleportPlayerSafe(SnapGround(playerSpawnPos + new Vector3(-18f, 0f, -150f)) + Vector3.up * 0.25f);
                    }
                    UpdateControlGroups();
                    missionText = "• SIMULATION COMPLETE: FULL MAP & STATION SCENE DONE!";
                }
            }
        }

        void ToggleEnterExitStation()
        {
            if (player == null || currentVehicle != null || ridingTrain != null) return;
            float railX = playerSpawnPos.x - 42f;
            float dxRail = Mathf.Abs(player.position.x - railX);
            if (dxRail < 13f)
            {
                // Currently inside station -> Exit to clear street outside
                TeleportPlayerSafe(SnapGround(new Vector3(railX + 24f, 0f, player.position.z)) + Vector3.up * 0.25f);
                missionText = "• EXITED STATION TO STREET";
            }
            else
            {
                // Outside near station -> Enter clear platform edge facing West (R->L train view)
                TeleportPlayerSafe(SnapGround(new Vector3(railX + 7.5f, 0f, player.position.z)) + Vector3.up * 0.25f);
                player.rotation = Quaternion.LookRotation(Vector3.left);
                camYaw = -90f; camPitch = 12f;
                missionText = "• ENTERED STATION — WATCH TRAINS R->L OR TAP BOARD";
            }
        }

        public void ToggleEnterExitVehicle()
        {
            if (ridingTrain != null)
            {
                if (player != null)
                {
                    player.gameObject.SetActive(true);
                    TeleportPlayerSafe(SnapGround(ridingTrain.position + Vector3.right * 22f) + Vector3.up * 0.25f);
                }
                ridingTrain = null;
                camPitch = 16f;
                camDistance = 5.4f;
                UpdateControlGroups();
                return;
            }
            if (currentVehicle != null)
            {
                bool wasAir = currentVehicle.kind == "Heli" || currentVehicle.kind == "Plane";
                if (player != null)
                {
                    player.gameObject.SetActive(true);
                    player.position = currentVehicle.root.transform.position + currentVehicle.root.transform.right * 3.0f + Vector3.up * 0.4f;
                    if (wasAir && player.position.y > 4.0f)
                    {
                        isFreefalling = true;
                        currentVehicle = null;
                        DeployParachute();
                        UpdateControlGroups();
                        return;
                    }
                }
                currentVehicle = null;
                UpdateControlGroups();
                return;
            }
            if (player == null) return;
            VehicleEntry best = null;
            float bestDist = 8.5f;
            foreach (var v in vehicles)
            {
                if (v == null || v.root == null) continue;
                float d = Vector3.Distance(player.position, v.root.transform.position);
                if (d < bestDist) { bestDist = d; best = v; }
            }
            if (best != null)
            {
                currentVehicle = best;
                if (best.kind != "Bike") player.gameObject.SetActive(false);
                UpdateControlGroups();
                return;
            }
            // Allow boarding Mumbai Local Train from stations or near the railway tracks
            if (localTrains.Count > 0 && Mathf.Abs(player.position.x - (playerSpawnPos.x - 42f)) < 26f)
            {
                Transform bestTrain = null;
                float bestTDist = float.MaxValue;
                foreach (var tr in localTrains)
                {
                    if (tr == null) continue;
                    float td = Vector3.Distance(player.position, tr.position);
                    if (td < bestTDist) { bestTDist = td; bestTrain = tr; }
                }
                if (bestTrain != null)
                {
                    ridingTrain = bestTrain;
                    player.gameObject.SetActive(false);
                    missionText = "• BOARDED LOCAL TRAIN — TOP VIEW ACROSS CITY";
                    UpdateControlGroups();
                }
            }
        }

        void UpdateControlGroups()
        {
            bool inVeh = currentVehicle != null;
            bool onTrain = ridingTrain != null;
            bool isAir = inVeh && (currentVehicle.kind == "Heli" || currentVehicle.kind == "Plane");
            if (onFootGroup != null) onFootGroup.SetActive(!inVeh && !onTrain);
            if (vehicleGroup != null) vehicleGroup.SetActive(inVeh);
            if (heliGroup != null) heliGroup.SetActive(isAir);
            if (enterExitLabel != null)
            {
                bool nearRail = !inVeh && !onTrain && player != null && Mathf.Abs(player.position.x - (playerSpawnPos.x - 42f)) < 26f;
                enterExitLabel.text = (inVeh || onTrain) ? "EXIT" : (nearRail ? "BOARD" : "DRIVE");
            }
        }

        public void DeployParachute()
        {
            if (player == null || isParachuting) return;
            isFreefalling = false;
            isParachuting = true;
            if (parachuteBtn != null) parachuteBtn.gameObject.SetActive(false);
            missionText = "• PARACHUTE DEPLOYED! GLIDE TO LAND";

            parachuteCanopy = new GameObject("ParachuteCanopy");
            parachuteCanopy.transform.SetParent(player, false);
            parachuteCanopy.transform.localPosition = new Vector3(0, 3.6f, 0);

            var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dome.transform.SetParent(parachuteCanopy.transform, false);
            dome.transform.localScale = new Vector3(3.8f, 1.4f, 3.2f);
            Destroy(dome.GetComponent<Collider>());
            dome.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.95f, 0.25f, 0.65f), 0.35f);

            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    var cord = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    cord.transform.SetParent(parachuteCanopy.transform, false);
                    cord.transform.localPosition = new Vector3(sx * 0.65f, -1.1f, sz * 0.45f);
                    cord.transform.localRotation = Quaternion.Euler(sz * -14f, 0f, sx * 22f);
                    cord.transform.localScale = new Vector3(0.03f, 1.2f, 0.03f);
                    Destroy(cord.GetComponent<Collider>());
                    cord.GetComponent<Renderer>().material = MakeWorldMat(null, Color.white, 0.2f);
                }
            }
        }

        void ApplyDayNight()
        {
            if (sunLight != null)
            {
                sunLight.color = isNight ? new Color(0.55f, 0.62f, 0.95f) : new Color(1f, 0.88f, 0.68f);
                sunLight.intensity = isNight ? 0.68f : 1.65f;
                sunLight.shadowBias = 0.03f;
                sunLight.shadowNormalBias = 0.4f;
                sunLight.shadowStrength = 0.88f;
                sunLight.transform.rotation = Quaternion.Euler(isNight ? 28f : 32f, -45f, 0f);
            }
            Material sky = isNight ? nightSkybox : daySkybox;
            if (sky != null) RenderSettings.skybox = sky;
            if (mainCam != null)
            {
                mainCam.clearFlags = sky != null ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
                mainCam.backgroundColor = isNight ? new Color(0.05f, 0.04f, 0.14f) : new Color(0.45f, 0.72f, 0.95f);
            }
            if (skyDome != null)
            {
                var r = skyDome.GetComponent<Renderer>();
                if (r != null)
                    r.material = MakeSkyMat(isNight);
            }
            RenderSettings.ambientLight = isNight ? new Color(0.18f, 0.16f, 0.3f) : new Color(0.6f, 0.62f, 0.7f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = isNight ? new Color(0.08f, 0.06f, 0.18f) : new Color(0.78f, 0.68f, 0.65f);
            RenderSettings.fogDensity = isNight ? 0.0028f : 0.0018f;

            foreach (var nl in nightLights)
                if (nl != null && nl.pointLight != null) nl.pointLight.enabled = isNight;
        }

        void UpdateHUD()
        {
            if (hudStatusText != null)
            {
                string zone = "Bandra";
                if (player != null)
                {
                    float dz = player.position.z - playerSpawnPos.z;
                    if (dz > 230f) zone = "Borivali";
                    else if (dz > 100f) zone = "Andheri";
                    else if (dz > -60f) zone = "Bandra";
                    else if (dz > -240f) zone = "Dadar";
                    else zone = "Churchgate";
                }
                hudStatusText.text = ridingTrain != null ? $"Local Train • {zone} • Top View (Tap EXIT)" : (currentVehicle != null ? $"{currentVehicle.kind} • {zone} • VEH {currentVehicle.vehHealth:F0}% ({Mathf.Abs(Mathf.RoundToInt(currentVehicle.speed * 3.2f))} km/h)" : $"On Foot • Mumbai ({zone})");
                if (fullMapPlayerDot != null && player != null)
                {
                    float mx = Mathf.Clamp((player.position.x - playerSpawnPos.x) * 0.45f, -220f, 220f);
                    float my = Mathf.Clamp((player.position.z - playerSpawnPos.z) * 0.42f, -165f, 165f);
                    fullMapPlayerDot.anchoredPosition = new Vector2(mx, my);
                }
            }
            if (hudMissionText != null) hudMissionText.text = missionText;
            if (hudCashText != null) hudCashText.text = $"${cash:N0}";
            if (hudWantedText != null)
            {
                string s = "";
                for (int i = 0; i < 5; i++) s += i < wantedStars ? "★" : "☆";
                hudWantedText.text = s;
            }
            if (healthFill != null) healthFill.fillAmount = Mathf.Clamp01(health / maxHealth);
            if (armorFill != null) armorFill.fillAmount = Mathf.Clamp01(armor / 100f);

            if (player != null)
            {
                for (int i = 0; i < policeUnits.Count && i < radarPoliceDots.Count; i++)
                {
                    if (policeUnits[i].root == null) continue;
                    Vector3 rel = policeUnits[i].root.transform.position - player.position;
                    Vector2 mapPos = new Vector2(rel.x, rel.z) * 1.1f;
                    radarPoliceDots[i].anchoredPosition = Vector2.ClampMagnitude(mapPos, 78f);
                }
            }
        }

        // ==================== 600x600 VICE CITY OPEN WORLD ====================
        void BuildCityWorld()
        {
            if (useExistingCartoonCity)
            {
                // Register all existing Cartoon City FREE cars in Demonstration.unity as driveable!
                foreach (var r in FindObjectsByType<Renderer>())
                {
                    string n = r.gameObject.name;
                    if ((n.StartsWith("Car_") || n.StartsWith("Futuristic_Car")) && !n.Contains("Wheel") && !n.Contains("Spoiler"))
                    {
                        if (r.gameObject.GetComponent<VehicleMarker>() == null)
                            r.gameObject.AddComponent<VehicleMarker>().kind = "Car";
                    }
                }

                // Entry Asset House right on Vice City Boulevard & Spawn directly in Vice City Center!
                Vector3 housePos = playerSpawnPos + new Vector3(-14f, 0.05f, -4f);
                if (entryHousePrefab != null)
                {
                    var house = Instantiate(entryHousePrefab, housePos, Quaternion.Euler(0, 90f, 0));
                    UpgradeMaterialsToUrp(house);
                    var hRends = house.GetComponentsInChildren<Renderer>(true);
                    if (hRends.Length > 0)
                    {
                        Bounds hb = hRends[0].bounds;
                        for (int ri = 1; ri < hRends.Length; ri++) hb.Encapsulate(hRends[ri].bounds);
                        if (hb.size.y > 0.1f && hb.size.y < 7.2f)
                            house.transform.localScale *= (7.2f / hb.size.y);
                    }
                    foreach (var col in house.GetComponentsInChildren<Collider>(true))
                        Destroy(col); // make house interior & doorway 100% roamable!
                }
                if (entryDoorPrefab != null)
                {
                    var door = Instantiate(entryDoorPrefab, housePos + new Vector3(4.9f, 0f, 1.0f), Quaternion.identity);
                    UpgradeMaterialsToUrp(door);
                    FitToHeight(door, 2.3f);
                    foreach (var col in door.GetComponentsInChildren<Collider>(true))
                        Destroy(col);
                    introDoorTransform = door.transform;
                }
                // Spawn 3D Armor Plate Pickups from Battle Royale UI asset pack
                if (armourPlatePrefab != null)
                {
                    Vector3[] apPos = { playerSpawnPos + new Vector3(-6f, 0f, 2f), playerSpawnPos + new Vector3(6.5f, 0f, 14f) };
                    foreach (var p in apPos)
                    {
                        var ap = Instantiate(armourPlatePrefab, SnapGround(p), Quaternion.identity);
                        UpgradeMaterialsToUrp(ap);
                        ap.transform.localScale = Vector3.one * 0.65f;
                        AlignToRoad(ap, 0.2f);
                        armorPickups.Add(ap);
                    }
                }
                // Spawn extra destroyable asset crates/cabinets/sheds in open vacant spaces for destruction
                if (destructibleAssetPrefabs != null && destructibleAssetPrefabs.Length > 0)
                {
                    Vector3[] dSpots = {
                        playerSpawnPos + new Vector3(-16f, 0.05f, 14f),
                        playerSpawnPos + new Vector3(18f, 0.05f, -14f),
                        playerSpawnPos + new Vector3(24f, 0.05f, 24f),
                        playerSpawnPos + new Vector3(-22f, 0.05f, 34f),
                        playerSpawnPos + new Vector3(32f, 0.05f, -28f),
                        playerSpawnPos + new Vector3(48f, 0.05f, 12f),
                        playerSpawnPos + new Vector3(-58f, 0.05f, -22f),
                        playerSpawnPos + new Vector3(62f, 0.05f, -38f)
                    };
                    for (int ds = 0; ds < dSpots.Length; ds++)
                    {
                        var dp = destructibleAssetPrefabs[ds % destructibleAssetPrefabs.Length];
                        if (dp == null) continue;
                        var dobj = Instantiate(dp, SnapGround(dSpots[ds]), Quaternion.Euler(0, ds * 45f, 0));
                        UpgradeMaterialsToUrp(dobj);
                        dobj.transform.localScale = Vector3.one * (dp.name.ToLowerInvariant().Contains("shed") ? 1.25f : 0.85f);
                        AlignToRoad(dobj, 0.02f);
                        if (dobj.GetComponentInChildren<Collider>() == null)
                            dobj.AddComponent<BoxCollider>().size = new Vector3(1.8f, 1.8f, 1.8f);
                        explosiveBarrels.Add(dobj);
                    }
                }

                // Spawn Player (Jason / Lucia) cleanly on top of the surface!
                player = CreateDetailedPlayer(SnapGround(playerSpawnPos + new Vector3(-6.5f, 0f, -2f)) + Vector3.up * 0.25f);
                camYaw = 10f; camPitch = 16f;

                // Don't flood spawn with dozens of parked cars: place 1 starter Auto Rickshaw + 1 Superbike nearby,
                // and spawn NPCs driving different vehicles on the roads that the player can punch/stop & steal!
                SpawnAutoRickshaw("Auto_Rickshaw_Starter", playerSpawnPos + new Vector3(-3.6f, 0.55f, 6f), 15f);
                GameObject starterBike = (allBikePrefabs != null && allBikePrefabs.Length > 0 && allBikePrefabs[0] != null) ? allBikePrefabs[0] : motoPrefab;
                SpawnBike("NakedBike_Starter", playerSpawnPos + new Vector3(3.6f, 0.55f, 4f), Color.cyan, starterBike);
                SpawnHeli("Starter_Heli", playerSpawnPos + new Vector3(19f, 0.05f, 34f));

                // NPC-driven vehicles moving along Mumbai roads (punch or shoot to slow/stop driver & steal!)
                for (int nv = 0; nv < 8; nv++)
                {
                    bool north = nv % 2 == 0;
                    Vector3 nPos = playerSpawnPos + new Vector3(north ? 4.4f : -4.4f, 0.55f, -90f + nv * 32f);
                    float nYaw = north ? 0f : 180f;
                    GameObject vehObj = null;
                    string kind = "Car";
                    if (nv % 4 == 0) vehObj = SpawnAutoRickshaw("NPC_Rickshaw_" + nv, nPos, nYaw);
                    else if (nv % 4 == 1) vehObj = SpawnPrefabCar("NPC_Taxi_" + nv, nPos, nYaw, otakuTaxiPrefab ?? classicCarPrefab);
                    else if (nv % 4 == 2) vehObj = SpawnBestBus("NPC_BEST_Bus_" + nv, nPos, nYaw);
                    else { vehObj = SpawnBike("NPC_Bike_" + nv, nPos, Color.yellow, starterBike); kind = "Bike"; }
                    if (vehObj != null)
                    {
                        var vm = vehObj.GetComponent<VehicleMarker>();
                        if (vm != null) Destroy(vm);
                        GameObject drv = null;
                        if (npcPrefabs != null && npcPrefabs.Length > 0 && npcPrefabs[nv % npcPrefabs.Length] != null)
                        {
                            drv = Instantiate(npcPrefabs[nv % npcPrefabs.Length], vehObj.transform, false);
                            UpgradeMaterialsToUrp(drv);
                            FitToHeight(drv, 1.55f);
                            drv.transform.localPosition = new Vector3(0f, 0.25f, 0f);
                        }
                        npcCars.Add(new NpcDriverCar { root = vehObj.transform, driverNpc = drv, kind = kind, speed = 4.5f + (nv % 3) * 0.9f });
                    }
                }

                // Roaming Pet Dogs on sidewalks & parks
                for (int dg = 0; dg < 5; dg++)
                    SpawnPetDog("PetDog_" + dg, playerSpawnPos + new Vector3((dg % 2 == 0 ? -9.5f : 9.5f), 0.1f, -15f + dg * 18f), dg * 72f);

                // 2 Moving Mumbai Western Railway Local Trains (Borivali <-> Churchgate, 20s cycle both sides)
                localTrains.Add(SpawnMumbaiLocalTrain("Mumbai_Local_North", new Vector3(playerSpawnPos.x - 42f + 2.65f, playerSpawnPos.y + 0.1f, playerSpawnPos.z - 55f), 0f));
                localTrains.Add(SpawnMumbaiLocalTrain("Mumbai_Local_South", new Vector3(playerSpawnPos.x - 42f - 2.65f, playerSpawnPos.y + 0.1f, playerSpawnPos.z + 65f), 180f));
                SpawnHeli("Cartoon_Heli_1", playerSpawnPos + new Vector3(255f, 1.1f, 24f));
                SpawnHeliVariant("Cartoon_Heli_2", playerSpawnPos + new Vector3(255f, 1.1f, -20f), heli2Prefab ?? heliPrefab);
                SpawnBoat("Vice_River_Boat", playerSpawnPos + new Vector3(170f, 0.0f, 10f));
                SpawnBoat("Vice_Ocean_Boat", playerSpawnPos + new Vector3(360f, 0.0f, -15f));

                // Spawn Water Buoy Rings for Boat & Swimming activities
                Vector3[] ringOffsets = { new Vector3(170f, 0.5f, 35f), new Vector3(170f, 0.5f, 75f), new Vector3(360f, 0.5f, 25f), new Vector3(360f, 0.5f, 65f) };
                foreach (var ro in ringOffsets)
                {
                    var wr = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    wr.name = "WaterRing";
                    wr.transform.position = playerSpawnPos + ro;
                    wr.transform.localScale = new Vector3(4.5f, 0.25f, 4.5f);
                    Destroy(wr.GetComponent<Collider>());
                    wr.GetComponent<Renderer>().material = MakeWorldMat(null, Color.cyan, 0.9f, Color.cyan * 3.5f);
                    waterRings.Add(wr);
                }

                // Multi-layered Fluffy 3D Clouds in Sky
                for (int c = 0; c < 14; c++)
                {
                    var cloud = new GameObject("SkyCloud_" + c);
                    cloud.transform.position = playerSpawnPos + new Vector3(-220f + c * 36f, 65f + (c % 3) * 14f, -160f + (c % 5) * 75f);
                    for (int p = 0; p < 3; p++)
                    {
                        var puff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        puff.transform.SetParent(cloud.transform, false);
                        puff.transform.localPosition = new Vector3((p - 1) * 7f, (p == 1 ? 1.8f : 0f), (p % 2) * 2.5f);
                        puff.transform.localScale = new Vector3(14f + p * 2f, 5.5f, 10f);
                        Destroy(puff.GetComponent<Collider>());
                        puff.GetComponent<Renderer>().material = MakeWorldMat(null, Color.white, 0.05f);
                    }
                    skyClouds.Add(cloud.transform);
                }

                SpawnOfficerNPC("SWAT_1", SnapGround(playerSpawnPos + new Vector3(-6f, 0f, 6f)), true);
                SpawnOfficerNPC("SWAT_2", SnapGround(playerSpawnPos + new Vector3(6f, 0f, 14f)), true);

                // Spawn Adventure Character Pedestrians
                for (int i = 0; i < 8; i++)
                {
                    if (npcPrefabs == null || npcPrefabs.Length == 0 || npcPrefabs[i % npcPrefabs.Length] == null) continue;
                    var ped = new GameObject("AdventureNPC_" + i);
                    ped.transform.position = SnapGround(playerSpawnPos + new Vector3((i % 2 == 0) ? -7.5f : 7.5f, 0f, -20f + i * 8f));
                    ped.transform.rotation = Quaternion.Euler(0f, (i % 2 == 0) ? 0f : 180f, 0f);
                    var npcModel = Instantiate(npcPrefabs[i % npcPrefabs.Length], ped.transform, false);
                    UpgradeMaterialsToUrp(npcModel);
                    FitToHeight(npcModel, 1.78f);
                    pedestrians.Add(ped.transform);
                    pedAnims.Add(BindPedAnim(ped.transform, npcModel, i * 1.1f));
                }
                return;
            }

            // Sky Dome
            skyDome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            skyDome.name = "ViceSkyDome";
            skyDome.transform.localScale = Vector3.one * 750f;
            Destroy(skyDome.GetComponent<Collider>());
            // Invert normals by negative scale or use Back-culled unlit? Better: invert triangles so inner face renders!
            var skyMesh = skyDome.GetComponent<MeshFilter>().mesh;
            var tris = skyMesh.triangles;
            for (int i = 0; i < tris.Length; i += 3) { int t = tris[i]; tris[i] = tris[i + 1]; tris[i + 1] = t; }
            skyMesh.triangles = tris;
            skyDome.GetComponent<Renderer>().material = MakeSkyMat(isNight);

            // Huge 1000x1000 ground, Vice River, Bridges, Vice Beach, Vice Ocean & Airport
            CreateWorldPlane("CityGround", new Vector3(-60, -0.02f, 0), new Vector3(85, 1, 100), grassTex, new Color(0.14f, 0.24f, 0.16f), 0.15f);
            CreateWorldPlane("ViceRiver", new Vector3(240, -0.22f, 0), new Vector3(6, 1, 100), waterTex, new Color(0.06f, 0.42f, 0.65f), 0.94f);
            CreateWorldPlane("ViceBeach", new Vector3(295, 0.01f, 0), new Vector3(6, 1, 100), sandTex, new Color(0.9f, 0.8f, 0.6f), 0.18f);
            CreateWorldPlane("ViceOcean", new Vector3(440, -0.25f, 0), new Vector3(30, 1, 110), waterTex, new Color(0.06f, 0.4f, 0.66f), 0.95f);

            // Airport Runway in South-West
            CreateWorldRoad("AirportRunway", new Vector3(-220, 0.03f, -180), new Vector3(30f, 0.08f, 280f), asphaltTex);
            for (int z = -290; z <= -60; z += 18)
                CreateStripe(new Vector3(-220, 0.08f, z), new Vector3(1.2f, 0.02f, 9f), Color.white);

            // 7x7 City Boulevard Grid (800m x 800m)
            float[] roadPos = { -220f, -110f, -55f, 0f, 55f, 110f, 200f };
            foreach (float x in roadPos)
                CreateWorldRoad("Blvd_NS_" + x, new Vector3(x, 0.02f, 0), new Vector3(18f, 0.06f, 760f), asphaltTex);
            foreach (float z in roadPos)
                CreateWorldRoad("Ave_EW_" + z, new Vector3(0, 0.02f, z), new Vector3(520f, 0.06f, 18f), asphaltTex);

            // 3 Drivable Concrete Highway Bridges across Vice River
            CreateBridge("North_Bridge", new Vector3(240, 0.25f, 110f), 68f);
            CreateBridge("Main_Bridge", new Vector3(240, 0.25f, 0f), 68f);
            CreateBridge("South_Bridge", new Vector3(240, 0.25f, -110f), 68f);

            // Populate Cartoon City FREE Street Props (Traffic Lights, Bus Stops, Fountains, Billboards)
            if (cityPropPrefabs != null && cityPropPrefabs.Length > 0)
            {
                for (int i = 0; i < 16; i++)
                {
                    var pp = cityPropPrefabs[i % cityPropPrefabs.Length];
                    if (pp == null) continue;
                    var propGo = Instantiate(pp);
                    float px = (i % 2 == 0) ? -11.5f : 11.5f;
                    float pz = -160f + i * 24f;
                    propGo.transform.position = new Vector3(px, 0.24f, pz);
                    propGo.transform.localScale = Vector3.one * 1.25f;
                    UpgradeMaterialsToUrp(propGo);
                }
            }

            // Yellow center lines & white crosswalks on main Vice Blvd
            for (int z = -180; z <= 180; z += 12)
            {
                CreateStripe(new Vector3(-0.22f, 0.06f, z), new Vector3(0.16f, 0.02f, 8f), new Color(0.95f, 0.78f, 0.15f));
                CreateStripe(new Vector3(0.22f, 0.06f, z), new Vector3(0.16f, 0.02f, 8f), new Color(0.95f, 0.78f, 0.15f));
            }
            for (float x = -7f; x <= 7f; x += 2f)
                CreateStripe(new Vector3(x, 0.06f, -4f), new Vector3(0.9f, 0.02f, 3.2f), Color.white);

            CreateSidewalk(new Vector3(-12.5f, 0.12f, 0), new Vector3(7f, 0.24f, 440f));
            CreateSidewalk(new Vector3(12.5f, 0.12f, 0), new Vector3(7f, 0.24f, 440f));

            // VICE BANK + 18 Art Deco & Modern Glass Skyscrapers
            BuildArtDecoBuilding("VICE BANK", new Vector3(24, 0, 22), new Vector3(20, 24, 24), glassTex, new Color(0.22f, 0.28f, 0.36f), new Color(0.15f, 0.95f, 1f), true);
            Color[] neons = { new Color(1f, 0.22f, 0.78f), new Color(0.2f, 0.92f, 1f), new Color(1f, 0.72f, 0.2f), new Color(0.2f, 1f, 0.65f) };
            int bi = 0;
            float[] bx = { -78f, -24f, 24f };
            float[] bz = { -135f, -82f, -26f, 26f, 82f, 135f };
            foreach (float x in bx)
            {
                foreach (float z in bz)
                {
                    if (Mathf.Abs(x - 24f) < 1f && Mathf.Abs(z - 26f) < 6f) continue; // skip VICE BANK slot
                    float h = 22f + ((bi * 7) % 26);
                    BuildArtDecoBuilding($"Skyscraper_{bi}", new Vector3(x, 0, z), new Vector3(19, h, 20),
                        (bi % 2 == 0) ? glassTex : brickTex,
                        (bi % 2 == 0) ? new Color(0.16f, 0.22f, 0.32f) : new Color(0.32f, 0.26f, 0.34f),
                        neons[bi % neons.Length], false);
                    bi++;
                }
            }

            // Street lamps, Palm trees & Beach Umbrellas
            for (int z = -110; z <= 130; z += 24)
            {
                CreateStreetLamp(new Vector3(-9.8f, 0.24f, z));
                CreateStreetLamp(new Vector3(9.8f, 0.24f, z + 12));
                CreatePalmTree(new Vector3(-10.5f, 0.24f, z + 6));
                CreatePalmTree(new Vector3(10.5f, 0.24f, z + 18));
                CreatePalmTree(new Vector3(114f, 0f, z));
                CreateBeachUmbrella(new Vector3(128f, 0f, z + 8), neons[(Mathf.Abs(z) / 24) % neons.Length]);
            }

            // Real 3D Player (Jackson.glb)
            player = CreateDetailedPlayer(new Vector3(0.5f, 0.1f, -9f));

            // Luxury Supercars (Ferrari SF90, Porsche 911 GT, Pink Supercar, G-Wagon SUV), Helicopter, Jet & Military/Police NPCs
            SpawnPorsche("Porsche_911_GT", new Vector3(-5.5f, 0.55f, 2f), new Color(0.98f, 0.78f, 0.12f), 15f);
            SpawnFerrari("Ferrari_SF90", new Vector3(5.6f, 0.55f, 12f), new Color(0.92f, 0.08f, 0.12f), 25f);
            SpawnCar("Pink_Supercar", new Vector3(-5.8f, 0.55f, -22f), new Color(0.95f, 0.12f, 0.65f), 0f);
            SpawnSUV("G_Wagon_SUV", new Vector3(5.8f, 0.55f, -18f), new Color(0.1f, 0.11f, 0.13f), 180f);
            SpawnCar("Cyan_SportsCar", new Vector3(5.5f, 0.55f, -35f), new Color(0.1f, 0.88f, 0.98f), 180f);
            SpawnPrefabCar("Futuristic_Hypercar", new Vector3(5.5f, 0.55f, -2f), 0f, futuristicCarPrefab);
            SpawnArmoredTruck(new Vector3(6.8f, 0.55f, 23f));
            SpawnBike("Neon_Moto", new Vector3(-5.2f, 0.55f, -5f), new Color(1f, 0.45f, 0.1f));
            SpawnHeli("Vice_Apache_Heli", new Vector3(280f, 1.1f, 14f));
            SpawnHeliVariant("Vice_Patrol_Heli", new Vector3(280f, 1.1f, -25f), heli2Prefab ?? heliPrefab);
            SpawnJet("Vice_Private_Jet", new Vector3(-220f, 1.2f, -150f));
            SpawnBoat("Vice_Speedboat", new Vector3(345f, 0.2f, -10f));

            // VCPD Police & Military SWAT Characters
            SpawnOfficerNPC("VCPD_Officer_1", new Vector3(-8.5f, 0.24f, 6f), false);
            SpawnOfficerNPC("VCPD_Officer_2", new Vector3(9.5f, 0.24f, 18f), false);
            SpawnOfficerNPC("Military_SWAT_1", new Vector3(10.5f, 0.24f, 26f), true);
            SpawnOfficerNPC("Military_SWAT_2", new Vector3(-9.5f, 0.24f, 20f), true);

            // Ambient Moving Traffic Cars, Sidewalk Pedestrians & Drifting Sky Clouds
            Color[] tCols = { new Color(0.85f, 0.85f, 0.88f), new Color(0.15f, 0.35f, 0.65f), new Color(0.65f, 0.15f, 0.2f), new Color(0.2f, 0.22f, 0.25f) };
            for (int i = 0; i < 6; i++)
            {
                bool north = (i % 2 == 0);
                var tc = new GameObject("TrafficCar_" + i);
                tc.AddComponent<VehicleMarker>().kind = "Car";
                tc.transform.position = new Vector3(north ? 4.2f : -4.2f, 0.55f, -150f + i * 55f);
                tc.transform.rotation = Quaternion.Euler(0f, north ? 0f : 180f, 0f);
                if (classicCarPrefab != null)
                {
                    var cm = Instantiate(classicCarPrefab, tc.transform, false);
                    UpgradeMaterialsToUrp(cm);
                    FitCarGltf(cm, 4.4f);
                }
                else
                {
                    BuildDetailedCarMesh(tc.transform, tCols[i % tCols.Length], new Color(0.08f, 0.1f, 0.14f), false);
                }
                trafficCars.Add(tc.transform);
            }
            for (int i = 0; i < 8; i++)
            {
                var ped = new GameObject("Pedestrian_" + i);
                ped.transform.position = new Vector3((i % 2 == 0) ? -11.5f : 11.5f, 0.24f, -80f + i * 22f);
                ped.transform.rotation = Quaternion.Euler(0f, (i % 2 == 0) ? 0f : 180f, 0f);
                if (npcPrefabs != null && npcPrefabs.Length > 0 && npcPrefabs[i % npcPrefabs.Length] != null)
                {
                    var npcModel = Instantiate(npcPrefabs[i % npcPrefabs.Length], ped.transform, false);
                    UpgradeMaterialsToUrp(npcModel);
                    FitToHeight(npcModel, 1.78f);
                }
                else
                {
                    Color shirt = tCols[(i + 1) % tCols.Length];
                    var pt = GameObject.CreatePrimitive(PrimitiveType.Cube); pt.transform.SetParent(ped.transform, false); pt.transform.localPosition = new Vector3(0, 1.15f, 0); pt.transform.localScale = new Vector3(0.44f, 0.6f, 0.26f); Destroy(pt.GetComponent<Collider>()); pt.GetComponent<Renderer>().material = MakeWorldMat(null, shirt, 0.3f);
                    var ph = GameObject.CreatePrimitive(PrimitiveType.Sphere); ph.transform.SetParent(ped.transform, false); ph.transform.localPosition = new Vector3(0, 1.6f, 0); ph.transform.localScale = Vector3.one * 0.28f; Destroy(ph.GetComponent<Collider>()); ph.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.82f, 0.62f, 0.5f), 0.2f);
                    CreateLimb(ped.transform, "LL", new Vector3(-0.12f, 0.82f, 0), new Vector3(0.16f, 0.78f, 0.18f), new Color(0.15f, 0.18f, 0.25f));
                    CreateLimb(ped.transform, "RL", new Vector3(0.12f, 0.82f, 0), new Vector3(0.16f, 0.78f, 0.18f), new Color(0.15f, 0.18f, 0.25f));
                }
                pedestrians.Add(ped.transform);
            }
            for (int i = 0; i < 10; i++)
            {
                var cl = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                cl.name = "Cloud_" + i;
                cl.transform.position = new Vector3(-200f + i * 45f, 95f + (i % 3) * 14f, -140f + (i % 4) * 85f);
                cl.transform.localScale = new Vector3(28f, 6f, 18f);
                Destroy(cl.GetComponent<Collider>());
                cl.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.65f, 0.58f, 0.75f), 0.05f);
                skyClouds.Add(cl.transform);
            }

            // Glowing fire/smoke particle effect at Vice Bank entrance
            // Bank fire effect only spawns on actual heist explosion, never at startup
        }

        void RegisterSpawnedVehicle(GameObject v, string kind)
        {
            var entry = new VehicleEntry { root = v, kind = kind, baseY = v.transform.position.y };
            if (kind == "Heli") entry.maxSpeed = 30f;
            else if (kind == "Plane") entry.maxSpeed = 54f;
            else if (kind == "Bike") { entry.maxSpeed = 36f; entry.turnSpeed = 115f; }
            else if (kind == "Boat") entry.maxSpeed = 28f;
            else entry.maxSpeed = 42f;
            var rotorList = new List<Transform>();
            foreach (Transform t in v.GetComponentsInChildren<Transform>())
                if (t.name.Contains("Rotor")) rotorList.Add(t);
            entry.rotors = rotorList.ToArray();
            vehicles.Add(entry);
        }

        void CallVehicle(string type)
        {
            if (garagePanel != null) garagePanel.SetActive(false);
            Vector3 fwd = player != null ? player.forward : Vector3.forward;
            Vector3 pos = (player != null ? player.position : Vector3.zero) + fwd * 7f;
            pos.y = (type == "Heli" || type == "Jet") ? 1.2f : 0.55f;
            float yaw = player != null ? player.eulerAngles.y : 0f;

            if (type == "Rickshaw") { var v = SpawnAutoRickshaw("Called_Rickshaw", pos, yaw); RegisterSpawnedVehicle(v, "Car"); }
            else if (type == "Hypercar") { var v = SpawnCar("Called_Hypercar", pos, new Color(0.1f, 0.88f, 0.98f), yaw); RegisterSpawnedVehicle(v, "Car"); }
            else if (type == "Futuristic") { var v = SpawnPrefabCar("Called_Futuristic", pos, yaw, futuristicCarPrefab); RegisterSpawnedVehicle(v, "Car"); }
            else if (type == "Classic50s") { var v = SpawnPrefabCar("Called_Classic50s", pos, yaw, classicCarPrefab); RegisterSpawnedVehicle(v, "Car"); }
            else if (type == "OtakuTaxi") { var v = SpawnPrefabCar("Called_MumbaiTaxi", pos, yaw, otakuTaxiPrefab ?? classicCarPrefab); RegisterSpawnedVehicle(v, "Car"); }
            else if (type == "OtakuSedan") { var v = SpawnPrefabCar("Called_OtakuSedan", pos, yaw, otakuSedanPrefab ?? classicCarPrefab); RegisterSpawnedVehicle(v, "Car"); }
            else if (type == "Car06") { var v = SpawnPrefabCar("Called_Car06", pos, yaw, (cityCarPrefabs != null && cityCarPrefabs.Length > 0) ? cityCarPrefabs[0] : classicCarPrefab); RegisterSpawnedVehicle(v, "Car"); }
            else if (type == "Car13") { var v = SpawnPrefabCar("Called_Car13", pos, yaw, (cityCarPrefabs != null && cityCarPrefabs.Length > 1) ? cityCarPrefabs[1] : classicCarPrefab); RegisterSpawnedVehicle(v, "Car"); }
            else if (type == "Car19") { var v = SpawnPrefabCar("Called_Car19", pos, yaw, (cityCarPrefabs != null && cityCarPrefabs.Length > 3) ? cityCarPrefabs[3] : classicCarPrefab); RegisterSpawnedVehicle(v, "Car"); }
            else if (type == "Heli") { var v = SpawnHeli("Called_Heli", pos + Vector3.up * 0.6f); RegisterSpawnedVehicle(v, "Heli"); }
            else if (type == "Heli2") { var v = SpawnHeliVariant("Called_Heli2", pos + Vector3.up * 0.6f, heli2Prefab ?? heliPrefab); RegisterSpawnedVehicle(v, "Heli"); }
            else if (type == "Bike")
            {
                GameObject bp = (allBikePrefabs != null && allBikePrefabs.Length > 0) ? allBikePrefabs[bikeCycleIdx++ % allBikePrefabs.Length] : motoPrefab;
                var v = SpawnBike("Called_Bike_" + bikeCycleIdx, pos, new Color(0.1f, 0.9f, 1f), bp);
                RegisterSpawnedVehicle(v, "Bike");
            }
            missionText = $"• CALLED {type.ToUpperInvariant()}";
        }

        GameObject SpawnPrefabCar(string name, Vector3 pos, float yaw, GameObject prefab)
        {
            var root = new GameObject(name);
            root.AddComponent<VehicleMarker>().kind = "Car";
            root.transform.position = SnapGround(pos) + Vector3.up * 0.04f;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (prefab != null)
            {
                var model = Instantiate(prefab, root.transform, false);
                UpgradeMaterialsToUrp(model);
                FitCarGltf(model, 4.6f);
                var colBox = root.AddComponent<BoxCollider>();
                colBox.size = new Vector3(2.1f, 1.3f, 4.6f);
                colBox.center = new Vector3(0, 0.25f, 0);
                return root;
            }
            BuildDetailedCarMesh(root.transform, Color.cyan, new Color(0.08f, 0.1f, 0.14f), false);
            return root;
        }

        GameObject SpawnHeliVariant(string name, Vector3 pos, GameObject prefab)
        {
            var root = new GameObject(name);
            root.AddComponent<VehicleMarker>().kind = "Heli";
            root.transform.position = pos;
            if (prefab != null)
            {
                var model = Instantiate(prefab, root.transform, false);
                UpgradeMaterialsToUrp(model);
                FitCarGltf(model, 8.5f);
                return root;
            }
            return SpawnHeli(name, pos);
        }

        void SpawnOfficerNPC(string name, Vector3 pos, bool isMilitary)
        {
            var npc = new GameObject(name);
            npc.transform.position = pos;
            if (soldierPrefab != null)
            {
                var model = Instantiate(soldierPrefab, npc.transform, false);
                UpgradeMaterialsToUrp(model);
                FitToHeight(model, 1.82f);
                pedestrians.Add(npc.transform);
                pedAnims.Add(BindPedAnim(npc.transform, model, pos.x * 0.3f));
                return;
            }
            Color uniform = isMilitary ? new Color(0.22f, 0.28f, 0.16f) : new Color(0.08f, 0.14f, 0.28f);
            Color vest = isMilitary ? new Color(0.14f, 0.16f, 0.12f) : new Color(0.05f, 0.08f, 0.16f);

            var torso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            torso.transform.SetParent(npc.transform, false);
            torso.transform.localPosition = new Vector3(0, 1.15f, 0);
            torso.transform.localScale = new Vector3(0.48f, 0.62f, 0.3f);
            torso.GetComponent<Renderer>().material = MakeWorldMat(null, vest, 0.4f);

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.transform.SetParent(npc.transform, false);
            head.transform.localPosition = new Vector3(0, 1.62f, 0);
            head.transform.localScale = new Vector3(0.28f, 0.32f, 0.3f);
            head.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.8f, 0.6f, 0.48f), 0.2f);

            var helmet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            helmet.transform.SetParent(npc.transform, false);
            helmet.transform.localPosition = new Vector3(0, 1.7f, 0);
            helmet.transform.localScale = new Vector3(0.32f, 0.22f, 0.34f);
            helmet.GetComponent<Renderer>().material = MakeWorldMat(null, uniform, 0.45f);

            CreateLimb(npc.transform, "LA", new Vector3(-0.32f, 1.38f, 0), new Vector3(0.14f, 0.55f, 0.14f), uniform);
            CreateLimb(npc.transform, "RA", new Vector3(0.32f, 1.38f, 0), new Vector3(0.14f, 0.55f, 0.14f), uniform);
            CreateLimb(npc.transform, "LL", new Vector3(-0.14f, 0.82f, 0), new Vector3(0.18f, 0.78f, 0.2f), uniform);
            CreateLimb(npc.transform, "RL", new Vector3(0.14f, 0.82f, 0), new Vector3(0.18f, 0.78f, 0.2f), uniform);

            // Tactical rifle
            var gun = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gun.transform.SetParent(npc.transform, false);
            gun.transform.localPosition = new Vector3(0.22f, 1.12f, 0.35f);
            gun.transform.localScale = new Vector3(0.08f, 0.12f, 0.75f);
            gun.GetComponent<Renderer>().material = MakeWorldMat(null, Color.black, 0.6f);
        }

        static void CreateBridge(string name, Vector3 pos, float length)
        {
            var root = new GameObject(name);
            root.transform.position = pos;
            var deck = GameObject.CreatePrimitive(PrimitiveType.Cube);
            deck.transform.SetParent(root.transform, false);
            deck.transform.localScale = new Vector3(length, 0.6f, 14f);
            deck.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.34f, 0.35f, 0.38f), 0.3f);
            for (int s = -1; s <= 1; s += 2)
            {
                var rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rail.transform.SetParent(root.transform, false);
                rail.transform.localPosition = new Vector3(0, 0.75f, s * 6.8f);
                rail.transform.localScale = new Vector3(length, 0.9f, 0.35f);
                rail.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.55f, 0.57f, 0.6f), 0.4f);
            }
        }

        static void CreateBeachUmbrella(Vector3 pos, Color col)
        {
            var root = new GameObject("Umbrella");
            root.transform.position = pos;
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.transform.SetParent(root.transform, false);
            pole.transform.localPosition = new Vector3(0, 1.3f, 0);
            pole.transform.localScale = new Vector3(0.08f, 1.3f, 0.08f);
            pole.GetComponent<Renderer>().material = MakeWorldMat(null, Color.white, 0.3f);
            var top = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            top.transform.SetParent(root.transform, false);
            top.transform.localPosition = new Vector3(0, 2.5f, 0);
            top.transform.localScale = new Vector3(2.8f, 0.12f, 2.8f);
            top.GetComponent<Renderer>().material = MakeWorldMat(null, col, 0.25f);
        }

        void CreateBankFireEffect(Vector3 pos)
        {
            var go = new GameObject("BankExplosionFX");
            go.transform.position = pos;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 1.2f;
            main.startSpeed = 3.8f;
            main.startSize = 3.4f;
            main.startColor = new Color(1f, 0.55f, 0.12f, 0.85f);
            main.maxParticles = 40;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 1.3f;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.material = MakeParticleMat(new Color(1f, 0.5f, 0.1f));
        }

        Material MakeParticleMat(Color col)
        {
            Shader sh = Shader.Find("Sprites/Default")
                ?? particleShader
                ?? Shader.Find("Universal Render Pipeline/Particles/Unlit");
            var m = new Material(sh);
            if (softParticleTex != null)
            {
                if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", softParticleTex);
            }
            if (m.HasProperty("_Color")) m.SetColor("_Color", col);
            m.renderQueue = 3000;
            return m;
        }

        static Texture2D CreateProceduralNormalMap()
        {
            int sz = 128;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float nx = Mathf.PerlinNoise(x * 0.18f, y * 0.18f) - 0.5f;
                    float ny = Mathf.PerlinNoise((x + 37) * 0.18f, (y + 53) * 0.18f) - 0.5f;
                    tex.SetPixel(x, y, new Color(0.5f + nx * 0.35f, 0.5f + ny * 0.35f, 1f, 1f));
                }
            }
            tex.Apply();
            return tex;
        }

        static Texture2D CreateSoftParticleTexture()
        {
            int sz = 64;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            float c = sz * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / c;
                    float a = Mathf.Pow(Mathf.Clamp01(1f - d), 2.2f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return tex;
        }

        Material MakeSkyMat(bool night)
        {
            int h = 128;
            var tex = new Texture2D(1, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            Color bot = night ? new Color(0.28f, 0.12f, 0.38f) : new Color(0.98f, 0.62f, 0.38f);
            Color mid = night ? new Color(0.08f, 0.07f, 0.22f) : new Color(0.85f, 0.48f, 0.55f);
            Color top = night ? new Color(0.02f, 0.02f, 0.08f) : new Color(0.22f, 0.48f, 0.85f);
            for (int y = 0; y < h; y++)
            {
                float t = (float)y / (h - 1);
                Color c = t < 0.55f ? Color.Lerp(bot, mid, t / 0.55f) : Color.Lerp(mid, top, (t - 0.55f) / 0.45f);
                tex.SetPixel(0, y, c);
            }
            tex.Apply();
            Shader sh = unlitShader
                ?? Shader.Find("Universal Render Pipeline/Unlit")
                ?? Shader.Find("Universal Render Pipeline/Lit")
                ?? Shader.Find("Standard");
            var m = new Material(sh);
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
            if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
            return m;
        }

        static Material MakeWorldMat(Texture2D tex, Color col, float smoothness, Color emission = default, Vector2 tiling = default)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var m = new Material(sh);
            if (tex != null)
            {
                if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
                if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
                if (tiling != default) m.mainTextureScale = tiling;
            }
            if (proceduralBumpTex != null && m.HasProperty("_BumpMap"))
            {
                m.SetTexture("_BumpMap", proceduralBumpTex);
                m.SetFloat("_BumpScale", 0.45f);
                m.EnableKeyword("_NORMALMAP");
            }
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
            if (m.HasProperty("_Color")) m.SetColor("_Color", col);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            if (emission != default)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emission);
            }
            return m;
        }

        static void CreateWorldPlane(string name, Vector3 pos, Vector3 scale, Texture2D tex, Color col, float smoothness)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Plane);
            go.name = name; go.transform.position = pos; go.transform.localScale = scale;
            go.GetComponent<Renderer>().material = MakeWorldMat(tex, col, smoothness, default, new Vector2(scale.x * 0.6f, scale.z * 0.6f));
        }

        static void CreateWorldRoad(string name, Vector3 pos, Vector3 scale, Texture2D tex)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name; go.transform.position = pos; go.transform.localScale = scale;
            go.GetComponent<Renderer>().material = MakeWorldMat(tex, new Color(0.14f, 0.15f, 0.18f), 0.92f, default, new Vector2(Mathf.Max(1f, scale.x / 18f), Mathf.Max(1f, scale.z / 18f)));
        }

        static void CreateStripe(Vector3 pos, Vector3 scale, Color col)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.position = pos; go.transform.localScale = scale;
            Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().material = MakeWorldMat(null, col, 0.6f);
        }

        static void CreateSidewalk(Vector3 pos, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.position = pos; go.transform.localScale = scale;
            go.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.32f, 0.33f, 0.36f), 0.35f);
        }

        static void BuildArtDecoBuilding(string name, Vector3 pos, Vector3 size, Texture2D tex, Color col, Color neonCol, bool isBank)
        {
            var root = new GameObject(name);
            root.transform.position = pos;

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0, size.y * 0.5f, 0);
            body.transform.localScale = size;
            body.GetComponent<Renderer>().material = MakeWorldMat(tex, col, 0.7f);

            var tier = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tier.transform.SetParent(root.transform, false);
            tier.transform.localPosition = new Vector3(0, size.y + 3f, 0);
            tier.transform.localScale = new Vector3(size.x * 0.7f, 6f, size.z * 0.7f);
            tier.GetComponent<Renderer>().material = MakeWorldMat(tex, col, 0.75f);

            var trim = GameObject.CreatePrimitive(PrimitiveType.Cube);
            trim.transform.SetParent(root.transform, false);
            trim.transform.localPosition = new Vector3(0, size.y + 0.3f, 0);
            trim.transform.localScale = new Vector3(size.x + 0.5f, 0.45f, size.z + 0.5f);
            trim.GetComponent<Renderer>().material = MakeWorldMat(null, neonCol, 0.9f, neonCol * 4.2f);

            float streetSideX = pos.x > 0 ? -size.x * 0.51f : size.x * 0.51f;
            var vertNeon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            vertNeon.transform.SetParent(root.transform, false);
            vertNeon.transform.localPosition = new Vector3(streetSideX, size.y * 0.55f, 0);
            vertNeon.transform.localScale = new Vector3(0.35f, size.y * 0.82f, 0.5f);
            vertNeon.GetComponent<Renderer>().material = MakeWorldMat(null, neonCol, 0.9f, neonCol * 4.5f);

            var awning = GameObject.CreatePrimitive(PrimitiveType.Cube);
            awning.transform.SetParent(root.transform, false);
            awning.transform.localPosition = new Vector3(pos.x > 0 ? -size.x * 0.5f - 1.2f : size.x * 0.5f + 1.2f, 4.4f, 0);
            awning.transform.localScale = new Vector3(2.8f, 0.35f, size.z * 0.75f);
            awning.GetComponent<Renderer>().material = MakeWorldMat(null, isBank ? Color.cyan : neonCol, 0.85f, (isBank ? Color.cyan : neonCol) * 3.5f);

            if (isBank)
            {
                var signGo = new GameObject("ViceBankSign");
                signGo.transform.SetParent(root.transform, false);
                signGo.transform.localPosition = new Vector3(-size.x * 0.5f - 2.65f, 5.5f, 0);
                signGo.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
                var tm = signGo.AddComponent<TextMesh>();
                tm.text = "VICE BANK";
                tm.fontSize = 48;
                tm.characterSize = 0.28f;
                tm.anchor = TextAnchor.MiddleCenter;
                tm.color = new Color(0.65f, 0.98f, 1f);
            }

            var lGo = new GameObject("NeonLight");
            lGo.transform.SetParent(root.transform, false);
            lGo.transform.localPosition = new Vector3(pos.x > 0 ? -size.x * 0.65f : size.x * 0.65f, 6f, 0);
            var l = lGo.AddComponent<Light>();
            l.type = LightType.Point; l.color = neonCol; l.range = 32f; l.intensity = 4.2f;
        }

        static void CreateStreetLamp(Vector3 pos)
        {
            var root = new GameObject("StreetLamp");
            root.transform.position = pos;
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.transform.SetParent(root.transform, false);
            pole.transform.localPosition = new Vector3(0, 3.2f, 0);
            pole.transform.localScale = new Vector3(0.14f, 3.2f, 0.14f);
            pole.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.2f, 0.22f, 0.25f), 0.7f);

            var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bulb.transform.SetParent(root.transform, false);
            bulb.transform.localPosition = new Vector3(pos.x > 0 ? -0.9f : 0.9f, 6.2f, 0);
            bulb.transform.localScale = Vector3.one * 0.45f;
            Destroy(bulb.GetComponent<Collider>());
            Color warm = new Color(1f, 0.82f, 0.55f);
            bulb.GetComponent<Renderer>().material = MakeWorldMat(null, warm, 0.9f, warm * 4f);

            var lGo = new GameObject("LampLight");
            lGo.transform.SetParent(root.transform, false);
            lGo.transform.localPosition = new Vector3(pos.x > 0 ? -1f : 1f, 5.8f, 0);
            var l = lGo.AddComponent<Light>();
            l.type = LightType.Point; l.color = warm; l.range = 20f; l.intensity = 2.6f;
        }

        static void CreatePalmTree(Vector3 pos)
        {
            var root = new GameObject("PalmTree");
            root.transform.position = pos;
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.transform.SetParent(root.transform, false);
            trunk.transform.localPosition = new Vector3(0, 4.2f, 0);
            trunk.transform.localRotation = Quaternion.Euler(4f, 0f, 3f);
            trunk.transform.localScale = new Vector3(0.38f, 4.2f, 0.38f);
            trunk.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.42f, 0.28f, 0.16f), 0.15f);

            for (int i = 0; i < 7; i++)
            {
                var leaf = GameObject.CreatePrimitive(PrimitiveType.Cube);
                leaf.transform.SetParent(root.transform, false);
                leaf.transform.localPosition = new Vector3(0, 8.3f, 0);
                leaf.transform.localRotation = Quaternion.Euler(22f, i * 51.4f, 0f);
                leaf.transform.localScale = new Vector3(0.85f, 0.1f, 3.8f);
                leaf.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.12f, 0.52f, 0.22f), 0.25f);
            }
        }

        Transform CreateDetailedPlayer(Vector3 pos)
        {
            var pGo = new GameObject("Player");
            pGo.transform.position = pos;
            var cc = pGo.AddComponent<CharacterController>();
            cc.height = 1.8f; cc.radius = 0.35f; cc.center = new Vector3(0, 0.9f, 0);

            if (jacksonPrefab != null)
            {
                var model = Instantiate(jacksonPrefab, pGo.transform, false);
                UpgradeMaterialsToUrp(model);
                FitToHeight(model, 1.8f);
                playerVisual = model.transform;
                var pa = BindPedAnim(pGo.transform, model, 0f);
                leftArm = pa.leftArm; leftArmRest = pa.laRest;
                rightArm = pa.rightArm; rightArmRest = pa.raRest;
                leftLeg = pa.leftLeg; leftLegRest = pa.llRest;
                rightLeg = pa.rightLeg; rightLegRest = pa.rlRest;
                return pGo.transform;
            }

            var torso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            torso.transform.SetParent(pGo.transform, false);
            torso.transform.localPosition = new Vector3(0, 1.15f, 0);
            torso.transform.localScale = new Vector3(0.48f, 0.62f, 0.28f);
            Destroy(torso.GetComponent<Collider>());
            torso.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.12f, 0.12f, 0.15f), 0.55f);

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.transform.SetParent(pGo.transform, false);
            head.transform.localPosition = new Vector3(0, 1.62f, 0);
            head.transform.localScale = new Vector3(0.28f, 0.32f, 0.3f);
            Destroy(head.GetComponent<Collider>());
            head.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.82f, 0.62f, 0.5f), 0.25f);

            leftArm = CreateLimb(pGo.transform, "LeftArm", new Vector3(-0.32f, 1.38f, 0), new Vector3(0.14f, 0.55f, 0.14f), new Color(0.12f, 0.12f, 0.15f));
            rightArm = CreateLimb(pGo.transform, "RightArm", new Vector3(0.32f, 1.38f, 0), new Vector3(0.14f, 0.55f, 0.14f), new Color(0.12f, 0.12f, 0.15f));
            leftLeg = CreateLimb(pGo.transform, "LeftLeg", new Vector3(-0.14f, 0.82f, 0), new Vector3(0.18f, 0.78f, 0.2f), new Color(0.14f, 0.22f, 0.36f));
            rightLeg = CreateLimb(pGo.transform, "RightLeg", new Vector3(0.14f, 0.82f, 0), new Vector3(0.18f, 0.78f, 0.2f), new Color(0.14f, 0.22f, 0.36f));
            return pGo.transform;
        }

        static void DropArmFromTPose(Transform upperArm, Transform root, float sideSign)
        {
            if (upperArm == null || upperArm.childCount == 0) return;
            Transform child = upperArm.GetChild(0);
            Vector3 armVec = (child.position - upperArm.position).normalized;
            if (Mathf.Abs(armVec.y) < 0.45f)
            {
                Vector3 downTarget = (Vector3.down * 0.94f + root.right * (sideSign * 0.25f)).normalized;
                upperArm.rotation = Quaternion.FromToRotation(armVec, downTarget) * upperArm.rotation;
            }
        }

        static PedAnim BindPedAnim(Transform root, GameObject model, float startPhase)
        {
            var pa = new PedAnim { root = root, phase = startPhase };
            foreach (Transform bone in model.GetComponentsInChildren<Transform>(true))
            {
                string bn = bone.name.ToLowerInvariant();
                if (pa.leftArm == null && (bn.Contains("leftarm") || bn.Contains("leftupperarm") || bn.Contains("upperarm_l") || bn.Contains("arm_l") || bn.Contains("l_upperarm")))
                    pa.leftArm = bone;
                else if (pa.rightArm == null && (bn.Contains("rightarm") || bn.Contains("rightupperarm") || bn.Contains("upperarm_r") || bn.Contains("arm_r") || bn.Contains("r_upperarm")))
                    pa.rightArm = bone;
                else if (pa.leftLeg == null && (bn.Contains("leftupleg") || bn.Contains("leftthigh") || bn.Contains("thigh_l") || bn.Contains("upleg_l") || bn.Contains("l_thigh")))
                    pa.leftLeg = bone;
                else if (pa.rightLeg == null && (bn.Contains("rightupleg") || bn.Contains("rightthigh") || bn.Contains("thigh_r") || bn.Contains("upleg_r") || bn.Contains("r_thigh")))
                    pa.rightLeg = bone;
            }
            DropArmFromTPose(pa.leftArm, root, -1f);
            DropArmFromTPose(pa.rightArm, root, 1f);
            if (pa.leftArm != null) pa.laRest = pa.leftArm.localRotation;
            if (pa.rightArm != null) pa.raRest = pa.rightArm.localRotation;
            if (pa.leftLeg != null) pa.llRest = pa.leftLeg.localRotation;
            if (pa.rightLeg != null) pa.rlRest = pa.rightLeg.localRotation;
            return pa;
        }

        static Transform CreateLimb(Transform parent, string name, Vector3 pivotPos, Vector3 scale, Color col)
        {
            var pivot = new GameObject(name);
            pivot.transform.SetParent(parent, false);
            pivot.transform.localPosition = pivotPos;
            var mesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mesh.transform.SetParent(pivot.transform, false);
            mesh.transform.localPosition = new Vector3(0, -scale.y * 0.5f, 0);
            mesh.transform.localScale = scale;
            Destroy(mesh.GetComponent<Collider>());
            mesh.GetComponent<Renderer>().material = MakeWorldMat(null, col, 0.35f);
            return pivot.transform;
        }

        static void FitToHeight(GameObject go, float targetH)
        {
            var rends = go.GetComponentsInChildren<Renderer>();
            if (rends.Length == 0) return;
            Bounds b = rends[0].bounds;
            foreach (var r in rends) b.Encapsulate(r.bounds);
            if (b.size.y > 0.001f)
            {
                float s = targetH / b.size.y;
                go.transform.localScale *= s;
                go.transform.localPosition = Vector3.zero;
            }
        }

        static void FitLocalMesh(GameObject go, Vector3 targetSize, float yOffset)
        {
            var mfs = go.GetComponentsInChildren<MeshFilter>();
            if (mfs.Length == 0 || mfs[0].sharedMesh == null) return;
            Bounds b = mfs[0].sharedMesh.bounds;
            foreach (var mf in mfs)
                if (mf.sharedMesh != null) b.Encapsulate(mf.sharedMesh.bounds);
            if (b.size.x > 0.001f && b.size.y > 0.001f && b.size.z > 0.001f)
            {
                float s = Mathf.Min(targetSize.x / b.size.x, Mathf.Min(targetSize.y / b.size.y, targetSize.z / b.size.z));
                go.transform.localScale = Vector3.one * s;
                Vector3 c = b.center * s;
                go.transform.localPosition = new Vector3(-c.x, -b.min.y * s + yOffset, -c.z);
            }
        }

        static float SnapHeliRoofOrGround(Vector3 p, GameObject selfRoot)
        {
            var hits = Physics.RaycastAll(new Vector3(p.x, p.y + 4.0f, p.z), Vector3.down, p.y + 15f);
            float bestY = 0.02f;
            foreach (var h in hits)
            {
                if (h.collider == null || h.normal.y < 0.65f) continue;
                if (selfRoot != null && h.collider.transform.IsChildOf(selfRoot.transform)) continue;
                string hn = h.collider.gameObject.name.ToLowerInvariant();
                if (hn.Contains("player") || hn.Contains("npc") || hn.Contains("swat") || hn.Contains("dog") || hn.Contains("armor"))
                    continue;
                if (h.point.y <= p.y + 1.5f && h.point.y > bestY) bestY = h.point.y;
            }
            return bestY;
        }

        static Vector3 SnapGround(Vector3 p)
        {
            var hits = Physics.RaycastAll(new Vector3(p.x, 30f, p.z), Vector3.down, 70f);
            float bestY = float.MinValue;
            foreach (var h in hits)
            {
                if (h.collider == null || h.normal.y < 0.65f) continue;
                string hn = h.collider.gameObject.name.ToLowerInvariant();
                if (hn.Contains("car") || hn.Contains("heli") || hn.Contains("bike") || hn.Contains("cruiser") || hn.Contains("player") || hn.Contains("swat") || hn.Contains("npc") || hn.Contains("barrel") || hn.Contains("ramp") || hn.Contains("dog") || hn.Contains("prop") || hn.Contains("taxi") || hn.Contains("rickshaw") || hn.Contains("bus") || hn.Contains("armor") || hn.Contains("crate") || hn.Contains("dumpster"))
                    continue;
                if (h.point.y >= -0.5f && h.point.y < 3.5f && h.point.y > bestY) bestY = h.point.y;
            }
            return bestY > float.MinValue ? new Vector3(p.x, bestY + 0.02f, p.z) : new Vector3(p.x, 0.02f, p.z);
        }

        static void AlignToRoad(GameObject go, float extraY = 0.02f)
        {
            if (go == null) return;
            var cols = go.GetComponentsInChildren<Collider>(true);
            foreach (var c in cols) c.enabled = false;
            var rends = go.GetComponentsInChildren<Renderer>(true);
            if (rends.Length > 0)
            {
                Bounds b = rends[0].bounds;
                for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
                float roadY = SnapGround(go.transform.position).y;
                go.transform.position += new Vector3(0f, (roadY + extraY) - b.min.y, 0f);
            }
            foreach (var c in cols) c.enabled = true;
        }

        static void FitCarGltf(GameObject go, float targetLen)
        {
            var cols = go.GetComponentsInChildren<Collider>(true);
            foreach (var c in cols) c.enabled = false;

            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            var rends = go.GetComponentsInChildren<Renderer>(true);
            if (rends.Length == 0) { foreach (var c in cols) c.enabled = true; return; }
            Bounds b = rends[0].bounds;
            foreach (var r in rends) b.Encapsulate(r.bounds);
            if (b.size.y > Mathf.Max(b.size.x, b.size.z) * 1.15f)
            {
                go.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
                Physics.SyncTransforms();
                b = rends[0].bounds;
                foreach (var r in rends) b.Encapsulate(r.bounds);
            }
            float maxDim = Mathf.Max(b.size.x, b.size.z);
            if (maxDim > 0.001f)
            {
                float s = targetLen / maxDim;
                go.transform.localScale = Vector3.one * s;
            }
            Physics.SyncTransforms();
            Bounds b2 = rends[0].bounds;
            foreach (var r in rends) b2.Encapsulate(r.bounds);
            float maxVehH = targetLen < 2.6f ? 1.25f : (targetLen < 3.5f ? 1.85f : (targetLen <= 5.5f ? 1.65f : (targetLen <= 9.5f ? 3.1f : 3.5f)));
            float maxVehW = targetLen <= 5.5f ? 2.25f : 4.5f;
            float shrink = 1f;
            if (b2.size.y > maxVehH && b2.size.y > 0.05f) shrink = Mathf.Min(shrink, maxVehH / b2.size.y);
            if (targetLen <= 5.5f && Mathf.Min(b2.size.x, b2.size.z) > maxVehW) shrink = Mathf.Min(shrink, maxVehW / Mathf.Min(b2.size.x, b2.size.z));
            if (shrink < 0.999f)
            {
                go.transform.localScale *= shrink;
                Physics.SyncTransforms();
                b2 = rends[0].bounds;
                foreach (var r in rends) b2.Encapsulate(r.bounds);
            }
            Transform root = go.transform.parent;
            if (root != null)
            {
                Vector3 g = SnapGround(root.position);
                root.position = new Vector3(root.position.x, g.y, root.position.z);
            }
            float rx = root != null ? root.position.x : 0f;
            float rz = root != null ? root.position.z : 0f;
            float roadY = SnapGround(new Vector3(rx, 0f, rz)).y + 0.02f;
            go.transform.position += new Vector3(rx - b2.center.x, roadY - b2.min.y, rz - b2.center.z);

            foreach (var c in cols) c.enabled = true;
        }

        static void TintCarPaint(GameObject go, Color col)
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                foreach (var m in r.materials)
                {
                    string mn = m.name.ToLowerInvariant();
                    if (mn.Contains("body") || mn.Contains("paint") || mn.Contains("car"))
                    {
                        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
                        if (m.HasProperty("_Color")) m.SetColor("_Color", col);
                    }
                }
            }
        }

        static void UpgradeMaterialsToUrp(GameObject go)
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null) return;
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.materials;
                for (int i = 0; i < mats.Length; i++)
                {
                    var m = mats[i];
                    if (m == null || m.shader.name.Contains("Universal Render Pipeline")) continue;
                    Texture mainTex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
                    Color col = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
                    float gloss = m.HasProperty("_Glossiness") ? m.GetFloat("_Glossiness") : 0.65f;
                    float met = m.HasProperty("_Metallic") ? m.GetFloat("_Metallic") : 0.2f;
                    m.shader = urpLit;
                    if (mainTex != null && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", mainTex);
                    if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
                    if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", gloss);
                    if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", met);
                }
            }
        }

        GameObject SpawnCar(string name, Vector3 pos, Color col, float yaw)
        {
            var root = new GameObject(name);
            root.AddComponent<VehicleMarker>().kind = "Car";
            root.transform.position = pos;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            GameObject chosen = hypercarPrefab ?? ferrariPrefab;
            if (chosen != null)
            {
                var model = Instantiate(chosen, root.transform, false);
                UpgradeMaterialsToUrp(model);
                FitCarGltf(model, 4.65f);
                TintCarPaint(model, col);
                var colBox = root.AddComponent<BoxCollider>();
                colBox.size = new Vector3(2.1f, 1.2f, 4.6f);
                colBox.center = new Vector3(0, 0.25f, 0);
                return root;
            }
            BuildDetailedCarMesh(root.transform, col, new Color(0.06f, 0.08f, 0.12f), false,
                name.Contains("Supercar") ? supercarBodyPrefab : sportsCarPrefab,
                name.Contains("Supercar") ? supercarCabinPrefab : null);
            return root;
        }

        GameObject SpawnPorsche(string name, Vector3 pos, Color col, float yaw)
        {
            var root = new GameObject(name);
            root.AddComponent<VehicleMarker>().kind = "Car";
            root.transform.position = pos;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            GameObject chosen = hypercarPrefab ?? ferrariPrefab;
            if (chosen != null)
            {
                var model = Instantiate(chosen, root.transform, false);
                UpgradeMaterialsToUrp(model);
                FitCarGltf(model, 4.55f);
                TintCarPaint(model, col);
                var colBox = root.AddComponent<BoxCollider>();
                colBox.size = new Vector3(2.1f, 1.2f, 4.55f);
                colBox.center = new Vector3(0, 0.25f, 0);
                return root;
            }
            BuildDetailedCarMesh(root.transform, col, new Color(0.05f, 0.08f, 0.12f), false, sportsCarPrefab, supercarCabinPrefab);
            // Porsche 911 GT whale-tail rear wing
            var wing = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wing.transform.SetParent(root.transform, false);
            wing.transform.localPosition = new Vector3(0, 0.88f, -2.0f);
            wing.transform.localScale = new Vector3(1.9f, 0.1f, 0.45f);
            Destroy(wing.GetComponent<Collider>());
            wing.GetComponent<Renderer>().material = MakeWorldMat(null, Color.black, 0.9f);
            return root;
        }

        GameObject SpawnFerrari(string name, Vector3 pos, Color col, float yaw)
        {
            var root = new GameObject(name);
            root.AddComponent<VehicleMarker>().kind = "Car";
            root.transform.position = pos;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            GameObject chosen = hypercarPrefab ?? ferrariPrefab;
            if (chosen != null)
            {
                var model = Instantiate(chosen, root.transform, false);
                UpgradeMaterialsToUrp(model);
                FitCarGltf(model, 4.7f);
                TintCarPaint(model, col);
                var colBox = root.AddComponent<BoxCollider>();
                colBox.size = new Vector3(2.1f, 1.2f, 4.7f);
                colBox.center = new Vector3(0, 0.25f, 0);
                return root;
            }
            BuildDetailedCarMesh(root.transform, col, new Color(0.05f, 0.06f, 0.1f), false, supercarBodyPrefab, supercarCabinPrefab);
            // Ferrari SF90 racing stripe
            var stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stripe.transform.SetParent(root.transform, false);
            stripe.transform.localPosition = new Vector3(0, 0.52f, 0.4f);
            stripe.transform.localScale = new Vector3(0.32f, 0.04f, 4.1f);
            Destroy(stripe.GetComponent<Collider>());
            stripe.GetComponent<Renderer>().material = MakeWorldMat(null, Color.white, 0.9f);
            return root;
        }

        GameObject SpawnSUV(string name, Vector3 pos, Color col, float yaw)
        {
            var root = new GameObject(name);
            root.AddComponent<VehicleMarker>().kind = "Car";
            root.transform.position = pos;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            BuildDetailedCarMesh(root.transform, col, new Color(0.08f, 0.1f, 0.14f), false);
            var roofBox = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roofBox.transform.SetParent(root.transform, false);
            roofBox.transform.localPosition = new Vector3(0, 0.92f, -0.35f);
            roofBox.transform.localScale = new Vector3(1.8f, 0.65f, 2.7f);
            Destroy(roofBox.GetComponent<Collider>());
            roofBox.GetComponent<Renderer>().material = MakeWorldMat(null, col, 0.85f);
            return root;
        }

        static void BuildDetailedCarMesh(Transform root, Color bodyCol, Color glassCol, bool isPolice, GameObject bodyPrefab = null, GameObject cabinPrefab = null)
        {
            if (!isPolice)
            {
                // Sleek sculpted aerodynamic supercar body (100% aligned with wheels)
                var chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
                chassis.transform.SetParent(root, false);
                chassis.transform.localPosition = new Vector3(0, 0.14f, 0);
                chassis.transform.localScale = new Vector3(2.08f, 0.52f, 4.65f);
                chassis.GetComponent<Renderer>().material = MakeWorldMat(null, bodyCol, 0.96f);

                // Sloped front hood
                var hood = GameObject.CreatePrimitive(PrimitiveType.Cube);
                hood.transform.SetParent(root, false);
                hood.transform.localPosition = new Vector3(0, 0.34f, 1.35f);
                hood.transform.localRotation = Quaternion.Euler(8f, 0f, 0f);
                hood.transform.localScale = new Vector3(1.9f, 0.25f, 1.75f);
                Destroy(hood.GetComponent<Collider>());
                hood.GetComponent<Renderer>().material = MakeWorldMat(null, bodyCol, 0.96f);

                // Aerodynamic tinted glass cabin
                var cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cabin.transform.SetParent(root, false);
                cabin.transform.localPosition = new Vector3(0, 0.62f, -0.25f);
                cabin.transform.localScale = new Vector3(1.65f, 0.48f, 2.15f);
                Destroy(cabin.GetComponent<Collider>());
                cabin.GetComponent<Renderer>().material = MakeWorldMat(null, glassCol, 0.98f);

                // Front splitter & rear diffuser
                var splitter = GameObject.CreatePrimitive(PrimitiveType.Cube);
                splitter.transform.SetParent(root, false);
                splitter.transform.localPosition = new Vector3(0, -0.08f, 2.22f);
                splitter.transform.localScale = new Vector3(2.12f, 0.1f, 0.38f);
                Destroy(splitter.GetComponent<Collider>());
                splitter.GetComponent<Renderer>().material = MakeWorldMat(null, Color.black, 0.8f);
            }
            else
            {
                var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
                body.transform.SetParent(root, false);
                body.transform.localPosition = new Vector3(0, 0.15f, 0);
                body.transform.localScale = new Vector3(2.05f, 0.65f, 4.6f);
                body.GetComponent<Renderer>().material = MakeWorldMat(null, bodyCol, 0.94f);

                var cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cabin.transform.SetParent(root, false);
                cabin.transform.localPosition = new Vector3(0, 0.7f, -0.2f);
                cabin.transform.localScale = new Vector3(1.75f, 0.55f, 2.2f);
                cabin.GetComponent<Renderer>().material = MakeWorldMat(null, isPolice ? new Color(0.12f, 0.16f, 0.22f) : glassCol, 0.95f);
            }

            // 4 Wheels + Metallic Alloy Rims
            float[] wx = { -0.96f, 0.96f };
            float[] wz = { 1.42f, -1.42f };
            foreach (float x in wx)
            {
                foreach (float z in wz)
                {
                    var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    wheel.transform.SetParent(root, false);
                    wheel.transform.localPosition = new Vector3(x, -0.18f, z);
                    wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                    wheel.transform.localScale = new Vector3(0.7f, 0.16f, 0.7f);
                    Destroy(wheel.GetComponent<Collider>());
                    wheel.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.07f, 0.07f, 0.09f), 0.4f);

                    var rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    rim.transform.SetParent(root, false);
                    rim.transform.localPosition = new Vector3(x + (x > 0 ? 0.04f : -0.04f), -0.18f, z);
                    rim.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                    rim.transform.localScale = new Vector3(0.42f, 0.14f, 0.42f);
                    Destroy(rim.GetComponent<Collider>());
                    rim.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.82f, 0.85f, 0.9f), 0.95f);
                }
            }

            for (int s = -1; s <= 1; s += 2)
            {
                var hl = GameObject.CreatePrimitive(PrimitiveType.Cube);
                hl.transform.SetParent(root, false);
                hl.transform.localPosition = new Vector3(s * 0.7f, 0.18f, 2.31f);
                hl.transform.localScale = new Vector3(0.35f, 0.14f, 0.06f);
                Destroy(hl.GetComponent<Collider>());
                hl.GetComponent<Renderer>().material = MakeWorldMat(null, Color.white, 0.9f, Color.white * 4f);

                var tl = GameObject.CreatePrimitive(PrimitiveType.Cube);
                tl.transform.SetParent(root, false);
                tl.transform.localPosition = new Vector3(s * 0.7f, 0.22f, -2.31f);
                tl.transform.localScale = new Vector3(0.42f, 0.14f, 0.06f);
                Destroy(tl.GetComponent<Collider>());
                tl.GetComponent<Renderer>().material = MakeWorldMat(null, Color.red, 0.9f, Color.red * 3.8f);
            }

            if (isPolice)
            {
                var barR = GameObject.CreatePrimitive(PrimitiveType.Cube);
                barR.transform.SetParent(root, false);
                barR.transform.localPosition = new Vector3(-0.35f, 1.05f, -0.2f);
                barR.transform.localScale = new Vector3(0.65f, 0.16f, 0.28f);
                barR.GetComponent<Renderer>().material = MakeWorldMat(null, Color.red, 0.9f, Color.red * 5f);

                var barB = GameObject.CreatePrimitive(PrimitiveType.Cube);
                barB.transform.SetParent(root, false);
                barB.transform.localPosition = new Vector3(0.35f, 1.05f, -0.2f);
                barB.transform.localScale = new Vector3(0.65f, 0.16f, 0.28f);
                barB.GetComponent<Renderer>().material = MakeWorldMat(null, Color.blue, 0.9f, Color.blue * 5f);
            }
        }

        static void SpawnArmoredTruck(Vector3 pos)
        {
            var truck = new GameObject("Armored_Bank_Truck");
            truck.transform.position = pos;
            var hull = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hull.transform.SetParent(truck.transform, false);
            hull.transform.localPosition = new Vector3(0, 0.95f, 0);
            hull.transform.localScale = new Vector3(2.4f, 2.2f, 5.8f);
            hull.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.18f, 0.2f, 0.22f), 0.55f);
        }

        GameObject SpawnBike(string name, Vector3 pos, Color col, GameObject overridePrefab = null)
        {
            var root = new GameObject(name);
            root.AddComponent<VehicleMarker>().kind = "Bike";
            root.transform.position = SnapGround(pos);
            GameObject chosen = overridePrefab ?? motoPrefab;
            if (chosen != null)
            {
                var model = Instantiate(chosen, root.transform, false);
                UpgradeMaterialsToUrp(model);
                FitCarGltf(model, 2.3f);
                return root;
            }
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.transform.SetParent(root.transform, false);
            body.transform.localScale = new Vector3(0.65f, 0.75f, 2.2f);
            body.GetComponent<Renderer>().material = MakeWorldMat(null, col, 0.9f);
            AlignToRoad(root, 0.02f);
            return root;
        }

        GameObject SpawnHeli(string name, Vector3 pos)
        {
            var root = new GameObject(name);
            root.AddComponent<VehicleMarker>().kind = "Heli";
            root.transform.position = pos;
            if (heliPrefab != null)
            {
                var model = Instantiate(heliPrefab, root.transform, false);
                UpgradeMaterialsToUrp(model);
                FitCarGltf(model, 8.5f);
                return root;
            }

            // Main Apache-style fuselage
            var hull = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            hull.transform.SetParent(root.transform, false);
            hull.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            hull.transform.localScale = new Vector3(2.1f, 3.2f, 1.8f);
            hull.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.24f, 0.28f, 0.22f), 0.65f);

            // Tinted cockpit canopy
            var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            canopy.transform.SetParent(root.transform, false);
            canopy.transform.localPosition = new Vector3(0, 0.45f, 1.3f);
            canopy.transform.localScale = new Vector3(1.45f, 1.15f, 2.2f);
            canopy.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.05f, 0.1f, 0.16f), 0.96f);

            // Tail boom + vertical fin + TailRotor
            var tail = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tail.transform.SetParent(root.transform, false);
            tail.transform.localPosition = new Vector3(0, 0.3f, -3.8f);
            tail.transform.localScale = new Vector3(0.45f, 0.45f, 4.8f);
            tail.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.24f, 0.28f, 0.22f), 0.6f);

            var fin = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fin.transform.SetParent(root.transform, false);
            fin.transform.localPosition = new Vector3(0, 1.1f, -5.9f);
            fin.transform.localScale = new Vector3(0.18f, 1.6f, 0.9f);
            fin.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.24f, 0.28f, 0.22f), 0.6f);

            var tailRotor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tailRotor.name = "TailRotor";
            tailRotor.transform.SetParent(root.transform, false);
            tailRotor.transform.localPosition = new Vector3(0.28f, 1.4f, -6.1f);
            tailRotor.transform.localScale = new Vector3(0.08f, 1.8f, 0.2f);
            tailRotor.GetComponent<Renderer>().material = MakeWorldMat(null, Color.black, 0.5f);

            // Landing skids + weapon stubs
            for (int s = -1; s <= 1; s += 2)
            {
                var skid = GameObject.CreatePrimitive(PrimitiveType.Cube);
                skid.transform.SetParent(root.transform, false);
                skid.transform.localPosition = new Vector3(s * 1.15f, -0.95f, 0.2f);
                skid.transform.localScale = new Vector3(0.12f, 0.12f, 4.4f);
                skid.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.15f, 0.15f, 0.18f), 0.5f);

                var wing = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wing.transform.SetParent(root.transform, false);
                wing.transform.localPosition = new Vector3(s * 1.55f, 0.1f, -0.3f);
                wing.transform.localScale = new Vector3(1.6f, 0.18f, 0.9f);
                wing.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.22f, 0.25f, 0.2f), 0.6f);
            }

            // 4-blade Main Rotor
            var hub = new GameObject("MainRotor");
            hub.transform.SetParent(root.transform, false);
            hub.transform.localPosition = new Vector3(0, 1.45f, 0);
            for (int i = 0; i < 2; i++)
            {
                var blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
                blade.transform.SetParent(hub.transform, false);
                blade.transform.localRotation = Quaternion.Euler(0f, i * 90f, 0f);
                blade.transform.localScale = new Vector3(9.5f, 0.06f, 0.38f);
                blade.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.12f, 0.12f, 0.14f), 0.6f);
            }
            return root;
        }

        GameObject SpawnAutoRickshaw(string name, Vector3 pos, float yaw)
        {
            var root = new GameObject(name);
            root.AddComponent<VehicleMarker>().kind = "Car";
            root.transform.position = SnapGround(pos) + Vector3.up * 0.02f;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            if (rickshawPrefabs != null && rickshawPrefabs.Length > 0)
            {
                var prefab = rickshawPrefabs[rickshawCycleIdx++ % rickshawPrefabs.Length];
                if (prefab != null)
                {
                    var model = Instantiate(prefab, root.transform, false);
                    UpgradeMaterialsToUrp(model);
                    FitCarGltf(model, 2.85f);
                    var box = root.AddComponent<BoxCollider>();
                    box.size = new Vector3(1.45f, 1.5f, 2.75f);
                    box.center = new Vector3(0f, 0.75f, 0f);
                    return root;
                }
            }

            // Fallback Kaali-Peeli primitive
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.transform.SetParent(root.transform, false);
            body.transform.localScale = new Vector3(1.35f, 0.65f, 2.35f);
            body.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.08f, 0.08f, 0.1f), 0.7f);
            return root;
        }

        GameObject SpawnBestBus(string name, Vector3 pos, float yaw)
        {
            if (viceBusPrefab == null)
            {
                GameObject fallbackCar = otakuSedanPrefab ?? classicCarPrefab;
                if (fallbackCar != null) return SpawnPrefabCar(name, pos, yaw, fallbackCar);
            }
            var root = new GameObject(name);
            root.AddComponent<VehicleMarker>().kind = "Car";
            root.transform.position = SnapGround(pos) + Vector3.up * 0.05f;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            if (viceBusPrefab != null)
            {
                var model = Instantiate(viceBusPrefab, root.transform, false);
                UpgradeMaterialsToUrp(model);
                FitCarGltf(model, 8.8f);
                return root;
            }

            var deck1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            deck1.transform.SetParent(root.transform, false);
            deck1.transform.localPosition = new Vector3(0, 0.6f, 0);
            deck1.transform.localScale = new Vector3(2.45f, 1.6f, 7.2f);
            deck1.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.86f, 0.1f, 0.12f), 0.65f);

            var deck2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            deck2.transform.SetParent(root.transform, false);
            deck2.transform.localPosition = new Vector3(0, 2.15f, 0);
            deck2.transform.localScale = new Vector3(2.4f, 1.45f, 7.0f);
            deck2.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.9f, 0.14f, 0.16f), 0.7f);

            var win = GameObject.CreatePrimitive(PrimitiveType.Cube);
            win.transform.SetParent(root.transform, false);
            win.transform.localPosition = new Vector3(0, 2.25f, 0);
            win.transform.localScale = new Vector3(2.44f, 0.65f, 6.2f);
            Destroy(win.GetComponent<Collider>());
            win.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.12f, 0.22f, 0.32f), 0.9f);
            return root;
        }

        Transform SpawnMumbaiLocalTrain(string name, Vector3 pos, float yaw)
        {
            var train = new GameObject(name);
            train.transform.position = new Vector3(pos.x, SnapGround(pos).y + 0.28f, pos.z);
            train.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            for (int c = 0; c < 4; c++)
            {
                var coach = new GameObject("Coach_" + c);
                coach.transform.SetParent(train.transform, false);
                coach.transform.localPosition = new Vector3(0f, 0f, -c * 25.0f);

                if (trainPrefabs != null && trainPrefabs.Length > 0)
                {
                    var prefab = trainPrefabs[c % trainPrefabs.Length];
                    if (prefab != null)
                    {
                        var model = Instantiate(prefab, coach.transform, false);
                        UpgradeMaterialsToUrp(model);
                        FitCarGltf(model, 22.0f);
                        var rList = model.GetComponentsInChildren<Renderer>(true);
                        if (rList.Length > 0)
                        {
                            Bounds tb = rList[0].bounds;
                            for (int ri = 1; ri < rList.Length; ri++) tb.Encapsulate(rList[ri].bounds);
                            if (tb.size.y > 0.05f && tb.size.x > 0.05f)
                            {
                                float hFactor = 2.75f / tb.size.y; // slightly taller than 1.8m character
                                float wFactor = tb.size.x < 2.6f ? (2.8f / tb.size.x) : 1f;
                                Vector3 ls = model.transform.localScale;
                                model.transform.localScale = new Vector3(ls.x * wFactor, ls.y * hFactor, ls.z);
                            }
                        }
                        AlignToRoad(coach, 0.35f);
                        continue;
                    }
                }

                var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
                body.transform.SetParent(coach.transform, false);
                body.transform.localPosition = new Vector3(0, 1.8f, 0);
                body.transform.localScale = new Vector3(3.4f, 3.4f, 19.2f);
                body.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.92f, 0.92f, 0.95f), 0.6f);
            }
            return train.transform;
        }

        static GameObject SpawnJet(string name, Vector3 pos)
        {
            var root = new GameObject(name);
            root.AddComponent<VehicleMarker>().kind = "Plane";
            root.transform.position = pos;

            var fuse = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            fuse.transform.SetParent(root.transform, false);
            fuse.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            fuse.transform.localScale = new Vector3(2.2f, 6.5f, 2.2f);
            fuse.GetComponent<Renderer>().material = MakeWorldMat(null, Color.white, 0.9f);

            var wings = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wings.transform.SetParent(root.transform, false);
            wings.transform.localPosition = new Vector3(0, -0.1f, -0.5f);
            wings.transform.localScale = new Vector3(14f, 0.2f, 3.2f);
            wings.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.92f, 0.94f, 0.98f), 0.9f);

            var tailFin = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tailFin.transform.SetParent(root.transform, false);
            tailFin.transform.localPosition = new Vector3(0, 1.8f, -5.2f);
            tailFin.transform.localScale = new Vector3(0.25f, 3.2f, 2.2f);
            tailFin.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.1f, 0.45f, 0.85f), 0.85f);
            return root;
        }

        static GameObject SpawnBoat(string name, Vector3 pos)
        {
            var root = new GameObject(name);
            root.AddComponent<VehicleMarker>().kind = "Boat";
            root.transform.position = pos;

            var hull = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hull.transform.SetParent(root.transform, false);
            hull.transform.localScale = new Vector3(2.6f, 0.75f, 6.2f);
            hull.GetComponent<Renderer>().material = MakeWorldMat(null, Color.white, 0.88f);

            var bow = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bow.transform.SetParent(root.transform, false);
            bow.transform.localPosition = new Vector3(0, 0.05f, 3.2f);
            bow.transform.localRotation = Quaternion.Euler(0, 45f, 0);
            bow.transform.localScale = new Vector3(1.8f, 0.7f, 1.8f);
            Destroy(bow.GetComponent<Collider>());
            bow.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.1f, 0.75f, 0.95f), 0.9f);

            var glass = GameObject.CreatePrimitive(PrimitiveType.Cube);
            glass.transform.SetParent(root.transform, false);
            glass.transform.localPosition = new Vector3(0, 0.65f, 0.8f);
            glass.transform.localRotation = Quaternion.Euler(-25f, 0, 0);
            glass.transform.localScale = new Vector3(2.1f, 0.65f, 0.12f);
            Destroy(glass.GetComponent<Collider>());
            glass.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.08f, 0.14f, 0.2f), 0.96f);

            var motor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            motor.transform.SetParent(root.transform, false);
            motor.transform.localPosition = new Vector3(0, 0.35f, -3.2f);
            motor.transform.localScale = new Vector3(0.6f, 0.85f, 0.7f);
            Destroy(motor.GetComponent<Collider>());
            motor.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.15f, 0.15f, 0.18f), 0.7f);
            return root;
        }

        // ==================== PLAY CONSOLE STYLE HUD & PEDALS ====================
        void BuildMobileHUD()
        {
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            var canvasGo = new GameObject("ViceHUDCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGo.AddComponent<GraphicRaycaster>();

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var dragArea = CreateStretchPanel(canvasGo.transform, "CamDrag", new Color(0, 0, 0, 0));
            AddDragTrigger(dragArea, delta =>
            {
                camYaw += delta.x * 0.25f;
                camPitch = Mathf.Clamp(camPitch - delta.y * 0.2f, 4f, 60f);
                manualCamTimer = 4.5f;
            });

            // Top-left Mission pill (taller so 2-line mission never overlaps status)
            var topLeft = CreateCornerPanel(canvasGo.transform, "TopLeftHUD", new Vector2(0f, 1f), new Vector2(28, -24), new Vector2(580, 128), new Color(0.05f, 0.07f, 0.13f, 0.78f));
            hudMissionText = CreateText(topLeft.transform, uiFont, missionText, 21, TextAnchor.UpperLeft, new Color(1f, 0.86f, 0.35f), new Vector2(18, 46), new Vector2(-18, -10));
            hudStatusText = CreateText(topLeft.transform, uiFont, "On Foot • Vice Blvd", 20, TextAnchor.LowerLeft, Color.white, new Vector2(18, 10), new Vector2(-18, -82));

            // Top-right Health/Armor/Cash/Stars card with Unity Armor Vest Asset Icon
            var topRight = CreateCornerPanel(canvasGo.transform, "TopRightHUD", new Vector2(1f, 1f), new Vector2(-28, -24), new Vector2(400, 130), new Color(0.05f, 0.07f, 0.13f, 0.78f));
            if (armourVestSprite != null)
            {
                var armIcon = CreateCornerPanel(topRight.transform, "ArmorVestIcon", new Vector2(0f, 1f), new Vector2(12, -14), new Vector2(40, 40), Color.white);
                armIcon.GetComponent<Image>().sprite = armourVestSprite;
            }
            var solidTex = new Texture2D(2, 2);
            solidTex.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
            solidTex.Apply();
            var solidSprite = Sprite.Create(solidTex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f));
            var hpBg = CreateCornerPanel(topRight.transform, "HPBg", new Vector2(0f, 1f), new Vector2(60, -16), new Vector2(324, 18), new Color(0.2f, 0.22f, 0.28f, 0.95f));
            var hpFillGo = CreateStretchPanel(hpBg.transform, "HPFill", new Color(0.15f, 0.92f, 0.82f, 1f));
            healthFill = hpFillGo.GetComponent<Image>();
            healthFill.sprite = solidSprite;
            healthFill.type = Image.Type.Filled; healthFill.fillMethod = Image.FillMethod.Horizontal;

            var armBg = CreateCornerPanel(topRight.transform, "ArmBg", new Vector2(0f, 1f), new Vector2(60, -42), new Vector2(324, 12), new Color(0.2f, 0.22f, 0.28f, 0.95f));
            var armFillGo = CreateStretchPanel(armBg.transform, "ArmFill", new Color(0.65f, 0.35f, 0.98f, 1f));
            armorFill = armFillGo.GetComponent<Image>();
            armorFill.sprite = solidSprite;
            armorFill.type = Image.Type.Filled; armorFill.fillMethod = Image.FillMethod.Horizontal;

            hudCashText = CreateText(topRight.transform, uiFont, "$12,500", 26, TextAnchor.LowerLeft, new Color(0.35f, 1f, 0.55f), new Vector2(16, 14), new Vector2(-16, 56));
            hudWantedText = CreateText(topRight.transform, uiFont, "★★★☆☆", 28, TextAnchor.LowerRight, new Color(1f, 0.82f, 0.2f), new Vector2(16, 14), new Vector2(-16, 56));

            CreateActionButton(canvasGo.transform, uiFont, "DAY / NIGHT", new Vector2(1f, 1f), new Vector2(-28, -168), new Vector2(175, 52), new Color(0.16f, 0.2f, 0.36f, 0.88f), () =>
            {
                isNight = !isNight;
                ApplyDayNight();
            });
            CreateActionButton(canvasGo.transform, uiFont, "GARAGE", new Vector2(1f, 1f), new Vector2(-214, -168), new Vector2(150, 52), new Color(0.85f, 0.22f, 0.55f, 0.9f), () =>
            {
                if (garagePanel != null) garagePanel.SetActive(!garagePanel.activeSelf);
            });
            CreateActionButton(canvasGo.transform, uiFont, "MAP", new Vector2(1f, 1f), new Vector2(-374, -168), new Vector2(120, 52), new Color(0.12f, 0.55f, 0.42f, 0.92f), () =>
            {
                if (mapPanel != null) mapPanel.SetActive(!mapPanel.activeSelf);
            });
            CreateActionButton(canvasGo.transform, uiFont, "WEAPONS", new Vector2(1f, 1f), new Vector2(-504, -168), new Vector2(155, 52), new Color(0.75f, 0.32f, 0.12f, 0.92f), () =>
            {
                if (weaponsPanel != null) weaponsPanel.SetActive(!weaponsPanel.activeSelf);
            });
            CreateActionButton(canvasGo.transform, uiFont, "HOME", new Vector2(1f, 1f), new Vector2(-669, -168), new Vector2(120, 52), new Color(0.24f, 0.32f, 0.65f, 0.92f), () =>
            {
                if (homePagePanel != null) homePagePanel.SetActive(!homePagePanel.activeSelf);
            });
            CreateActionButton(canvasGo.transform, uiFont, "SIMULATE", new Vector2(1f, 1f), new Vector2(-799, -168), new Vector2(150, 52), new Color(0.18f, 0.62f, 0.28f, 0.94f), () =>
            {
                if (simulatePanel != null) simulatePanel.SetActive(!simulatePanel.activeSelf);
            });

            simulatePanel = CreateCornerPanel(canvasGo.transform, "SimulatePanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520, 260), new Color(0.05f, 0.08f, 0.14f, 0.96f));
            CreateText(simulatePanel.transform, uiFont, "SIMULATE AUTO-PLAY", 26, TextAnchor.UpperCenter, new Color(0.35f, 0.95f, 1f), new Vector2(12, -16), new Vector2(-12, -56));
            CreateActionButton(simulatePanel.transform, uiFont, "1. WHOLE MAP (HELI -> CAR -> TRAIN)", new Vector2(0.5f, 0.5f), new Vector2(0, 22), new Vector2(460, 58), new Color(0.14f, 0.58f, 0.34f, 0.96f), () =>
            {
                simulatePanel.SetActive(false);
                StartWholeMapSimulation();
            });
            CreateActionButton(simulatePanel.transform, uiFont, "2. STATION & TRAIN JOURNEY SCENE", new Vector2(0.5f, 0.5f), new Vector2(0, -46), new Vector2(460, 58), new Color(0.16f, 0.42f, 0.72f, 0.96f), () =>
            {
                simulatePanel.SetActive(false);
                StartStationTrainScene();
            });
            CreateActionButton(simulatePanel.transform, uiFont, "CLOSE", new Vector2(0.5f, 0f), new Vector2(0, 16), new Vector2(150, 44), new Color(0.45f, 0.18f, 0.22f, 0.92f), () => simulatePanel.SetActive(false));
            simulatePanel.SetActive(false);

            // Home Page with All Playable Mission Cards
            homePagePanel = CreateCornerPanel(canvasGo.transform, "HomePagePanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(780, 520), new Color(0.05f, 0.08f, 0.14f, 0.96f));
            CreateText(homePagePanel.transform, uiFont, "MUMBAI OPEN WORLD • MISSION SELECT", 28, TextAnchor.UpperCenter, new Color(0.35f, 0.95f, 1f), new Vector2(10, -16), new Vector2(-10, -56));
            string[] mTitles = {
                "MISSION 1 (GUIDED): HOUSE BREAKOUT & POLICE BATTLE (+$5,000)",
                "MISSION 2: VICE BANK HEIST & SURVIVE VCPD (+$15,000)",
                "MISSION 3: STUNT RAMP & JUHU BEACH RUN (+$2,000)",
                "MISSION 4: SKYDIVING PARACHUTE FROM HELI (+$25,000)"
            };
            string[] mDescs = {
                "Exit green-area house -> Destroy 2 objects -> Wait 10s -> Defeat Police & Military!",
                "Shoot near Vice Bank (downtown) and escape the Police & Military chase!",
                "Grab a vehicle, hit any neon Stunt Ramp or reach the Arabian Sea beach!",
                "Call Helicopter in GARAGE, fly high, press EXIT & tap CHUTE!"
            };
            for (int mi = 0; mi < mTitles.Length; mi++)
            {
                int mIdx = mi;
                var cardBtn = CreateActionButton(homePagePanel.transform, uiFont, mTitles[mi] + "\n" + mDescs[mi], new Vector2(0.5f, 1f), new Vector2(0, -84 - mi * 92), new Vector2(720, 78), mi == 0 ? new Color(0.14f, 0.48f, 0.32f, 0.96f) : new Color(0.14f, 0.2f, 0.32f, 0.94f), () =>
                {
                    missionIndex = mIdx;
                    if (mIdx == 0) { guidedStep = 0; missionText = "• GUIDED 1/4: WALK OUT OF THE HOUSE"; }
                    else UpdateMissionObjectiveText();
                    homePagePanel.SetActive(false);
                });
            }
            CreateActionButton(homePagePanel.transform, uiFont, "FREE ROAM", new Vector2(0.5f, 0f), new Vector2(0, 16), new Vector2(210, 48), new Color(0.72f, 0.22f, 0.45f, 0.95f), () => homePagePanel.SetActive(false));
            homePagePanel.SetActive(false);

            // Mumbai Original Map Overlay (Borivali -> Andheri -> Bandra/Sea Link -> Dadar -> Churchgate/Gateway)
            mapPanel = CreateCornerPanel(canvasGo.transform, "MumbaiMapPanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(680, 520), new Color(0.05f, 0.09f, 0.14f, 0.96f));
            CreateText(mapPanel.transform, uiFont, "MUMBAI WESTERN LINE MAP", 26, TextAnchor.UpperCenter, new Color(0.35f, 0.95f, 1f), new Vector2(10, -14), new Vector2(-10, -52));
            var railStrip = CreateCornerPanel(mapPanel.transform, "RailLine", new Vector2(0.5f, 0.5f), new Vector2(-60, -10), new Vector2(10, 360), new Color(0.95f, 0.78f, 0.15f, 0.95f));
            var seaStrip = CreateCornerPanel(mapPanel.transform, "ArabianSea", new Vector2(0.5f, 0.5f), new Vector2(190, -10), new Vector2(150, 380), new Color(0.12f, 0.52f, 0.85f, 0.85f));
            CreateText(seaStrip.transform, uiFont, "ARABIAN\nSEA", 20, TextAnchor.MiddleCenter, Color.white, Vector2.zero, Vector2.zero);
            string[] mapZones = { "BORIVALI (NATIONAL PARK)", "ANDHERI STATION", "BANDRA & SEA LINK", "DADAR JUNCTION", "CHURCHGATE & GATEWAY" };
            float[] mapY = { 150f, 75f, 0f, -75f, -150f };
            for (int mz = 0; mz < mapZones.Length; mz++)
            {
                var zLbl = CreateCornerPanel(mapPanel.transform, "MapZone_" + mz, new Vector2(0.5f, 0.5f), new Vector2(-10, mapY[mz]), new Vector2(360, 34), new Color(0.12f, 0.18f, 0.28f, 0.9f));
                CreateText(zLbl.transform, uiFont, mapZones[mz], 18, TextAnchor.MiddleLeft, Color.white, new Vector2(12, 0), new Vector2(-8, 0));
            }
            var fmDot = CreateCornerPanel(mapPanel.transform, "MapPlayerDot", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(20, 20), new Color(0.2f, 1f, 0.45f, 1f));
            fullMapPlayerDot = fmDot.GetComponent<RectTransform>();
            CreateActionButton(mapPanel.transform, uiFont, "CLOSE", new Vector2(0.5f, 0f), new Vector2(0, 14), new Vector2(160, 46), new Color(0.8f, 0.2f, 0.25f, 0.95f), () => mapPanel.SetActive(false));
            mapPanel.SetActive(false);

            // Weapons Armory Panel (Low Poly Guns Pack)
            weaponsPanel = CreateCornerPanel(canvasGo.transform, "WeaponsPanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560, 380), new Color(0.06f, 0.08f, 0.14f, 0.96f));
            CreateText(weaponsPanel.transform, uiFont, "SELECT WEAPON (ASSETS)", 26, TextAnchor.UpperCenter, new Color(1f, 0.72f, 0.2f), new Vector2(10, -14), new Vector2(-10, -52));
            WeaponKind[] wKinds = { WeaponKind.Pistol, WeaponKind.SMG, WeaponKind.Shotgun, WeaponKind.RPG };
            string[] wNames = { "PISTOL (FAST)", "SMG (RAPID FIRE)", "SHOTGUN (5-PELLET)", "ASSAULT RPG (HEAVY BLAST)" };
            for (int wi = 0; wi < wKinds.Length; wi++)
            {
                WeaponKind wk = wKinds[wi];
                CreateActionButton(weaponsPanel.transform, uiFont, wNames[wi], new Vector2(0.5f, 1f), new Vector2(0, -76 - wi * 68), new Vector2(460, 54), new Color(0.2f, 0.25f, 0.38f, 0.95f), () =>
                {
                    currentWeapon = wk;
                    gunEquipped = true;
                    EquipWeapon(wk);
                    if (weaponBtnLabel != null) weaponBtnLabel.text = wk.ToString().ToUpperInvariant();
                    weaponsPanel.SetActive(false);
                });
            }
            weaponsPanel.SetActive(false);

            // Vehicle Calling / Garage Menu (ALL 12 Vehicles in 2-Column Grid)
            garagePanel = CreateCornerPanel(canvasGo.transform, "GarageMenu", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(780, 510), new Color(0.06f, 0.08f, 0.14f, 0.95f));
            CreateText(garagePanel.transform, uiFont, "CALL ANY VEHICLE (GARAGE)", 28, TextAnchor.UpperCenter, new Color(0.35f, 0.95f, 1f), new Vector2(12, -16), new Vector2(-12, -56));
            string[] vLabels = {
                "AUTO RICKSHAW", "HYPERCAR CELESTIA",
                "FUTURISTIC CAR", "1950s CLASSIC CAR",
                "MUMBAI TAXI", "OTAKU SEDAN",
                "CARTOON CAR 06", "CARTOON CAR 13",
                "CARTOON CAR 19", "HELICOPTER 1",
                "HELICOPTER 2", "NAKED SUPERBIKE"
            };
            string[] vKeys = {
                "Rickshaw", "Hypercar",
                "Futuristic", "Classic50s",
                "OtakuTaxi", "OtakuSedan",
                "Car06", "Car13",
                "Car19", "Heli",
                "Heli2", "Bike"
            };
            for (int i = 0; i < vLabels.Length; i++)
            {
                string key = vKeys[i];
                int colIdx = i % 2;
                int rowIdx = i / 2;
                float xPos = (colIdx == 0) ? -185f : 185f;
                float yPos = -80f - rowIdx * 66f;
                CreateActionButton(garagePanel.transform, uiFont, vLabels[i], new Vector2(0.5f, 1f), new Vector2(xPos, yPos), new Vector2(345, 54), new Color(0.16f, 0.22f, 0.34f, 0.95f), () => CallVehicle(key));
            }
            garagePanel.SetActive(false);

            circleSprite = CreateCircleSprite();
            ringSprite = CreateRingSprite();

            // Center-screen Aiming Crosshair Reticle
            var chGo = CreateCornerPanel(canvasGo.transform, "AimCrosshair", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(46, 46), new Color(0, 0, 0, 0));
            chGo.GetComponent<Image>().raycastTarget = false;
            crosshairRect = chGo.GetComponent<RectTransform>();
            var tTop = CreateCornerPanel(chGo.transform, "ChTop", new Vector2(0.5f, 1f), new Vector2(0, 0), new Vector2(3, 12), Color.white);
            var tBot = CreateCornerPanel(chGo.transform, "ChBot", new Vector2(0.5f, 0f), new Vector2(0, 0), new Vector2(3, 12), Color.white);
            var tLeft = CreateCornerPanel(chGo.transform, "ChLeft", new Vector2(0f, 0.5f), new Vector2(0, 0), new Vector2(12, 3), Color.white);
            var tRight = CreateCornerPanel(chGo.transform, "ChRight", new Vector2(1f, 0.5f), new Vector2(0, 0), new Vector2(12, 3), Color.white);
            var tDot = CreateCornerPanel(chGo.transform, "ChDot", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(5, 5), Color.white);
            tDot.GetComponent<Image>().sprite = circleSprite;
            crosshairTicks = new[] { tTop.GetComponent<Image>(), tBot.GetComponent<Image>(), tLeft.GetComponent<Image>(), tRight.GetComponent<Image>(), tDot.GetComponent<Image>() };
            foreach (var img in crosshairTicks) img.raycastTarget = false;

            // Bottom-left Circular Minimap Radar (hidden until destruction! Shows Roads, Buildings & Police)
            var radarBg = CreateCornerPanel(canvasGo.transform, "MinimapRadar", new Vector2(0f, 0f), new Vector2(32, 32), new Vector2(195, 195), new Color(0.06f, 0.09f, 0.14f, 0.9f));
            radarBg.GetComponent<Image>().sprite = circleSprite;
            circularRadarGo = radarBg;
            CreateCornerPanel(radarBg.transform, "RadarRoadNS", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(18, 165), new Color(0.26f, 0.28f, 0.34f, 0.9f));
            CreateCornerPanel(radarBg.transform, "RadarRoadEW", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(165, 18), new Color(0.26f, 0.28f, 0.34f, 0.9f));
            Vector2[] bldgSpots = { new Vector2(-36, 36), new Vector2(36, 36), new Vector2(-36, -36), new Vector2(36, -36) };
            for (int bs = 0; bs < bldgSpots.Length; bs++)
                CreateCornerPanel(radarBg.transform, "RadarBldg_" + bs, new Vector2(0.5f, 0.5f), bldgSpots[bs], new Vector2(26, 26), new Color(0.22f, 0.45f, 0.65f, 0.85f));
            var radarRing = CreateStretchPanel(radarBg.transform, "RadarRing", new Color(0.35f, 0.85f, 1f, 0.75f));
            radarRing.GetComponent<Image>().sprite = ringSprite;
            var pDot = CreateCornerPanel(radarBg.transform, "RadarPlayer", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(18, 18), Color.white);
            pDot.GetComponent<Image>().sprite = circleSprite;
            radarPlayerDot = pDot.GetComponent<RectTransform>();
            for (int i = 0; i < 5; i++)
            {
                var cDot = CreateCornerPanel(radarBg.transform, "RadarCop_" + i, new Vector2(0.5f, 0.5f), new Vector2(999, 999), new Vector2(13, 13), new Color(1f, 0.25f, 0.25f, 1f));
                cDot.GetComponent<Image>().sprite = circleSprite;
                radarPoliceDots.Add(cDot.GetComponent<RectTransform>());
            }
            radarBg.SetActive(hasDoneDestruction);

            // 10-Second Train Boarding Prompt when a train stops at a station near the player
            trainPromptPanel = CreateCornerPanel(canvasGo.transform, "TrainBoardPrompt", new Vector2(0.5f, 0.5f), new Vector2(0, 70), new Vector2(540, 210), new Color(0.06f, 0.1f, 0.18f, 0.96f));
            trainPromptText = CreateText(trainPromptPanel.transform, uiFont, "TRAIN AT STATION\nBoard Train for Top-View Ride? (10s)", 22, TextAnchor.UpperCenter, Color.white, new Vector2(18, -16), new Vector2(-18, -110));
            CreateActionButton(trainPromptPanel.transform, uiFont, "BOARD TRAIN", new Vector2(0.5f, 0f), new Vector2(-120, 18), new Vector2(210, 56), new Color(0.14f, 0.62f, 0.35f, 0.96f), () =>
            {
                if (promptedTrain != null && player != null)
                {
                    ridingTrain = promptedTrain;
                    player.gameObject.SetActive(false);
                    missionText = "• BOARDED LOCAL TRAIN — TOP VIEW ACROSS CITY";
                    UpdateControlGroups();
                }
                trainPromptPanel.SetActive(false);
            });
            CreateActionButton(trainPromptPanel.transform, uiFont, "STAY", new Vector2(0.5f, 0f), new Vector2(120, 18), new Vector2(180, 56), new Color(0.55f, 0.22f, 0.26f, 0.95f), () =>
            {
                trainPromptDismissed = true;
                trainPromptPanel.SetActive(false);
            });
            trainPromptPanel.SetActive(false);

            // Bottom-left Circular Virtual Joystick using Joystick Pack Asset Sprites
            var joyGo = CreateCornerPanel(canvasGo.transform, "JoystickBG", new Vector2(0f, 0f), new Vector2(252, 36), new Vector2(195, 195), new Color(1f, 1f, 1f, 0.28f));
            joyGo.GetComponent<Image>().sprite = uiJoyBgSprite != null ? uiJoyBgSprite : circleSprite;
            joyBg = joyGo.GetComponent<RectTransform>();
            var knobGo = CreateCornerPanel(joyGo.transform, "JoystickKnob", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(82, 82), new Color(0.95f, 0.98f, 1f, 0.85f));
            knobGo.GetComponent<Image>().sprite = uiJoyKnobSprite != null ? uiJoyKnobSprite : circleSprite;
            joyHandle = knobGo.GetComponent<RectTransform>();
            AddJoystickTrigger(joyGo, joyBg, joyHandle, v => joyInput = v);

            // Bottom-right Circular Action Buttons & Drive-By Aim/Shoot (active on foot AND in vehicles!)
            enterExitBtn = CreateRingButton(canvasGo.transform, uiFont, "DRIVE", new Vector2(1f, 0f), new Vector2(-42, 235), new Vector2(115, 115), new Color(0.08f, 0.1f, 0.16f, 0.78f), ToggleEnterExitVehicle);
            enterExitLabel = enterExitBtn.GetComponentInChildren<Text>();
            stationToggleBtn = CreateActionButton(canvasGo.transform, uiFont, "ENTER STATION", new Vector2(0f, 1f), new Vector2(28, -172), new Vector2(215, 52), new Color(0.16f, 0.52f, 0.78f, 0.94f), ToggleEnterExitStation);
            stationToggleLabel = stationToggleBtn.GetComponentInChildren<Text>();
            stationToggleBtn.gameObject.SetActive(false);
            CreateRingButton(canvasGo.transform, uiFont, "SHOOT", new Vector2(1f, 0f), new Vector2(-175, 220), new Vector2(125, 125), new Color(0.75f, 0.16f, 0.16f, 0.85f), TriggerHeistOrShoot);
            var wpnBtn = CreateRingButton(canvasGo.transform, uiFont, "PISTOL", new Vector2(1f, 0f), new Vector2(-42, 368), new Vector2(115, 115), new Color(0.18f, 0.22f, 0.36f, 0.85f), CycleWeapon);
            weaponBtnLabel = wpnBtn.GetComponentInChildren<Text>();

            onFootGroup = CreateStretchPanel(canvasGo.transform, "OnFootButtons", new Color(0, 0, 0, 0));
            onFootGroup.GetComponent<Image>().raycastTarget = false;
            CreateRingButton(onFootGroup.transform, uiFont, "PUNCH", new Vector2(1f, 0f), new Vector2(-350, 168), new Vector2(115, 115), new Color(0.85f, 0.45f, 0.12f, 0.85f), TriggerPunchOrSteal);
            var sprintBtn = CreateRingButton(onFootGroup.transform, uiFont, "SPRINT", new Vector2(1f, 0f), new Vector2(-350, 36), new Vector2(115, 115), new Color(0.08f, 0.1f, 0.16f, 0.78f), null);
            AddHoldTrigger(sprintBtn.gameObject, held => sprintHeld = held);

            // WASTED / ARRESTED Popup Panel
            wastedPanel = CreateCornerPanel(canvasGo.transform, "WastedPanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(620, 290), new Color(0.08f, 0.02f, 0.04f, 0.95f));
            CreateText(wastedPanel.transform, uiFont, "WASTED", 52, TextAnchor.UpperCenter, new Color(0.95f, 0.18f, 0.22f), new Vector2(10, -24), new Vector2(-10, -95));
            wastedSubText = CreateText(wastedPanel.transform, uiFont, "ARRESTED BY POLICE & MILITARY!", 24, TextAnchor.MiddleCenter, Color.white, new Vector2(20, -20), new Vector2(-20, 20));
            CreateActionButton(wastedPanel.transform, uiFont, "RESPAWN AT HOUSE", new Vector2(0.5f, 0f), new Vector2(0, 24), new Vector2(280, 56), new Color(0.18f, 0.62f, 0.34f, 0.96f), RespawnAfterWasted);
            wastedPanel.SetActive(false);

            BuildCharacterSelectUI(canvasGo.transform, uiFont);

            parachuteBtn = CreateRingButton(canvasGo.transform, uiFont, "CHUTE", new Vector2(1f, 0f), new Vector2(-175, 220), new Vector2(125, 125), new Color(0.95f, 0.25f, 0.6f, 0.88f), DeployParachute);
            parachuteBtn.gameObject.SetActive(false);

            // Realistic Gas, Brake & Left/Right Steering Vehicle Controls
            vehicleGroup = CreateStretchPanel(canvasGo.transform, "VehicleButtons", new Color(0, 0, 0, 0));
            vehicleGroup.GetComponent<Image>().raycastTarget = false;
            var leftBtn = CreateRingButton(vehicleGroup.transform, uiFont, "◀", new Vector2(0f, 0f), new Vector2(36, 245), new Vector2(115, 115), new Color(0.08f, 0.1f, 0.16f, 0.85f), null);
            AddHoldTrigger(leftBtn.gameObject, held => steerLeftHeld = held);
            var rightBtn = CreateRingButton(vehicleGroup.transform, uiFont, "▶", new Vector2(0f, 0f), new Vector2(170, 245), new Vector2(115, 115), new Color(0.08f, 0.1f, 0.16f, 0.85f), null);
            AddHoldTrigger(rightBtn.gameObject, held => steerRightHeld = held);
            var gasBtn = CreateActionButton(vehicleGroup.transform, uiFont, "GAS\nPEDAL", new Vector2(1f, 0f), new Vector2(-42, 36), new Vector2(115, 175), new Color(0.1f, 0.12f, 0.16f, 0.85f), null);
            AddHoldTrigger(gasBtn.gameObject, held => gasHeld = held);
            var brakeBtn = CreateActionButton(vehicleGroup.transform, uiFont, "BRAKE\nPEDAL", new Vector2(1f, 0f), new Vector2(-180, 36), new Vector2(125, 125), new Color(0.28f, 0.1f, 0.12f, 0.85f), null);
            AddHoldTrigger(brakeBtn.gameObject, held => brakeHeld = held);

            heliGroup = CreateStretchPanel(vehicleGroup.transform, "HeliButtons", new Color(0, 0, 0, 0));
            heliGroup.GetComponent<Image>().raycastTarget = false;
            var upBtn = CreateRingButton(heliGroup.transform, uiFont, "▲ UP", new Vector2(1f, 0f), new Vector2(-325, 155), new Vector2(115, 115), new Color(0.08f, 0.1f, 0.16f, 0.78f), null);
            AddHoldTrigger(upBtn.gameObject, held => upHeld = held);
            var downBtn = CreateRingButton(heliGroup.transform, uiFont, "▼ DN", new Vector2(1f, 0f), new Vector2(-325, 30), new Vector2(115, 115), new Color(0.08f, 0.1f, 0.16f, 0.78f), null);
            AddHoldTrigger(downBtn.gameObject, held => downHeld = held);

            UpdateControlGroups();
        }

        Button CreateRingButton(Transform parent, Font font, string label, Vector2 anchor, Vector2 pos, Vector2 size, Color col, UnityEngine.Events.UnityAction onClick)
        {
            var go = CreateCornerPanel(parent, label + "_Btn", anchor, pos, size, col);
            go.GetComponent<Image>().sprite = circleSprite;
            var ring = CreateStretchPanel(go.transform, "Ring", new Color(1f, 1f, 1f, 0.72f));
            ring.GetComponent<Image>().sprite = uiRingSprite != null ? uiRingSprite : ringSprite;
            ring.GetComponent<Image>().raycastTarget = false;
            var btn = go.AddComponent<Button>();
            if (onClick != null) btn.onClick.AddListener(onClick);
            CreateText(go.transform, font, label, 22, TextAnchor.MiddleCenter, Color.white, Vector2.zero, Vector2.zero);
            return btn;
        }

        void TriggerPlayerFall(Vector3 hitFromPos)
        {
            if (fallTimer > 0f || player == null) return;
            fallTimer = 1.6f;
            fallKnockDir = player.position - hitFromPos;
            fallKnockDir.y = 0f;
            if (fallKnockDir.sqrMagnitude < 0.01f) fallKnockDir = -player.forward;
            fallKnockDir.Normalize();
            health = Mathf.Max(5f, health - maxHealth * 0.10f);
            missionText = "• HIT BY VEHICLE! -10% HP (CARS STOPPED 5s)";
            // All nearby civilian cars stop at their place for 5 seconds; Police do NOT stop!
            foreach (var nc in npcCars)
            {
                if (nc.root != null && Vector3.Distance(nc.root.position, player.position) < 28f)
                    nc.stopTimer = 5.0f;
            }
            trafficStopTimer = 5.0f;
        }

        void ApplyVehicleCrash(VehicleEntry v)
        {
            if (v == null || isWasted) return;
            health = Mathf.Max(0f, health - maxHealth * 0.05f);
            v.vehHealth = Mathf.Max(0f, v.vehHealth - 10f);
            if (v.vehHealth <= 0f)
            {
                if (v.root != null) SpawnExplosion(v.root.transform.position, 5.0f, new Color(1f, 0.35f, 0.05f));
                health = 0f;
                TriggerWasted("VEHICLE DESTROYED!");
            }
            else if (v.vehHealth < 30f)
            {
                missionText = $"⚠ VEHICLE CRITICAL ({v.vehHealth:F0}%)! EXIT & SWITCH VEHICLE!";
            }
            else if (health <= 0f)
            {
                TriggerWasted("WASTED IN CRASH!");
            }
            else
            {
                missionText = $"• CRASH! PLAYER -5% HP | VEH HP: {v.vehHealth:F0}%";
            }
        }

        void TriggerWasted(string reason)
        {
            isWasted = true;
            if (wastedSubText != null) wastedSubText.text = reason;
            if (wastedPanel != null) wastedPanel.SetActive(true);
        }

        void RespawnAfterWasted()
        {
            isWasted = false;
            if (wastedPanel != null) wastedPanel.SetActive(false);
            wantedStars = 0;
            health = maxHealth;
            armor = 85f;
            policeOrbitRadius = 18f;
            policeSpawnDelayTimer = -1f;
            foreach (var p in policeUnits) if (p.root != null) Destroy(p.root);
            policeUnits.Clear();
            foreach (var m in militaryUnits) if (m.root != null) Destroy(m.root);
            militaryUnits.Clear();
            if (policeHeliRoot != null) { Destroy(policeHeliRoot); policeHeliRoot = null; }
            if (currentVehicle != null) { currentVehicle = null; UpdateControlGroups(); }
            if (player != null)
            {
                player.gameObject.SetActive(true);
                player.position = playerSpawnPos + new Vector3(-24.5f, 0.15f, -13.5f);
            }
            missionText = "• RESPAWNED! STAY ALERT";
        }

        void SpawnMilitaryUnit(int idx, Vector3 pos)
        {
            pos.y = playerSpawnPos.y + 0.1f;
            var npc = new GameObject("Military_" + idx);
            npc.transform.position = pos;
            var cc = npc.AddComponent<CapsuleCollider>();
            cc.height = 1.85f; cc.radius = 0.55f; cc.center = new Vector3(0f, 0.92f, 0f);
            PedAnim anim = null;
            GameObject milPrefab = (npcPrefabs != null && npcPrefabs.Length > 3 && npcPrefabs[3] != null) ? npcPrefabs[3] : soldierPrefab;
            if (milPrefab != null)
            {
                var model = Instantiate(milPrefab, npc.transform, false);
                UpgradeMaterialsToUrp(model);
                Material camoMat = MakeWorldMat(null, new Color(0.22f, 0.34f, 0.16f), 0.25f);
                foreach (var r in model.GetComponentsInChildren<Renderer>(true))
                    r.material = camoMat;
                FitToHeight(model, 1.82f);
                anim = BindPedAnim(npc.transform, model, idx * 0.4f);
            }
            militaryUnits.Add(new MilitaryUnit { root = npc, hp = 3, anim = anim, attackTimer = 4.2f, surroundAngle = idx * 2.1f });
        }

        void EquipWeapon(WeaponKind kind)
        {
            if (heldGunObj != null) Destroy(heldGunObj);
            if (gunPrefabs == null || gunPrefabs.Length == 0 || rightArm == null) return;
            int idx = Mathf.Clamp((int)kind, 0, gunPrefabs.Length - 1);
            if (gunPrefabs[idx] == null) return;
            Transform attach = rightArm;
            foreach (Transform t in rightArm.GetComponentsInChildren<Transform>(true))
            {
                if (t.name.ToLowerInvariant().Contains("hand")) { attach = t; break; }
            }
            heldGunObj = Instantiate(gunPrefabs[idx], attach, false);
            UpgradeMaterialsToUrp(heldGunObj);
            Material gunMetal = MakeWorldMat(null, new Color(0.14f, 0.16f, 0.2f), 0.72f);
            foreach (var r in heldGunObj.GetComponentsInChildren<Renderer>(true))
            {
                if (r.sharedMaterial == null || !r.sharedMaterial.HasProperty("_BaseMap") || r.sharedMaterial.GetTexture("_BaseMap") == null)
                    r.material = gunMetal;
            }
            heldGunObj.transform.localScale = Vector3.one;
            var rends = heldGunObj.GetComponentsInChildren<Renderer>(true);
            if (rends.Length > 0)
            {
                Bounds b = rends[0].bounds;
                foreach (var r in rends) b.Encapsulate(r.bounds);
                float maxDim = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
                if (maxDim > 0.0001f) heldGunObj.transform.localScale = Vector3.one * (0.52f / maxDim);
            }
            heldGunObj.transform.localPosition = attach == rightArm ? new Vector3(0f, -0.32f, 0.12f) : new Vector3(0f, 0.04f, 0.08f);
            heldGunObj.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            aimHoldTimer = 2.0f;
        }

        void EjectAndHijackReady(NpcDriverCar nc)
        {
            if (nc == null || nc.hijacked) return;
            nc.hijacked = true;
            nc.speed = 0f;
            if (nc.driverNpc != null && nc.root != null)
            {
                nc.driverNpc.transform.SetParent(null, true);
                nc.driverNpc.transform.position = nc.root.position + nc.root.right * 2.2f;
                pedestrians.Add(nc.driverNpc.transform);
                pedAnims.Add(BindPedAnim(nc.driverNpc.transform, nc.driverNpc, 0f));
            }
            if (nc.root != null)
                RegisterSpawnedVehicle(nc.root.gameObject, nc.kind);
            missionText = "• DRIVER STOPPED! PRESS DRIVE TO TAKE VEHICLE";
        }

        void SpawnPetDog(string name, Vector3 pos, float yaw)
        {
            var dog = new GameObject(name);
            dog.transform.position = SnapGround(pos) + Vector3.up * 0.05f;
            dog.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            Material fur = MakeWorldMat(null, new Color(0.68f, 0.44f, 0.22f), 0.2f);
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.transform.SetParent(dog.transform, false);
            body.transform.localPosition = new Vector3(0, 0.38f, 0);
            body.transform.localScale = new Vector3(0.32f, 0.3f, 0.68f);
            Destroy(body.GetComponent<Collider>());
            body.GetComponent<Renderer>().material = fur;

            var head = GameObject.CreatePrimitive(PrimitiveType.Cube);
            head.transform.SetParent(dog.transform, false);
            head.transform.localPosition = new Vector3(0, 0.56f, 0.36f);
            head.transform.localScale = new Vector3(0.24f, 0.24f, 0.28f);
            Destroy(head.GetComponent<Collider>());
            head.GetComponent<Renderer>().material = fur;

            var tail = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tail.name = "DogTail";
            tail.transform.SetParent(dog.transform, false);
            tail.transform.localPosition = new Vector3(0, 0.52f, -0.4f);
            tail.transform.localScale = new Vector3(0.07f, 0.07f, 0.26f);
            Destroy(tail.GetComponent<Collider>());
            tail.GetComponent<Renderer>().material = fur;

            for (int l = 0; l < 4; l++)
            {
                var leg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                leg.transform.SetParent(dog.transform, false);
                leg.transform.localPosition = new Vector3((l % 2 == 0 ? -0.11f : 0.11f), 0.14f, (l < 2 ? 0.22f : -0.22f));
                leg.transform.localScale = new Vector3(0.08f, 0.28f, 0.08f);
                Destroy(leg.GetComponent<Collider>());
                leg.GetComponent<Renderer>().material = fur;
            }
            petDogs.Add(dog.transform);
        }

        static Sprite CreateCircleSprite()
        {
            int sz = 128;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            float r = sz * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(r, r));
                    float a = Mathf.Clamp01((r - d) * 0.7f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f));
        }

        static Sprite CreateRingSprite()
        {
            int sz = 128;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            float r = sz * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(r, r));
                    float outer = Mathf.Clamp01((r - d) * 0.7f);
                    float inner = Mathf.Clamp01((d - (r - 4.5f)) * 0.7f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, outer * inner));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f));
        }

        static GameObject CreateCornerPanel(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size, Color col)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = anchor;
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.color = col;
            return go;
        }

        static GameObject CreateStretchPanel(Transform parent, string name, Color col)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.color = col;
            return go;
        }

        static Text CreateText(Transform parent, Font font, string content, int size, TextAnchor align, Color col, Vector2 offMin, Vector2 offMax)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = offMin; rt.offsetMax = offMax;
            var t = go.AddComponent<Text>();
            t.font = font; t.text = content; t.fontSize = size; t.alignment = align; t.color = col;
            return t;
        }

        static Button CreateActionButton(Transform parent, Font font, string label, Vector2 anchor, Vector2 pos, Vector2 size, Color col, UnityEngine.Events.UnityAction onClick)
        {
            var go = CreateCornerPanel(parent, label + "_Btn", anchor, pos, size, col);
            var btn = go.AddComponent<Button>();
            if (onClick != null) btn.onClick.AddListener(onClick);
            CreateText(go.transform, font, label, 22, TextAnchor.MiddleCenter, Color.white, Vector2.zero, Vector2.zero);
            return btn;
        }

        static void AddHoldTrigger(GameObject go, System.Action<bool> onState)
        {
            var trig = go.AddComponent<EventTrigger>();
            var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            down.callback.AddListener(_ => onState(true));
            var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            up.callback.AddListener(_ => onState(false));
            trig.triggers.Add(down); trig.triggers.Add(up);
        }

        static void AddDragTrigger(GameObject go, System.Action<Vector2> onDrag)
        {
            var trig = go.AddComponent<EventTrigger>();
            var drag = new EventTrigger.Entry { eventID = EventTriggerType.Drag };
            drag.callback.AddListener(d => { var pd = d as PointerEventData; if (pd != null) onDrag(pd.delta); });
            trig.triggers.Add(drag);
        }

        static void AddJoystickTrigger(GameObject go, RectTransform bg, RectTransform handle, System.Action<Vector2> onMove)
        {
            var trig = go.AddComponent<EventTrigger>();
            System.Action<BaseEventData> updateStick = d =>
            {
                var pd = d as PointerEventData;
                if (pd == null) return;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(bg, pd.position, pd.pressEventCamera, out Vector2 local);
                float radius = bg.sizeDelta.x * 0.42f;
                Vector2 clamped = Vector2.ClampMagnitude(local, radius);
                handle.anchoredPosition = clamped;
                onMove(clamped / radius);
            };
            var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown }; down.callback.AddListener(d => updateStick(d));
            var drag = new EventTrigger.Entry { eventID = EventTriggerType.Drag }; drag.callback.AddListener(d => updateStick(d));
            var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp }; up.callback.AddListener(_ => { handle.anchoredPosition = Vector2.zero; onMove(Vector2.zero); });
            trig.triggers.Add(down); trig.triggers.Add(drag); trig.triggers.Add(up);
        }
    }
}
