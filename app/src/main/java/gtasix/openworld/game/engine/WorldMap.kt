package gtasix.openworld.game.engine

import android.graphics.Color
import kotlin.math.sin

enum class PropType(
    val radius: Float,
    val maxHp: Float,
    val explosive: Boolean,
    val color: Int
) {
    CRATE(22f, 40f, false, Color.rgb(184, 134, 72)),
    FUEL_BARREL(18f, 30f, true, Color.rgb(220, 45, 45)),
    STREET_LAMP(12f, 50f, false, Color.rgb(190, 200, 210)),
    PALM_TREE(20f, 80f, false, Color.rgb(46, 160, 67)),
    BEACH_UMBRELLA(24f, 35f, false, Color.rgb(255, 110, 140))
}

data class DestructibleProp(
    val id: Int,
    val type: PropType,
    val pos: Vec2,
    var hp: Float = type.maxHp,
    var destroyed: Boolean = false
)

enum class BuildingStyle { SKYSCRAPER, APARTMENT, MINT_HOUSE, RED_ROOF_HOUSE }

data class Building(
    val rect: RectF2D,
    val name: String,
    val roofColor: Int,
    val wallColor: Int,
    val heightFactor: Float = 16f,
    val isBank: Boolean = false,
    val isSafehouse: Boolean = false,
    val style: BuildingStyle = BuildingStyle.SKYSCRAPER
)

class WorldMap {
    companion object {
        const val WIDTH = 12000f
        const val HEIGHT = 9600f
        const val BEACH_TOP_Y = 7600f
        const val OCEAN_TOP_Y = 8300f
    }

    val buildings = mutableListOf<Building>()
    val roads = mutableListOf<RectF2D>()
    val bridges = mutableListOf<RectF2D>()
    val props = mutableListOf<DestructibleProp>()

    // Key landmarks
    val bankVaultZone = RectF2D(1580f, 920f, 1780f, 1080f)
    val safehouseZone = RectF2D(440f, 1780f, 640f, 1960f)
    val airportRunway = RectF2D(7600f, 600f, 10800f, 920f)
    val helipadCenter = Vec2(8200f, 1450f)
    val playerSpawn = Vec2(1740f, 1320f)
    val spawnPad = RectF2D(1580f, 1260f, 1860f, 1410f)

    init {
        buildRoads()
        buildBridges()
        buildCityBuildings()
        buildProps()
    }

    private fun buildRoads() {
        // 7 Horizontal Avenues spanning the 12,000-unit metropolis
        val hY = listOf(620f, 1260f, 1960f, 3000f, 4200f, 5400f, 6600f)
        for (y in hY) {
            roads += RectF2D(200f, y, 11800f, y + 160f)
        }
        // 7 Vertical Boulevards down to Vice Beach
        val vX = listOf(520f, 1320f, 2220f, 3400f, 4600f, 7000f, 9200f)
        for (x in vX) {
            roads += RectF2D(x, 260f, x + 160f, 7560f)
        }
    }

    private fun buildBridges() {
        val bridgeYs = listOf(600f, 1240f, 1940f, 2980f, 4180f, 5380f, 6580f)
        for (by in bridgeYs) {
            val rx = riverCenterX(by + 80f)
            bridges += RectF2D(rx - 450f, by, rx + 450f, by + 200f)
        }
    }

