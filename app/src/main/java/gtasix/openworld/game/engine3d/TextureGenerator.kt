package gtasix.openworld.game.engine3d

import android.content.Context
import android.graphics.Bitmap
import android.graphics.BitmapFactory
import android.graphics.Canvas
import android.graphics.Color
import android.graphics.Paint
import android.opengl.GLES20
import android.opengl.GLUtils

class TextureAtlas(context: Context) {
    val buildingTex: Int
    val apartmentTex: Int
    val roadTex: Int
    val waterTex: Int
    val sandTex: Int
    val grassTex: Int
    val headTex: Int
    val torsoPlayerTex: Int
    val torsoPoliceTex: Int
    val torsoCivTex: Int
    val armSkinTex: Int
    val legJeansTex: Int

    init {
        buildingTex = loadAssetTexture(context, "textures/skyscraper_glass.png")
        apartmentTex = loadAssetTexture(context, "textures/brick_apartment.png")
        roadTex = loadAssetTexture(context, "textures/asphalt_road.png")
        waterTex = loadAssetTexture(context, "textures/ocean_water.png")
        sandTex = loadAssetTexture(context, "textures/beach_sand.png")
        grassTex = loadAssetTexture(context, "textures/city_grass.png")

        headTex = uploadBitmap(createHeadBitmap())
        torsoPlayerTex = uploadBitmap(createTorsoPlayerBitmap())
        torsoPoliceTex = uploadBitmap(createTorsoPoliceBitmap())
        torsoCivTex = uploadBitmap(createTorsoCivBitmap())
        armSkinTex = uploadBitmap(createArmSkinBitmap())
        legJeansTex = uploadBitmap(createLegJeansBitmap())
    }

    private fun loadAssetTexture(context: Context, assetPath: String): Int {
        val bmp = context.assets.open(assetPath).use { BitmapFactory.decodeStream(it) }
        return uploadBitmap(bmp)
    }

    private fun uploadBitmap(bmp: Bitmap): Int {
        val ids = IntArray(1)
        GLES20.glGenTextures(1, ids, 0)
        GLES20.glBindTexture(GLES20.GL_TEXTURE_2D, ids[0])
        GLES20.glTexParameteri(GLES20.GL_TEXTURE_2D, GLES20.GL_TEXTURE_MIN_FILTER, GLES20.GL_LINEAR_MIPMAP_LINEAR)
        GLES20.glTexParameteri(GLES20.GL_TEXTURE_2D, GLES20.GL_TEXTURE_MAG_FILTER, GLES20.GL_LINEAR)
        GLES20.glTexParameteri(GLES20.GL_TEXTURE_2D, GLES20.GL_TEXTURE_WRAP_S, GLES20.GL_REPEAT)
        GLES20.glTexParameteri(GLES20.GL_TEXTURE_2D, GLES20.GL_TEXTURE_WRAP_T, GLES20.GL_REPEAT)
        GLUtils.texImage2D(GLES20.GL_TEXTURE_2D, 0, bmp, 0)
        GLES20.glGenerateMipmap(GLES20.GL_TEXTURE_2D)
        bmp.recycle()
        return ids[0]
    }

    private fun createHeadBitmap(): Bitmap {
        val bmp = Bitmap.createBitmap(256, 256, Bitmap.Config.ARGB_8888)
        val c = Canvas(bmp)
        c.drawColor(Color.rgb(236, 186, 148))
        val p = Paint(Paint.ANTI_ALIAS_FLAG)
        p.color = Color.rgb(34, 24, 20)
        c.drawRect(0f, 0f, 256f, 68f, p)
        c.drawRect(0f, 0f, 76f, 195f, p)
        c.drawRect(180f, 0f, 256f, 195f, p)
        p.color = Color.rgb(42, 30, 24)
        c.drawRect(102f, 94f, 120f, 100f, p)
        c.drawRect(136f, 94f, 154f, 100f, p)
        p.color = Color.WHITE
        c.drawCircle(111f, 112f, 6f, p)
        c.drawCircle(145f, 112f, 6f, p)
        p.color = Color.rgb(48, 82, 120)
        c.drawCircle(111f, 112f, 3.5f, p)
        c.drawCircle(145f, 112f, 3.5f, p)
        p.color = Color.BLACK
        c.drawCircle(111f, 112f, 1.8f, p)
        c.drawCircle(145f, 112f, 1.8f, p)
        p.color = Color.rgb(206, 152, 118)
        c.drawRect(125f, 114f, 131f, 146f, p)
        p.color = Color.rgb(184, 104, 96)
        c.drawRect(114f, 166f, 142f, 173f, p)
        p.color = Color.argb(45, 40, 30, 25)
        c.drawRect(86f, 178f, 170f, 256f, p)
        return bmp
    }

