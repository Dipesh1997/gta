package gtasix.openworld.game

import android.annotation.SuppressLint
import android.content.Intent
import android.os.Bundle
import android.view.MotionEvent
import android.widget.Toast
import androidx.appcompat.app.AlertDialog
import androidx.appcompat.app.AppCompatActivity
import androidx.core.view.WindowCompat
import androidx.core.view.WindowInsetsCompat
import androidx.core.view.WindowInsetsControllerCompat
import gtasix.openworld.game.databinding.ActivityMainBinding
import gtasix.openworld.game.engine.SaveManager
import gtasix.openworld.game.engine.VehicleType

class MainActivity : AppCompatActivity() {

    private lateinit var binding: ActivityMainBinding
    private lateinit var saveManager: SaveManager

    @SuppressLint("ClickableViewAccessibility")
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        binding = ActivityMainBinding.inflate(layoutInflater)
        setContentView(binding.root)
        hideSystemBars()

        val world = binding.gameSurface.world
        saveManager = SaveManager(this)
        saveManager.load(world)
        binding.minimapView.world = world

        binding.cardLucy.setOnClickListener {
            synchronized(world) { world.player.isLucy = true }
            binding.characterMenu.visibility = android.view.View.GONE
        }
        binding.cardJackson.setOnClickListener {
            synchronized(world) { world.player.isLucy = false }
            binding.characterMenu.visibility = android.view.View.GONE
        }

        binding.moveJoystick.onMoveListener = { dx, dy ->
            world.rawStick.x = dx
            world.rawStick.y = dy
        }

        binding.btnFire.setOnTouchListener { _, event ->
            when (event.actionMasked) {
                MotionEvent.ACTION_DOWN, MotionEvent.ACTION_MOVE -> {
                    world.isFiring = true
                    true
                }
                MotionEvent.ACTION_UP, MotionEvent.ACTION_CANCEL -> {
                    world.isFiring = false
                    true
                }
                else -> false
            }
        }

        binding.btnWeapon.setOnClickListener {
            synchronized(world) { world.cycleWeapon() }
        }

        binding.btnPunch.setOnClickListener {
            synchronized(world) { world.punchMelee() }
        }

        binding.btnSprint.setOnTouchListener { _, event ->
            when (event.actionMasked) {
                MotionEvent.ACTION_DOWN, MotionEvent.ACTION_MOVE -> { world.isSprinting = true; true }
                MotionEvent.ACTION_UP, MotionEvent.ACTION_CANCEL -> { world.isSprinting = false; true }
                else -> false
            }
        }

        binding.btnAim.setOnTouchListener { _, event ->
            when (event.actionMasked) {
                MotionEvent.ACTION_DOWN, MotionEvent.ACTION_MOVE -> { world.isAiming = true; true }
                MotionEvent.ACTION_UP, MotionEvent.ACTION_CANCEL -> { world.isAiming = false; true }
                else -> false
            }
        }

        binding.btnGas.setOnTouchListener { _, event ->
            when (event.actionMasked) {
                MotionEvent.ACTION_DOWN, MotionEvent.ACTION_MOVE -> { world.isGasPressed = true; true }
                MotionEvent.ACTION_UP, MotionEvent.ACTION_CANCEL -> { world.isGasPressed = false; true }
                else -> false
            }
        }

        binding.btnBrake.setOnTouchListener { _, event ->
            when (event.actionMasked) {
                MotionEvent.ACTION_DOWN, MotionEvent.ACTION_MOVE -> { world.isBrakePressed = true; true }
                MotionEvent.ACTION_UP, MotionEvent.ACTION_CANCEL -> { world.isBrakePressed = false; true }
                else -> false
            }
        }

        binding.btnUp.setOnTouchListener { _, event ->
            when (event.actionMasked) {
                MotionEvent.ACTION_DOWN, MotionEvent.ACTION_MOVE -> { world.isAscendPressed = true; true }
                MotionEvent.ACTION_UP, MotionEvent.ACTION_CANCEL -> { world.isAscendPressed = false; true }
                else -> false
            }
        }

        binding.btnDown.setOnTouchListener { _, event ->
            when (event.actionMasked) {
                MotionEvent.ACTION_DOWN, MotionEvent.ACTION_MOVE -> { world.isDescendPressed = true; true }
                MotionEvent.ACTION_UP, MotionEvent.ACTION_CANCEL -> { world.isDescendPressed = false; true }
                else -> false
            }
        }

        binding.btnVehicle.setOnClickListener {
            synchronized(world) { world.toggleEnterExitVehicle() }
        }

        binding.btnPlan.setOnClickListener {
            saveManager.save(world)
            startActivity(Intent(this, PlanActivity::class.java))
        }

