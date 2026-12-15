package gtasix.openworld.game.ui

import android.content.Context
import android.opengl.GLSurfaceView
import android.util.AttributeSet
import android.view.MotionEvent
import gtasix.openworld.game.engine.GameWorld
import gtasix.openworld.game.engine3d.GameRenderer3D

class GameGLSurfaceView @JvmOverloads constructor(
    context: Context,
    attrs: AttributeSet? = null
) : GLSurfaceView(context, attrs) {

    val world = GameWorld()
    private val renderer3D = GameRenderer3D(context, world)

    private var lastTouchX = 0f
    private var lastTouchY = 0f

    var onHudUpdate: ((HudSnapshot) -> Unit)? = null

    init {
        setEGLContextClientVersion(2)
        renderer3D.onFrameHudTick = {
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
        setRenderer(renderer3D)
        renderMode = RENDERMODE_CONTINUOUSLY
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

    fun startLoop() {
        onResume()
    }

    fun stopLoop() {
        onPause()
    }
}
