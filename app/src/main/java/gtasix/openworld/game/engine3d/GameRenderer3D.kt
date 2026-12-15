package gtasix.openworld.game.engine3d

import android.content.Context
import android.graphics.Color
import android.opengl.GLES20
import android.opengl.GLSurfaceView
import android.opengl.Matrix
import gtasix.openworld.game.engine.BuildingStyle
import gtasix.openworld.game.engine.GameWorld
import gtasix.openworld.game.engine.MathUtil
import gtasix.openworld.game.engine.PickupType
import gtasix.openworld.game.engine.PropType
import gtasix.openworld.game.engine.Vehicle
import gtasix.openworld.game.engine.VehicleType
import gtasix.openworld.game.engine.WorldMap
import javax.microedition.khronos.egl.EGLConfig
import javax.microedition.khronos.opengles.GL10
import kotlin.math.cos
import kotlin.math.sin
import kotlin.random.Random

class GameRenderer3D(private val context: Context, private val world: GameWorld) : GLSurfaceView.Renderer {

    private lateinit var shader: ShaderProgram
    private lateinit var textures: TextureAtlas
    private lateinit var boxMesh: Mesh3D
    private lateinit var cylinderMesh: Mesh3D
    private lateinit var sphereMesh: Mesh3D
    private lateinit var coneMesh: Mesh3D
    private lateinit var humanTorsoMesh: Mesh3D
    private lateinit var humanHeadMesh: Mesh3D
    private lateinit var humanArmMesh: Mesh3D
    private lateinit var humanLegMesh: Mesh3D
    private lateinit var sportsCarMesh: Mesh3D
    private lateinit var supercarBodyMesh: Mesh3D
    private lateinit var supercarCabinMesh: Mesh3D
    private var jacksonGlb: GlbModel? = null
    private lateinit var buildingBoxMesh: Mesh3D
    private lateinit var groundTileMesh: Mesh3D
    private lateinit var unitQuadMesh: Mesh3D

    private val projMatrix = FloatArray(16)
    private val viewMatrix = FloatArray(16)
    private val modelMatrix = FloatArray(16)
    private val mvpMatrix = FloatArray(16)
    private val vpMatrix = FloatArray(16)
    private val pointLightPos = FloatArray(8 * 3)
    private val pointLightCol = FloatArray(8 * 3)

    private var cameraYaw = 0f
    private var animTime = 0f
    private var lastFrameNs = 0L
    private var hudAccum = 0f
    var onFrameHudTick: (() -> Unit)? = null

    override fun onSurfaceCreated(gl: GL10?, config: EGLConfig?) {
        // Vice City neon twilight sky matching Play Console screenshots
        GLES20.glClearColor(0.08f, 0.13f, 0.24f, 1.0f)
        GLES20.glEnable(GLES20.GL_DEPTH_TEST)
        GLES20.glEnable(GLES20.GL_BLEND)
        GLES20.glBlendFunc(GLES20.GL_SRC_ALPHA, GLES20.GL_ONE_MINUS_SRC_ALPHA)

        shader = ShaderProgram()
        textures = TextureAtlas(context)
        boxMesh = Mesh3D.createUnitBox(1f)
        cylinderMesh = Mesh3D.createCylinder(14)
        sphereMesh = Mesh3D.createSphere(8, 12)
        coneMesh = Mesh3D.createCone(14)
        humanTorsoMesh = ObjLoader.loadFromAssets(context, "models/human_torso.obj")
        humanHeadMesh = ObjLoader.loadFromAssets(context, "models/human_head.obj")
        humanArmMesh = ObjLoader.loadFromAssets(context, "models/human_arm.obj")
        humanLegMesh = ObjLoader.loadFromAssets(context, "models/human_leg.obj")
        sportsCarMesh = ObjLoader.loadFromAssets(context, "models/sports_car.obj")
        supercarBodyMesh = ObjLoader.loadFromAssets(context, "models/supercar_body.obj")
        supercarCabinMesh = ObjLoader.loadFromAssets(context, "models/supercar_cabin.obj")
        jacksonGlb = try {
            GlbLoader.loadFromAssets(context, "models/Jackson.glb")
        } catch (_: Throwable) {
            null
        }
        buildingBoxMesh = Mesh3D.createUnitBox(3f)
        groundTileMesh = Mesh3D.createGroundQuad(64f, 64f)
        unitQuadMesh = Mesh3D.createGroundQuad(1f, 1f)
        cameraYaw = world.player.angle
    }

    override fun onSurfaceChanged(gl: GL10?, width: Int, height: Int) {
        GLES20.glViewport(0, 0, width, height)
        val aspect = width.toFloat() / height.coerceAtLeast(1).toFloat()
        Matrix.perspectiveM(projMatrix, 0, 58f, aspect, 4f, 5200f)
    }

    override fun onDrawFrame(gl: GL10?) {
        val nowNs = System.nanoTime()
        val dt = if (lastFrameNs == 0L) 0.016f else ((nowNs - lastFrameNs) / 1_000_000_000f).coerceIn(0.001f, 0.05f)
        lastFrameNs = nowNs
        animTime += dt

        val nf = world.nightFactor
        val skyR = MathUtil.lerp(0.624f, 0.08f, nf)
        val skyG = MathUtil.lerp(0.773f, 0.13f, nf)
        val skyB = MathUtil.lerp(0.910f, 0.24f, nf)
        GLES20.glClearColor(skyR, skyG, skyB, 1.0f)
        GLES20.glClear(GLES20.GL_COLOR_BUFFER_BIT or GLES20.GL_DEPTH_BUFFER_BIT)

        shader.use()
        GLES20.glUniform3f(shader.uLightDirLoc, 0.45f, 0.85f, -0.35f)
        GLES20.glUniform3f(shader.uFogColorLoc, skyR, skyG, skyB)
        GLES20.glUniform1f(shader.uFogDensityLoc, MathUtil.lerp(0.00014f, 0.00022f, nf))
        GLES20.glUniform1f(shader.uNightFactorLoc, nf)
        GLES20.glUniform1f(shader.uEmissiveLoc, 0f)

        synchronized(world) {
            world.update(dt)
            setupThirdPersonCamera()
            Matrix.multiplyMM(vpMatrix, 0, projMatrix, 0, viewMatrix, 0)
            uploadDynamicLights()

            drawWorldTerrain()
            drawRoadsAndBridges()
            drawMissionZones()
            drawBuildings3D()
            drawProps3D()
            drawPickups3D()
            drawVehicles3D()
            drawCivilians3D()
            drawPoliceNpcs3D()
            drawPlayer3D()
            drawProjectilesAndParticles3D()
        }

        hudAccum += dt
        if (hudAccum >= 0.1f) {
            hudAccum = 0f
            onFrameHudTick?.invoke()
        }
    }