    private fun createTorsoPlayerBitmap(): Bitmap {
        val bmp = Bitmap.createBitmap(256, 256, Bitmap.Config.ARGB_8888)
        val c = Canvas(bmp)
        c.drawColor(Color.rgb(215, 48, 118))
        val p = Paint()
        p.color = Color.rgb(240, 244, 248)
        c.drawRect(108f, 24f, 148f, 224f, p)
        p.color = Color.rgb(150, 28, 82)
        c.drawRect(98f, 24f, 108f, 224f, p)
        c.drawRect(148f, 24f, 158f, 224f, p)
        p.color = Color.rgb(236, 186, 148)
        c.drawRect(0f, 0f, 256f, 26f, p)
        p.color = Color.rgb(28, 28, 32)
        c.drawRect(0f, 224f, 256f, 256f, p)
        p.color = Color.rgb(200, 208, 218)
        c.drawRect(118f, 228f, 138f, 250f, p)
        return bmp
    }

    private fun createTorsoPoliceBitmap(): Bitmap {
        val bmp = Bitmap.createBitmap(256, 256, Bitmap.Config.ARGB_8888)
        val c = Canvas(bmp)
        c.drawColor(Color.rgb(32, 62, 138))
        val p = Paint()
        p.color = Color.rgb(236, 186, 148)
        c.drawRect(0f, 0f, 256f, 24f, p)
        p.color = Color.rgb(20, 24, 34)
        c.drawRect(122f, 24f, 134f, 160f, p)
        p.color = Color.rgb(255, 210, 45)
        c.drawCircle(146f, 82f, 10f, p)
        p.color = Color.rgb(20, 20, 24)
        c.drawRect(0f, 220f, 256f, 256f, p)
        return bmp
    }

    private fun createTorsoCivBitmap(): Bitmap {
        val bmp = Bitmap.createBitmap(256, 256, Bitmap.Config.ARGB_8888)
        val c = Canvas(bmp)
        c.drawColor(Color.rgb(235, 235, 240))
        val p = Paint()
        p.color = Color.rgb(236, 186, 148)
        c.drawRect(0f, 0f, 256f, 24f, p)
        p.color = Color.rgb(180, 180, 190)
        c.drawRect(125f, 24f, 131f, 224f, p)
        p.color = Color.rgb(36, 36, 40)
        c.drawRect(0f, 224f, 256f, 256f, p)
        return bmp
    }

    private fun createArmSkinBitmap(): Bitmap {
        val bmp = Bitmap.createBitmap(128, 128, Bitmap.Config.ARGB_8888)
        val c = Canvas(bmp)
        val p = Paint()
        p.color = Color.rgb(220, 220, 225)
        c.drawRect(0f, 0f, 128f, 44f, p)
        p.color = Color.rgb(236, 186, 148)
        c.drawRect(0f, 44f, 128f, 128f, p)
        p.color = Color.rgb(50, 55, 65)
        c.drawRect(0f, 94f, 128f, 102f, p)
        return bmp
    }

    private fun createLegJeansBitmap(): Bitmap {
        val bmp = Bitmap.createBitmap(128, 128, Bitmap.Config.ARGB_8888)
        val c = Canvas(bmp)
        val p = Paint()
        p.color = Color.rgb(42, 64, 102)
        c.drawRect(0f, 0f, 128f, 104f, p)
        p.color = Color.rgb(32, 48, 80)
        c.drawRect(60f, 0f, 68f, 104f, p)
        p.color = Color.rgb(30, 32, 38)
        c.drawRect(0f, 104f, 128f, 120f, p)
        p.color = Color.rgb(240, 242, 245)
        c.drawRect(0f, 120f, 128f, 128f, p)
        return bmp
    }
}
