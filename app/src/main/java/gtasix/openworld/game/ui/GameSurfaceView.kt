package gtasix.openworld.game.ui

import android.content.Context
import android.util.AttributeSet
import android.view.SurfaceHolder
import android.view.SurfaceView
import gtasix.openworld.game.engine.GameRenderer
import gtasix.openworld.game.engine.GameWorld

data class HudSnapshot(
    val hp: Int,
    val armor: Int,
    val cash: Int,
    val wantedStars: Int,
    val weaponName: String,
    val vehicleName: String?,
    val isFlying: Boolean,
    val isSwimming: Boolean,
    val missionTitle: String,
    val missionObjective: String
)

class GameSurfaceView @JvmOverloads constructor(
    context: Context,
    attrs: AttributeSet? = null
) : SurfaceView(context, attrs), SurfaceHolder.Callback {

    val world = GameWorld()
    private val renderer = GameRenderer()
    private var gameThread: Thread? = null

    @Volatile
    private var running = false

    var onHudUpdate: ((HudSnapshot) -> Unit)? = null

    init {
        holder.addCallback(this)
    }

    override fun surfaceCreated(holder: SurfaceHolder) {
        startLoop()
    }

    override fun surfaceChanged(holder: SurfaceHolder, format: Int, width: Int, height: Int) = Unit

    override fun surfaceDestroyed(holder: SurfaceHolder) {
        stopLoop()
    }

    fun startLoop() {
        if (running) return
        running = true
        gameThread = Thread {
            var lastNs = System.nanoTime()
            var hudAccum = 0f
            while (running) {
                val nowNs = System.nanoTime()
                val dt = ((nowNs - lastNs) / 1_000_000_000f).coerceIn(0.001f, 0.05f)
                lastNs = nowNs

                world.update(dt)

                val canvas = holder.lockCanvas()
                if (canvas != null) {
                    try {
                        renderer.render(canvas, world, dt)
                    } finally {
                        holder.unlockCanvasAndPost(canvas)
                    }
                }

                hudAccum += dt
                if (hudAccum >= 0.1f) {
                    hudAccum = 0f
                    val snap = HudSnapshot(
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
                    post { onHudUpdate?.invoke(snap) }
                }
            }
        }.apply { start() }
    }

    fun stopLoop() {
        running = false
        try {
            gameThread?.join(500)
        } catch (_: InterruptedException) {
        }
        gameThread = null
    }
}
