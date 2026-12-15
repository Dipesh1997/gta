package gtasix.openworld.game.filament

import android.content.Context
import android.graphics.Color
import android.opengl.Matrix
import android.util.AttributeSet
import android.view.Choreographer
import android.view.MotionEvent
import android.view.Surface
import android.view.SurfaceView
import com.google.android.filament.Camera
import com.google.android.filament.Engine
import com.google.android.filament.EntityManager
import com.google.android.filament.IndirectLight
import com.google.android.filament.LightManager
import com.google.android.filament.MaterialInstance
import com.google.android.filament.Renderer
import com.google.android.filament.Scene
import com.google.android.filament.Skybox
import com.google.android.filament.SwapChain
import com.google.android.filament.View
import com.google.android.filament.Viewport
import com.google.android.filament.android.UiHelper
import com.google.android.filament.gltfio.AssetLoader
import com.google.android.filament.gltfio.FilamentAsset
import com.google.android.filament.gltfio.ResourceLoader
import com.google.android.filament.utils.Utils
import gtasix.openworld.game.engine.BuildingStyle
import gtasix.openworld.game.engine.GameWorld
import gtasix.openworld.game.engine.MathUtil
import gtasix.openworld.game.engine.PropType
import gtasix.openworld.game.engine.VehicleType
import gtasix.openworld.game.engine.WorldMap
import gtasix.openworld.game.ui.HudSnapshot
import java.nio.ByteBuffer
import kotlin.math.cos
import kotlin.math.sin
import kotlin.random.Random