    private fun buildCityBuildings() {
        // Vice City Bank (Heist Target)
        buildings += Building(
            rect = RectF2D(1540f, 820f, 1840f, 1060f),
            name = "VICE BANK",
            roofColor = Color.rgb(225, 228, 234),
            wallColor = Color.rgb(190, 196, 206),
            heightFactor = 30f,
            isBank = true,
            style = BuildingStyle.SKYSCRAPER
        )

        // Safehouse
        buildings += Building(
            rect = RectF2D(360f, 1660f, 620f, 1860f),
            name = "SAFEHOUSE",
            roofColor = Color.rgb(69, 184, 132),
            wallColor = Color.rgb(235, 236, 238),
            heightFactor = 12f,
            isSafehouse = true,
            style = BuildingStyle.MINT_HOUSE
        )

        // Core Downtown & Spawn Plaza blocks
        val blocks = mutableListOf(
            Building(RectF2D(760f, 1490f, 990f, 1660f), "VICE HOUSE", Color.rgb(69, 184, 132), Color.rgb(235, 236, 238), 11f, style = BuildingStyle.MINT_HOUSE),
            Building(RectF2D(760f, 1700f, 990f, 1900f), "PALM APTS", Color.rgb(220, 224, 230), Color.rgb(220, 224, 230), 18f, style = BuildingStyle.APARTMENT),
            Building(RectF2D(1020f, 1480f, 1260f, 1620f), "OCEAN SUITES", Color.rgb(228, 230, 234), Color.rgb(228, 230, 234), 22f, style = BuildingStyle.APARTMENT),
            Building(RectF2D(760f, 1020f, 1000f, 1210f), "CORNER VILLA", Color.rgb(69, 184, 132), Color.rgb(235, 236, 238), 11f, style = BuildingStyle.MINT_HOUSE),
            Building(RectF2D(1040f, 820f, 1260f, 1200f), "METRO TOWER", Color.rgb(225, 228, 234), Color.rgb(190, 196, 206), 34f, style = BuildingStyle.SKYSCRAPER),
            Building(RectF2D(1540f, 1490f, 1780f, 1720f), "BAYVIEW TOWER", Color.rgb(225, 228, 234), Color.rgb(190, 196, 206), 36f, style = BuildingStyle.SKYSCRAPER),
            Building(RectF2D(1540f, 1760f, 1790f, 1910f), "COASTAL VILLA", Color.rgb(201, 59, 59), Color.rgb(235, 236, 238), 11f, style = BuildingStyle.RED_ROOF_HOUSE),
            Building(RectF2D(1120f, 2170f, 1340f, 2320f), "BEACH HOUSE", Color.rgb(69, 184, 132), Color.rgb(235, 236, 238), 10f, style = BuildingStyle.MINT_HOUSE),
            Building(RectF2D(1560f, 2170f, 1820f, 2320f), "BOARDWALK APTS", Color.rgb(220, 224, 230), Color.rgb(220, 224, 230), 17f, style = BuildingStyle.APARTMENT),
            Building(RectF2D(760f, 300f, 1220f, 540f), "NEON PLAZA", Color.rgb(225, 228, 234), Color.rgb(190, 196, 206), 32f, style = BuildingStyle.SKYSCRAPER),
            Building(RectF2D(1560f, 300f, 1920f, 540f), "CORP TOWER", Color.rgb(225, 228, 234), Color.rgb(190, 196, 206), 38f, style = BuildingStyle.SKYSCRAPER)
        )

        // Procedurally populate Suburban Villas, Apartments & Skyscrapers across the 10x map grid
        val gridXs = listOf(2550f, 3750f, 4950f, 7400f, 9600f)
        val gridYs = listOf(2300f, 3350f, 4550f, 5750f, 6950f)
        for ((xi, gx) in gridXs.withIndex()) {
            for ((yi, gy) in gridYs.withIndex()) {
                val mod = (xi * 3 + yi) % 4
                when (mod) {
                    0 -> blocks += Building(RectF2D(gx, gy, gx + 320f, gy + 260f), "VICE TOWER", Color.rgb(225, 228, 234), Color.rgb(190, 196, 206), 34f, style = BuildingStyle.SKYSCRAPER)
                    1 -> blocks += Building(RectF2D(gx, gy, gx + 280f, gy + 220f), "MIDTOWN APTS", Color.rgb(220, 224, 230), Color.rgb(220, 224, 230), 19f, style = BuildingStyle.APARTMENT)
                    2 -> blocks += Building(RectF2D(gx, gy, gx + 240f, gy + 190f), "PALM VILLA", Color.rgb(69, 184, 132), Color.rgb(235, 236, 238), 11f, style = BuildingStyle.MINT_HOUSE)
                    else -> blocks += Building(RectF2D(gx, gy, gx + 240f, gy + 190f), "SUNSET VILLA", Color.rgb(201, 59, 59), Color.rgb(235, 236, 238), 11f, style = BuildingStyle.RED_ROOF_HOUSE)
                }
            }
        }

        // Airport Control Tower & Hangar
        blocks += Building(RectF2D(7600f, 1100f, 7860f, 1340f), "ATC TOWER", Color.rgb(225, 228, 234), Color.rgb(190, 196, 206), 40f, style = BuildingStyle.SKYSCRAPER)
        blocks += Building(RectF2D(8600f, 1100f, 9100f, 1380f), "JET HANGAR", Color.rgb(210, 214, 220), Color.rgb(170, 176, 186), 16f, style = BuildingStyle.APARTMENT)

        buildings.addAll(blocks)
    }

