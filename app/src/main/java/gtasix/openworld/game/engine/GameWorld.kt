package gtasix.openworld.game.engine

import android.graphics.Color
import kotlin.math.abs
import kotlin.math.atan2
import kotlin.math.cos
import kotlin.math.max
import kotlin.math.min
import kotlin.math.sin
import kotlin.random.Random

class GameWorld {
    val map = WorldMap()
    val player = Player(pos = map.playerSpawn.copy(), angle = 3.52f)
    val vehicles = mutableListOf<Vehicle>()
    val policeNpcs = mutableListOf<PoliceNpc>()
    val civilians = mutableListOf<CivilianNpc>()
    val projectiles = mutableListOf<Projectile>()
    val particles = mutableListOf<Particle>()
    val pickups = mutableListOf<Pickup>()
    val mission = MissionState()
    val audio = GameAudio()

    var playerDamageMult = 1.0f
    var playerMaxArmor = 100f

    val cameraPos = Vec2(player.pos.x, player.pos.y)
    var cameraYaw = 3.52f
    var cameraPitch = 0.21f
    var manualCameraHoldTimer = 0f
    var cameraShake = 0f
    var isNightMode = true
    var nightFactor = 1f
    var gameOver = false
    var gameOverTimer = 0f

    // Live input state from HUD controls
    val rawStick = Vec2(0f, 0f)
    val moveInput = Vec2(0f, 0f)
    val aimInput = Vec2(0f, 0f)
    var isFiring = false
    var isSprinting = false
    var isAiming = false
    var isGasPressed = false
    var isBrakePressed = false
    var isAscendPressed = false
    var isDescendPressed = false

    private var nextEntityId = 100
    private var policeSpawnTimer = 0f
    private var policeFireDelayTimer = 0f
    private var spawnGraceTimer = 3.0f
    private var rippleTimer = 0f

    init {
        spawnInitialVehicles()
        spawnCivilians()
        spawnPickups()
        setupMission(MissionId.VICE_BEACH_PATROL)
    }

    private fun spawnInitialVehicles() {
        vehicles.clear()
        // Hero Scene Vehicles right outside Vice Bank (Magenta Vice GT, Heist Van, VCPD Cruiser, Superbike)
        vehicles += Vehicle(nextEntityId++, VehicleType.SPORTS_CAR, Vec2(1660f, 1275f), 3.14f)
        vehicles += Vehicle(nextEntityId++, VehicleType.ARMORED_VAN, Vec2(1540f, 1235f), 3.14f)
        vehicles += Vehicle(nextEntityId++, VehicleType.POLICE_CRUISER, Vec2(1380f, 1340f), 0.15f, isPoliceOwned = false)
        vehicles += Vehicle(nextEntityId++, VehicleType.MOTORCYCLE, Vec2(1800f, 1360f), 3.14f)
        vehicles += Vehicle(nextEntityId++, VehicleType.MUSCLE_CAR, Vec2(1420f, 2040f), 3.14f)
        vehicles += Vehicle(nextEntityId++, VehicleType.SPORTS_CAR, Vec2(1660f, 1340f), 0f)
        vehicles += Vehicle(nextEntityId++, VehicleType.MUSCLE_CAR, Vec2(620f, 1980f), 0f)
        // AI Traffic Cars cruising cleanly on open avenues
        vehicles += Vehicle(nextEntityId++, VehicleType.SPORTS_CAR, Vec2(900f, 690f), 0f, speed = 175f, isTraffic = true)
        vehicles += Vehicle(nextEntityId++, VehicleType.MUSCLE_CAR, Vec2(2800f, 1340f), 3.14f, speed = 165f, isTraffic = true)
        vehicles += Vehicle(nextEntityId++, VehicleType.SPORTS_CAR, Vec2(2290f, 2400f), 1.57f, speed = 170f, isTraffic = true)
        vehicles += Vehicle(nextEntityId++, VehicleType.ARMORED_VAN, Vec2(4200f, 3080f), 0f, speed = 155f, isTraffic = true)
        vehicles += Vehicle(nextEntityId++, VehicleType.SPORTS_CAR, Vec2(6800f, 4280f), 3.14f, speed = 185f, isTraffic = true)
        // Boats & Jet Skis on Vice Beach Ocean & Vice River
        vehicles += Vehicle(nextEntityId++, VehicleType.SPEEDBOAT, Vec2(1260f, 8450f), 0f)
        vehicles += Vehicle(nextEntityId++, VehicleType.JET_SKI, Vec2(1140f, 8420f), 0f)
        vehicles += Vehicle(nextEntityId++, VehicleType.SPEEDBOAT, Vec2(4600f, 8450f), 0f)
        vehicles += Vehicle(nextEntityId++, VehicleType.JET_SKI, Vec2(map.riverCenterX(3600f), 3600f), -1.57f)
        // Helicopters at Helipad, Downtown & Vice Beach Helipad (with red supercar)
        vehicles += Vehicle(nextEntityId++, VehicleType.HELICOPTER, map.helipadCenter.copy(), 0f)
        vehicles += Vehicle(nextEntityId++, VehicleType.HELICOPTER, Vec2(1400f, 2240f), 0f)
        vehicles += Vehicle(nextEntityId++, VehicleType.HELICOPTER, Vec2(1600f, 7850f), 0f)
        vehicles += Vehicle(nextEntityId++, VehicleType.SPORTS_CAR, Vec2(1750f, 7800f), 1.57f)
        // Jets on International Airport Runway
        vehicles += Vehicle(nextEntityId++, VehicleType.PLANE, Vec2(7800f, 760f), 0f)
        vehicles += Vehicle(nextEntityId++, VehicleType.PLANE, Vec2(8500f, 760f), 0f)
    }