    private fun setupThirdPersonCamera() {
        val p = world.player
        val v = p.vehicle
        val yaw = world.cameraYaw
        val pitch = world.cameraPitch

        val camDist: Float
        val targetY: Float
        val lookAhead: Float

        when {
            v != null && v.type.isFlying -> {
                val flyY = 12f + v.altitude * 150f
                camDist = 280f
                targetY = flyY + 18f
                lookAhead = 90f
            }
            v != null -> {
                camDist = 210f
                targetY = 18f
                lookAhead = 55f
            }
            world.isAiming -> {
                camDist = 82f
                targetY = 25f
                lookAhead = 75f
            }
            else -> {
                camDist = 114f
                targetY = 23f
                lookAhead = 58f
            }
        }

        var horizDist = camDist * cos(pitch)
        var camHeight = targetY + camDist * sin(pitch)

        // SpringArm building collision: pull camera forward if any building blocks view of player
        val dirX = -cos(yaw)
        val dirZ = -sin(yaw)
        val steps = 12
        for (i in 1..steps) {
            val t = i.toFloat() / steps
            val testDist = horizDist * t
            val tx = p.pos.x + dirX * testDist
            val tz = p.pos.y + dirZ * testDist
            val blocked = world.map.buildings.any { it.rect.contains(tx, tz) }
            if (blocked) {
                val safeDist = (testDist - 18f).coerceAtLeast(38f)
                val ratio = safeDist / horizDist.coerceAtLeast(1f)
                horizDist = safeDist
                camHeight = targetY + (camDist * sin(pitch)) * ratio.coerceAtLeast(0.45f)
                break
            }
        }

        val shakeX = if (world.cameraShake > 0f) (Random.nextFloat() - 0.5f) * world.cameraShake else 0f
        val shakeY = if (world.cameraShake > 0f) (Random.nextFloat() - 0.5f) * world.cameraShake * 0.6f else 0f

        val eyeX = p.pos.x + dirX * horizDist + shakeX
        val eyeZ = p.pos.y + dirZ * horizDist + shakeY
        val lookX = p.pos.x + cos(yaw) * lookAhead
        val lookZ = p.pos.y + sin(yaw) * lookAhead

        GLES20.glUniform3f(shader.uCameraPosLoc, eyeX, camHeight, eyeZ)

        Matrix.setLookAtM(
            viewMatrix, 0,
            eyeX, camHeight, eyeZ,
            lookX, targetY, lookZ,
            0f, 1f, 0f
        )
    }

    private fun uploadDynamicLights() {
        var count = 0
        fun addLight(lx: Float, ly: Float, lz: Float, r: Float, g: Float, b: Float) {
            if (count >= 8) return
            val i3 = count * 3
            pointLightPos[i3] = lx; pointLightPos[i3 + 1] = ly; pointLightPos[i3 + 2] = lz
            pointLightCol[i3] = r; pointLightCol[i3 + 1] = g; pointLightCol[i3 + 2] = b
            count++
        }

        // 1. Police Cruiser red/blue sirens near player
        val flashRed = ((animTime * 10f).toInt() % 2 == 0)
        for (v in world.vehicles) {
            if (!v.destroyed && v.type == VehicleType.POLICE_CRUISER && v.pos.distTo(world.player.pos) < 900f) {
                if (flashRed) addLight(v.pos.x, 34f, v.pos.y, 1.6f, 0.15f, 0.2f)
                else addLight(v.pos.x, 34f, v.pos.y, 0.15f, 0.55f, 1.7f)
            }
        }

        // 2. Explosion fireballs
        for (pt in world.particles) {
            if (!pt.isRing && pt.size > 14f && pt.pos.distTo(world.player.pos) < 900f) {
                addLight(pt.pos.x, 28f, pt.pos.y, 1.9f, 0.85f, 0.2f)
            }
        }

        // 3. Vice Bank cyan glow & neon avenue accents
        val bz = world.map.bankVaultZone
        addLight(bz.centerX, 42f, bz.bottom + 20f, 0.15f, 0.75f, 0.95f)
        addLight(world.player.pos.x - 160f, 55f, world.player.pos.y - 120f, 0.85f, 0.2f, 0.55f)
        addLight(world.player.pos.x + 180f, 55f, world.player.pos.y - 140f, 0.15f, 0.65f, 0.85f)

        GLES20.glUniform1i(shader.uPointLightCountLoc, count)
        GLES20.glUniform3fv(shader.uPointLightPosLoc, count, pointLightPos, 0)
        GLES20.glUniform3fv(shader.uPointLightColLoc, count, pointLightCol, 0)
    }

    private fun drawWorldTerrain() {
        drawTexturedQuad(
            WorldMap.WIDTH * 0.5f, 0f, WorldMap.BEACH_TOP_Y * 0.5f,
            WorldMap.WIDTH, WorldMap.BEACH_TOP_Y,
            textures.grassTex, 1f, 1f, 1f, 1f
        )
        val beachH = WorldMap.OCEAN_TOP_Y - WorldMap.BEACH_TOP_Y
        drawTexturedQuad(
            WorldMap.WIDTH * 0.5f, 0.1f, WorldMap.BEACH_TOP_Y + beachH * 0.5f,
            WorldMap.WIDTH, beachH,
            textures.sandTex, 1f, 1f, 1f, 1f
        )
        val oceanH = WorldMap.HEIGHT - WorldMap.OCEAN_TOP_Y
        drawTexturedQuad(
            WorldMap.WIDTH * 0.5f, -0.5f, WorldMap.OCEAN_TOP_Y + oceanH * 0.5f,
            WorldMap.WIDTH, oceanH,
            textures.waterTex, 1f, 1f, 1f, 1f
        )
        var y = 0f
        while (y < WorldMap.OCEAN_TOP_Y) {
            val rx = world.map.riverCenterX(y)
            drawTexturedQuad(rx, 0.25f, y + 70f, 330f, 160f, textures.waterTex, 1f, 1f, 1f, 1f, useUnitQuad = true)
            y += 140f
        }
    }

