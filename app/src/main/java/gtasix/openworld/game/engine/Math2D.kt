package gtasix.openworld.game.engine

import kotlin.math.PI
import kotlin.math.atan2
import kotlin.math.cos
import kotlin.math.hypot
import kotlin.math.max
import kotlin.math.min
import kotlin.math.sin

data class Vec2(var x: Float = 0f, var y: Float = 0f) {
    operator fun plus(o: Vec2) = Vec2(x + o.x, y + o.y)
    operator fun minus(o: Vec2) = Vec2(x - o.x, y - o.y)
    operator fun times(s: Float) = Vec2(x * s, y * s)

    fun length(): Float = hypot(x, y)

    fun normalized(): Vec2 {
        val len = length()
        return if (len > 1e-5f) Vec2(x / len, y / len) else Vec2(0f, 0f)
    }

    fun distTo(o: Vec2): Float = hypot(x - o.x, y - o.y)

    fun angleTo(o: Vec2): Float = atan2(o.y - y, o.x - x)

    fun copyFrom(o: Vec2) {
        x = o.x
        y = o.y
    }

    companion object {
        fun fromAngle(rad: Float, mag: Float = 1f) = Vec2(cos(rad) * mag, sin(rad) * mag)
    }
}

data class RectF2D(
    val left: Float,
    val top: Float,
    val right: Float,
    val bottom: Float
) {
    val width: Float get() = right - left
    val height: Float get() = bottom - top
    val centerX: Float get() = (left + right) * 0.5f
    val centerY: Float get() = (top + bottom) * 0.5f

    fun contains(px: Float, py: Float): Boolean =
        px >= left && px <= right && py >= top && py <= bottom

    fun overlapsCircle(cx: Float, cy: Float, r: Float): Boolean {
        val closestX = max(left, min(cx, right))
        val closestY = max(top, min(cy, bottom))
        val dx = cx - closestX
        val dy = cy - closestY
        return dx * dx + dy * dy < r * r
    }

    fun pushOutCircle(pos: Vec2, r: Float): Boolean {
        val closestX = max(left, min(pos.x, right))
        val closestY = max(top, min(pos.y, bottom))
        val dx = pos.x - closestX
        val dy = pos.y - closestY
        val distSq = dx * dx + dy * dy
        if (distSq >= r * r) return false

        if (distSq > 1e-6f) {
            val dist = kotlin.math.sqrt(distSq)
            val overlap = r - dist
            pos.x += (dx / dist) * overlap
            pos.y += (dy / dist) * overlap
        } else {
            // Center is inside the rect; push out along nearest edge
            val dLeft = pos.x - left
            val dRight = right - pos.x
            val dTop = pos.y - top
            val dBottom = bottom - pos.y
            val minD = min(min(dLeft, dRight), min(dTop, dBottom))
            when (minD) {
                dLeft -> pos.x = left - r
                dRight -> pos.x = right + r
                dTop -> pos.y = top - r
                else -> pos.y = bottom + r
            }
        }
        return true
    }
}

object MathUtil {
    fun clamp(v: Float, minV: Float, maxV: Float): Float = max(minV, min(maxV, v))

    fun lerp(a: Float, b: Float, t: Float): Float = a + (b - a) * t

    fun normalizeAngle(a: Float): Float {
        var res = a
        val twoPi = (2.0 * PI).toFloat()
        while (res > PI) res -= twoPi
        while (res < -PI) res += twoPi
        return res
    }

    fun lerpAngle(a: Float, b: Float, t: Float): Float {
        val diff = normalizeAngle(b - a)
        return normalizeAngle(a + diff * t)
    }
}
