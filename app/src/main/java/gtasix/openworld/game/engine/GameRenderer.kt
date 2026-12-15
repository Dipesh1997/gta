package gtasix.openworld.game.engine

import android.graphics.Canvas
import android.graphics.Color
import android.graphics.DashPathEffect
import android.graphics.Paint
import android.graphics.Path
import kotlin.math.cos
import kotlin.math.sin
import kotlin.random.Random

class GameRenderer {
    private val paint = Paint(Paint.ANTI_ALIAS_FLAG)
    private val textPaint = Paint(Paint.ANTI_ALIAS_FLAG).apply {
        color = Color.WHITE
        textSize = 26f
        isFakeBoldText = true
    }
    private val roadLinePaint = Paint(Paint.ANTI_ALIAS_FLAG).apply {
        color = Color.rgb(245, 200, 66)
        strokeWidth = 4f
        style = Paint.Style.STROKE
        pathEffect = DashPathEffect(floatArrayOf(28f, 22f), 0f)
    }
    private val riverPath = Path()
    private var animTime = 0f

    fun render(canvas: Canvas, world: GameWorld, dt: Float) {
        animTime += dt
        val w = canvas.width.toFloat()
        val h = canvas.height.toFloat()

        // Camera transform with screen shake
        val shakeX = if (world.cameraShake > 0f) (Random.nextFloat() - 0.5f) * world.cameraShake else 0f
        val shakeY = if (world.cameraShake > 0f) (Random.nextFloat() - 0.5f) * world.cameraShake else 0f
        val camLeft = world.cameraPos.x - w * 0.5f + shakeX
        val camTop = world.cameraPos.y - h * 0.5f + shakeY

        canvas.save()
        canvas.translate(-camLeft, -camTop)

        drawTerrain(canvas, world)
        drawRoadsAndAirport(canvas, world)
        drawMissionZones(canvas, world)
        drawProps(canvas, world)
        drawPickups(canvas, world)
        drawGroundVehicles(canvas, world)
        drawPoliceNpcs(canvas, world)
        drawPlayer(canvas, world)
        drawBuildings(canvas, world)
        drawFlyingVehicles(canvas, world)
        drawProjectiles(canvas, world)
        drawParticles(canvas, world)

        canvas.restore()

        drawObjectiveArrow(canvas, world, w, h)
        drawMinimap(canvas, world)

        if (world.gameOver) {
            paint.style = Paint.Style.FILL
            paint.color = Color.argb(165, 140, 0, 0)
            canvas.drawRect(0f, 0f, w, h, paint)
            textPaint.textSize = 84f
            textPaint.color = Color.rgb(255, 65, 85)
            val msg = "WASTED"
            val tw = textPaint.measureText(msg)
            canvas.drawText(msg, (w - tw) * 0.5f, h * 0.5f, textPaint)
        }
    }

    private fun drawTerrain(canvas: Canvas, world: GameWorld) {
        // City grass base
        paint.style = Paint.Style.FILL
        paint.color = Color.rgb(42, 86, 56)
        canvas.drawRect(0f, 0f, WorldMap.WIDTH, WorldMap.BEACH_TOP_Y, paint)

        // Vice Beach sand
        paint.color = Color.rgb(235, 206, 148)
        canvas.drawRect(0f, WorldMap.BEACH_TOP_Y, WorldMap.WIDTH, WorldMap.OCEAN_TOP_Y, paint)

        // Vice Ocean
        paint.color = Color.rgb(22, 118, 178)
        canvas.drawRect(0f, WorldMap.OCEAN_TOP_Y, WorldMap.WIDTH, WorldMap.HEIGHT, paint)

        // Animated shoreline foam
        paint.color = Color.argb(140, 220, 248, 255)
        val waveY = WorldMap.OCEAN_TOP_Y + sin(animTime * 2.5f) * 8f
        canvas.drawRect(0f, waveY - 6f, WorldMap.WIDTH, waveY + 6f, paint)

        // Winding Vice River
        riverPath.reset()
        var y = 0f
        while (y <= WorldMap.OCEAN_TOP_Y + 40f) {
            val cx = world.map.riverCenterX(y)
            if (y == 0f) riverPath.moveTo(cx, y) else riverPath.lineTo(cx, y)
            y += 60f
        }
        paint.style = Paint.Style.STROKE
        paint.strokeWidth = 230f
        paint.color = Color.rgb(28, 132, 192)
        canvas.drawPath(riverPath, paint)
        paint.style = Paint.Style.FILL
    }