    private fun drawRoadsAndBridges() {
        for (r in world.map.roads) {
            drawTexturedQuad(
                r.centerX, 0.5f, r.centerY,
                r.width, r.height,
                textures.roadTex, 1f, 1f, 1f, 1f,
                useUnitQuad = true
            )
        }
        for (b in world.map.bridges) {
            drawMesh(boxMesh, b.centerX, 0f, b.centerY, b.width, 8f, b.height + 18f, 0f, Color.rgb(125, 132, 145))
            drawTexturedQuad(b.centerX, 8.2f, b.centerY, b.width, b.height, textures.roadTex, 1f, 1f, 1f, 1f, useUnitQuad = true)
        }
        val rw = world.map.airportRunway
        drawMesh(boxMesh, rw.centerX, 0f, rw.centerY, rw.width, 1.2f, rw.height, 0f, Color.rgb(58, 62, 70))
        // Helipad
        val hp = world.map.helipadCenter
        drawMesh(cylinderMesh, hp.x, 0f, hp.y, 150f, 1.6f, 150f, 0f, Color.rgb(72, 76, 86))
        drawMesh(boxMesh, hp.x, 1.7f, hp.y, 82f, 0.6f, 16f, 0f, Color.rgb(255, 204, 40))

        // Beach Helipad
        drawMesh(cylinderMesh, 1600f, 0.2f, 7850f, 150f, 1.6f, 150f, 0f, Color.rgb(58, 64, 74))
        drawMesh(boxMesh, 1600f, 1.9f, 7850f, 82f, 0.6f, 16f, 0f, Color.rgb(255, 204, 40))
    }

    private fun drawMissionZones() {
        val pulse = 0.55f + 0.45f * sin(animTime * 4f)
        val bz = world.map.bankVaultZone
        drawMesh(cylinderMesh, bz.centerX, 0.8f, bz.centerY, bz.width * 0.7f, 2.5f, bz.height * 0.7f, 0f, Color.argb((130 * pulse).toInt(), 255, 215, 0))
        val sz = world.map.safehouseZone
        drawMesh(cylinderMesh, sz.centerX, 0.8f, sz.centerY, sz.width * 0.7f, 2.5f, sz.height * 0.7f, 0f, Color.argb((130 * pulse).toInt(), 60, 235, 130))
    }

    private fun drawBuildings3D() {
        val px = world.player.pos.x
        val py = world.player.pos.y
        for (b in world.map.buildings) {
            val r = b.rect
            val dx = r.centerX - px
            val dy = r.centerY - py
            if (dx * dx + dy * dy > 2800f * 2800f) continue
            // Light concrete sidewalk pad under every building
            drawMesh(boxMesh, r.centerX, 0.2f, r.centerY, r.width + 36f, 1.2f, r.height + 36f, 0f, Color.rgb(220, 220, 216))

            when (b.style) {
                BuildingStyle.MINT_HOUSE, BuildingStyle.RED_ROOF_HOUSE -> {
                    val wallH = 54f
                    drawMesh(boxMesh, r.centerX, 1.2f, r.centerY, r.width, wallH, r.height, 0f, Color.rgb(236, 238, 240))
                    drawMesh(boxMesh, r.centerX, 2f, r.bottom + 1.5f, r.width * 0.34f, 26f, 4f, 0f, Color.rgb(42, 46, 54))
                    drawMesh(coneMesh, r.centerX, 1.2f + wallH, r.centerY, r.width * 1.42f, 38f, r.height * 1.42f, 0.785f, b.roofColor)
                    drawMesh(sphereMesh, r.left + 26f, 2f, r.bottom + 14f, 22f, 16f, 22f, 0f, Color.rgb(72, 165, 86))
                    drawMesh(sphereMesh, r.right - 26f, 2f, r.bottom + 14f, 22f, 16f, 22f, 0f, Color.rgb(72, 165, 86))
                }
                BuildingStyle.APARTMENT -> {
                    val h = b.heightFactor * 7.2f
                    drawTexturedBox(r.centerX, 1.2f, r.centerY, r.width, h, r.height, textures.apartmentTex, Color.WHITE)
                    var by = 24f
                    while (by < h - 14f) {
                        drawMesh(boxMesh, r.centerX, by, r.bottom + 5f, r.width * 0.65f, 5f, 10f, 0f, Color.rgb(40, 44, 52))
                        by += 28f
                    }
                    drawMesh(boxMesh, r.centerX, 1.2f + h, r.centerY, r.width + 8f, 6f, r.height + 8f, 0f, Color.rgb(212, 216, 222))
                }
                BuildingStyle.SKYSCRAPER -> {
                    val h = b.heightFactor * 8.4f
                    drawMesh(boxMesh, r.centerX, 1.2f, r.centerY, r.width + 14f, 16f, r.height + 14f, 0f, Color.rgb(210, 214, 222))
                    drawTexturedBox(r.centerX, 17.2f, r.centerY, r.width, h, r.height, textures.buildingTex, Color.WHITE)
                    val topY = 17.2f + h
                    drawTexturedBox(r.centerX, topY, r.centerY, r.width * 0.72f, h * 0.22f, r.height * 0.72f, textures.buildingTex, Color.WHITE)
                    val trimColor = when {
                        b.isBank -> Color.rgb(34, 211, 238)
                        b.isSafehouse -> Color.rgb(65, 240, 140)
                        else -> Color.rgb(255, 59, 154)
                    }
                    GLES20.glUniform1f(shader.uEmissiveLoc, 1f)
                    drawMesh(boxMesh, r.centerX, topY, r.centerY, r.width + 6f, 4.5f, r.height + 6f, 0f, trimColor)
                    // Vertical neon corner light tubes (Art-Deco Vice City style)
                    val cornerCol = if (b.isBank) Color.rgb(34, 211, 238) else Color.rgb(255, 59, 154)
                    drawMesh(boxMesh, r.left, 17.2f, r.bottom, 5f, h, 5f, 0f, cornerCol)
                    drawMesh(boxMesh, r.right, 17.2f, r.bottom, 5f, h, 5f, 0f, Color.rgb(34, 211, 238))
                    if (b.isBank) {
                        // Glowing cyan VICE BANK entrance awning
                        drawMesh(boxMesh, r.centerX, 34f, r.bottom + 8f, r.width * 0.72f, 8f, 18f, 0f, Color.rgb(34, 211, 238))
                    }
                    GLES20.glUniform1f(shader.uEmissiveLoc, 0f)
                    if (b.heightFactor >= 24f) {
                        drawMesh(cylinderMesh, r.centerX, topY + h * 0.22f, r.centerY, 6f, 36f, 6f, 0f, Color.LTGRAY)
                    }
                }
            }
        }
    }