    private fun spawnCivilians() {
        civilians.clear()
        val colors = intArrayOf(
            Color.rgb(255, 190, 60),
            Color.rgb(90, 220, 255),
            Color.rgb(180, 120, 255),
            Color.rgb(255, 120, 120),
            Color.rgb(110, 240, 150)
        )
        // Vice Beach & Downtown pedestrians
        val spots = listOf(
            Vec2(1050f, 2480f), Vec2(1380f, 2460f), Vec2(1720f, 2500f),
            Vec2(2400f, 2470f), Vec2(1240f, 1920f), Vec2(1500f, 1210f),
            Vec2(880f, 1210f), Vec2(1750f, 1210f)
        )
        for ((i, s) in spots.withIndex()) {
            civilians += CivilianNpc(nextEntityId++, s, Random.nextFloat() * 6.28f, colors[i % colors.size])
        }
    }

    private fun spawnPickups() {
        pickups.clear()
        pickups += Pickup(Vec2(1420f, 2220f), PickupType.RPG_AMMO)
        pickups += Pickup(Vec2(1700f, 1140f), PickupType.ARMOR)
        pickups += Pickup(Vec2(540f, 1880f), PickupType.HEALTH)
        pickups += Pickup(Vec2(2880f, 640f), PickupType.HEALTH)
        pickups += Pickup(Vec2(2420f, 1340f), PickupType.CASH)
        pickups += Pickup(Vec2(3200f, 2260f), PickupType.CASH)
    }

    fun setupMission(id: MissionId) {
        mission.currentMission = id
        mission.stage = 0
        mission.vaultProgress = 0f
        when (id) {
            MissionId.VICE_BEACH_PATROL -> {
                mission.title = "Mission 1: Vice Beach Patrol"
                mission.objectiveText = "Explore Vice Beach/River or hijack a car & drive to Vice Bank"
                mission.targetPos = Vec2(map.bankVaultZone.centerX, map.bankVaultZone.centerY)
            }
            MissionId.BANK_HEIST -> {
                mission.title = "Mission 2: Vice Bank Heist"
                mission.objectiveText = "Stand in the Vault Zone to crack the safe!"
                mission.targetPos = Vec2(map.bankVaultZone.centerX, map.bankVaultZone.centerY)
            }
            MissionId.SKYFALL_ESCAPE -> {
                mission.title = "Mission 3: Skyfall Escape"
                mission.objectiveText = "Head to the Airport & steal the Helicopter or Plane!"
                mission.targetPos = map.helipadCenter.copy()
            }
            MissionId.FREE_ROAM -> {
                mission.title = "Vice City Free Roam"
                mission.objectiveText = "Cause chaos, fly jets, or survive a 5-Star Police Chase!"
                mission.targetPos = null
            }
        }
    }

    fun update(dt: Float) {
        val clampedDt = min(dt, 0.05f)
        if (spawnGraceTimer > 0f) spawnGraceTimer = max(0f, spawnGraceTimer - clampedDt)
        // Compute camera-relative movement vector each frame for smooth multi-touch
        val forward = -rawStick.y
        val right = rawStick.x
        val cosA = cos(cameraYaw)
        val sinA = sin(cameraYaw)
        moveInput.x = cosA * forward - sinA * right
        moveInput.y = sinA * forward + cosA * right

        if (gameOver) {
            gameOverTimer -= clampedDt
            if (gameOverTimer <= 0f) respawnPlayer()
            updateParticles(clampedDt)
            return
        }

        updatePlayer(clampedDt)
        updateVehicles(clampedDt)
        updateCivilians(clampedDt)
        updateProjectiles(clampedDt)
        updatePoliceAI(clampedDt)
        updatePickups()
        updateMission(clampedDt)
        updateParticles(clampedDt)
        updateCamera(clampedDt)
    }

