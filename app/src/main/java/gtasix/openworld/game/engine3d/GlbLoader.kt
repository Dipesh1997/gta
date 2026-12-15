package gtasix.openworld.game.engine3d

import android.content.Context
import android.graphics.BitmapFactory
import android.graphics.Color
import android.opengl.GLES20
import android.opengl.GLUtils
import org.json.JSONObject
import java.nio.ByteBuffer
import java.nio.ByteOrder

data class GlbPart(
    val mesh: Mesh3D,
    val textureId: Int,
    val tintColor: Int
)

class GlbModel(val parts: List<GlbPart>)

object GlbLoader {

    fun loadFromAssets(context: Context, assetPath: String): GlbModel {
        val bytes = context.assets.open(assetPath).use { it.readBytes() }
        val header = ByteBuffer.wrap(bytes).order(ByteOrder.LITTLE_ENDIAN)
        val magic = header.getInt(0)
        require(magic == 0x46546C67) { "Invalid GLB magic" }

        val jsonLen = header.getInt(12)
        val jsonStr = String(bytes, 20, jsonLen, Charsets.UTF_8)
        val root = JSONObject(jsonStr)

        // Chunk 1 (BIN) starts after 12 + 8 + jsonLen (padded to 4 bytes)
        val binHeaderOffset = 20 + jsonLen
        val binLen = header.getInt(binHeaderOffset)
        val binOffset = binHeaderOffset + 8
        val binBuf = ByteBuffer.wrap(bytes, binOffset, binLen).order(ByteOrder.LITTLE_ENDIAN)

        val bufferViews = root.getJSONArray("bufferViews")
        val accessors = root.getJSONArray("accessors")
        val materials = root.optJSONArray("materials")
        val texturesJson = root.optJSONArray("textures")
        val imagesJson = root.optJSONArray("images")

        // Cache uploaded GL textures by image index
        val imageTexCache = HashMap<Int, Int>()

        fun getTextureForMaterial(matIdx: Int): Pair<Int, Int> {
            if (matIdx < 0 || materials == null) return Pair(0, Color.WHITE)
            val mat = materials.getJSONObject(matIdx)
            val pbr = mat.optJSONObject("pbrMetallicRoughness") ?: return Pair(0, Color.WHITE)

            var tint = Color.WHITE
            val factor = pbr.optJSONArray("baseColorFactor")
            if (factor != null && factor.length() == 4) {
                tint = Color.argb(
                    (factor.getDouble(3) * 255).toInt().coerceIn(0, 255),
                    (factor.getDouble(0) * 255).toInt().coerceIn(0, 255),
                    (factor.getDouble(1) * 255).toInt().coerceIn(0, 255),
                    (factor.getDouble(2) * 255).toInt().coerceIn(0, 255)
                )
            }

            val baseTexObj = pbr.optJSONObject("baseColorTexture") ?: return Pair(0, tint)
            val texIdx = baseTexObj.getInt("index")
            if (texturesJson == null || imagesJson == null) return Pair(0, tint)
            val imgIdx = texturesJson.getJSONObject(texIdx).getInt("source")

            val cached = imageTexCache[imgIdx]
            if (cached != null) return Pair(cached, tint)

            val imgObj = imagesJson.getJSONObject(imgIdx)
            val bvIdx = imgObj.optInt("bufferView", -1)
            if (bvIdx < 0) return Pair(0, tint)
            val bv = bufferViews.getJSONObject(bvIdx)
            val bvOffset = bv.optInt("byteOffset", 0)
            val bvLength = bv.getInt("byteLength")

            val bmp = BitmapFactory.decodeByteArray(bytes, binOffset + bvOffset, bvLength)
                ?: return Pair(0, tint)
            val texIds = IntArray(1)
            GLES20.glGenTextures(1, texIds, 0)
            GLES20.glBindTexture(GLES20.GL_TEXTURE_2D, texIds[0])
            GLES20.glTexParameteri(GLES20.GL_TEXTURE_2D, GLES20.GL_TEXTURE_MIN_FILTER, GLES20.GL_LINEAR_MIPMAP_LINEAR)
            GLES20.glTexParameteri(GLES20.GL_TEXTURE_2D, GLES20.GL_TEXTURE_MAG_FILTER, GLES20.GL_LINEAR)
            GLES20.glTexParameteri(GLES20.GL_TEXTURE_2D, GLES20.GL_TEXTURE_WRAP_S, GLES20.GL_REPEAT)
            GLES20.glTexParameteri(GLES20.GL_TEXTURE_2D, GLES20.GL_TEXTURE_WRAP_T, GLES20.GL_REPEAT)
            GLUtils.texImage2D(GLES20.GL_TEXTURE_2D, 0, bmp, 0)
            GLES20.glGenerateMipmap(GLES20.GL_TEXTURE_2D)
            bmp.recycle()

            imageTexCache[imgIdx] = texIds[0]
            return Pair(texIds[0], tint)
        }

        fun readFloatAccessor(accIdx: Int, numComps: Int): FloatArray {
            val acc = accessors.getJSONObject(accIdx)
            val count = acc.getInt("count")
            val accOffset = acc.optInt("byteOffset", 0)
            val bv = bufferViews.getJSONObject(acc.getInt("bufferView"))
            val bvOffset = bv.optInt("byteOffset", 0)
            val stride = bv.optInt("byteStride", numComps * 4)
            val out = FloatArray(count * numComps)
            val base = binOffset + bvOffset + accOffset
            for (i in 0 until count) {
                val pos = base + i * stride
                for (c in 0 until numComps) {
                    out[i * numComps + c] = binBuf.getFloat(pos + c * 4)
                }
            }
            return out
        }

        fun readIndicesAccessor(accIdx: Int): IntArray {
            val acc = accessors.getJSONObject(accIdx)
            val count = acc.getInt("count")
            val compType = acc.getInt("componentType")
            val accOffset = acc.optInt("byteOffset", 0)
            val bv = bufferViews.getJSONObject(acc.getInt("bufferView"))
            val bvOffset = bv.optInt("byteOffset", 0)
            val base = binOffset + bvOffset + accOffset
            val out = IntArray(count)
            for (i in 0 until count) {
                out[i] = when (compType) {
                    5121 -> bytes[base + i].toInt() and 0xFF
                    5123 -> binBuf.getShort(base + i * 2).toInt() and 0xFFFF
                    5125 -> binBuf.getInt(base + i * 4)
                    else -> i
                }
            }
            return out
        }

        val parts = ArrayList<GlbPart>()
        val meshes = root.getJSONArray("meshes")
        for (mi in 0 until meshes.length()) {
            val meshObj = meshes.getJSONObject(mi)
            val prims = meshObj.getJSONArray("primitives")
            for (pi in 0 until prims.length()) {
                val prim = prims.getJSONObject(pi)
                val attrs = prim.getJSONObject("attributes")
                val posAcc = attrs.optInt("POSITION", -1)
                if (posAcc < 0) continue

                val positions = readFloatAccessor(posAcc, 3)
                val normAcc = attrs.optInt("NORMAL", -1)
                val normals = if (normAcc >= 0) readFloatAccessor(normAcc, 3) else null
                val uvAcc = attrs.optInt("TEXCOORD_0", -1)
                val uvs = if (uvAcc >= 0) readFloatAccessor(uvAcc, 2) else null

                val idxAcc = prim.optInt("indices", -1)
                val indices = if (idxAcc >= 0) {
                    readIndicesAccessor(idxAcc)
                } else {
                    IntArray(positions.size / 3) { it }
                }

                val vertData = FloatArray(indices.size * 8)
                for (k in indices.indices) {
                    val vi = indices[k]
                    val dst = k * 8
                    vertData[dst] = positions[vi * 3]
                    vertData[dst + 1] = positions[vi * 3 + 1]
                    vertData[dst + 2] = positions[vi * 3 + 2]
                    if (normals != null) {
                        vertData[dst + 3] = normals[vi * 3]
                        vertData[dst + 4] = normals[vi * 3 + 1]
                        vertData[dst + 5] = normals[vi * 3 + 2]
                    } else {
                        vertData[dst + 3] = 0f; vertData[dst + 4] = 1f; vertData[dst + 5] = 0f
                    }
                    if (uvs != null) {
                        vertData[dst + 6] = uvs[vi * 2]
                        vertData[dst + 7] = uvs[vi * 2 + 1]
                    } else {
                        vertData[dst + 6] = 0.5f; vertData[dst + 7] = 0.5f
                    }
                }

                val matIdx = prim.optInt("material", -1)
                val (texId, tint) = getTextureForMaterial(matIdx)
                parts += GlbPart(Mesh3D(vertData), texId, tint)
            }
        }
        return GlbModel(parts)
    }
}