    private fun drawProps3D() {
        val px = world.player.pos.x
        val py = world.player.pos.y
        for (p in world.map.props) {
            if (p.destroyed) continue
            val dx = p.pos.x - px
            val dy = p.pos.y - py
            if (dx * dx + dy * dy > 2200f * 2200f) continue
            when (p.type) {
                PropType.PALM_TREE -> {
                    drawMesh(cylinderMesh, p.pos.x, 0f, p.pos.y, 10f, 44f, 10f, 0f, Color.rgb(112, 76, 46))
                    drawMesh(cylinderMesh, p.pos.x + 2f, 42f, p.pos.y + 1f, 8f, 38f, 8f, 0.1f, Color.rgb(122, 84, 52))
                    drawMesh(sphereMesh, p.pos.x + 2f, 76f, p.pos.y + 1f, 20f, 14f, 20f, 0f, Color.rgb(38, 145, 64))
                    for (fi in 0 until 6) {
                        val fang = fi * 1.047f
                        drawMesh(
                            boxMesh,
                            p.pos.x + 2f + cos(fang) * 20f, 78f, p.pos.y + 1f + sin(fang) * 20f,
                            38f, 3f, 11f, fang, Color.rgb(46, 175, 78)
                        )
                    }
                }
                PropType.FUEL_BARREL -> {
                    drawMesh(cylinderMesh, p.pos.x, 0f, p.pos.y, 24f, 34f, 24f, 0f, Color.rgb(225, 42, 42))
                    drawMesh(cylinderMesh, p.pos.x, 33f, p.pos.y, 25f, 3f, 25f, 0f, Color.YELLOW)
                }
                PropType.CRATE -> {
                    drawMesh(boxMesh, p.pos.x, 0f, p.pos.y, 34f, 32f, 34f, 0f, Color.rgb(184, 134, 72))
                }
                PropType.STREET_LAMP -> {
                    drawMesh(cylinderMesh, p.pos.x, 0f, p.pos.y, 6f, 72f, 6f, 0f, Color.rgb(150, 160, 175))
                    drawMesh(sphereMesh, p.pos.x, 70f, p.pos.y, 14f, 12f, 14f, 0f, Color.rgb(255, 240, 150))
                }
                PropType.BEACH_UMBRELLA -> {
                    drawMesh(cylinderMesh, p.pos.x, 0f, p.pos.y, 4f, 36f, 4f, 0f, Color.LTGRAY)
                    drawMesh(coneMesh, p.pos.x, 32f, p.pos.y, 48f, 14f, 48f, 0f, Color.rgb(255, 85, 145))
                }
            }
        }
    }

    private fun drawPickups3D() {
        val bob = 8f + sin(animTime * 4f) * 5f
        for (p in world.pickups) {
            if (p.collected) continue
            val col = when (p.type) {
                PickupType.HEALTH -> Color.rgb(65, 225, 105)
                PickupType.ARMOR -> Color.rgb(65, 165, 255)
                PickupType.CASH -> Color.rgb(255, 215, 50)
                PickupType.RPG_AMMO -> Color.rgb(255, 95, 50)
            }
            drawMesh(sphereMesh, p.pos.x, bob, p.pos.y, 20f, 20f, 20f, animTime * 2f, col)
        }
    }

    private fun drawVehicles3D() {
        for (v in world.vehicles) {
            val baseCol = if (v.destroyed) Color.rgb(42, 42, 46) else v.type.primaryColor
            val groundY = world.map.groundHeightAt(v.pos.x, v.pos.y)
            val y = if (v.type.isFlying) groundY + 4f + v.altitude * 150f else groundY + 2f

            if (v.type.isFlying) {
                if (v.type.isPlane) {
                    drawMesh(cylinderMesh, v.pos.x, y + 4f, v.pos.y, v.type.width * 0.85f, 18f, 22f, v.angle, baseCol)
                    drawMesh(coneMesh, v.pos.x + cos(v.angle) * 42f, y + 6f, v.pos.y + sin(v.angle) * 42f, 22f, 20f, 22f, v.angle, Color.WHITE)
                    drawMesh(boxMesh, v.pos.x, y + 10f, v.pos.y, 32f, 5f, v.type.height, v.angle, baseCol)
                    drawMesh(coneMesh, v.pos.x - cos(v.angle) * 38f, y + 18f, v.pos.y - sin(v.angle) * 38f, 18f, 22f, 7f, v.angle, Color.rgb(120, 210, 255))
                } else {
                    drawHelicopter3D(v, groundY, y)
                }
            } else if (v.type.isBoat) {
                drawMesh(boxMesh, v.pos.x, 1.5f, v.pos.y, v.type.width * 0.75f, 10f, v.type.height, v.angle, baseCol)
                drawMesh(coneMesh, v.pos.x + cos(v.angle) * (v.type.width * 0.42f), 2f, v.pos.y + sin(v.angle) * (v.type.width * 0.42f), 26f, 12f, v.type.height * 0.85f, v.angle, baseCol)
                drawMesh(sphereMesh, v.pos.x, 10f, v.pos.y, v.type.width * 0.38f, 10f, v.type.height * 0.65f, v.angle, Color.rgb(120, 225, 255))
            } else if (v.type == VehicleType.MOTORCYCLE) {
                drawMotorcycle3D(v, baseCol, groundY)
            } else {
                drawCar3D(v, baseCol, groundY)
            }
        }
    }