    private fun drawRoadsAndAirport(canvas: Canvas, world: GameWorld) {
        // Roads
        paint.style = Paint.Style.FILL
        paint.color = Color.rgb(48, 52, 60)
        for (r in world.map.roads) {
            canvas.drawRect(r.left, r.top, r.right, r.bottom, paint)
            if (r.width > r.height) {
                canvas.drawLine(r.left, r.centerY, r.right, r.centerY, roadLinePaint)
            } else {
                canvas.drawLine(r.centerX, r.top, r.centerX, r.bottom, roadLinePaint)
            }
        }

        // Bridges over Vice River
        for (b in world.map.bridges) {
            paint.color = Color.rgb(125, 130, 140)
            canvas.drawRect(b.left, b.top - 10f, b.right, b.bottom + 10f, paint)
            paint.color = Color.rgb(58, 62, 70)
            canvas.drawRect(b.left, b.top, b.right, b.bottom, paint)
            canvas.drawLine(b.left, b.centerY, b.right, b.centerY, roadLinePaint)
        }

        // Airport Runway
        val rw = world.map.airportRunway
        paint.color = Color.rgb(62, 66, 74)
        canvas.drawRect(rw.left, rw.top, rw.right, rw.bottom, paint)
        paint.color = Color.WHITE
        var rx = rw.left + 60f
        while (rx < rw.right - 60f) {
            canvas.drawRect(rx, rw.centerY - 6f, rx + 50f, rw.centerY + 6f, paint)
            rx += 110f
        }

        // Helipad
        val hp = world.map.helipadCenter
        paint.color = Color.rgb(70, 74, 82)
        canvas.drawCircle(hp.x, hp.y, 76f, paint)
        paint.style = Paint.Style.STROKE
        paint.strokeWidth = 6f
        paint.color = Color.rgb(255, 200, 40)
        canvas.drawCircle(hp.x, hp.y, 66f, paint)
        paint.style = Paint.Style.FILL
        textPaint.textSize = 48f
        textPaint.color = Color.rgb(255, 200, 40)
        canvas.drawText("H", hp.x - 16f, hp.y + 17f, textPaint)
    }

    private fun drawMissionZones(canvas: Canvas, world: GameWorld) {
        val pulse = 0.5f + 0.5f * sin(animTime * 4f)
        // Bank Vault Zone
        val bz = world.map.bankVaultZone
        paint.style = Paint.Style.STROKE
        paint.strokeWidth = 5f
        paint.color = Color.argb((150 + 105 * pulse).toInt(), 255, 215, 0)
        canvas.drawRect(bz.left, bz.top, bz.right, bz.bottom, paint)

        // Safehouse Dropoff Zone
        val sz = world.map.safehouseZone
        paint.color = Color.argb((150 + 105 * pulse).toInt(), 60, 235, 130)
        canvas.drawRect(sz.left, sz.top, sz.right, sz.bottom, paint)
        paint.style = Paint.Style.FILL
    }

    private fun drawProps(canvas: Canvas, world: GameWorld) {
        paint.style = Paint.Style.FILL
        for (p in world.map.props) {
            if (p.destroyed) continue
            paint.color = p.type.color
            when (p.type) {
                PropType.CRATE -> canvas.drawRect(
                    p.pos.x - p.type.radius, p.pos.y - p.type.radius,
                    p.pos.x + p.type.radius, p.pos.y + p.type.radius, paint
                )
                PropType.FUEL_BARREL -> {
                    canvas.drawCircle(p.pos.x, p.pos.y, p.type.radius, paint)
                    paint.color = Color.YELLOW
                    canvas.drawCircle(p.pos.x, p.pos.y, 6f, paint)
                }
                PropType.PALM_TREE -> {
                    paint.color = Color.rgb(120, 82, 48)
                    canvas.drawCircle(p.pos.x, p.pos.y, 8f, paint)
                    paint.color = p.type.color
                    canvas.drawCircle(p.pos.x, p.pos.y, p.type.radius + 8f, paint)
                }
                else -> canvas.drawCircle(p.pos.x, p.pos.y, p.type.radius, paint)
            }
        }
    }

    private fun drawPickups(canvas: Canvas, world: GameWorld) {
        for (p in world.pickups) {
            if (p.collected) continue
            paint.color = when (p.type) {
                PickupType.HEALTH -> Color.rgb(65, 225, 105)
                PickupType.ARMOR -> Color.rgb(65, 165, 255)
                PickupType.CASH -> Color.rgb(255, 215, 50)
                PickupType.RPG_AMMO -> Color.rgb(255, 95, 50)
            }
            canvas.drawCircle(p.pos.x, p.pos.y, 16f, paint)
            textPaint.textSize = 18f
            textPaint.color = Color.BLACK
            val label = when (p.type) {
                PickupType.HEALTH -> "+"
                PickupType.ARMOR -> "A"
                PickupType.CASH -> "$"
                PickupType.RPG_AMMO -> "R"
            }
            canvas.drawText(label, p.pos.x - 6f, p.pos.y + 6f, textPaint)
        }
    }