    private fun updatePlayer(dt: Float) {
        if (player.fireTimer > 0f) player.fireTimer -= dt
        if (player.punchTimer > 0f) player.punchTimer -= dt

        // Wanted cooldown & Escape when driving far from all police
        if (player.wantedStars > 0) {
            var minPoliceDist = Float.MAX_VALUE
            for (v in vehicles) {
                if (!v.destroyed && v.isPoliceOwned) {
                    minPoliceDist = min(minPoliceDist, v.pos.distTo(player.pos))
                }
            }
            for (cop in policeNpcs) {
                if (!cop.dead) {
                    minPoliceDist = min(minPoliceDist, cop.pos.distTo(player.pos))
                }
            }
            val escapedFar = minPoliceDist > 1250f
            player.wantedTimer -= dt * (if (escapedFar) 4.0f else 0.7f)
            if (player.wantedTimer <= 0f) {
                if (escapedFar) {
                    // Successfully escaped the police chase!
                    player.wantedStars = 0
                    vehicles.removeAll { it.isPoliceOwned && it.pos.distTo(player.pos) > 1100f }
                    policeNpcs.removeAll { it.pos.distTo(player.pos) > 1100f }
                } else {
                    player.wantedStars = max(0, player.wantedStars - 1)
                    player.wantedTimer = 14f
                }
            }
        }

        val v = player.vehicle
        if (v != null) {
            // Player is driving/flying a vehicle
            if (v.destroyed) {
                player.vehicle = null
                damagePlayer(35f)
                return
            }
            player.pos.copyFrom(v.pos)
            player.angle = v.angle
            player.isSwimming = false

            // Vehicle-specific controls:
            // Helicopter / Plane -> UP / DOWN altitude + stick steer/thrust
            // Car / Bike / Boat -> GAS / BRAKE + stick steer
            if (v.type.isFlying) {
                if (isAscendPressed) {
                    v.altitude = min(1.5f, v.altitude + dt * 0.75f)
                } else if (isDescendPressed) {
                    v.altitude = max(0f, v.altitude - dt * 0.75f)
                } else if (!v.type.isPlane && abs(rawStick.y) > 0.1f) {
                    v.altitude = MathUtil.lerp(v.altitude, 1f, dt * 1.4f)
                }

                if (abs(rawStick.x) > 0.1f) {
                    v.angle = MathUtil.normalizeAngle(v.angle + rawStick.x * v.type.turnRate * dt)
                }
                val forwardThrust = when {
                    isGasPressed -> 1f
                    isBrakePressed -> -0.5f
                    else -> -rawStick.y
                }
                if (abs(forwardThrust) > 0.1f) {
                    v.speed = MathUtil.clamp(
                        v.speed + v.type.accel * forwardThrust * dt,
                        if (v.type.isPlane) 0f else -160f,
                        v.type.maxSpeed
                    )
                } else {
                    v.speed = MathUtil.lerp(v.speed, 0f, dt * (if (v.type.isPlane) 0.7f else 2.6f))
                }
                if (v.type.isPlane && !isAscendPressed && !isDescendPressed) {
                    val targetAlt = if (v.speed > 210f) 1f else 0f
                    v.altitude = MathUtil.lerp(v.altitude, targetAlt, dt * 1.4f)
                }
            } else {
                // Car, Bike, or Boat: Gas / Brake buttons + Joystick steering
                val throttle = when {
                    isGasPressed -> 1f
                    isBrakePressed -> -1f
                    else -> -rawStick.y * 0.65f
                }
                if (abs(throttle) > 0.08f) {
                    v.speed = MathUtil.clamp(
                        v.speed + v.type.accel * throttle * dt,
                        -v.type.maxSpeed * 0.45f,
                        v.type.maxSpeed
                    )
                } else {
                    v.speed = MathUtil.lerp(v.speed, 0f, dt * 2.4f)
                }
                if (abs(rawStick.x) > 0.1f) {
                    val steerDir = if (v.speed >= -5f) 1f else -1f
                    val speedFactor = 0.35f + 0.65f * (abs(v.speed) / v.type.maxSpeed)
                    v.angle = MathUtil.normalizeAngle(v.angle + rawStick.x * v.type.turnRate * steerDir * speedFactor * dt)
                }
            }

            // Firing from vehicle (Heli / Plane / Drive-by)
            if (isFiring && player.fireTimer <= 0f) {
                val dir = if (aimInput.length() > 0.2f) aimInput.normalized() else Vec2.fromAngle(v.angle)
                fireWeapon(dir)
            }
            return
        }

        // On-foot movement
        val inWater = map.isWater(player.pos.x, player.pos.y)
        player.isSwimming = inWater
        val baseSpeed = if (inWater) 140f else 235f
        val moveSpeed = if (isSprinting) baseSpeed * 1.55f else baseSpeed

        if (moveInput.length() > 0.08f) {
            val dir = moveInput.normalized()
            player.pos.x += dir.x * moveSpeed * dt
            player.pos.y += dir.y * moveSpeed * dt
            if (aimInput.length() <= 0.15f) {
                player.angle = atan2(dir.y, dir.x)
            }
            if (inWater) {
                player.swimAnimPhase += dt * 8f
                rippleTimer -= dt
                if (rippleTimer <= 0f) {
                    rippleTimer = 0.22f
                    particles += Particle(
                        pos = player.pos.copy(),
                        vel = Vec2(0f, 0f),
                        color = Color.argb(140, 200, 240, 255),
                        size = 12f,
                        life = 0.6f,
                        maxLife = 0.6f,
                        isRing = true
                    )
                }
            }
        }

        if (aimInput.length() > 0.15f) {
            player.angle = atan2(aimInput.y, aimInput.x)
        }

        if (isFiring && !inWater && player.fireTimer <= 0f) {
            if (moveInput.length() <= 0.08f) {
                player.angle = cameraYaw
            }
            val aimDir = if (aimInput.length() > 0.15f) aimInput.normalized() else Vec2.fromAngle(player.angle)
            fireWeapon(aimDir)
        }

        constrainToWorldAndBuildings(player.pos, player.radius)
    }

    fun fireWeapon(dir: Vec2) {
        val w = player.weapon
        player.fireTimer = w.cooldown
        audio.playGunshot(w.isRocket)
        val baseAngle = atan2(dir.y, dir.x)
        val spawnPos = player.pos + Vec2.fromAngle(baseAngle, 26f)

        repeat(w.pellets) {
            val spread = (Random.nextFloat() - 0.5f) * 2f * w.spreadRad
            val ang = baseAngle + spread
            val vel = Vec2.fromAngle(ang, w.speed)
            projectiles += Projectile(
                pos = spawnPos.copy(),
                vel = vel,
                damage = w.damage * playerDamageMult,
                explosionRadius = w.explosionRadius,
                fromPlayer = true,
                isRocket = w.isRocket
            )
        }

        // Muzzle flash particle
        particles += Particle(
            pos = spawnPos,
            vel = Vec2.fromAngle(baseAngle, 60f),
            color = Color.rgb(255, 220, 90),
            size = if (w.isRocket) 16f else 10f,
            life = 0.12f,
            maxLife = 0.12f
        )

        if (player.wantedStars == 0 && w == WeaponType.RPG) {
            addWanted(1)
        }
    }