    private fun drawHelicopter3D(v: Vehicle, groundY: Float, y: Float) {
        val ca = cos(v.angle)
        val sa = sin(v.angle)
        val bodyWhite = if (v.destroyed) Color.DKGRAY else Color.rgb(228, 234, 240)
        val stripeBlue = if (v.destroyed) Color.GRAY else if (v.isPoliceOwned) Color.rgb(34, 72, 168) else Color.rgb(74, 138, 198)
        val darkGlass = Color.rgb(22, 28, 38)
        val skidGray = Color.rgb(155, 162, 172)

        // Ground shadow beneath helicopter
        drawMesh(cylinderMesh, v.pos.x + 8f, groundY + 0.5f, v.pos.y + 8f, 86f, 0.6f, 48f, v.angle, Color.argb(90, 0, 0, 0))

        // Twin landing skids & vertical struts
        drawMesh(boxMesh, v.pos.x - sa * 15f, y + 1f, v.pos.y + ca * 15f, 56f, 2.5f, 2.5f, v.angle, skidGray)
        drawMesh(boxMesh, v.pos.x + sa * 15f, y + 1f, v.pos.y - ca * 15f, 56f, 2.5f, 2.5f, v.angle, skidGray)
        drawMesh(boxMesh, v.pos.x + ca * 12f - sa * 12f, y + 5f, v.pos.y + sa * 12f + ca * 12f, 3f, 8f, 3f, v.angle, skidGray)
        drawMesh(boxMesh, v.pos.x + ca * 12f + sa * 12f, y + 5f, v.pos.y + sa * 12f - ca * 12f, 3f, 8f, 3f, v.angle, skidGray)
        drawMesh(boxMesh, v.pos.x - ca * 12f - sa * 12f, y + 5f, v.pos.y - sa * 12f + ca * 12f, 3f, 8f, 3f, v.angle, skidGray)
        drawMesh(boxMesh, v.pos.x - ca * 12f + sa * 12f, y + 5f, v.pos.y - sa * 12f - ca * 12f, 3f, 8f, 3f, v.angle, skidGray)

        // Main rounded white fuselage + blue lower belly stripe
        drawMesh(sphereMesh, v.pos.x + ca * 4f, y + 8f, v.pos.y + sa * 4f, 64f, 24f, 28f, v.angle, bodyWhite)
        drawMesh(boxMesh, v.pos.x + ca * 4f, y + 8f, v.pos.y + sa * 4f, 46f, 6f, 29f, v.angle, stripeBlue)

        // Dark tinted wrap-around cockpit & side cabin windows
        drawMesh(sphereMesh, v.pos.x + ca * 22f, y + 13f, v.pos.y + sa * 22f, 26f, 15f, 22f, v.angle, darkGlass)
        drawMesh(boxMesh, v.pos.x + ca * 2f, y + 16f, v.pos.y + sa * 2f, 24f, 10f, 29.5f, v.angle, darkGlass)

        // Top engine cowling + red beacon + rotor mast
        drawMesh(boxMesh, v.pos.x - ca * 2f, y + 29f, v.pos.y - sa * 2f, 28f, 8f, 14f, v.angle, bodyWhite)
        drawMesh(cylinderMesh, v.pos.x, y + 36f, v.pos.y, 5f, 6f, 5f, 0f, Color.DKGRAY)
        GLES20.glUniform1f(shader.uEmissiveLoc, 1f)
        drawMesh(sphereMesh, v.pos.x - ca * 6f, y + 37f, v.pos.y - sa * 6f, 4f, 4f, 4f, 0f, Color.RED)
        GLES20.glUniform1f(shader.uEmissiveLoc, 0f)

        // Tapered blue tail boom + horizontal stabilizer + vertical tail fin + spinning tail rotor
        drawMesh(boxMesh, v.pos.x - ca * 38f, y + 16f, v.pos.y - sa * 38f, 44f, 7f, 7f, v.angle, stripeBlue)
        drawMesh(boxMesh, v.pos.x - ca * 46f, y + 17f, v.pos.y - sa * 46f, 10f, 2.5f, 24f, v.angle, stripeBlue)
        drawMesh(boxMesh, v.pos.x - ca * 56f, y + 16f, v.pos.y - sa * 56f, 12f, 18f, 4f, v.angle, stripeBlue)
        drawMesh(boxMesh, v.pos.x - ca * 56f - sa * 4f, y + 25f, v.pos.y - sa * 56f + ca * 4f, 3f, 18f, 3f, v.angle, Color.LTGRAY)

        // 4-blade main rotor
        drawMesh(boxMesh, v.pos.x, y + 41f, v.pos.y, 124f, 2f, 5f, v.rotorAngle, Color.rgb(65, 70, 78))
        drawMesh(boxMesh, v.pos.x, y + 41f, v.pos.y, 5f, 2f, 124f, v.rotorAngle, Color.rgb(65, 70, 78))
    }

    private fun drawMotorcycle3D(v: Vehicle, baseCol: Int, groundY: Float) {
        val ca = cos(v.angle)
        val sa = sin(v.angle)
        // Front & rear wheels on top of ground/bridge
        drawMesh(cylinderMesh, v.pos.x + ca * 17f, groundY, v.pos.y + sa * 17f, 13f, 11f, 6f, v.angle, Color.rgb(22, 24, 28))
        drawMesh(cylinderMesh, v.pos.x - ca * 17f, groundY, v.pos.y - sa * 17f, 13f, 11f, 6f, v.angle, Color.rgb(22, 24, 28))
        // Sleek bike chassis + tank + handlebars
        drawMesh(boxMesh, v.pos.x, groundY + 7f, v.pos.y, 40f, 9f, 10f, v.angle, baseCol)
        drawMesh(boxMesh, v.pos.x + ca * 13f, groundY + 15f, v.pos.y + sa * 13f, 6f, 6f, 18f, v.angle, Color.DKGRAY)
        drawMesh(sphereMesh, v.pos.x + ca * 21f, groundY + 12f, v.pos.y + sa * 21f, 5f, 5f, 5f, 0f, Color.rgb(255, 245, 180))
    }

