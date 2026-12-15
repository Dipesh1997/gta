package gtasix.openworld.game.engine3d

import android.content.Context
import java.io.BufferedReader
import java.io.InputStreamReader

object ObjLoader {

    fun loadFromAssets(context: Context, assetPath: String): Mesh3D {
        val positions = ArrayList<FloatArray>()
        val normals = ArrayList<FloatArray>()
        val texCoords = ArrayList<FloatArray>()
        val outData = ArrayList<Float>()

        BufferedReader(InputStreamReader(context.assets.open(assetPath))).use { reader ->
            var line: String?
            while (reader.readLine().also { line = it } != null) {
                val trimmed = line!!.trim()
                if (trimmed.isEmpty() || trimmed.startsWith("#")) continue
                val parts = trimmed.split(Regex("\\s+"))
                when (parts[0]) {
                    "v" -> positions.add(
                        floatArrayOf(parts[1].toFloat(), parts[2].toFloat(), parts[3].toFloat())
                    )
                    "vn" -> normals.add(
                        floatArrayOf(parts[1].toFloat(), parts[2].toFloat(), parts[3].toFloat())
                    )
                    "vt" -> texCoords.add(
                        floatArrayOf(parts[1].toFloat(), parts[2].toFloat())
                    )
                    "f" -> {
                        // Triangulate polygon fan (supports 3 or 4+ vertices per face)
                        for (i in 2 until parts.size) {
                            appendFaceVertex(parts[1], positions, normals, texCoords, outData)
                            appendFaceVertex(parts[i - 1], positions, normals, texCoords, outData)
                            appendFaceVertex(parts[i], positions, normals, texCoords, outData)
                        }
                    }
                }
            }
        }
        return Mesh3D(outData.toFloatArray())
    }

    private fun appendFaceVertex(
        token: String,
        positions: List<FloatArray>,
        normals: List<FloatArray>,
        texCoords: List<FloatArray>,
        outData: MutableList<Float>
    ) {
        val idx = token.split("/")
        val pIdx = idx[0].toInt() - 1
        val pos = positions[pIdx]

        val uv = if (idx.size > 1 && idx[1].isNotEmpty()) {
            texCoords[idx[1].toInt() - 1]
        } else {
            floatArrayOf(0.5f, 0.5f)
        }

        val norm = if (idx.size > 2 && idx[2].isNotEmpty()) {
            normals[idx[2].toInt() - 1]
        } else {
            floatArrayOf(0f, 1f, 0f)
        }

        outData.add(pos[0]); outData.add(pos[1]); outData.add(pos[2])
        outData.add(norm[0]); outData.add(norm[1]); outData.add(norm[2])
        outData.add(uv[0]); outData.add(uv[1])
    }
}