    fun toggleEnterExitVehicle() {
        val current = player.vehicle
        if (current != null) {
            // Exit vehicle
            val exitOffset = Vec2.fromAngle(current.angle + 1.57f, 52f)
            player.pos.copyFrom(current.pos + exitOffset)
            player.vehicle = null
            constrainToWorldAndBuildings(player.pos, player.radius)
            return
        }

        // Find nearest undamaged vehicle
        var best: Vehicle? = null
        var bestDist = 115f
        for (v in vehicles) {
            if (v.destroyed) continue
            val d = player.pos.distTo(v.pos)
            if (d < bestDist) {
                bestDist = d
                best = v
            }
        }
        if (best != null) {
            player.vehicle = best
            player.isSwimming = false
            if (best.isTraffic) {
                // Pull NPC driver out of the car and make them hostile to fight back!
                best.isTraffic = false
                val ejectPos = best.pos + Vec2.fromAngle(best.angle - 1.57f, 48f)
                civilians += CivilianNpc(
                    id = nextEntityId++,
                    pos = ejectPos,
                    angle = ejectPos.angleTo(player.pos),
                    shirtColor = Color.rgb(225, 110, 80),
                    isHostile = true
                )
                addWanted(1)
            }
            if (best.isPoliceOwned) {
                best.isPoliceOwned = false
                addWanted(1)
            }
        }
    }

    fun punchMelee() {
        if (player.vehicle != null || player.punchTimer > 0f) return
        player.punchTimer = 0.35f
        audio.playGunshot(false)
        val reachPos = player.pos + Vec2.fromAngle(player.angle, 34f)

        // Hit nearby civilians (they fight back!)
        for (npc in civilians) {
            if (npc.dead) continue
            if (reachPos.distTo(npc.pos) < 42f) {
                npc.hp -= 28f
                npc.isHostile = true
                npc.pos.x += cos(player.angle) * 18f
                npc.pos.y += sin(player.angle) * 18f
                if (npc.hp <= 0f) {
                    npc.dead = true
                    pickups += Pickup(npc.pos.copy(), PickupType.CASH)
                    addWanted(1)
                }
            }
        }
        // Hit nearby police
        for (cop in policeNpcs) {
            if (cop.dead) continue
            if (reachPos.distTo(cop.pos) < 42f) {
                cop.hp -= 25f
                if (cop.hp <= 0f) {
                    cop.dead = true
                    pickups += Pickup(cop.pos.copy(), PickupType.CASH)
                }
                addWanted(1)
            }
        }
        // Hit destructible props
        for (prop in map.props) {
            if (!prop.destroyed && reachPos.distTo(prop.pos) < prop.type.radius + 26f) {
                damageProp(prop, 35f)
            }
        }
    }

    fun cycleWeapon() {
        val all = WeaponType.entries
        val nextIdx = (all.indexOf(player.weapon) + 1) % all.size
        player.weapon = all[nextIdx]
    }