    private fun drawCar3D(v: Vehicle, baseCol: Int, groundY: Float) {
        val hw = v.type.width * 0.32f
        val hh = v.type.height * 0.44f
        val ca = cos(v.angle)
        val sa = sin(v.angle)
        val y = groundY + 1.5f

        // Ground shadow beneath car
        drawMesh(boxMesh, v.pos.x, groundY + 0.4f, v.pos.y, v.type.width * 1.04f, 0.4f, v.type.height * 1.04f, v.angle, Color.argb(105, 0, 0, 0))

        if (v.type == VehicleType.ARMORED_VAN) {
            val suvCol = if (v.destroyed) Color.rgb(42, 42, 46) else Color.rgb(24, 26, 30)
            drawMesh(boxMesh, v.pos.x, y + 4f, v.pos.y, v.type.width, 15f, v.type.height, v.angle, suvCol)
            drawMesh(boxMesh, v.pos.x - ca * 6f, y + 19f, v.pos.y - sa * 6f, v.type.width * 0.62f, 14f, v.type.height * 0.88f, v.angle, Color.rgb(32, 36, 42))
            drawMesh(cylinderMesh, v.pos.x - ca * (v.type.width * 0.52f), y + 12f, v.pos.y - sa * (v.type.width * 0.52f), 8f, 16f, 16f, v.angle, Color.rgb(18, 20, 24))
        } else if (v.type == VehicleType.POLICE_CRUISER) {
            val vcpdWhite = if (v.destroyed) Color.DKGRAY else Color.rgb(238, 242, 248)
            val vcpdTeal = if (v.destroyed) Color.GRAY else Color.rgb(28, 156, 178)
            drawMesh(supercarBodyMesh, v.pos.x, y, v.pos.y, v.type.width, 28f, v.type.height, v.angle, vcpdWhite)
            drawMesh(boxMesh, v.pos.x, y + 7f, v.pos.y, v.type.width * 0.62f, 5f, v.type.height * 0.99f, v.angle, vcpdTeal)
            drawMesh(supercarCabinMesh, v.pos.x, y, v.pos.y, v.type.width, 28f, v.type.height, v.angle, Color.rgb(22, 28, 38))
        } else {
            // Sharp sculpted supercar body + fastback glass canopy + rear spoiler
            drawMesh(supercarBodyMesh, v.pos.x, y, v.pos.y, v.type.width, 28f, v.type.height, v.angle, baseCol)
            drawMesh(supercarCabinMesh, v.pos.x, y, v.pos.y, v.type.width, 28f, v.type.height, v.angle, Color.rgb(22, 28, 38))
            drawMesh(boxMesh, v.pos.x - ca * (v.type.width * 0.44f), y + 15f, v.pos.y - sa * (v.type.width * 0.44f), 8f, 2.5f, v.type.height * 0.88f, v.angle, baseCol)
        }

        // 4 wheels with silver alloy rims resting cleanly on groundY
        val wheelOffsets = arrayOf(
            Pair(hw, hh), Pair(hw, -hh),
            Pair(-hw, hh), Pair(-hw, -hh)
        )
        for ((ox, oz) in wheelOffsets) {
            val wx = v.pos.x + ca * ox - sa * oz
            val wz = v.pos.y + sa * ox + ca * oz
            drawMesh(cylinderMesh, wx, groundY, wz, 15f, 11f, 8f, v.angle, Color.rgb(20, 22, 26))
            drawMesh(cylinderMesh, wx, groundY + 2.5f, wz, 9f, 6f, 8.6f, v.angle, Color.rgb(185, 192, 204))
        }

        // Flush rectangular LED headlights & glowing red taillights
        GLES20.glUniform1f(shader.uEmissiveLoc, 1f)
        val hlx = v.pos.x + ca * (v.type.width * 0.49f)
        val hlz = v.pos.y + sa * (v.type.width * 0.49f)
        drawMesh(boxMesh, hlx - sa * 11f, y + 6f, hlz + ca * 11f, 3f, 3.5f, 8f, v.angle, Color.rgb(235, 248, 255))
        drawMesh(boxMesh, hlx + sa * 11f, y + 6f, hlz - ca * 11f, 3f, 3.5f, 8f, v.angle, Color.rgb(235, 248, 255))
        val tlx = v.pos.x - ca * (v.type.width * 0.49f)
        val tlz = v.pos.y - sa * (v.type.width * 0.49f)
        drawMesh(boxMesh, tlx - sa * 11f, y + 8f, tlz + ca * 11f, 3f, 3f, 8f, v.angle, Color.rgb(255, 40, 45))
        drawMesh(boxMesh, tlx + sa * 11f, y + 8f, tlz - ca * 11f, 3f, 3f, 8f, v.angle, Color.rgb(255, 40, 45))
        GLES20.glUniform1f(shader.uEmissiveLoc, 0f)

        // Police dual red & blue glowing siren lightbar
        if (v.type == VehicleType.POLICE_CRUISER && !v.destroyed) {
            val flashRed = ((animTime * 10f).toInt() % 2 == 0)
            GLES20.glUniform1f(shader.uEmissiveLoc, 1f)
            drawMesh(boxMesh, v.pos.x - ca * 4f - sa * 6f, y + 24f, v.pos.y - sa * 4f + ca * 6f, 8f, 5f, 10f, v.angle, if (flashRed) Color.RED else Color.BLUE)
            drawMesh(boxMesh, v.pos.x - ca * 4f + sa * 6f, y + 24f, v.pos.y - sa * 4f - ca * 6f, 8f, 5f, 10f, v.angle, if (flashRed) Color.BLUE else Color.RED)
            GLES20.glUniform1f(shader.uEmissiveLoc, 0f)
        }
    }

    private fun drawCivilians3D() {
        for (npc in world.civilians) {
            if (npc.dead) continue
            val gy = world.map.groundHeightAt(npc.pos.x, npc.pos.y)
            drawCharacter3D(
                npc.pos.x, gy, npc.pos.y, npc.angle,
                textures.torsoCivTex, npc.shirtColor,
                false, false, animTime * 5f + npc.id, npc.punchTimer
            )
        }
    }

    private fun drawPoliceNpcs3D() {
        for (cop in world.policeNpcs) {
            if (cop.dead) continue
            val gy = world.map.groundHeightAt(cop.pos.x, cop.pos.y)
            drawCharacter3D(
                cop.pos.x, gy, cop.pos.y, cop.angle,
                textures.torsoPoliceTex, Color.WHITE,
                false, true, animTime * 7f, 0f
            )
        }
    }

    private fun drawPlayer3D() {
        val p = world.player
        val v = p.vehicle
        val glb = jacksonGlb
        val playerTint = if (p.isLucy) Color.rgb(255, 200, 225) else Color.WHITE

        if (v != null) {
            if (v.type == VehicleType.MOTORCYCLE || v.type == VehicleType.JET_SKI) {
                val gy = world.map.groundHeightAt(p.pos.x, p.pos.y)
                val seatY = if (v.type == VehicleType.JET_SKI) 9f else gy + 8f
                val rx = p.pos.x - cos(p.angle) * 4f
                val rz = p.pos.y - sin(p.angle) * 4f
                if (glb != null) {
                    drawGlbModel(glb, rx, seatY, rz, p.angle, 22f, playerTint)
                } else {
                    drawCharacter3D(rx, seatY, rz, p.angle, textures.torsoCivTex, playerTint, true, false, 0f, 0f)
                }
            }
            return
        }

        val gy = world.map.groundHeightAt(p.pos.x, p.pos.y)
        val y = if (p.isSwimming) -6f else gy
        val moving = world.moveInput.length() > 0.1f
        val stride = if (moving) animTime * (if (world.isSprinting) 15f else 11f) else 0f
        val bobY = if (moving && !p.isSwimming) kotlin.math.abs(sin(stride)) * 1.4f else 0f

        // Render articulated animated body (swinging legs, arms, jacket, gun/punch)
        drawCharacter3D(
            p.pos.x, y + bobY, p.pos.y, p.angle,
            textures.torsoPlayerTex, Color.WHITE,
            p.isSwimming, !p.isSwimming, stride, p.punchTimer,
            skipHead = (glb != null)
        )
        // Attach sculpted Ready Player Me head (EyeLeft..Hair) on top so there is zero T-pose!
        if (glb != null) {
            drawGlbHeadOnly(glb, p.pos.x, y + bobY - 2f, p.pos.y, p.angle, 22f, Color.WHITE)
        }
    }