class FilamentGameView @JvmOverloads constructor(
    context: Context,
    attrs: AttributeSet? = null
) : SurfaceView(context, attrs), Choreographer.FrameCallback {

    companion object {
        init {
            Utils.init()
        }
    }

    val world = GameWorld()
    var onHudUpdate: ((HudSnapshot) -> Unit)? = null

    private val uiHelper = UiHelper(UiHelper.ContextErrorPolicy.DONT_CHECK)
    private val engine: Engine = Engine.create()
    private val renderer: Renderer = engine.createRenderer()
    private val scene: Scene = engine.createScene()
    private val filView: View = engine.createView()
    private val camEntity: Int = EntityManager.get().create()
    private val camera: Camera = engine.createCamera(camEntity)
    private val assets = FilamentAssets(engine, context)
    private val tm = engine.transformManager
    private val lm = engine.lightManager

    private var swapChain: SwapChain? = null
    private lateinit var skybox: Skybox
    private lateinit var indirectLight: IndirectLight
    private var sunEntity: Int = 0
    private var bankLightEntity: Int = 0
    private var sirenLightEntity: Int = 0
    private var explosionLightEntity: Int = 0

    // GLB Protagonist
    private var jacksonAsset: FilamentAsset? = null

    // Dynamic entity pools (reused every frame for 0 GC!)
    private val poolEntities = ArrayList<Int>()
    private var poolCursor = 0

    // Prop entities mapped to prop id
    private val propEntities = HashMap<Int, List<Int>>()

    // Vehicle paint material cache
    private val paintMats = HashMap<Int, MaterialInstance>()

    private var lastTouchX = 0f
    private var lastTouchY = 0f
    private var lastFrameNs = 0L
    private var animTime = 0f
    private var hudAccum = 0f
    private var running = false

    private val mat4 = FloatArray(16)

    init {
        setupPbrScene()
        buildStaticWorld()
        loadJacksonGlb()

        filView.scene = scene
        filView.camera = camera
        filView.isPostProcessingEnabled = true
        filView.bloomOptions = View.BloomOptions().apply {
            enabled = true
            strength = 0.28f
            resolution = 360
            lensFlare = true
        }

        uiHelper.renderCallback = object : UiHelper.RendererCallback {
            override fun onNativeWindowChanged(surface: Surface) {
                swapChain?.let { engine.destroySwapChain(it) }
                swapChain = engine.createSwapChain(surface)
            }

            override fun onDetachedFromSurface() {
                swapChain?.let {
                    engine.destroySwapChain(it)
                    swapChain = null
                }
            }

            override fun onResized(width: Int, height: Int) {
                filView.viewport = Viewport(0, 0, width, height)
                val aspect = width.toDouble() / height.coerceAtLeast(1).toDouble()
                camera.setProjection(55.0, aspect, 2.0, 4800.0, Camera.Fov.VERTICAL)
            }
        }
        uiHelper.attachTo(this)
    }

    private fun setupPbrScene() {
        camera.setExposure(16.0f, 1.0f / 125.0f, 100.0f)

        skybox = Skybox.Builder().color(0.08f, 0.13f, 0.24f, 1.0f).build(engine)
        scene.skybox = skybox

        indirectLight = IndirectLight.Builder()
            .irradiance(1, floatArrayOf(0.85f, 0.90f, 1.0f))
            .intensity(45000f)
            .build(engine)
        scene.indirectLight = indirectLight

        sunEntity = EntityManager.get().create()
        LightManager.Builder(LightManager.Type.DIRECTIONAL)
            .color(0.92f, 0.95f, 1.0f)
            .intensity(95000f)
            .direction(-0.45f, -0.85f, 0.35f)
            .castShadows(true)
            .build(engine, sunEntity)
        scene.addEntity(sunEntity)

        bankLightEntity = EntityManager.get().create()
        LightManager.Builder(LightManager.Type.POINT)
            .color(0.15f, 0.85f, 1.0f)
            .intensity(260000f)
            .falloff(320f)
            .position(world.map.bankVaultZone.centerX, 45f, world.map.bankVaultZone.bottom + 20f)
            .build(engine, bankLightEntity)
        scene.addEntity(bankLightEntity)

        sirenLightEntity = EntityManager.get().create()
        LightManager.Builder(LightManager.Type.POINT)
            .color(1.0f, 0.12f, 0.18f)
            .intensity(0f)
            .falloff(280f)
            .build(engine, sirenLightEntity)
        scene.addEntity(sirenLightEntity)

        explosionLightEntity = EntityManager.get().create()
        LightManager.Builder(LightManager.Type.POINT)
            .color(1.0f, 0.55f, 0.12f)
            .intensity(0f)
            .falloff(360f)
            .build(engine, explosionLightEntity)
        scene.addEntity(explosionLightEntity)
    }

    private fun loadJacksonGlb() {
        try {
            val bytes = context.assets.open("models/Jackson.glb").use { it.readBytes() }
            val buf = ByteBuffer.allocateDirect(bytes.size).apply {
                put(bytes)
                flip()
            }
            val loader = AssetLoader(engine, assets.matProvider, EntityManager.get())
            val asset = loader.createAsset(buf)
            if (asset != null) {
                ResourceLoader(engine).loadResources(asset)
                asset.releaseSourceData()
                scene.addEntities(asset.entities)
                jacksonAsset = asset
            }
            loader.destroy()
        } catch (_: Throwable) {
        }
    }

    private fun spawnStatic(mesh: FilamentMesh, mat: MaterialInstance, x: Float, y: Float, z: Float, sx: Float, sy: Float, sz: Float, yawRad: Float = 0f, castShadow: Boolean = true): Int {
        val e = EntityManager.get().create()
        assets.attachMesh(e, mesh, mat, castShadow)
        setEntityTransform(e, x, y, z, sx, sy, sz, yawRad)
        scene.addEntity(e)
        return e
    }

    private fun buildStaticWorld() {
        // Terrain: Grass, Beach Sand, Ocean, Winding River
        spawnStatic(assets.groundQuadMesh, assets.grassMat, WorldMap.WIDTH * 0.5f, 0f, WorldMap.BEACH_TOP_Y * 0.5f, WorldMap.WIDTH, 1f, WorldMap.BEACH_TOP_Y, castShadow = false)
        val beachH = WorldMap.OCEAN_TOP_Y - WorldMap.BEACH_TOP_Y
        spawnStatic(assets.groundQuadMesh, assets.sandMat, WorldMap.WIDTH * 0.5f, 0.1f, WorldMap.BEACH_TOP_Y + beachH * 0.5f, WorldMap.WIDTH, 1f, beachH, castShadow = false)
        val oceanH = WorldMap.HEIGHT - WorldMap.OCEAN_TOP_Y
        spawnStatic(assets.groundQuadMesh, assets.waterMat, WorldMap.WIDTH * 0.5f, -0.4f, WorldMap.OCEAN_TOP_Y + oceanH * 0.5f, WorldMap.WIDTH, 1f, oceanH, castShadow = false)

        var ry = 0f
        while (ry < WorldMap.OCEAN_TOP_Y) {
            val rx = world.map.riverCenterX(ry)
            spawnStatic(assets.unitQuadMesh, assets.waterMat, rx, 0.25f, ry + 70f, 330f, 1f, 160f, castShadow = false)
            ry += 140f
        }

        // Roads & Bridges
        for (r in world.map.roads) {
            spawnStatic(assets.unitQuadMesh, assets.roadMat, r.centerX, 0.5f, r.centerY, r.width, 1f, r.height, castShadow = false)
        }
        for (b in world.map.bridges) {
            spawnStatic(assets.boxMesh, assets.bridgeDeckMat, b.centerX, 0f, b.centerY, b.width, 8f, b.height + 18f)
            spawnStatic(assets.unitQuadMesh, assets.roadMat, b.centerX, 8.2f, b.centerY, b.width, 1f, b.height, castShadow = false)
        }

        // Airport Runway & Helipads
        val rw = world.map.airportRunway
        spawnStatic(assets.boxMesh, assets.darkMetalMat, rw.centerX, 0f, rw.centerY, rw.width, 1.2f, rw.height, castShadow = false)
        val hp = world.map.helipadCenter
        spawnStatic(assets.cylinderMesh, assets.darkMetalMat, hp.x, 0f, hp.y, 150f, 1.6f, 150f, castShadow = false)
        spawnStatic(assets.boxMesh, assets.neonGoldMat, hp.x, 1.7f, hp.y, 82f, 0.6f, 16f, castShadow = false)
        spawnStatic(assets.cylinderMesh, assets.darkMetalMat, 1600f, 0.2f, 7850f, 150f, 1.6f, 150f, castShadow = false)
        spawnStatic(assets.boxMesh, assets.neonGoldMat, 1600f, 1.9f, 7850f, 82f, 0.6f, 16f, castShadow = false)

        // Buildings
        for (b in world.map.buildings) {
            val r = b.rect
            spawnStatic(assets.boxMesh, assets.bridgeDeckMat, r.centerX, 0.2f, r.centerY, r.width + 36f, 1.2f, r.height + 36f, castShadow = false)
            when (b.style) {
                BuildingStyle.MINT_HOUSE, BuildingStyle.RED_ROOF_HOUSE -> {
                    val roofMat = if (b.style == BuildingStyle.MINT_HOUSE) assets.mintRoofMat else assets.redRoofMat
                    spawnStatic(assets.boxMesh, assets.whiteStuccoMat, r.centerX, 1.2f, r.centerY, r.width, 54f, r.height)
                    spawnStatic(assets.boxMesh, assets.darkMetalMat, r.centerX, 2f, r.bottom + 1.5f, r.width * 0.34f, 26f, 4f)
                    spawnStatic(assets.coneMesh, assets.mintRoofMat.let { roofMat }, r.centerX, 55.2f, r.centerY, r.width * 1.42f, 38f, r.height * 1.42f, 0.785f)
                    spawnStatic(assets.sphereMesh, assets.palmLeafMat, r.left + 26f, 2f, r.bottom + 14f, 22f, 16f, 22f)
                    spawnStatic(assets.sphereMesh, assets.palmLeafMat, r.right - 26f, 2f, r.bottom + 14f, 22f, 16f, 22f)
                }
                BuildingStyle.APARTMENT -> {
                    val h = b.heightFactor * 7.2f
                    spawnStatic(assets.boxMesh, assets.apartmentMat, r.centerX, 1.2f, r.centerY, r.width, h, r.height)
                    spawnStatic(assets.boxMesh, assets.bridgeDeckMat, r.centerX, 1.2f + h, r.centerY, r.width + 8f, 6f, r.height + 8f)
                }
                BuildingStyle.SKYSCRAPER -> {
                    val h = b.heightFactor * 8.4f
                    spawnStatic(assets.boxMesh, assets.bridgeDeckMat, r.centerX, 1.2f, r.centerY, r.width + 14f, 16f, r.height + 14f)
                    spawnStatic(assets.boxMesh, assets.skyscraperMat, r.centerX, 17.2f, r.centerY, r.width, h, r.height)
                    val topY = 17.2f + h
                    spawnStatic(assets.boxMesh, assets.skyscraperMat, r.centerX, topY, r.centerY, r.width * 0.72f, h * 0.22f, r.height * 0.72f)
                    val trimMat = when {
                        b.isBank -> assets.neonCyanMat
                        b.isSafehouse -> assets.mintRoofMat
                        else -> assets.neonPinkMat
                    }
                    spawnStatic(assets.boxMesh, trimMat, r.centerX, topY, r.centerY, r.width + 6f, 4.5f, r.height + 6f, castShadow = false)
                    spawnStatic(assets.boxMesh, trimMat, r.left, 17.2f, r.bottom, 5f, h, 5f, castShadow = false)
                    spawnStatic(assets.boxMesh, assets.neonCyanMat, r.right, 17.2f, r.bottom, 5f, h, 5f, castShadow = false)
                    if (b.isBank) {
                        spawnStatic(assets.boxMesh, assets.neonCyanMat, r.centerX, 34f, r.bottom + 8f, r.width * 0.72f, 8f, 18f, castShadow = false)
                    }
                }
            }
        }

        // Destructible Props (stored in propEntities so they hide when destroyed)
        for (p in world.map.props) {
            val list = ArrayList<Int>()
            when (p.type) {
                PropType.PALM_TREE -> {
                    list += spawnStatic(assets.cylinderMesh, assets.palmTrunkMat, p.pos.x, 0f, p.pos.y, 10f, 76f, 10f)
                    list += spawnStatic(assets.sphereMesh, assets.palmLeafMat, p.pos.x, 72f, p.pos.y, 20f, 14f, 20f)
                    for (fi in 0 until 6) {
                        val fang = fi * 1.047f
                        list += spawnStatic(assets.boxMesh, assets.palmLeafMat, p.pos.x + cos(fang) * 20f, 76f, p.pos.y + sin(fang) * 20f, 38f, 3f, 11f, fang)
                    }
                }
                PropType.FUEL_BARREL -> {
                    list += spawnStatic(assets.cylinderMesh, assets.barrelRedMat, p.pos.x, 0f, p.pos.y, 24f, 34f, 24f)
                    list += spawnStatic(assets.cylinderMesh, assets.neonGoldMat, p.pos.x, 33f, p.pos.y, 25f, 3f, 25f, castShadow = false)
                }
                PropType.CRATE -> {
                    list += spawnStatic(assets.boxMesh, assets.palmTrunkMat, p.pos.x, 0f, p.pos.y, 34f, 32f, 34f)
                }
                PropType.STREET_LAMP -> {
                    list += spawnStatic(assets.cylinderMesh, assets.darkMetalMat, p.pos.x, 0f, p.pos.y, 6f, 72f, 6f)
                    list += spawnStatic(assets.sphereMesh, assets.neonGoldMat, p.pos.x, 70f, p.pos.y, 14f, 12f, 14f, castShadow = false)
                }
                PropType.BEACH_UMBRELLA -> {
                    list += spawnStatic(assets.cylinderMesh, assets.rimMat, p.pos.x, 0f, p.pos.y, 4f, 36f, 4f)
                    list += spawnStatic(assets.coneMesh, assets.neonPinkMat, p.pos.x, 32f, p.pos.y, 48f, 14f, 48f)
                }
            }
            propEntities[p.id] = list
        }
    }

    private fun getPaintMat(colorInt: Int): MaterialInstance {
        return paintMats.getOrPut(colorInt) {
            assets.createColorPbr(
                Color.red(colorInt) / 255f,
                Color.green(colorInt) / 255f,
                Color.blue(colorInt) / 255f,
                metallic = 0.25f,
                roughness = 0.32f
            )
        }
    }

    private fun beginDynamicFrame() {
        // Clear previous frame's pooled entities from scene (or hide them by scaling to 0)
        for (i in 0 until poolCursor) {
            val e = poolEntities[i]
            scene.removeEntity(e)
        }
        poolCursor = 0
    }

    private fun drawDynamic(mesh: FilamentMesh, mat: MaterialInstance, x: Float, y: Float, z: Float, sx: Float, sy: Float, sz: Float, yawRad: Float = 0f) {
        val e: Int
        if (poolCursor < poolEntities.size) {
            e = poolEntities[poolCursor]
        } else {
            e = EntityManager.get().create()
            poolEntities.add(e)
        }
        poolCursor++
        assets.attachMesh(e, mesh, mat, castShadow = true)
        setEntityTransform(e, x, y, z, sx, sy, sz, yawRad)
        scene.addEntity(e)
    }

    private fun setEntityTransform(entity: Int, x: Float, y: Float, z: Float, sx: Float, sy: Float, sz: Float, yawRad: Float) {
        Matrix.setIdentityM(mat4, 0)
        Matrix.translateM(mat4, 0, x, y, z)
        Matrix.rotateM(mat4, 0, -Math.toDegrees(yawRad.toDouble()).toFloat(), 0f, 1f, 0f)
        Matrix.scaleM(mat4, 0, sx, sy, sz)
        val ti = tm.getInstance(entity)
        if (ti != 0) {
            tm.setTransform(ti, mat4)
        } else {
            tm.create(entity, 0, mat4)
        }
    }

    override fun onTouchEvent(event: MotionEvent): Boolean {
        when (event.actionMasked) {
            MotionEvent.ACTION_DOWN -> {
                lastTouchX = event.x
                lastTouchY = event.y
                return true
            }
            MotionEvent.ACTION_MOVE -> {
                val dx = event.x - lastTouchX
                val dy = event.y - lastTouchY
                lastTouchX = event.x
                lastTouchY = event.y
                world.cameraYaw += dx * 0.0055f
                world.cameraPitch = (world.cameraPitch + dy * 0.004f).coerceIn(0.12f, 0.95f)
                world.manualCameraHoldTimer = 5.0f
                return true
            }
        }
        return super.onTouchEvent(event)
    }

    override fun doFrame(frameTimeNanos: Long) {
        if (!running) return
        Choreographer.getInstance().postFrameCallback(this)

        val dt = if (lastFrameNs == 0L) 0.016f else ((frameTimeNanos - lastFrameNs) / 1_000_000_000f).coerceIn(0.001f, 0.05f)
        lastFrameNs = frameTimeNanos
        animTime += dt

        synchronized(world) {
            world.update(dt)
            updateEnvironmentLighting()
            updateCamera()
            updatePropVisibility()
            renderDynamicEntities()
        }

        hudAccum += dt
        if (hudAccum >= 0.1f) {
            hudAccum = 0f
            val snap = synchronized(world) {
                HudSnapshot(
                    hp = world.player.hp.toInt(),
                    armor = world.player.armor.toInt(),
                    cash = world.player.cash,
                    wantedStars = world.player.wantedStars,
                    weaponName = world.player.weapon.displayName,
                    vehicleName = world.player.vehicle?.type?.displayName,
                    isFlying = world.player.vehicle?.type?.isFlying == true,
                    isSwimming = world.player.isSwimming,
                    missionTitle = world.mission.title,
                    missionObjective = world.mission.objectiveText
                )
            }
            post { onHudUpdate?.invoke(snap) }
        }

        val sc = swapChain ?: return
        if (renderer.beginFrame(sc, frameTimeNanos)) {
            renderer.render(filView)
            renderer.endFrame()
        }
    }

    private fun updateEnvironmentLighting() {
        val nf = world.nightFactor
        val r = MathUtil.lerp(0.624f, 0.07f, nf)
        val g = MathUtil.lerp(0.773f, 0.12f, nf)
        val b = MathUtil.lerp(0.910f, 0.22f, nf)
        skybox.setColor(r, g, b, 1.0f)
        indirectLight.intensity = MathUtil.lerp(75000f, 38000f, nf)
        val sunInst = lm.getInstance(sunEntity)
        if (sunInst != 0) {
            lm.setIntensity(sunInst, MathUtil.lerp(130000f, 52000f, nf))
        }

        // Dynamic Police Siren point light
        val flashRed = ((animTime * 10f).toInt() % 2 == 0)
        val nearestPolice = world.vehicles.firstOrNull { !it.destroyed && it.type == VehicleType.POLICE_CRUISER && it.pos.distTo(world.player.pos) < 850f }
        val sirenInst = lm.getInstance(sirenLightEntity)
        if (sirenInst != 0) {
            if (nearestPolice != null) {
                lm.setPosition(sirenInst, nearestPolice.pos.x, 32f, nearestPolice.pos.y)
                if (flashRed) lm.setColor(sirenInst, 1f, 0.12f, 0.16f) else lm.setColor(sirenInst, 0.12f, 0.45f, 1f)
                lm.setIntensity(sirenInst, 320000f)
            } else {
                lm.setIntensity(sirenInst, 0f)
            }
        }

        // Dynamic Explosion point light
        val firePt = world.particles.firstOrNull { !it.isRing && it.size > 14f }
        val expInst = lm.getInstance(explosionLightEntity)
        if (expInst != 0) {
            if (firePt != null) {
                lm.setPosition(expInst, firePt.pos.x, 28f, firePt.pos.y)
                lm.setIntensity(expInst, 550000f)
            } else {
                lm.setIntensity(expInst, 0f)
            }
        }
    }

    private fun updateCamera() {
        val p = world.player
        val v = p.vehicle
        val yaw = world.cameraYaw
        val pitch = world.cameraPitch
        val camDist = when {
            v != null && v.type.isFlying -> 260f
            v != null -> 195f
            world.isAiming -> 82f
            else -> 114f
        }
        val targetY = when {
            v != null && v.type.isFlying -> 28f + v.altitude * 150f
            v != null -> 18f
            else -> 24f
        }
        val lookAhead = when {
            v != null && v.type.isFlying -> 90f
            v != null -> 55f
            world.isAiming -> 75f
            else -> 58f
        }

        var horizDist = camDist * cos(pitch)
        var camHeight = targetY + camDist * sin(pitch)
        val dirX = -cos(yaw)
        val dirZ = -sin(yaw)

        for (i in 1..12) {
            val testDist = horizDist * (i / 12f)
            val tx = p.pos.x + dirX * testDist
            val tz = p.pos.y + dirZ * testDist
            if (world.map.buildings.any { it.rect.contains(tx, tz) }) {
                val safeDist = (testDist - 18f).coerceAtLeast(38f)
                val ratio = safeDist / horizDist.coerceAtLeast(1f)
                horizDist = safeDist
                camHeight = targetY + (camDist * sin(pitch)) * ratio.coerceAtLeast(0.45f)
                break
            }
        }

        val shakeX = if (world.cameraShake > 0f) (Random.nextFloat() - 0.5f) * world.cameraShake else 0f
        val shakeY = if (world.cameraShake > 0f) (Random.nextFloat() - 0.5f) * world.cameraShake * 0.6f else 0f

        camera.lookAt(
            (p.pos.x + dirX * horizDist + shakeX).toDouble(),
            camHeight.toDouble(),
            (p.pos.y + dirZ * horizDist + shakeY).toDouble(),
            (p.pos.x + cos(yaw) * lookAhead).toDouble(),
            targetY.toDouble(),
            (p.pos.y + sin(yaw) * lookAhead).toDouble(),
            0.0, 1.0, 0.0
        )
    }

    private fun updatePropVisibility() {
        for (p in world.map.props) {
            if (p.destroyed) {
                val ents = propEntities.remove(p.id) ?: continue
                for (e in ents) scene.removeEntity(e)
            }
        }
    }

    private fun renderDynamicEntities() {
        beginDynamicFrame()

        // 1. Player (Jackson.glb + ground ring)
        val p = world.player
        val gy = world.map.groundHeightAt(p.pos.x, p.pos.y)
        val py = if (p.vehicle != null) {
            if (p.vehicle!!.type == VehicleType.MOTORCYCLE || p.vehicle!!.type == VehicleType.JET_SKI) gy + 8f else -200f
        } else if (p.isSwimming) -6f else gy

        jacksonAsset?.let { asset ->
            val root = asset.root
            val moving = world.moveInput.length() > 0.1f && p.vehicle == null && !p.isSwimming
            val bob = if (moving) kotlin.math.abs(sin(animTime * 11f)) * 1.6f else 0f
            Matrix.setIdentityM(mat4, 0)
            Matrix.translateM(mat4, 0, p.pos.x, py + bob, p.pos.y)
            Matrix.rotateM(mat4, 0, -Math.toDegrees(p.angle.toDouble()).toFloat() + 90f, 0f, 1f, 0f)
            Matrix.scaleM(mat4, 0, 22f, 22f, 22f)
            tm.setTransform(tm.getInstance(root), mat4)
        }
        if (p.vehicle == null && !p.isSwimming) {
            drawDynamic(assets.cylinderMesh, assets.neonCyanMat, p.pos.x, py + 0.5f, p.pos.y, 24f, 0.3f, 24f)
        }

        // 2. Vehicles
        for (v in world.vehicles) {
            val vgy = world.map.groundHeightAt(v.pos.x, v.pos.y)
            val vy = if (v.type.isFlying) vgy + 4f + v.altitude * 150f else vgy + 1.5f
            val ca = cos(v.angle); val sa = sin(v.angle)

            if (v.type.isFlying) {
                if (v.type.isPlane) {
                    val bodyMat = getPaintMat(v.type.primaryColor)
                    drawDynamic(assets.cylinderMesh, bodyMat, v.pos.x, vy + 4f, v.pos.y, v.type.width * 0.85f, 18f, 22f, v.angle)
                    drawDynamic(assets.boxMesh, bodyMat, v.pos.x, vy + 10f, v.pos.y, 32f, 5f, v.type.height, v.angle)
                } else {
                    // Bell Helicopter
                    drawDynamic(assets.sphereMesh, assets.whiteStuccoMat, v.pos.x + ca * 4f, vy + 8f, v.pos.y + sa * 4f, 64f, 24f, 28f, v.angle)
                    drawDynamic(assets.boxMesh, assets.darkGlassMat, v.pos.x + ca * 14f, vy + 14f, v.pos.y + sa * 14f, 28f, 12f, 26f, v.angle)
                    drawDynamic(assets.boxMesh, assets.sirenBlueMat, v.pos.x - ca * 38f, vy + 16f, v.pos.y - sa * 38f, 44f, 7f, 7f, v.angle)
                    drawDynamic(assets.boxMesh, assets.darkMetalMat, v.pos.x, vy + 36f, v.pos.y, 124f, 2f, 5f, v.rotorAngle)
                    drawDynamic(assets.boxMesh, assets.darkMetalMat, v.pos.x, vy + 36f, v.pos.y, 5f, 2f, 124f, v.rotorAngle)
                }
            } else if (v.type == VehicleType.MOTORCYCLE) {
                val bikeMat = getPaintMat(v.type.primaryColor)
                drawDynamic(assets.cylinderMesh, assets.tireMat, v.pos.x + ca * 17f, vgy, v.pos.y + sa * 17f, 13f, 11f, 6f, v.angle)
                drawDynamic(assets.cylinderMesh, assets.tireMat, v.pos.x - ca * 17f, vgy, v.pos.y - sa * 17f, 13f, 11f, 6f, v.angle)
                drawDynamic(assets.boxMesh, bikeMat, v.pos.x, vgy + 7f, v.pos.y, 40f, 9f, 10f, v.angle)
            } else {
                val bodyMat = if (v.type == VehicleType.ARMORED_VAN) assets.darkMetalMat else if (v.type == VehicleType.POLICE_CRUISER) assets.whiteStuccoMat else getPaintMat(v.type.primaryColor)
                drawDynamic(assets.supercarBodyMesh, bodyMat, v.pos.x, vy, v.pos.y, v.type.width, 28f, v.type.height, v.angle)
                drawDynamic(assets.supercarCabinMesh, assets.darkGlassMat, v.pos.x, vy, v.pos.y, v.type.width, 28f, v.type.height, v.angle)
                val hw = v.type.width * 0.32f; val hh = v.type.height * 0.44f
                for ((ox, oz) in arrayOf(Pair(hw, hh), Pair(hw, -hh), Pair(-hw, hh), Pair(-hw, -hh))) {
                    val wx = v.pos.x + ca * ox - sa * oz
                    val wz = v.pos.y + sa * ox + ca * oz
                    drawDynamic(assets.cylinderMesh, assets.tireMat, wx, vgy, wz, 15f, 11f, 8f, v.angle)
                    drawDynamic(assets.cylinderMesh, assets.rimMat, wx, vgy + 2.5f, wz, 9f, 6f, 8.6f, v.angle)
                }
                if (v.type == VehicleType.POLICE_CRUISER && !v.destroyed) {
                    val flashRed = ((animTime * 10f).toInt() % 2 == 0)
                    drawDynamic(assets.boxMesh, if (flashRed) assets.sirenRedMat else assets.sirenBlueMat, v.pos.x - ca * 4f - sa * 6f, vy + 24f, v.pos.y - sa * 4f + ca * 6f, 8f, 5f, 10f, v.angle)
                    drawDynamic(assets.boxMesh, if (flashRed) assets.sirenBlueMat else assets.sirenRedMat, v.pos.x - ca * 4f + sa * 6f, vy + 24f, v.pos.y - sa * 4f - ca * 6f, 8f, 5f, 10f, v.angle)
                }
            }
        }

        // 3. Civilians & Police NPCs
        for (npc in world.civilians) {
            if (npc.dead) continue
            val ngy = world.map.groundHeightAt(npc.pos.x, npc.pos.y)
            drawDynamic(assets.cylinderMesh, getPaintMat(npc.shirtColor), npc.pos.x, ngy + 12f, npc.pos.y, 14f, 16f, 11f, npc.angle)
            drawDynamic(assets.cylinderMesh, assets.darkMetalMat, npc.pos.x, ngy, npc.pos.y, 10f, 12f, 8f, npc.angle)
            drawDynamic(assets.sphereMesh, assets.whiteStuccoMat, npc.pos.x, ngy + 28f, npc.pos.y, 10f, 10f, 10f, npc.angle)
        }
        for (cop in world.policeNpcs) {
            if (cop.dead) continue
            val cgy = world.map.groundHeightAt(cop.pos.x, cop.pos.y)
            drawDynamic(assets.cylinderMesh, assets.sirenBlueMat, cop.pos.x, cgy + 12f, cop.pos.y, 14f, 16f, 11f, cop.angle)
            drawDynamic(assets.cylinderMesh, assets.darkMetalMat, cop.pos.x, cgy, cop.pos.y, 10f, 12f, 8f, cop.angle)
            drawDynamic(assets.sphereMesh, assets.whiteStuccoMat, cop.pos.x, cgy + 28f, cop.pos.y, 10f, 10f, 10f, cop.angle)
        }

        // 4. Projectiles & Explosions
        for (pr in world.projectiles) {
            drawDynamic(assets.sphereMesh, assets.fireMat, pr.pos.x, 20f, pr.pos.y, if (pr.isRocket) 12f else 6f, if (pr.isRocket) 12f else 6f, if (pr.isRocket) 12f else 6f)
        }
        for (pt in world.particles) {
            val ratio = (pt.life / pt.maxLife).coerceIn(0f, 1f)
            val s = (pt.size * (1.1f - ratio * 0.35f)).coerceAtLeast(3f)
            val py = if (pt.isRing) 3f else 14f + (1f - ratio) * 34f
            drawDynamic(if (pt.isRing) assets.cylinderMesh else assets.sphereMesh, assets.fireMat, pt.pos.x, py, pt.pos.y, s, if (pt.isRing) 3f else s, s)
        }
    }

    fun startLoop() {
        if (running) return
        running = true
        lastFrameNs = 0L
        Choreographer.getInstance().postFrameCallback(this)
    }

    fun stopLoop() {
        running = false
        Choreographer.getInstance().removeFrameCallback(this)
    }
}