    private fun drawGroundVehicles(canvas: Canvas, world: GameWorld) {
        for (v in world.vehicles) {
            if (v.type.isFlying) continue
            drawVehicleBody(canvas, v)
        }
    }

    private fun drawFlyingVehicles(canvas: Canvas, world: GameWorld) {
        for (v in world.vehicles) {
            if (!v.type.isFlying) continue
            // Ground shadow
            paint.color = Color.argb(95, 0, 0, 0)
            val shadowOffset = 20f + v.altitude * 45f
            canvas.save()
            canvas.translate(v.pos.x + shadowOffset, v.pos.y + shadowOffset)
            canvas.rotate(Math.toDegrees(v.angle.toDouble()).toFloat())
            canvas.drawRect(-v.type.width * 0.45f, -v.type.height * 0.4f, v.type.width * 0.45f, v.type.height * 0.4f, paint)
            canvas.restore()

            val scale = 1f + v.altitude * 0.25f
            canvas.save()
            canvas.translate(v.pos.x, v.pos.y)
            canvas.scale(scale, scale)
            canvas.rotate(Math.toDegrees(v.angle.toDouble()).toFloat())

            paint.color = if (v.destroyed) Color.DKGRAY else v.type.primaryColor
            if (v.type.isPlane) {
                // Plane fuselage + wings
                canvas.drawRect(-v.type.width * 0.5f, -14f, v.type.width * 0.5f, 14f, paint)
                canvas.drawRect(-16f, -v.type.height * 0.5f, 18f, v.type.height * 0.5f, paint)
                paint.color = Color.rgb(120, 210, 255)
                canvas.drawRect(22f, -9f, 44f, 9f, paint)
            } else {
                // Helicopter body + rotor
                canvas.drawRect(-v.type.width * 0.42f, -18f, v.type.width * 0.35f, 18f, paint)
                paint.color = Color.rgb(120, 210, 255)
                canvas.drawRect(10f, -13f, 30f, 13f, paint)
                // Spinning rotor
                canvas.rotate(Math.toDegrees(v.rotorAngle.toDouble()).toFloat())
                paint.color = Color.argb(190, 220, 225, 230)
                canvas.drawRect(-58f, -4f, 58f, 4f, paint)
                canvas.drawRect(-4f, -58f, 4f, 58f, paint)
            }
            canvas.restore()
        }
    }

    private fun drawVehicleBody(canvas: Canvas, v: Vehicle) {
        canvas.save()
        canvas.translate(v.pos.x, v.pos.y)
        canvas.rotate(Math.toDegrees(v.angle.toDouble()).toFloat())

        val hw = v.type.width * 0.5f
        val hh = v.type.height * 0.5f

        paint.color = if (v.destroyed) Color.rgb(45, 45, 48) else v.type.primaryColor
        canvas.drawRoundRect(-hw, -hh, hw, hh, 10f, 10f, paint)

        // Windshield
        paint.color = Color.rgb(110, 185, 225)
        canvas.drawRect(hw * 0.2f, -hh * 0.72f, hw * 0.62f, hh * 0.72f, paint)

        // Police siren lightbar
        if (v.type == VehicleType.POLICE_CRUISER && !v.destroyed) {
            val flashRed = ((animTime * 8f).toInt() % 2 == 0)
            paint.color = if (flashRed) Color.RED else Color.BLUE
            canvas.drawRect(-8f, -hh * 0.65f, 6f, 0f, paint)
            paint.color = if (flashRed) Color.BLUE else Color.RED
            canvas.drawRect(-8f, 0f, 6f, hh * 0.65f, paint)
        }
        canvas.restore()
    }

    private fun drawPoliceNpcs(canvas: Canvas, world: GameWorld) {
        for (cop in world.policeNpcs) {
            if (cop.dead) continue
            paint.color = Color.rgb(40, 85, 210)
            canvas.drawCircle(cop.pos.x, cop.pos.y, cop.radius, paint)
            paint.color = Color.rgb(255, 210, 175)
            canvas.drawCircle(cop.pos.x, cop.pos.y, 9f, paint)
        }
    }

    private fun drawPlayer(canvas: Canvas, world: GameWorld) {
        val p = world.player
        if (p.vehicle != null) return

        if (p.isSwimming) {
            paint.style = Paint.Style.STROKE
            paint.strokeWidth = 3f
            paint.color = Color.argb(180, 215, 245, 255)
            canvas.drawCircle(p.pos.x, p.pos.y, p.radius + 6f + sin(p.swimAnimPhase) * 3f, paint)
            paint.style = Paint.Style.FILL
        }

        canvas.save()
        canvas.translate(p.pos.x, p.pos.y)
        canvas.rotate(Math.toDegrees(p.angle.toDouble()).toFloat())
        // Shoulders
        paint.color = Color.rgb(255, 70, 145)
        canvas.drawRoundRect(-12f, -16f, 12f, 16f, 8f, 8f, paint)
        // Head
        paint.color = Color.rgb(245, 200, 165)
        canvas.drawCircle(2f, 0f, 9f, paint)
        // Weapon barrel if on land
        if (!p.isSwimming) {
            paint.color = Color.DKGRAY
            canvas.drawRect(8f, 3f, 24f, 8f, paint)
        }
        canvas.restore()
    }

