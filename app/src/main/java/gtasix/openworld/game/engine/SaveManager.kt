package gtasix.openworld.game.engine

import android.content.Context

class SaveManager(context: Context) {
    private val prefs = context.getSharedPreferences("vice_save_data", Context.MODE_PRIVATE)

    fun save(world: GameWorld) {
        prefs.edit()
            .putInt("cash", world.player.cash)
            .putInt("completed_missions", world.mission.completedMissions)
            .putFloat("damage_mult", world.playerDamageMult)
            .putFloat("max_armor", world.playerMaxArmor)
            .apply()
    }

    fun load(world: GameWorld) {
        world.player.cash = prefs.getInt("cash", 500)
        world.mission.completedMissions = prefs.getInt("completed_missions", 0)
        world.playerDamageMult = prefs.getFloat("damage_mult", 1.0f)
        world.playerMaxArmor = prefs.getFloat("max_armor", 100f)
    }
}