        binding.btnDayNight.setOnClickListener {
            synchronized(world) {
                world.isNightMode = !world.isNightMode
                binding.btnDayNight.text = if (world.isNightMode) "NIGHT" else "DAY ☀"
            }
        }

        binding.btnRadio.setOnClickListener {
            val on = world.audio.toggleRadio()
            binding.btnRadio.text = if (on) "FM ON" else "FM ♫"
        }

        binding.btnShop.setOnClickListener {
            val options = arrayOf(
                "Refill Armor & HP ($250)",
                "Upgrade Gun Damage +25% ($1000)",
                "Spawn Vice GT Sports Car ($500)",
                "Spawn Sea Shark Jet Ski ($500)",
                "Spawn Buzzard Helicopter ($1200)",
                "Save Progress Now"
            )
            AlertDialog.Builder(this)
                .setTitle("Ammu-Nation & Garage (Cash: $${world.player.cash})")
                .setItems(options) { _, which ->
                    val ok = synchronized(world) {
                        when (which) {
                            0 -> world.buyArmor()
                            1 -> world.buyDamageUpgrade()
                            2 -> world.spawnGarageVehicle(VehicleType.SPORTS_CAR)
                            3 -> world.spawnGarageVehicle(VehicleType.JET_SKI)
                            4 -> world.spawnGarageVehicle(VehicleType.HELICOPTER)
                            5 -> {
                                saveManager.save(world)
                                true
                            }
                            else -> false
                        }
                    }
                    val msg = if (ok) "Done!" else "Not enough cash!"
                    Toast.makeText(this, msg, Toast.LENGTH_SHORT).show()
                    saveManager.save(world)
                }
                .setNegativeButton("Close", null)
                .show()
        }

        binding.gameSurface.onHudUpdate = { hud ->
            binding.tvMissionTitle.text = hud.missionTitle
            binding.tvMissionObjective.text = hud.missionObjective
            binding.tvCash.text = "$${hud.cash}"
            binding.pbHealth.progress = hud.hp
            binding.pbArmor.progress = hud.armor
            binding.tvHealthArmor.text = "HP ${hud.hp} | ARM ${hud.armor}"

            val stars = buildString {
                repeat(hud.wantedStars) { append("★") }
                repeat(5 - hud.wantedStars) { append("☆") }
            }
            binding.tvWantedStars.text = stars

            val mode = when {
                hud.vehicleName != null -> hud.vehicleName
                hud.isSwimming -> "Swimming"
                else -> "On Foot"
            }
            binding.tvStatus.text = "${hud.weaponName} | $mode"

            // Context-aware vehicle controls (FM Radio stays visible in all modes!)
            val inVehicle = hud.vehicleName != null
            val flying = inVehicle && hud.isFlying
            binding.btnPunch.visibility = if (!inVehicle) android.view.View.VISIBLE else android.view.View.GONE
            binding.btnSprint.visibility = if (!inVehicle) android.view.View.VISIBLE else android.view.View.GONE
            binding.btnAim.visibility = if (!inVehicle) android.view.View.VISIBLE else android.view.View.GONE
            binding.btnWeapon.visibility = if (!inVehicle) android.view.View.VISIBLE else android.view.View.GONE
            binding.btnFire.visibility = if (!inVehicle || flying) android.view.View.VISIBLE else android.view.View.GONE
            binding.btnGas.visibility = if (inVehicle) android.view.View.VISIBLE else android.view.View.GONE
            binding.btnBrake.visibility = if (inVehicle && !flying) android.view.View.VISIBLE else android.view.View.GONE
            binding.btnUp.visibility = if (flying) android.view.View.VISIBLE else android.view.View.GONE
            binding.btnDown.visibility = if (flying) android.view.View.VISIBLE else android.view.View.GONE
            binding.btnVehicle.text = if (inVehicle) "EXIT" else "DRIVE\nSTEAL"

            binding.minimapView.invalidate()
        }
    }

    override fun onResume() {
        super.onResume()
        binding.gameSurface.startLoop()
    }

    override fun onPause() {
        super.onPause()
        saveManager.save(binding.gameSurface.world)
        binding.gameSurface.world.audio.stopRadioLoop()
        binding.gameSurface.stopLoop()
    }

    private fun hideSystemBars() {
        WindowCompat.setDecorFitsSystemWindows(window, false)
        WindowInsetsControllerCompat(window, binding.root).apply {
            hide(WindowInsetsCompat.Type.systemBars())
            systemBarsBehavior = WindowInsetsControllerCompat.BEHAVIOR_SHOW_TRANSIENT_BARS_BY_SWIPE
        }
    }
}
