using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ViceOpenWorld
{
    public partial class ViceCityRuntime
    {
        public enum WeaponKind { Pistol, SMG, Shotgun, RPG }

        private WeaponKind currentWeapon = WeaponKind.Pistol;
        private Text weaponBtnLabel;
        private GameObject charSelectPanel;
        private bool isLucia;

        private int missionIndex = 0;
        private int barrelsDestroyed = 0;
        private int stuntsCompleted = 0;
        private int carsStolen = 0;
        private float punchAnimTimer = 0f;
        private float vehVelY = 0f;

        private List<GameObject> explosiveBarrels = new List<GameObject>();
        private List<Bounds> stuntRampBounds = new List<Bounds>();

        void InitMissionsAndProps()
        {
            Vector3 basePos = useExistingCartoonCity ? new Vector3(playerSpawnPos.x, 0f, playerSpawnPos.z) : Vector3.zero;
            // Ramps removed across map: stunts are performed by driving at speed off bridge slopes/mid-spans!

            // Explosive Red Fuel Barrels
            Vector3[] barrelPositions =
            {
                basePos + new Vector3(8.5f, 0.6f, 15f),
                basePos + new Vector3(9.5f, 0.6f, 16.5f),
                basePos + new Vector3(-8.2f, 0.6f, 14f),
                basePos + new Vector3(-8.5f, 0.6f, -12f),
                basePos + new Vector3(8.5f, 0.6f, -16f)
            };
            foreach (var bp in barrelPositions)
                CreateExplosiveBarrel(bp);

            // Enterable Safehouse Home & Ocean View Hotel Room + Airport ATC Tower & Hangar
            CreateEnterableRoom("VICE_SAFEHOUSE_HOME", new Vector3(-32f, 0f, -6f), new Color(0.95f, 0.35f, 0.72f), true);
            CreateEnterableRoom("OCEAN_HOTEL_SUITE", new Vector3(116f, 0f, -38f), new Color(0.2f, 0.92f, 1f), false);
            CreateAirportStructures(new Vector3(-135f, 0f, -95f));

            UpdateMissionObjectiveText();
        }

        void UpdateMissionsAndWorld(float dt)
        {
            if (punchAnimTimer > 0f)
            {
                punchAnimTimer -= dt;
                if (rightArm != null)
                {
                    float jab = Mathf.Sin(punchAnimTimer * 18f) * 75f;
                    rightArm.localRotation = rightArmRest * Quaternion.Euler(-jab, 0f, 0f);
                }
            }

            // Check heal inside Home / Hotel Suite
            if (player != null)
            {
                if (Vector3.Distance(player.position, new Vector3(-32f, 0f, -6f)) < 4.5f ||
                    Vector3.Distance(player.position, new Vector3(116f, 0f, -38f)) < 4.5f)
                {
                    health = Mathf.Min(maxHealth, health + 12f * dt);
                }
            }

            // Guided Mission 1 Flow: Walk out of house -> Destroy objects -> Wait 10s -> Defeat Police/Military
            if (missionIndex == 0 && player != null)
            {
                if (guidedStep == 0 && Vector3.Distance(player.position, playerSpawnPos + new Vector3(-28f, 0f, -14f)) > 11f)
                {
                    guidedStep = 1;
                    missionText = "• GUIDED 2/4: WALK TO STREET & DESTROY OBJECTS";
                }
                else if (guidedStep == 1 && hasDoneDestruction)
                {
                    guidedStep = 2;
                    missionText = "• GUIDED 3/4: POLICE & MILITARY IN 10s!";
                }
                else if (guidedStep == 2 && policeSpawnDelayTimer <= 0f && (policeUnits.Count > 0 || militaryUnits.Count > 0))
                {
                    guidedStep = 3;
                    missionText = "• GUIDED 4/4: ATTACK POLICE & MILITARY (3 HITS)!";
                }
                else if (guidedStep == 3 && policeDefeatedCount >= 1)
                {
                    guidedStep = 4;
                    missionIndex = 1;
                    cash += 5000;
                    missionText = "• MISSION 1 COMPLETE! +$5,000 REWARD";
                }
            }

            // Progressive Mission Checks: Easy -> Medium -> Hard -> Extreme
            if (missionIndex == 1 && (barrelsDestroyed >= 2 || carsStolen >= 1))
            {
                cash += 5000;
                missionIndex = 2;
                UpdateMissionObjectiveText();
            }
            else if (missionIndex == 2 && wantedStars >= 3 && cash >= 19500)
            {
                cash += 15000;
                missionIndex = 3;
                UpdateMissionObjectiveText();
            }
            else if (missionIndex == 3 && isParachuting)
            {
                cash += 25000;
                missionIndex = 4;
                UpdateMissionObjectiveText();
            }
        }

        void UpdateMissionObjectiveText()
        {
            if (missionIndex == 0) missionText = "• EASY: HIT A STUNT RAMP OR VISIT VICE BEACH (+$2K)";
            else if (missionIndex == 1) missionText = "• MEDIUM: BLOW UP 2 BARRELS OR STEAL A CAR (+$5K)";
            else if (missionIndex == 2) missionText = "• HARD: ROB VICE BANK & SURVIVE VCPD (+$15K)";
            else if (missionIndex == 3) missionText = "• EXTREME: SKYDIVING PARACHUTE FROM HELI/JET (+$25K)";
            else missionText = "• ALL MISSIONS COMPLETE! FREE ROAM VICE CITY";
        }

        public void CycleWeapon()
        {
            currentWeapon = (WeaponKind)(((int)currentWeapon + 1) % 4);
            gunEquipped = true;
            EquipWeapon(currentWeapon);
            if (weaponBtnLabel != null)
                weaponBtnLabel.text = currentWeapon.ToString().ToUpperInvariant();
        }

        public void TriggerPunchOrSteal()
        {
            if (currentVehicle != null || player == null) return;
            punchAnimTimer = 0.35f;

            // Punch nearby Military Units (3 hits to defeat)
            for (int mi = militaryUnits.Count - 1; mi >= 0; mi--)
            {
                var mu = militaryUnits[mi];
                if (mu.root != null && Vector3.Distance(player.position, mu.root.transform.position) < 3.6f)
                {
                    mu.hp--;
                    if (mu.hp <= 0)
                    {
                        SpawnExplosion(mu.root.transform.position, 2.5f, new Color(1f, 0.4f, 0.08f));
                        Destroy(mu.root);
                        militaryUnits.RemoveAt(mi);
                        policeDefeatedCount++;
                        militaryKilledCount++;
                        cash += 600;
                        missionText = "• MILITARY UNIT DEFEATED! +$600";
                    }
                    else
                    {
                        missionText = $"• MILITARY PUNCHED ({3 - mu.hp}/3)!";
                    }
                    return;
                }
            }

            // Slow, punch & stop NPC-driven vehicle so player can take it
            for (int ni = 0; ni < npcCars.Count; ni++)
            {
                var nc = npcCars[ni];
                if (nc.root != null && !nc.hijacked && Vector3.Distance(player.position, nc.root.position) < 7.8f)
                {
                    EjectAndHijackReady(nc);
                    carsStolen++;
                    AddCrime(1);
                    return;
                }
            }

            // Check nearby vehicle to punch/steal
            VehicleEntry nearest = null;
            float best = 6.5f;
            foreach (var v in vehicles)
            {
                float d = Vector3.Distance(player.position, v.root.transform.position);
                if (d < best) { best = d; nearest = v; }
            }
            if (nearest != null)
            {
                carsStolen++;
                AddCrime(1);
                currentVehicle = nearest;
                if (nearest.kind != "Bike") player.gameObject.SetActive(false);
                UpdateControlGroups();
                return;
            }

            // Check nearby barrel or NPC
            for (int i = explosiveBarrels.Count - 1; i >= 0; i--)
            {
                var b = explosiveBarrels[i];
                if (b != null && Vector3.Distance(player.position, b.transform.position) < 3.5f)
                {
                    DetonateBarrel(b, i);
                    return;
                }
            }
        }

        void DetonateBarrel(GameObject barrel, int listIdx)
        {
            Vector3 pos = barrel.transform.position;
            explosiveBarrels.RemoveAt(listIdx);
            Destroy(barrel);
            barrelsDestroyed++;
            cash += 500;
            SpawnExplosion(pos, 5.2f, new Color(1f, 0.42f, 0.05f));
            AddCrime(2);
        }

        void CreateStuntRamp(Vector3 pos, float yaw)
        {
            pos = SnapGround(pos);
            var root = new GameObject("StuntRamp");
            root.transform.position = pos;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            // Japanese highway asphalt ramp with flush road-level entry (14 deg gentle slope)
            float len = 14f;
            float angle = 14f;
            float rad = angle * Mathf.Deg2Rad;
            float centerY = (len * 0.5f) * Mathf.Sin(rad) - 0.14f;

            var deck = GameObject.CreatePrimitive(PrimitiveType.Cube);
            deck.name = "StuntRamp";
            deck.transform.SetParent(root.transform, false);
            deck.transform.localPosition = new Vector3(0f, centerY, 0f);
            deck.transform.localRotation = Quaternion.Euler(-angle, 0f, 0f);
            deck.transform.localScale = new Vector3(6.2f, 0.32f, len);
            deck.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.14f, 0.15f, 0.18f), 0.25f);

            // Concrete support pier at high end
            var pier = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pier.transform.SetParent(root.transform, false);
            pier.transform.localPosition = new Vector3(0f, centerY * 0.9f, (len * 0.42f) * Mathf.Cos(rad));
            pier.transform.localScale = new Vector3(5.6f, centerY * 1.85f, 1.2f);
            pier.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.55f, 0.57f, 0.6f), 0.2f);

            // Japanese steel/amber highway guardrails + cyan launch chevrons
            for (int i = -1; i <= 1; i += 2)
            {
                var rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rail.transform.SetParent(root.transform, false);
                rail.transform.localPosition = new Vector3(i * 3.05f, centerY + 0.32f, 0f);
                rail.transform.localRotation = Quaternion.Euler(-angle, 0f, 0f);
                rail.transform.localScale = new Vector3(0.2f, 0.5f, len);
                Destroy(rail.GetComponent<Collider>());
                rail.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(1f, 0.72f, 0.12f), 0.75f, new Color(1f, 0.55f, 0.05f) * 1.4f);
            }
            for (int z = -4; z <= 4; z += 4)
            {
                var chev = GameObject.CreatePrimitive(PrimitiveType.Cube);
                chev.transform.SetParent(root.transform, false);
                chev.transform.localPosition = new Vector3(0f, centerY + z * Mathf.Sin(rad) + 0.18f, z * Mathf.Cos(rad));
                chev.transform.localRotation = Quaternion.Euler(-angle, 0f, 0f);
                chev.transform.localScale = new Vector3(3.8f, 0.06f, 0.85f);
                Destroy(chev.GetComponent<Collider>());
                chev.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.15f, 0.92f, 1f), 0.85f, new Color(0.1f, 0.85f, 1f) * 2.0f);
            }
            stuntRampBounds.Add(new Bounds(pos + new Vector3(0f, centerY + 0.5f, 0f), new Vector3(6.8f, 4.2f, len + 1f)));
        }

        void CreateExplosiveBarrel(Vector3 pos)
        {
            pos = SnapGround(pos);
            var barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barrel.name = "ExplosiveBarrel";
            barrel.transform.position = pos + Vector3.up * 0.55f;
            barrel.transform.localScale = new Vector3(0.48f, 0.55f, 0.48f);
            barrel.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.88f, 0.12f, 0.12f), 0.55f);
            explosiveBarrels.Add(barrel);
        }

        void CreateEnterableRoom(string name, Vector3 pos, Color neonCol, bool isHome)
        {
            var root = new GameObject(name);
            root.transform.position = pos;

            // Floor
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.transform.SetParent(root.transform, false);
            floor.transform.localPosition = new Vector3(0, 0.1f, 0);
            floor.transform.localScale = new Vector3(12f, 0.2f, 12f);
            floor.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.32f, 0.26f, 0.22f), 0.4f);

            // Back & Side Walls (Front open doorway to explore!)
            var back = GameObject.CreatePrimitive(PrimitiveType.Cube);
            back.transform.SetParent(root.transform, false);
            back.transform.localPosition = new Vector3(0, 2.5f, -5.8f);
            back.transform.localScale = new Vector3(12f, 5f, 0.4f);
            back.GetComponent<Renderer>().material = MakeWorldMat(brickTex, new Color(0.75f, 0.72f, 0.7f), 0.3f);

            for (int s = -1; s <= 1; s += 2)
            {
                var side = GameObject.CreatePrimitive(PrimitiveType.Cube);
                side.transform.SetParent(root.transform, false);
                side.transform.localPosition = new Vector3(s * 5.8f, 2.5f, 0);
                side.transform.localScale = new Vector3(0.4f, 5f, 12f);
                side.GetComponent<Renderer>().material = MakeWorldMat(brickTex, new Color(0.72f, 0.7f, 0.68f), 0.3f);
            }

            // Roof + Neon Sign
            var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.transform.SetParent(root.transform, false);
            roof.transform.localPosition = new Vector3(0, 5.1f, 0);
            roof.transform.localScale = new Vector3(12.6f, 0.4f, 12.6f);
            roof.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.18f, 0.2f, 0.26f), 0.6f, neonCol * 1.8f);

            // Interior Bed / Sofa & Glowing TV
            var bed = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bed.transform.SetParent(root.transform, false);
            bed.transform.localPosition = new Vector3(-3.2f, 0.6f, -3.2f);
            bed.transform.localScale = new Vector3(2.8f, 0.7f, 3.6f);
            bed.GetComponent<Renderer>().material = MakeWorldMat(null, isHome ? new Color(0.25f, 0.55f, 0.85f) : new Color(0.9f, 0.25f, 0.65f), 0.3f);

            var tv = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tv.transform.SetParent(root.transform, false);
            tv.transform.localPosition = new Vector3(2.8f, 1.8f, -5.4f);
            tv.transform.localScale = new Vector3(2.6f, 1.4f, 0.15f);
            tv.GetComponent<Renderer>().material = MakeWorldMat(null, Color.cyan, 0.9f, Color.cyan * 2.5f);

            var signGo = new GameObject("RoomSign");
            signGo.transform.SetParent(root.transform, false);
            signGo.transform.localPosition = new Vector3(0, 5.8f, 6.2f);
            var tm = signGo.AddComponent<TextMesh>();
            tm.text = isHome ? "SAFEHOUSE HOME (+HP)" : "OCEAN HOTEL SUITE";
            tm.fontSize = 36; tm.characterSize = 0.2f; tm.anchor = TextAnchor.MiddleCenter;
            tm.color = neonCol;
        }

        void CreateAirportStructures(Vector3 pos)
        {
            var root = new GameObject("ViceAirportTerminal");
            root.transform.position = pos;

            var hangar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hangar.transform.SetParent(root.transform, false);
            hangar.transform.localPosition = new Vector3(0, 5f, 0);
            hangar.transform.localScale = new Vector3(22f, 10f, 26f);
            hangar.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.38f, 0.42f, 0.48f), 0.55f);

            var atc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            atc.transform.SetParent(root.transform, false);
            atc.transform.localPosition = new Vector3(16f, 12f, 0);
            atc.transform.localScale = new Vector3(4f, 12f, 4f);
            atc.GetComponent<Renderer>().material = MakeWorldMat(glassTex, new Color(0.2f, 0.26f, 0.34f), 0.7f);

            var cab = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cab.transform.SetParent(root.transform, false);
            cab.transform.localPosition = new Vector3(16f, 24.5f, 0);
            cab.transform.localScale = new Vector3(6.5f, 2.2f, 6.5f);
            cab.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.1f, 0.85f, 0.95f), 0.9f, Color.cyan * 2f);
        }

        Transform CreateLuciaCharacter(Vector3 pos)
        {
            var pGo = new GameObject("Player_Lucia");
            pGo.transform.position = pos;
            var cc = pGo.AddComponent<CharacterController>();
            cc.height = 1.75f; cc.radius = 0.34f; cc.center = new Vector3(0, 0.88f, 0);

            if (luciaPrefab != null)
            {
                var model = Instantiate(luciaPrefab, pGo.transform, false);
                FitToHeight(model, 1.75f);
                playerVisual = model.transform;
                foreach (Transform bone in model.GetComponentsInChildren<Transform>())
                {
                    string bn = bone.name.ToLowerInvariant();
                    if (leftArm == null && (bn.Contains("leftarm") || bn.Contains("leftupperarm"))) { leftArm = bone; leftArmRest = bone.localRotation; }
                    else if (rightArm == null && (bn.Contains("rightarm") || bn.Contains("rightupperarm"))) { rightArm = bone; rightArmRest = bone.localRotation; }
                    else if (leftLeg == null && (bn.Contains("leftupleg") || bn.Contains("leftthigh"))) { leftLeg = bone; leftLegRest = bone.localRotation; }
                    else if (rightLeg == null && (bn.Contains("rightupleg") || bn.Contains("rightthigh"))) { rightLeg = bone; rightLegRest = bone.localRotation; }
                }
                return pGo.transform;
            }

            var torso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            torso.transform.SetParent(pGo.transform, false);
            torso.transform.localPosition = new Vector3(0, 1.15f, 0);
            torso.transform.localScale = new Vector3(0.42f, 0.58f, 0.24f);
            Destroy(torso.GetComponent<Collider>());
            torso.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.92f, 0.16f, 0.58f), 0.45f);

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.transform.SetParent(pGo.transform, false);
            head.transform.localPosition = new Vector3(0, 1.6f, 0);
            head.transform.localScale = new Vector3(0.26f, 0.3f, 0.28f);
            Destroy(head.GetComponent<Collider>());
            head.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.82f, 0.6f, 0.48f), 0.25f);

            var hair = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hair.transform.SetParent(pGo.transform, false);
            hair.transform.localPosition = new Vector3(0, 1.56f, -0.15f);
            hair.transform.localScale = new Vector3(0.24f, 0.42f, 0.18f);
            Destroy(hair.GetComponent<Collider>());
            hair.GetComponent<Renderer>().material = MakeWorldMat(null, new Color(0.14f, 0.08f, 0.06f), 0.25f);

            leftArm = CreateLimb(pGo.transform, "LA", new Vector3(-0.28f, 1.38f, 0), new Vector3(0.12f, 0.52f, 0.12f), new Color(0.82f, 0.6f, 0.48f));
            rightArm = CreateLimb(pGo.transform, "RA", new Vector3(0.28f, 1.38f, 0), new Vector3(0.12f, 0.52f, 0.12f), new Color(0.82f, 0.6f, 0.48f));
            leftLeg = CreateLimb(pGo.transform, "LL", new Vector3(-0.13f, 0.82f, 0), new Vector3(0.16f, 0.78f, 0.18f), new Color(0.14f, 0.22f, 0.38f));
            rightLeg = CreateLimb(pGo.transform, "RL", new Vector3(0.13f, 0.82f, 0), new Vector3(0.16f, 0.78f, 0.18f), new Color(0.14f, 0.22f, 0.38f));
            leftArmRest = Quaternion.identity; rightArmRest = Quaternion.identity;
            leftLegRest = Quaternion.identity; rightLegRest = Quaternion.identity;
            return pGo.transform;
        }

        void SelectCharacter(bool chooseLucia)
        {
            isLucia = chooseLucia;
            if (charSelectPanel != null) charSelectPanel.SetActive(false);
            if (homePagePanel != null) homePagePanel.SetActive(true);
            if (!chooseLucia || player == null) return;

            Vector3 oldPos = player.position;
            Quaternion oldRot = player.rotation;
            Destroy(player.gameObject);
            player = CreateLuciaCharacter(oldPos);
            player.rotation = oldRot;
            charCtrl = player.GetComponent<CharacterController>();
        }

        void BuildCharacterSelectUI(Transform canvasRoot, Font uiFont)
        {
            charSelectPanel = CreateCornerPanel(canvasRoot, "CharSelectOverlay", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(680, 340), new Color(0.05f, 0.07f, 0.14f, 0.95f));
            CreateText(charSelectPanel.transform, uiFont, "CHOOSE YOUR CHARACTER", 32, TextAnchor.UpperCenter, new Color(0.25f, 0.95f, 1f), new Vector2(20, -24), new Vector2(-20, -76));
            CreateText(charSelectPanel.transform, uiFont, "Select Jason or Lucia to start Vice Open World", 22, TextAnchor.UpperCenter, Color.white, new Vector2(20, -80), new Vector2(-20, -120));

            CreateActionButton(charSelectPanel.transform, uiFont, "PLAY AS JASON", new Vector2(0.5f, 0.5f), new Vector2(-155, -45), new Vector2(260, 110), new Color(0.16f, 0.45f, 0.85f, 0.95f), () => SelectCharacter(false));
            CreateActionButton(charSelectPanel.transform, uiFont, "PLAY AS LUCIA", new Vector2(0.5f, 0.5f), new Vector2(155, -45), new Vector2(260, 110), new Color(0.92f, 0.18f, 0.58f, 0.95f), () => SelectCharacter(true));

            if (splashScreenTex != null)
            {
                charSelectPanel.SetActive(false);
                splashOverlayPanel = new GameObject("SplashOverlay");
                splashOverlayPanel.transform.SetParent(canvasRoot, false);
                var rt = splashOverlayPanel.AddComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                var raw = splashOverlayPanel.AddComponent<RawImage>();
                raw.texture = splashScreenTex;
                raw.color = Color.white;
                var btn = splashOverlayPanel.AddComponent<Button>();
                btn.onClick.AddListener(() =>
                {
                    splashTimer = 0f;
                    splashOverlayPanel.SetActive(false);
                    if (charSelectPanel != null) charSelectPanel.SetActive(true);
                });
                CreateText(splashOverlayPanel.transform, uiFont, "TAP TO CONTINUE", 24, TextAnchor.LowerRight, new Color(1f, 1f, 1f, 0.92f), new Vector2(20, 24), new Vector2(-32, 68));
                splashTimer = 2.6f;
            }
        }
    }
}