    private fun updateVehicles(dt: Float) {
        val iter = vehicles.iterator()
        while (iter.hasNext()) {
            val v = iter.next()
            if (v.destroyed) continue

            if (v.type.isFlying && (player.vehicle == v || v.isPoliceOwned)) {
                v.rotorAngle += dt * 22f
            }

            // AI Traffic cruise & wrap around roads
            if (v.isTraffic && player.vehicle != v && !v.isPoliceOwned) {
                v.speed = 165f
                if (v.pos.x < 160f || v.pos.x > WorldMap.WIDTH - 160f ||
                    v.pos.y < 160f || v.pos.y > WorldMap.BEACH_TOP_Y - 120f
                ) {
                    v.angle = MathUtil.normalizeAngle(v.angle + 3.14159f)
                }
            }

            // Apply velocity
            val vx = cos(v.angle) * v.speed
            val vy = sin(v.angle) * v.speed
            v.pos.x += vx * dt
            v.pos.y += vy * dt

            // Boat vs Ground Car water physics
            val inWater = map.isWater(v.pos.x, v.pos.y)
            if (v.type.isBoat) {
                if (!inWater) {
                    // Boats slow down on dry sand/land
                    v.speed *= (1f - 4.5f * dt)
                } else if (abs(v.speed) > 55f && Random.nextFloat() < 0.45f) {
                    particles += Particle(
                        pos = v.pos.copy(),
                        vel = Vec2(0f, 0f),
                        color = Color.argb(150, 210, 245, 255),
                        size = 14f,
                        life = 0.45f,
                        maxLife = 0.45f,
                        isRing = true
                    )
                }
            } else if (!v.type.isFlying && inWater) {
                v.speed *= (1f - 3.5f * dt)
                if (abs(v.speed) > 40f) {
                    particles += Particle(
                        pos = v.pos.copy(),
                        vel = Vec2(0f, 0f),
                        color = Color.argb(130, 190, 235, 255),
                        size = 16f,
                        life = 0.45f,
                        maxLife = 0.45f,
                        isRing = true
                    )
                }
            }

            // Keep in world bounds
            v.pos.x = MathUtil.clamp(v.pos.x, 40f, WorldMap.WIDTH - 40f)
            v.pos.y = MathUtil.clamp(v.pos.y, 40f, WorldMap.HEIGHT - 40f)

            // Ground vehicles collide with buildings, other vehicles, and destructible props
            if (v.altitude < 0.35f) {
                for (b in map.buildings) {
                    if (b.rect.pushOutCircle(v.pos, v.radius)) {
                        val impact = abs(v.speed)
                        if (impact > 95f) {
                            val dmg = (impact - 70f) * 0.18f
                            damageVehicle(v, dmg)
                            if (player.vehicle == v) damagePlayer(dmg * 0.28f)
                        }
                        v.speed *= -0.3f
                    }
                }
                // Vehicle-to-vehicle solid collision
                for (v2 in vehicles) {
                    if (v2 === v || v2.destroyed || v2.altitude >= 0.35f) continue
                    val dist = v.pos.distTo(v2.pos)
                    val minDist = v.radius + v2.radius
                    if (dist < minDist && dist > 0.01f) {
                        val overlap = (minDist - dist) * 0.5f
                        val nx = (v.pos.x - v2.pos.x) / dist
                        val ny = (v.pos.y - v2.pos.y) / dist
                        v.pos.x += nx * overlap
                        v.pos.y += ny * overlap
                        v2.pos.x -= nx * overlap
                        v2.pos.y -= ny * overlap
                        val relSpeed = abs(v.speed) + abs(v2.speed)
                        if (spawnGraceTimer <= 0f && player.vehicle == v && relSpeed > 130f) {
                            val dmg = relSpeed * 0.14f
                            damageVehicle(v, dmg)
                            damageVehicle(v2, dmg)
                            damagePlayer(dmg * 0.25f)
                        }
                        v.speed *= 0.45f
                        v2.speed *= 0.45f
                    }
                }
                // Solid collision with props (only player-driven vehicles smash props; AI traffic brakes cleanly)
                for (p in map.props) {
                    if (p.destroyed) continue
                    val dist = v.pos.distTo(p.pos)
                    val minDist = v.radius + p.type.radius
                    if (dist < minDist && dist > 0.01f) {
                        if (player.vehicle == v && abs(v.speed) > 95f) {
                            damageProp(p, 100f)
                            damageVehicle(v, 10f)
                            v.speed *= 0.78f
                        } else {
                            val overlap = minDist - dist
                            v.pos.x += ((v.pos.x - p.pos.x) / dist) * overlap
                            v.pos.y += ((v.pos.y - p.pos.y) / dist) * overlap
                            v.speed *= -0.25f
                        }
                    }
                }
                // Vehicle hitting civilians & police on foot
                if (abs(v.speed) > 70f) {
                    val hitDmg = abs(v.speed) * 0.22f
                    for (npc in civilians) {
                        if (!npc.dead && v.pos.distTo(npc.pos) < v.radius + npc.radius) {
                            npc.hp -= hitDmg
                            npc.isHostile = true
                            npc.pos.x += cos(v.angle) * 28f
                            npc.pos.y += sin(v.angle) * 28f
                            if (npc.hp <= 0f) {
                                npc.dead = true
                                pickups += Pickup(npc.pos.copy(), PickupType.CASH)
                                addWanted(1)
                            }
                        }
                    }
                    for (cop in policeNpcs) {
                        if (!cop.dead && v.pos.distTo(cop.pos) < v.radius + cop.radius) {
                            cop.hp -= hitDmg
                            cop.pos.x += cos(v.angle) * 28f
                            cop.pos.y += sin(v.angle) * 28f
                            if (cop.hp <= 0f) {
                                cop.dead = true
                                player.cash += 150
                                pickups += Pickup(cop.pos.copy(), PickupType.CASH)
                                addWanted(1)
                            }
                        }
                    }
                }
            }

            // Burning smoke
            if (v.hp < v.type.maxHp * 0.4f && Random.nextFloat() < 0.35f) {
                particles += Particle(
                    pos = v.pos.copy(),
                    vel = Vec2((Random.nextFloat() - 0.5f) * 30f, -40f),
                    color = Color.argb(160, 60, 60, 65),
                    size = 14f,
                    life = 0.7f,
                    maxLife = 0.7f
                )
            }
        }
    }

    private fun updateProjectiles(dt: Float) {
        val iter = projectiles.iterator()
        while (iter.hasNext()) {
            val pr = iter.next()
            pr.life -= dt
            if (pr.life <= 0f) {
                if (pr.isRocket) triggerExplosion(pr.pos, pr.explosionRadius, pr.damage)
                iter.remove()
                continue
            }

            pr.pos.x += pr.vel.x * dt
            pr.pos.y += pr.vel.y * dt

            if (pr.isRocket) {
                particles += Particle(
                    pos = pr.pos.copy(),
                    vel = Vec2(0f, 0f),
                    color = Color.argb(150, 220, 220, 220),
                    size = 7f,
                    life = 0.25f,
                    maxLife = 0.25f
                )
            }

            var hit = false
            // Building hit
            for (b in map.buildings) {
                if (b.rect.contains(pr.pos.x, pr.pos.y)) {
                    hit = true
                    break
                }
            }

            // Prop hit
            if (!hit) {
                for (prop in map.props) {
                    if (!prop.destroyed && pr.pos.distTo(prop.pos) < prop.type.radius + 6f) {
                        damageProp(prop, pr.damage)
                        hit = true
                        break
                    }
                }
            }

            // Vehicle hit
            if (!hit) {
                for (v in vehicles) {
                    if (v.destroyed) continue
                    if (pr.fromPlayer && player.vehicle == v) continue
                    if (!pr.fromPlayer && v.isPoliceOwned) continue
                    if (pr.pos.distTo(v.pos) < v.radius) {
                        damageVehicle(v, pr.damage)
                        hit = true
                        break
                    }
                }
            }

            // Civilian NPC hit
            if (!hit && pr.fromPlayer) {
                for (npc in civilians) {
                    if (!npc.dead && pr.pos.distTo(npc.pos) < npc.radius + 7f) {
                        npc.hp -= pr.damage
                        npc.isHostile = true
                        if (npc.hp <= 0f) {
                            npc.dead = true
                            player.cash += 100
                            addWanted(1)
                            pickups += Pickup(npc.pos.copy(), PickupType.CASH)
                            triggerExplosion(npc.pos, 75f, 45f)
                        }
                        hit = true
                        break
                    }
                }
            }

            // Police NPC hit
            if (!hit && pr.fromPlayer) {
                for (cop in policeNpcs) {
                    if (!cop.dead && pr.pos.distTo(cop.pos) < cop.radius + 7f) {
                        cop.hp -= pr.damage
                        if (cop.hp <= 0f) {
                            cop.dead = true
                            player.cash += 150
                            addWanted(1)
                            pickups += Pickup(cop.pos.copy(), PickupType.CASH)
                            triggerExplosion(cop.pos, 85f, 55f)
                        }
                        hit = true
                        break
                    }
                }
            }

            // Player hit
            if (!hit && !pr.fromPlayer && player.vehicle == null) {
                if (pr.pos.distTo(player.pos) < player.radius + 4f) {
                    damagePlayer(pr.damage)
                    hit = true
                }
            }

            if (hit) {
                if (pr.explosionRadius > 0f) {
                    triggerExplosion(pr.pos, pr.explosionRadius, pr.damage)
                } else {
                    // Fiery impact sparks & smoke burst on every hit
                    repeat(5) {
                        val ang = Random.nextFloat() * 6.283f
                        val spd = 30f + Random.nextFloat() * 90f
                        particles += Particle(
                            pos = pr.pos.copy(),
                            vel = Vec2.fromAngle(ang, spd),
                            color = if (it % 2 == 0) Color.rgb(255, 140, 30) else Color.rgb(255, 220, 80),
                            size = 11f,
                            life = 0.28f,
                            maxLife = 0.28f
                        )
                    }
                }
                iter.remove()
            }
        }
    }

