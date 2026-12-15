package gtasix.openworld.game.engine

import android.graphics.Color

enum class WeaponType(
    val displayName: String,
    val cooldown: Float,
    val damage: Float,
    val speed: Float,
    val pellets: Int,
    val spreadRad: Float,
    val explosionRadius: Float,
    val isRocket: Boolean
) {
    PISTOL("Pistol", 0.30f, 26f, 1150f, 1, 0.04f, 0f, false),
    SMG("SMG", 0.10f, 16f, 1250f, 1, 0.10f, 0f, false),
    SHOTGUN("Shotgun", 0.65f, 18f, 1050f, 5, 0.24f, 0f, false),
    RPG("RPG-7", 1.25f, 140f, 780f, 1, 0.02f, 130f, true)
}

enum class VehicleType(
    val displayName: String,
    val width: Float,
    val height: Float,
    val maxSpeed: Float,
    val accel: Float,
    val turnRate: Float,
    val maxHp: Float,
    val isFlying: Boolean,
    val isPlane: Boolean,
    val primaryColor: Int,
    val isBoat: Boolean = false
) {
    SPORTS_CAR("Vice GT", 76f, 38f, 560f, 480f, 3.2f, 140f, false, false, Color.rgb(255, 56, 112)),
    MUSCLE_CAR("Sabre V8", 80f, 40f, 490f, 420f, 2.8f, 180f, false, false, Color.rgb(255, 165, 32)),
    MOTORCYCLE("PCJ-600 Bike", 52f, 20f, 610f, 540f, 4.0f, 100f, false, false, Color.rgb(255, 70, 40)),
    POLICE_CRUISER("VCPD Cruiser", 78f, 38f, 540f, 460f, 3.1f, 160f, false, false, Color.rgb(34, 48, 86)),
    ARMORED_VAN("Heist Van", 92f, 44f, 390f, 300f, 2.2f, 320f, false, false, Color.rgb(74, 84, 96)),
    HELICOPTER("Buzzard Heli", 96f, 44f, 460f, 380f, 3.4f, 240f, true, false, Color.rgb(52, 68, 56)),
    PLANE("Vice Jet", 118f, 96f, 760f, 360f, 2.2f, 220f, true, true, Color.rgb(235, 240, 248)),
    SPEEDBOAT("Vice Speedboat", 90f, 38f, 520f, 440f, 3.0f, 170f, false, false, Color.rgb(0, 210, 225), true),
    JET_SKI("Sea Shark", 58f, 26f, 580f, 520f, 3.8f, 110f, false, false, Color.rgb(255, 220, 40), true)
}

data class Vehicle(
    val id: Int,
    val type: VehicleType,
    val pos: Vec2,
    var angle: Float = 0f,
    var speed: Float = 0f,
    var altitude: Float = 0f, // 0 = ground, 1 = full flight
    var rotorAngle: Float = 0f,
    var hp: Float = type.maxHp,
    var destroyed: Boolean = false,
    var isPoliceOwned: Boolean = false,
    var isTraffic: Boolean = false,
    var fireCooldown: Float = 0f
) {
    val radius: Float get() = type.height * 0.6f
}

data class CivilianNpc(
    val id: Int,
    val pos: Vec2,
    var angle: Float = 0f,
    val shirtColor: Int,
    var walkTimer: Float = 2f,
    var hp: Float = 60f,
    var isHostile: Boolean = false,
    var punchTimer: Float = 0f,
    var punchCooldown: Float = 0f,
    var dead: Boolean = false
) {
    val radius: Float = 15f
}

data class Player(
    val pos: Vec2,
    var angle: Float = 0f,
    var hp: Float = 100f,
    var maxHp: Float = 100f,
    var armor: Float = 50f,
    var cash: Int = 500,
    var weapon: WeaponType = WeaponType.PISTOL,
    var fireTimer: Float = 0f,
    var isSwimming: Boolean = false,
    var swimAnimPhase: Float = 0f,
    var vehicle: Vehicle? = null,
    var wantedStars: Int = 0,
    var wantedTimer: Float = 0f,
    var isLucy: Boolean = true,
    var punchTimer: Float = 0f
) {
    val radius: Float = 18f
}

data class PoliceNpc(
    val id: Int,
    val pos: Vec2,
    var angle: Float = 0f,
    var hp: Float = 65f,
    var fireCooldown: Float = 0.8f,
    var dead: Boolean = false
) {
    val radius: Float = 17f
}

data class Projectile(
    val pos: Vec2,
    val vel: Vec2,
    val damage: Float,
    val explosionRadius: Float,
    val fromPlayer: Boolean,
    val isRocket: Boolean,
    var life: Float = 1.6f
)

data class Particle(
    val pos: Vec2,
    val vel: Vec2,
    val color: Int,
    var size: Float,
    var life: Float,
    val maxLife: Float,
    val isRing: Boolean = false
)

enum class PickupType { HEALTH, ARMOR, CASH, RPG_AMMO }

data class Pickup(
    val pos: Vec2,
    val type: PickupType,
    var collected: Boolean = false
)

enum class MissionId {
    VICE_BEACH_PATROL,
    BANK_HEIST,
    SKYFALL_ESCAPE,
    FREE_ROAM
}

data class MissionState(
    var currentMission: MissionId = MissionId.VICE_BEACH_PATROL,
    var stage: Int = 0,
    var vaultProgress: Float = 0f,
    var title: String = "Mission 1: Vice Beach Patrol",
    var objectiveText: String = "Swim in the Ocean/River or steal a car & head to Vice Bank",
    var targetPos: Vec2? = null,
    var completedMissions: Int = 0
)