    private fun buildProps() {
        var nextId = 1
        // Explosive fuel barrels near bank, docks, airport, and intersections
        val barrelSpots = listOf(
            Vec2(1510f, 950f), Vec2(1870f, 960f), Vec2(7520f, 960f),
            Vec2(7580f, 960f), Vec2(1280f, 1460f), Vec2(2460f, 1460f),
            Vec2(3360f, 3040f), Vec2(4560f, 4240f), Vec2(6960f, 5440f)
        )
        for (p in barrelSpots) {
            props += DestructibleProp(nextId++, PropType.FUEL_BARREL, p)
        }

        // Crates around bank & docks
        val crateSpots = listOf(
            Vec2(1500f, 880f), Vec2(1500f, 920f), Vec2(1880f, 880f),
            Vec2(2440f, 1520f), Vec2(2440f, 1570f), Vec2(7540f, 1080f)
        )
        for (p in crateSpots) {
            props += DestructibleProp(nextId++, PropType.CRATE, p)
        }

        // Palm trees along main Downtown avenues & Vice Beach
        var avX = 480f
        while (avX < 4800f) {
            props += DestructibleProp(nextId++, PropType.PALM_TREE, Vec2(avX, 1245f))
            props += DestructibleProp(nextId++, PropType.PALM_TREE, Vec2(avX + 260f, 1945f))
            avX += 520f
        }
        var x = 320f
        while (x < 11650f) {
            props += DestructibleProp(nextId++, PropType.PALM_TREE, Vec2(x, BEACH_TOP_Y + 80f))
            if ((x.toInt() / 360) % 2 == 0) {
                props += DestructibleProp(nextId++, PropType.BEACH_UMBRELLA, Vec2(x + 140f, BEACH_TOP_Y + 260f))
            }
            x += 360f
        }

        // Street lamps along main avenues
        var lx = 400f
        while (lx < 11200f) {
            props += DestructibleProp(nextId++, PropType.STREET_LAMP, Vec2(lx, 1245f))
            props += DestructibleProp(nextId++, PropType.STREET_LAMP, Vec2(lx, 1945f))
            props += DestructibleProp(nextId++, PropType.STREET_LAMP, Vec2(lx, 2985f))
            lx += 550f
        }
    }

    /** Winding Vice River centerline X for a given Y */
    fun riverCenterX(y: Float): Float {
        return 5800f + sin(y * 0.0009f) * 480f
    }

    fun isWater(x: Float, y: Float): Boolean {
        if (y >= OCEAN_TOP_Y) return true
        if (y < OCEAN_TOP_Y) {
            for (b in bridges) {
                if (b.contains(x, y)) return false
            }
            val rx = riverCenterX(y)
            if (kotlin.math.abs(x - rx) < 165f) return true
        }
        return false
    }

    fun isRoad(x: Float, y: Float): Boolean {
        for (r in roads) {
            if (r.contains(x, y)) return true
        }
        return false
    }

    fun groundHeightAt(x: Float, y: Float): Float {
        for (b in bridges) {
            if (b.contains(x, y)) return 8.6f
        }
        return if (isRoad(x, y)) 0.6f else 0.2f
    }
}
