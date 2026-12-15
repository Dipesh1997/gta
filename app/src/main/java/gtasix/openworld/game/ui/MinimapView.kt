package gtasix.openworld.game.ui

import android.content.Context
import android.graphics.Canvas
import android.graphics.Color
import android.graphics.Paint
import android.graphics.Path
import android.util.AttributeSet
import android.view.View
import gtasix.openworld.game.engine.GameWorld
import gtasix.openworld.game.engine.WorldMap

class MinimapView @JvmOverloads constructor(
    context: Context,
    attrs: AttributeSet? = null
) : View(context, attrs) {

    var world: GameWorld? = null
    private val paint = Paint(Paint.ANTI_ALIAS_FLAG)
    private val textPaint = Paint(Paint.ANTI_ALIAS_FLAG).apply {
        color = Color.WHITE
        textSize = 20f
        isFakeBoldText = true
    }
    private val clipPath = Path()

    override fun onDraw(canvas: Canvas) {
        val w = world ?: return
        val size = width.toFloat().coerceAtMost(height.toFloat())
        val r = size * 0.5f
        val radarSpan = 3600f
        val scale = size / radarSpan

        clipPath.reset()
        clipPath.addCircle(r, r, r - 3f, Path.Direction.CW)

        canvas.save()
        canvas.clipPath(clipPath)

        paint.style = Paint.Style.FILL
        paint.color = Color.argb(215, 14, 20, 30)
        canvas.drawCircle(r, r, r, paint)

        synchronized(w) {
            val leftWorld = w.player.pos.x - radarSpan * 0.5f
            val topWorld = w.player.pos.y - radarSpan * 0.5f

            if (WorldMap.OCEAN_TOP_Y < topWorld + radarSpan) {
                val oceanTopPx = ((WorldMap.OCEAN_TOP_Y - topWorld) * scale).coerceIn(0f, size)
                paint.color = Color.rgb(22, 118, 178)
                canvas.drawRect(0f, oceanTopPx, size, size, paint)
            }

            paint.color = Color.rgb(55, 62, 74)
            for (road in w.map.roads) {
                canvas.drawRect(
                    (road.left - leftWorld) * scale,
                    (road.top - topWorld) * scale,
                    (road.right - leftWorld) * scale,
                    (road.bottom - topWorld) * scale,
                    paint
                )
            }

            paint.color = Color.rgb(145, 155, 172)
            for (b in w.map.buildings) {
                canvas.drawRect(
                    (b.rect.left - leftWorld) * scale,
                    (b.rect.top - topWorld) * scale,
                    (b.rect.right - leftWorld) * scale,
                    (b.rect.bottom - topWorld) * scale,
                    paint
                )
            }

            w.mission.targetPos?.let { t ->
                val tx = ((t.x - leftWorld) * scale).coerceIn(8f, size - 8f)
                val ty = ((t.y - topWorld) * scale).coerceIn(8f, size - 8f)
                paint.color = Color.YELLOW
                canvas.drawCircle(tx, ty, 5f, paint)
            }

            paint.color = Color.RED
            for (v in w.vehicles) {
                if (!v.destroyed && v.isPoliceOwned) {
                    val vx = (v.pos.x - leftWorld) * scale
                    val vy = (v.pos.y - topWorld) * scale
                    if (vx in 0f..size && vy in 0f..size) {
                        canvas.drawCircle(vx, vy, 3.5f, paint)
                    }
                }
            }

            paint.color = Color.rgb(65, 255, 130)
            canvas.drawCircle(r, r, 5.5f, paint)
        }
        canvas.restore()

        // Crisp circular border & North indicator matching screenshot_1 & 4
        paint.style = Paint.Style.STROKE
        paint.strokeWidth = 4f
        paint.color = Color.argb(210, 230, 240, 255)
        canvas.drawCircle(r, r, r - 3f, paint)
        canvas.drawText("N", r - 6f, 20f, textPaint)
    }
}