    private fun damageProp(prop: DestructibleProp, dmg: Float) {
        if (prop.destroyed) return
        prop.hp -= dmg
        if (prop.hp <= 0f) {
            prop.destroyed = true
            if (prop.type.explosive) {
                triggerExplosion(prop.pos, 155f, 125f)
                addWanted(1)
            } else {
                triggerExplosion(prop.pos, 75f, 40f)
            }
        }
    }

    private fun damageVehicle(v: Vehicle, dmg: Float) {
        if (v.destroyed) return
        v.hp -= dmg
        if (v.hp <= 0f) {
            v.destroyed = true
            triggerExplosion(v.pos, 160f, 130f)
            addWanted(1)
        }
    }

    fun triggerExplosion(center: Vec2, radius: Float, maxDamage: Float) {
        audio.playExplosion()
        cameraShake = max(cameraShake, 18f)
        // Shockwave ring
        particles += Particle(
            pos = center.copy(),
            vel = Vec2(0f, 0f),
            color = Color.rgb(255, 180, 50),
            size = radius * 0.85f,
            life = 0.35f,
            maxLife = 0.35f,
            isRing = true
        )
        // Fireball + smoke particles
        repeat(22) {
            val ang = Random.nextFloat() * 6.283f
            val spd = 40f + Random.nextFloat() * 240f
            val isFire = it % 2 == 0
            particles += Particle(
                pos = center.copy(),
                vel = Vec2.fromAngle(ang, spd),
                color = if (isFire) Color.rgb(255, 110 + Random.nextInt(90), 20) else Color.rgb(70, 70, 75),
                size = if (isFire) 18f else 22f,
                life = if (isFire) 0.45f else 0.85f,
                maxLife = if (isFire) 0.45f else 0.85f
            )
        }

        // Radial damage
        for (p in map.props) {
            if (!p.destroyed && center.distTo(p.pos) < radius) {
                damageProp(p, maxDamage)
            }
        }
        for (v in vehicles) {
            if (!v.destroyed && center.distTo(v.pos) < radius) {
                damageVehicle(v, maxDamage * 0.85f)
            }
        }
        for (cop in policeNpcs) {
            if (!cop.dead && center.distTo(cop.pos) < radius) {
                cop.hp -= maxDamage
                if (cop.hp <= 0f) {
                    cop.dead = true
                    player.cash += 150
                }
            }
        }
        for (npc in civilians) {
            if (!npc.dead && center.distTo(npc.pos) < radius) {
                npc.hp -= maxDamage
                npc.isHostile = true
                if (npc.hp <= 0f) {
                    npc.dead = true
                    pickups += Pickup(npc.pos.copy(), PickupType.CASH)
                }
            }
        }
        if (center.distTo(player.pos) < radius) {
            val falloff = 1f - (center.distTo(player.pos) / radius)
            val mult = if (player.vehicle == null) 0.65f else 0.35f
            damagePlayer(maxDamage * mult * falloff)
        }
    }