    private fun drawGlbHeadOnly(model: GlbModel, x: Float, y: Float, z: Float, yawRad: Float, scale: Float, tint: Int) {
        Matrix.setIdentityM(modelMatrix, 0)
        Matrix.translateM(modelMatrix, 0, x, y, z)
        Matrix.rotateM(modelMatrix, 0, -Math.toDegrees(yawRad.toDouble()).toFloat() + 90f, 0f, 1f, 0f)
        Matrix.scaleM(modelMatrix, 0, scale, scale, scale)
        Matrix.multiplyMM(mvpMatrix, 0, vpMatrix, 0, modelMatrix, 0)

        GLES20.glUniformMatrix4fv(shader.uMvpMatrixLoc, 1, false, mvpMatrix, 0)
        GLES20.glUniformMatrix4fv(shader.uModelMatrixLoc, 1, false, modelMatrix, 0)

        val headCount = minOf(6, model.parts.size)
        for (i in 0 until headCount) {
            val part = model.parts[i]
            if (part.textureId != 0) {
                GLES20.glActiveTexture(GLES20.GL_TEXTURE0)
                GLES20.glBindTexture(GLES20.GL_TEXTURE_2D, part.textureId)
                GLES20.glUniform1i(shader.uTextureLoc, 0)
                GLES20.glUniform1f(shader.uUseTextureLoc, 1f)
            } else {
                GLES20.glUniform1f(shader.uUseTextureLoc, 0f)
            }
            val r = (Color.red(part.tintColor) / 255f) * (Color.red(tint) / 255f)
            val g = (Color.green(part.tintColor) / 255f) * (Color.green(tint) / 255f)
            val b = (Color.blue(part.tintColor) / 255f) * (Color.blue(tint) / 255f)
            GLES20.glUniform4f(shader.uColorTintLoc, r, g, b, 1f)
            part.mesh.draw(shader)
        }
    }

    private fun drawGlbModel(model: GlbModel, x: Float, y: Float, z: Float, yawRad: Float, scale: Float, tint: Int) {
        Matrix.setIdentityM(modelMatrix, 0)
        Matrix.translateM(modelMatrix, 0, x, y, z)
        // Ready Player Me GLB faces +Z; rotate +90 deg so yawRad=0 faces +X
        Matrix.rotateM(modelMatrix, 0, -Math.toDegrees(yawRad.toDouble()).toFloat() + 90f, 0f, 1f, 0f)
        Matrix.scaleM(modelMatrix, 0, scale, scale, scale)
        Matrix.multiplyMM(mvpMatrix, 0, vpMatrix, 0, modelMatrix, 0)

        GLES20.glUniformMatrix4fv(shader.uMvpMatrixLoc, 1, false, mvpMatrix, 0)
        GLES20.glUniformMatrix4fv(shader.uModelMatrixLoc, 1, false, modelMatrix, 0)

        for (part in model.parts) {
            if (part.textureId != 0) {
                GLES20.glActiveTexture(GLES20.GL_TEXTURE0)
                GLES20.glBindTexture(GLES20.GL_TEXTURE_2D, part.textureId)
                GLES20.glUniform1i(shader.uTextureLoc, 0)
                GLES20.glUniform1f(shader.uUseTextureLoc, 1f)
            } else {
                GLES20.glUniform1f(shader.uUseTextureLoc, 0f)
            }
            val r = (Color.red(part.tintColor) / 255f) * (Color.red(tint) / 255f)
            val g = (Color.green(part.tintColor) / 255f) * (Color.green(tint) / 255f)
            val b = (Color.blue(part.tintColor) / 255f) * (Color.blue(tint) / 255f)
            GLES20.glUniform4f(shader.uColorTintLoc, r, g, b, 1f)
            part.mesh.draw(shader)
        }
    }

    private fun drawCharacter3D(
        x: Float, y: Float, z: Float, angle: Float,
        torsoTex: Int, torsoTint: Int,
        isSwimming: Boolean, hasGun: Boolean, stridePhase: Float, punchTimer: Float,
        skipHead: Boolean = false
    ) {
        val ca = cos(angle)
        val sa = sin(angle)
        val swing = sin(stridePhase) * 4.5f
        val punchExt = if (punchTimer > 0f) sin((punchTimer / 0.35f) * Math.PI).toFloat() * 14f else 0f

        // Ground contact shadow + subtle selection ring
        if (!isSwimming) {
            drawMesh(cylinderMesh, x, y + 0.4f, z, 20f, 0.5f, 20f, 0f, Color.argb(95, 0, 0, 0))
            if (hasGun) {
                GLES20.glUniform1f(shader.uEmissiveLoc, 0.8f)
                drawMesh(cylinderMesh, x, y + 0.6f, z, 26f, 0.3f, 26f, 0f, Color.argb(75, 220, 240, 255))
                GLES20.glUniform1f(shader.uEmissiveLoc, 0f)
            }
        }

        // Left & right sculpted denim legs + sneakers
        if (!isSwimming) {
            val lx = x - sa * 4.5f + ca * swing
            val lz = z + ca * 4.5f + sa * swing
            val rx = x + sa * 4.5f - ca * swing
            val rz = z - ca * 4.5f - sa * swing
            drawTexturedMesh(humanLegMesh, lx, y, lz, 7.5f, 16f, 7.5f, angle, textures.legJeansTex, Color.WHITE)
            drawTexturedMesh(humanLegMesh, rx, y, rz, 7.5f, 16f, 7.5f, angle, textures.legJeansTex, Color.WHITE)
        }

        // Sculpted athletic torso with jacket/shirt/badge texture
        drawTexturedMesh(humanTorsoMesh, x, y + 15f, z, 18f, 16f, 18f, angle, torsoTex, torsoTint)

        // Sculpted arms (right arm thrusts forward during punch!)
        val alx = x - sa * 9.5f - ca * swing * 0.6f
        val alz = z + ca * 9.5f - sa * swing * 0.6f
        val arx = x + sa * 9.5f + ca * (swing * 0.6f + punchExt)
        val arz = z - ca * 9.5f + sa * (swing * 0.6f + punchExt)
        drawTexturedMesh(humanArmMesh, alx, y + 16f, alz, 6.5f, 14f, 6.5f, angle, textures.armSkinTex, Color.WHITE)
        drawTexturedMesh(humanArmMesh, arx, y + 16f + (punchExt * 0.4f), arz, 6.5f, 14f, 6.5f, angle, textures.armSkinTex, Color.WHITE)

        // Sculpted anatomical head with face (eyes, brows, nose, lips, hair)
        if (!skipHead) {
            drawTexturedMesh(humanHeadMesh, x, y + 30.5f, z, 11.2f, 9.8f, 11.2f, angle, textures.headTex, Color.WHITE)
        }

        // Weapon in right hand
        if (hasGun && punchTimer <= 0f) {
            val gx = x + ca * 13f + sa * 6f
            val gz = z + sa * 13f - ca * 6f
            drawMesh(boxMesh, gx, y + 20f, gz, 18f, 4.5f, 4.5f, angle, Color.rgb(40, 44, 52))
        }
    }