    private fun drawBuildings(canvas: Canvas, world: GameWorld) {
        for (b in world.map.buildings) {
            val r = b.rect
            // Wall / shadow
            paint.color = b.wallColor
            canvas.drawRect(r.left + b.heightFactor, r.top + b.heightFactor, r.right + b.heightFactor, r.bottom + b.heightFactor, paint)
            // Roof
            paint.color = b.roofColor
            canvas.drawRect(r.left, r.top, r.right, r.bottom, paint)

            textPaint.textSize = 24f
            textPaint.color = Color.argb(210, 255, 255, 255)
            val tw = textPaint.measureText(b.name)
            canvas.drawText(b.name, r.centerX - tw * 0.5f, r.centerY + 8f, textPaint)
        }
    }

    private fun drawProjectiles(canvas: Canvas, world: GameWorld) {
        for (pr in world.projectiles) {
            paint.color = if (pr.isRocket) Color.rgb(255, 110, 40) else if (pr.fromPlayer) Color.YELLOW else Color.RED
            canvas.drawCircle(pr.pos.x, pr.pos.y, if (pr.isRocket) 7f else 4f, paint)
        }
    }

    private fun drawParticles(canvas: Canvas, world: GameWorld) {
        for (pt in world.particles) {
            val ratio = (pt.life / pt.maxLife).coerceIn(0f, 1f)
            val alpha = (255 * ratio).toInt()
            paint.color = Color.argb(alpha, Color.red(pt.color), Color.green(pt.color), Color.blue(pt.color))
            if (pt.isRing) {
                paint.style = Paint.Style.STROKE
                paint.strokeWidth = 4f
                canvas.drawCircle(pt.pos.x, pt.pos.y, pt.size, paint)
                paint.style = Paint.Style.FILL
            } else {
                canvas.drawCircle(pt.pos.x, pt.pos.y, pt.size * ratio, paint)
            }
        }
    }

    private fun drawObjectiveArrow(canvas: Canvas, world: GameWorld, w: Float, h: Float) {
        val target = world.mission.targetPos ?: return
        val dist = world.player.pos.distTo(target)
        if (dist < 220f) return
        val ang = world.player.pos.angleTo(target)
        val cx = w * 0.5f + cos(ang) * 140f
        val cy = h * 0.5f + sin(ang) * 140f
        paint.color = Color.rgb(255, 215, 40)
        canvas.drawCircle(cx, cy, 10f, paint)
    }

    private fun drawMinimap(canvas: Canvas, world: GameWorld) {
        val mapSize = 180f
        val left = 24f
        val top = 24f
        val scaleX = mapSize / WorldMap.WIDTH
        val scaleY = mapSize / WorldMap.HEIGHT

        paint.style = Paint.Style.FILL
        paint.color = Color.argb(190, 18, 22, 30)
        canvas.drawRoundRect(left, top, left + mapSize, top + mapSize, 14f, 14f, paint)

        // Ocean on minimap
        paint.color = Color.rgb(22, 118, 178)
        canvas.drawRect(left, top + WorldMap.OCEAN_TOP_Y * scaleY, left + mapSize, top + mapSize, paint)

        // Buildings on minimap
        paint.color = Color.rgb(120, 130, 150)
        for (b in world.map.buildings) {
            canvas.drawRect(
                left + b.rect.left * scaleX,
                top + b.rect.top * scaleY,
                left + b.rect.right * scaleX,
                top + b.rect.bottom * scaleY,
                paint
            )
        }

        // Mission target blip
        world.mission.targetPos?.let { t ->
            paint.color = Color.YELLOW
            canvas.drawCircle(left + t.x * scaleX, top + t.y * scaleY, 5f, paint)
        }

        // Police blips
        paint.color = Color.RED
        for (v in world.vehicles) {
            if (!v.destroyed && v.isPoliceOwned) {
                canvas.drawCircle(left + v.pos.x * scaleX, top + v.pos.y * scaleY, 3.5f, paint)
            }
        }

        // Player blip
        paint.color = Color.rgb(65, 255, 130)
        canvas.drawCircle(left + world.player.pos.x * scaleX, top + world.player.pos.y * scaleY, 5f, paint)
    }
}