    private fun updatePoliceAI(dt: Float) {
        if (policeFireDelayTimer > 0f) {
            policeFireDelayTimer = max(0f, policeFireDelayTimer - dt)
        }
        val canPoliceFire = player.wantedStars > 0 && policeFireDelayTimer <= 0f

        if (player.wantedStars > 0) {
            policeSpawnTimer -= dt
            val activePoliceVehicles = vehicles.count { !it.destroyed && it.isPoliceOwned }
            val desiredUnits = min(4, player.wantedStars)
            if (policeSpawnTimer <= 0f && activePoliceVehicles < desiredUnits) {
                policeSpawnTimer = 4.5f
                spawnPoliceUnit()
            }
        }

        // Update police vehicles: approach from afar, then revolve/circle around character
        for (v in vehicles) {
            if (v.destroyed || !v.isPoliceOwned || player.vehicle == v) continue
            val dist = v.pos.distTo(player.pos)
            val angToPlayer = v.pos.angleTo(player.pos)
            val orbitSign = if (v.id % 2 == 0) 1f else -1f

            if (v.type.isFlying) {
                v.altitude = 1f
                val desiredAng = if (dist < 460f) angToPlayer + orbitSign * 1.25f else angToPlayer
                v.angle = MathUtil.lerpAngle(v.angle, desiredAng, dt * 2.8f)
                v.speed = if (dist > 460f) 195f else 135f
            } else {
                // Cruisers drive smoothly in a wide orbit around the player instead of spinning in place
                val desiredAng = when {
                    dist > 440f -> angToPlayer
                    dist < 260f -> angToPlayer + orbitSign * 1.85f
                    else -> angToPlayer + orbitSign * 1.25f
                }
                v.angle = MathUtil.lerpAngle(v.angle, desiredAng, dt * 3.0f)
                v.speed = if (dist > 440f) 215f else 155f
            }

            // Police stay silent until policeFireDelayTimer expires
            v.fireCooldown -= dt
            if (canPoliceFire && dist < 560f && v.fireCooldown <= 0f) {
                v.fireCooldown = if (v.type.isFlying) 0.65f else 1.05f
                val dir = (player.pos - v.pos).normalized()
                projectiles += Projectile(
                    pos = v.pos + dir * 32f,
                    vel = dir * 820f,
                    damage = 9f,
                    explosionRadius = 0f,
                    fromPlayer = false,
                    isRocket = false
                )
            }
        }

        // Update on-foot police NPCs with wider surrounding ring
        for (cop in policeNpcs) {
            if (cop.dead) continue
            val dist = cop.pos.distTo(player.pos)
            cop.angle = cop.pos.angleTo(player.pos)
            if (dist > 280f && dist < 950f) {
                val dir = (player.pos - cop.pos).normalized()
                cop.pos.x += dir.x * 85f * dt
                cop.pos.y += dir.y * 85f * dt
                constrainToWorldAndBuildings(cop.pos, cop.radius)
            }
            cop.fireCooldown -= dt
            if (canPoliceFire && dist < 460f && cop.fireCooldown <= 0f) {
                cop.fireCooldown = 1.1f
                val dir = (player.pos - cop.pos).normalized()
                projectiles += Projectile(
                    pos = cop.pos + dir * 20f,
                    vel = dir * 780f,
                    damage = 8f,
                    explosionRadius = 0f,
                    fromPlayer = false,
                    isRocket = false
                )
            }
        }
    }

    private fun spawnPoliceUnit() {
        val ang = Random.nextFloat() * 6.283f
        val spawnPos = Vec2(
            MathUtil.clamp(player.pos.x + cos(ang) * 1050f, 120f, WorldMap.WIDTH - 120f),
            MathUtil.clamp(player.pos.y + sin(ang) * 1050f, 120f, WorldMap.HEIGHT - 120f)
        )
        val useHeli = player.wantedStars >= 3 && Random.nextFloat() < 0.4f
        val type = if (useHeli) VehicleType.HELICOPTER else VehicleType.POLICE_CRUISER
        vehicles += Vehicle(
            id = nextEntityId++,
            type = type,
            pos = spawnPos,
            angle = spawnPos.angleTo(player.pos),
            isPoliceOwned = true
        )
        if (!useHeli) {
            policeNpcs += PoliceNpc(nextEntityId++, spawnPos + Vec2(35f, 0f))
        }
    }

    private fun updateCivilians(dt: Float) {
        for (npc in civilians) {
            if (npc.dead) continue
            if (npc.punchTimer > 0f) npc.punchTimer -= dt
            if (npc.punchCooldown > 0f) npc.punchCooldown -= dt

            if (npc.isHostile && player.vehicle == null) {
                val dist = npc.pos.distTo(player.pos)
                npc.angle = npc.pos.angleTo(player.pos)
                if (dist > 34f && dist < 600f) {
                    val dir = (player.pos - npc.pos).normalized()
                    npc.pos.x += dir.x * 135f * dt
                    npc.pos.y += dir.y * 135f * dt
                } else if (dist <= 40f && npc.punchCooldown <= 0f) {
                    npc.punchTimer = 0.35f
                    npc.punchCooldown = 1.0f
                    damagePlayer(6f)
                }
            } else {
                npc.walkTimer -= dt
                if (npc.walkTimer <= 0f) {
                    npc.walkTimer = 2.0f + Random.nextFloat() * 3.0f
                    npc.angle = MathUtil.normalizeAngle(npc.angle + (Random.nextFloat() - 0.5f) * 2.4f)
                }
                npc.pos.x += cos(npc.angle) * 48f * dt
                npc.pos.y += sin(npc.angle) * 48f * dt
            }
            constrainToWorldAndBuildings(npc.pos, npc.radius)
            if (map.isWater(npc.pos.x, npc.pos.y)) {
                npc.angle = MathUtil.normalizeAngle(npc.angle + 3.14159f)
                npc.pos.x += cos(npc.angle) * 60f * dt
                npc.pos.y += sin(npc.angle) * 60f * dt
            }
        }
    }

    fun buyArmor(): Boolean {
        if (player.cash < 250) return false
        player.cash -= 250
        player.armor = playerMaxArmor
        player.hp = player.maxHp
        audio.playCashPickup()
        return true
    }

    fun buyDamageUpgrade(): Boolean {
        if (player.cash < 1000) return false
        player.cash -= 1000
        playerDamageMult += 0.25f
        audio.playCashPickup()
        return true
    }

    fun spawnGarageVehicle(type: VehicleType): Boolean {
        val cost = if (type == VehicleType.HELICOPTER) 1200 else 500
        if (player.cash < cost) return false
        player.cash -= cost
        val spawnPos = player.pos + Vec2.fromAngle(player.angle, 95f)
        vehicles += Vehicle(nextEntityId++, type, spawnPos, player.angle)
        audio.playCashPickup()
        return true
    }

