package gtasix.openworld.game

import android.content.Context
import android.graphics.Color
import android.os.Bundle
import android.widget.CheckBox
import android.widget.TextView
import androidx.appcompat.app.AppCompatActivity
import gtasix.openworld.game.databinding.ActivityPlanBinding

class PlanActivity : AppCompatActivity() {

    private lateinit var binding: ActivityPlanBinding

    private data class PlanItem(val key: String, val label: String, val defaultDone: Boolean)

    private val sections = listOf(
        "Phase 1: Core Engine & Open World (Completed)" to listOf(
            PlanItem("p1_gradle", "Android Kotlin project (gtasix.openworld.game) with inbuilt Android SDK", true),
            PlanItem("p1_engine", "60 FPS SurfaceView game loop & 2D/2.5D physics engine (Math2D, GameWorld)", true),
            PlanItem("p1_map", "Open World Map: Vice Beach, Ocean, Winding River, Bridges, Roads, Airport", true),
            PlanItem("p1_swim", "Player movement & automatic Swimming physics + water ripples", true),
            PlanItem("p1_guns", "Weapons & Destruction: Pistol, SMG, Shotgun, RPG-7 + Explosive Barrels/Crates", true),
            PlanItem("p1_cars", "Drivable Cars: Sports Car, Muscle Car, Armored Van, VCPD Cruiser", true),
            PlanItem("p1_air", "Flyable Helicopter (rotor + strafe) & Plane (runway takeoff + flight)", true),
            PlanItem("p1_police", "1-5 Star Police Chase AI (Cruisers, On-foot Cops, Police Helicopters)", true),
            PlanItem("p1_heist", "Missions: Vice Beach Patrol, Vice Bank Heist (Vault + Escape), Skyfall Escape", true),
            PlanItem("p1_hud", "GTA HUD, Minimap Radar, Virtual Joystick & In-App Plan Page", true),
            PlanItem("p1_3d", "3D Third-Person OpenGL ES Engine, Neon Textures, 3D Buildings & Vehicles", true),
            PlanItem("p1_aab", "Signed Play Store App Bundle (.aab) & 3D Play Console Assets", true)
        ),
        "Phase 2: Audio, Shop, Traffic & Boats (Completed)" to listOf(
            PlanItem("p2_audio", "Inbuilt AudioTrack SFX (gunshots, explosions, cash) & Vice Radio", true),
            PlanItem("p2_save", "Persistent Save/Load (Cash, Missions, Weapon & Armor Upgrades)", true),
            PlanItem("p2_shop", "Ammu-Nation Weapon Shop & Vehicle Garage Spawner", true),
            PlanItem("p2_traffic", "Ambient Civilian NPCs & AI Traffic Cars on city roads", true),
            PlanItem("p2_boat", "Drivable Speedboat & Jet Ski on Vice River & Ocean", true)
        ),
        "Phase 3: 10x World & HD Textures (v2.0.0 Completed)" to listOf(
            PlanItem("p3_map10x", "10x Open World (12000x9600) with 6 Districts, 7 Bridges & Airport", true),
            PlanItem("p3_hdtex", "1024x1024 Realistic PNG Textures & UV-mapped .obj Characters", true),
            PlanItem("p3_radar", "Player-centered Tactical Minimap & 3D Distance Culling", true)
        ),
        "Phase 4: Future Expansion" to listOf(
            PlanItem("p4_coop", "Local Wi-Fi / Co-op Bank Heist Mode", false),
            PlanItem("p4_weather", "Dynamic Day/Night & Rainstorm Weather Cycle", false)
        )
    )

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        binding = ActivityPlanBinding.inflate(layoutInflater)
        setContentView(binding.root)

        val prefs = getSharedPreferences("plan_progress", Context.MODE_PRIVATE)

        binding.btnBackToGame.setOnClickListener { finish() }

        for ((sectionTitle, items) in sections) {
            val header = TextView(this).apply {
                text = sectionTitle
                setTextColor(Color.parseColor("#38BDF8"))
                textSize = 16f
                setPadding(0, 18, 0, 8)
            }
            binding.planChecklistContainer.addView(header)

            for (item in items) {
                val cb = CheckBox(this).apply {
                    text = item.label
                    isChecked = prefs.getBoolean(item.key, item.defaultDone)
                    setTextColor(Color.parseColor("#E2E8F0"))
                    textSize = 14f
                    setOnCheckedChangeListener { _, checked ->
                        prefs.edit().putBoolean(item.key, checked).apply()
                    }
                }
                binding.planChecklistContainer.addView(cb)
            }
        }
    }
}