    private fun drawProjectilesAndParticles3D() {
        GLES20.glUniform1f(shader.uEmissiveLoc, 1f)
        for (pr in world.projectiles) {
            val col = if (pr.isRocket) Color.rgb(255, 110, 30) else if (pr.fromPlayer) Color.YELLOW else Color.RED
            val s = if (pr.isRocket) 11f else 5.5f
            drawMesh(sphereMesh, pr.pos.x, 20f, pr.pos.y, s, s, s, 0f, col)
        }
        for (pt in world.particles) {
            val ratio = (pt.life / pt.maxLife).coerceIn(0f, 1f)
            val s = (pt.size * (if (pt.isRing) 1.5f else (1.1f - ratio * 0.35f))).coerceAtLeast(3f)
            val mesh = if (pt.isRing) cylinderMesh else sphereMesh
            val py = if (pt.isRing) 3f else (14f + (1f - ratio) * 34f)
            drawMesh(mesh, pt.pos.x, py, pt.pos.y, s, if (pt.isRing) 3f else s, s, 0f, pt.color)
        }
        GLES20.glUniform1f(shader.uEmissiveLoc, 0f)
    }

    private fun drawMesh(mesh: Mesh3D, x: Float, y: Float, z: Float, sx: Float, sy: Float, sz: Float, yawRad: Float, color: Int) {
        Matrix.setIdentityM(modelMatrix, 0)
        Matrix.translateM(modelMatrix, 0, x, y, z)
        Matrix.rotateM(modelMatrix, 0, -Math.toDegrees(yawRad.toDouble()).toFloat(), 0f, 1f, 0f)
        Matrix.scaleM(modelMatrix, 0, sx, sy, sz)
        Matrix.multiplyMM(mvpMatrix, 0, vpMatrix, 0, modelMatrix, 0)

        GLES20.glUniformMatrix4fv(shader.uMvpMatrixLoc, 1, false, mvpMatrix, 0)
        GLES20.glUniformMatrix4fv(shader.uModelMatrixLoc, 1, false, modelMatrix, 0)
        GLES20.glUniform1f(shader.uUseTextureLoc, 0f)
        GLES20.glUniform4f(
            shader.uColorTintLoc,
            Color.red(color) / 255f,
            Color.green(color) / 255f,
            Color.blue(color) / 255f,
            Color.alpha(color) / 255f
        )
        mesh.draw(shader)
    }

    private fun drawTexturedMesh(
        mesh: Mesh3D, x: Float, y: Float, z: Float,
        sx: Float, sy: Float, sz: Float, yawRad: Float,
        texId: Int, tint: Int
    ) {
        Matrix.setIdentityM(modelMatrix, 0)
        Matrix.translateM(modelMatrix, 0, x, y, z)
        Matrix.rotateM(modelMatrix, 0, -Math.toDegrees(yawRad.toDouble()).toFloat(), 0f, 1f, 0f)
        Matrix.scaleM(modelMatrix, 0, sx, sy, sz)
        Matrix.multiplyMM(mvpMatrix, 0, vpMatrix, 0, modelMatrix, 0)

        GLES20.glUniformMatrix4fv(shader.uMvpMatrixLoc, 1, false, mvpMatrix, 0)
        GLES20.glUniformMatrix4fv(shader.uModelMatrixLoc, 1, false, modelMatrix, 0)
        GLES20.glActiveTexture(GLES20.GL_TEXTURE0)
        GLES20.glBindTexture(GLES20.GL_TEXTURE_2D, texId)
        GLES20.glUniform1i(shader.uTextureLoc, 0)
        GLES20.glUniform1f(shader.uUseTextureLoc, 1f)
        GLES20.glUniform4f(
            shader.uColorTintLoc,
            Color.red(tint) / 255f,
            Color.green(tint) / 255f,
            Color.blue(tint) / 255f,
            Color.alpha(tint) / 255f
        )
        mesh.draw(shader)
    }

    private fun drawTexturedBox(x: Float, y: Float, z: Float, sx: Float, sy: Float, sz: Float, texId: Int, tint: Int) {
        Matrix.setIdentityM(modelMatrix, 0)
        Matrix.translateM(modelMatrix, 0, x, y, z)
        Matrix.scaleM(modelMatrix, 0, sx, sy, sz)
        Matrix.multiplyMM(mvpMatrix, 0, vpMatrix, 0, modelMatrix, 0)

        GLES20.glUniformMatrix4fv(shader.uMvpMatrixLoc, 1, false, mvpMatrix, 0)
        GLES20.glUniformMatrix4fv(shader.uModelMatrixLoc, 1, false, modelMatrix, 0)
        GLES20.glActiveTexture(GLES20.GL_TEXTURE0)
        GLES20.glBindTexture(GLES20.GL_TEXTURE_2D, texId)
        GLES20.glUniform1i(shader.uTextureLoc, 0)
        GLES20.glUniform1f(shader.uUseTextureLoc, 1f)
        GLES20.glUniform4f(
            shader.uColorTintLoc,
            0.78f + (Color.red(tint) / 255f) * 0.22f,
            0.78f + (Color.green(tint) / 255f) * 0.22f,
            0.78f + (Color.blue(tint) / 255f) * 0.22f,
            1f
        )
        buildingBoxMesh.draw(shader)
    }

    private fun drawTexturedQuad(
        x: Float, y: Float, z: Float,
        sx: Float, sz: Float,
        texId: Int, r: Float, g: Float, b: Float, a: Float,
        useUnitQuad: Boolean = false
    ) {
        Matrix.setIdentityM(modelMatrix, 0)
        Matrix.translateM(modelMatrix, 0, x, y, z)
        Matrix.scaleM(modelMatrix, 0, sx, 1f, sz)
        Matrix.multiplyMM(mvpMatrix, 0, vpMatrix, 0, modelMatrix, 0)

        GLES20.glUniformMatrix4fv(shader.uMvpMatrixLoc, 1, false, mvpMatrix, 0)
        GLES20.glUniformMatrix4fv(shader.uModelMatrixLoc, 1, false, modelMatrix, 0)
        GLES20.glActiveTexture(GLES20.GL_TEXTURE0)
        GLES20.glBindTexture(GLES20.GL_TEXTURE_2D, texId)
        GLES20.glUniform1i(shader.uTextureLoc, 0)
        GLES20.glUniform1f(shader.uUseTextureLoc, 1f)
        GLES20.glUniform4f(shader.uColorTintLoc, r, g, b, a)
        if (useUnitQuad) unitQuadMesh.draw(shader) else groundTileMesh.draw(shader)
    }
}