    private fun updatePickups() {
        for (p in pickups) {
            if (p.collected) continue
            if (player.pos.distTo(p.pos) < 36f) {
                p.collected = true
                when (p.type) {
                    PickupType.HEALTH -> player.hp = min(player.maxHp, player.hp + 50f)
                    PickupType.ARMOR -> player.armor = min(playerMaxArmor, player.armor + 50f)
                    PickupType.CASH -> {
                        player.cash += 1000
                        audio.playCashPickup()
                    }
                    PickupType.RPG_AMMO -> player.weapon = WeaponType.RPG
                }
            }
        }
    }

    private fun updateMission(dt: Float) {
        when (mission.currentMission) {
            MissionId.VICE_BEACH_PATROL -> {
                if (map.bankVaultZone.contains(player.pos.x, player.pos.y) ||
                    player.pos.distTo(Vec2(map.bankVaultZone.centerX, map.bankVaultZone.centerY)) < 140f
                ) {
                    mission.completedMissions++
                    player.cash += 2500
                    setupMission(MissionId.BANK_HEIST)
                }
            }
            MissionId.BANK_HEIST -> {
                if (mission.stage == 0) {
                    if (map.bankVaultZone.contains(player.pos.x, player.pos.y)) {
                        mission.vaultProgress = min(100f, mission.vaultProgress + dt * 28f)
                        mission.objectiveText = "Cracking Vault: ${mission.vaultProgress.toInt()}% — Hold off VCPD!"
                        if (player.wantedStars < 3) addWanted(3)
                        if (mission.vaultProgress >= 100f) {
                            mission.stage = 1
                            addWanted(4)
                            mission.objectiveText = "Escape with the loot to your Safehouse!"
                            mission.targetPos = Vec2(map.safehouseZone.centerX, map.safehouseZone.centerY)
                        }
                    } else {
                        mission.objectiveText = "Enter the Vice Bank Vault Zone (${mission.vaultProgress.toInt()}%)"
                    }
                } else if (mission.stage == 1) {
                    if (map.safehouseZone.contains(player.pos.x, player.pos.y) ||
                        player.pos.distTo(Vec2(map.safehouseZone.centerX, map.safehouseZone.centerY)) < 120f
                    ) {
                        mission.completedMissions++
                        player.cash += 25000
                        player.wantedStars = 0
                        setupMission(MissionId.SKYFALL_ESCAPE)
                    }
                }
            }
            MissionId.SKYFALL_ESCAPE -> {
                val v = player.vehicle
                if (v != null && v.type.isFlying && v.altitude > 0.7f) {
                    mission.completedMissions++
                    player.cash += 15000
                    setupMission(MissionId.FREE_ROAM)
                }
            }
            MissionId.FREE_ROAM -> Unit
        }
    }

    private fun updateParticles(dt: Float) {
        val iter = particles.iterator()
        while (iter.hasNext()) {
            val pt = iter.next()
            pt.life -= dt
            if (pt.life <= 0f) {
                iter.remove()
                continue
            }
            pt.pos.x += pt.vel.x * dt
            pt.pos.y += pt.vel.y * dt
            if (pt.isRing) {
                pt.size += 85f * dt
            }
        }
    }

    private fun updateCamera(dt: Float) {
        val targetNight = if (isNightMode) 1f else 0f
        nightFactor = MathUtil.lerp(nightFactor, targetNight, dt * 3.0f)
        cameraPos.x = MathUtil.lerp(cameraPos.x, player.pos.x, dt * 8f)
        cameraPos.y = MathUtil.lerp(cameraPos.y, player.pos.y, dt * 8f)
        if (manualCameraHoldTimer > 0f) {
            manualCameraHoldTimer = max(0f, manualCameraHoldTimer - dt)
        }
        // Auto-follow behind vehicle while driving unless user manually dragged camera
        val v = player.vehicle
        if (v != null && manualCameraHoldTimer <= 0f && abs(v.speed) > 25f) {
            cameraYaw = MathUtil.lerpAngle(cameraYaw, v.angle, dt * 3.2f)
        }
        if (cameraShake > 0f) {
            cameraShake = max(0f, cameraShake - dt * 42f)
        }
    }

    private fun constrainToWorldAndBuildings(pos: Vec2, r: Float) {
        pos.x = MathUtil.clamp(pos.x, r, WorldMap.WIDTH - r)
        pos.y = MathUtil.clamp(pos.y, r, WorldMap.HEIGHT - r)
        for (b in map.buildings) {
            b.rect.pushOutCircle(pos, r)
        }
    }

    fun addWanted(stars: Int) {
        if (player.wantedStars == 0 && stars > 0) {
            policeFireDelayTimer = 4.5f
        }
        player.wantedStars = min(5, max(player.wantedStars, stars))
        player.wantedTimer = 18f
    }

    private fun damagePlayer(dmg: Float) {
        var rem = dmg
        if (player.armor > 0f) {
            val absorbed = min(player.armor, rem * 0.65f)
            player.armor -= absorbed
            rem -= absorbed
        }
        player.hp -= rem
        if (player.hp <= 0f) {
            player.hp = 0f
            gameOver = true
            gameOverTimer = 2.5f
        }
    }

    private fun respawnPlayer() {
        gameOver = false
        player.hp = player.maxHp
        player.armor = 50f
        player.wantedStars = 0
        player.vehicle = null
        player.pos.copyFrom(map.playerSpawn)
        player.cash = max(0, player.cash - 250)
    }
}
