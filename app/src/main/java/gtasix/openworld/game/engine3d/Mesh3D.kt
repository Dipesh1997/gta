package gtasix.openworld.game.engine3d

import android.opengl.GLES20
import java.nio.ByteBuffer
import java.nio.ByteOrder
import java.nio.FloatBuffer
import kotlin.math.PI
import kotlin.math.cos
import kotlin.math.sin

class Mesh3D(data: FloatArray) {
    private val vertexBuffer: FloatBuffer
    private val vertexCount: Int = data.size / 8 // 3 pos + 3 norm + 2 uv

    init {
        vertexBuffer = ByteBuffer.allocateDirect(data.size * 4)
            .order(ByteOrder.nativeOrder())
            .asFloatBuffer()
            .apply {
                put(data)
                position(0)
            }
    }

    fun draw(shader: ShaderProgram) {
        val stride = 8 * 4
        vertexBuffer.position(0)
        GLES20.glEnableVertexAttribArray(shader.aPositionLoc)
        GLES20.glVertexAttribPointer(shader.aPositionLoc, 3, GLES20.GL_FLOAT, false, stride, vertexBuffer)

        vertexBuffer.position(3)
        GLES20.glEnableVertexAttribArray(shader.aNormalLoc)
        GLES20.glVertexAttribPointer(shader.aNormalLoc, 3, GLES20.GL_FLOAT, false, stride, vertexBuffer)

        vertexBuffer.position(6)
        GLES20.glEnableVertexAttribArray(shader.aTexCoordLoc)
        GLES20.glVertexAttribPointer(shader.aTexCoordLoc, 2, GLES20.GL_FLOAT, false, stride, vertexBuffer)

        GLES20.glDrawArrays(GLES20.GL_TRIANGLES, 0, vertexCount)
    }

    companion object {
        /** Unit cube centered at (0, 0.5, 0) so Y=0 is the ground base */
        fun createUnitBox(uvScale: Float = 1f): Mesh3D {
            val u = uvScale
            val v = uvScale
            val verts = floatArrayOf(
                // Front (+Z)
                -0.5f, 0f, 0.5f, 0f, 0f, 1f, 0f, v,
                0.5f, 0f, 0.5f, 0f, 0f, 1f, u, v,
                0.5f, 1f, 0.5f, 0f, 0f, 1f, u, 0f,
                -0.5f, 0f, 0.5f, 0f, 0f, 1f, 0f, v,
                0.5f, 1f, 0.5f, 0f, 0f, 1f, u, 0f,
                -0.5f, 1f, 0.5f, 0f, 0f, 1f, 0f, 0f,
                // Back (-Z)
                0.5f, 0f, -0.5f, 0f, 0f, -1f, 0f, v,
                -0.5f, 0f, -0.5f, 0f, 0f, -1f, u, v,
                -0.5f, 1f, -0.5f, 0f, 0f, -1f, u, 0f,
                0.5f, 0f, -0.5f, 0f, 0f, -1f, 0f, v,
                -0.5f, 1f, -0.5f, 0f, 0f, -1f, u, 0f,
                0.5f, 1f, -0.5f, 0f, 0f, -1f, 0f, 0f,
                // Left (-X)
                -0.5f, 0f, -0.5f, -1f, 0f, 0f, 0f, v,
                -0.5f, 0f, 0.5f, -1f, 0f, 0f, u, v,
                -0.5f, 1f, 0.5f, -1f, 0f, 0f, u, 0f,
                -0.5f, 0f, -0.5f, -1f, 0f, 0f, 0f, v,
                -0.5f, 1f, 0.5f, -1f, 0f, 0f, u, 0f,
                -0.5f, 1f, -0.5f, -1f, 0f, 0f, 0f, 0f,
                // Right (+X)
                0.5f, 0f, 0.5f, 1f, 0f, 0f, 0f, v,
                0.5f, 0f, -0.5f, 1f, 0f, 0f, u, v,
                0.5f, 1f, -0.5f, 1f, 0f, 0f, u, 0f,
                0.5f, 0f, 0.5f, 1f, 0f, 0f, 0f, v,
                0.5f, 1f, -0.5f, 1f, 0f, 0f, u, 0f,
                0.5f, 1f, 0.5f, 1f, 0f, 0f, 0f, 0f,
                // Top (+Y)
                -0.5f, 1f, 0.5f, 0f, 1f, 0f, 0f, v,
                0.5f, 1f, 0.5f, 0f, 1f, 0f, u, v,
                0.5f, 1f, -0.5f, 0f, 1f, 0f, u, 0f,
                -0.5f, 1f, 0.5f, 0f, 1f, 0f, 0f, v,
                0.5f, 1f, -0.5f, 0f, 1f, 0f, u, 0f,
                -0.5f, 1f, -0.5f, 0f, 1f, 0f, 0f, 0f
            )
            return Mesh3D(verts)
        }

        /** Horizontal XZ quad centered at origin (Y = 0) */
        fun createGroundQuad(uRepeat: Float = 1f, vRepeat: Float = 1f): Mesh3D {
            val verts = floatArrayOf(
                -0.5f, 0f, 0.5f, 0f, 1f, 0f, 0f, vRepeat,
                0.5f, 0f, 0.5f, 0f, 1f, 0f, uRepeat, vRepeat,
                0.5f, 0f, -0.5f, 0f, 1f, 0f, uRepeat, 0f,
                -0.5f, 0f, 0.5f, 0f, 1f, 0f, 0f, vRepeat,
                0.5f, 0f, -0.5f, 0f, 1f, 0f, uRepeat, 0f,
                -0.5f, 0f, -0.5f, 0f, 1f, 0f, 0f, 0f
            )
            return Mesh3D(verts)
        }

        /** Smooth vertical cylinder from Y=0 to Y=1 with radius 0.5 */
        fun createCylinder(segments: Int = 14): Mesh3D {
            val list = ArrayList<Float>(segments * 12 * 8)
            val step = (2.0 * PI / segments).toFloat()
            for (i in 0 until segments) {
                val a0 = i * step
                val a1 = (i + 1) * step
                val x0 = cos(a0) * 0.5f
                val z0 = sin(a0) * 0.5f
                val x1 = cos(a1) * 0.5f
                val z1 = sin(a1) * 0.5f
                val nx0 = cos(a0)
                val nz0 = sin(a0)
                val nx1 = cos(a1)
                val nz1 = sin(a1)

                // Side quad (2 triangles)
                addVert(list, x0, 0f, z0, nx0, 0f, nz0, 0f, 1f)
                addVert(list, x1, 0f, z1, nx1, 0f, nz1, 1f, 1f)
                addVert(list, x1, 1f, z1, nx1, 0f, nz1, 1f, 0f)
                addVert(list, x0, 0f, z0, nx0, 0f, nz0, 0f, 1f)
                addVert(list, x1, 1f, z1, nx1, 0f, nz1, 1f, 0f)
                addVert(list, x0, 1f, z0, nx0, 0f, nz0, 0f, 0f)

                // Top cap
                addVert(list, 0f, 1f, 0f, 0f, 1f, 0f, 0.5f, 0.5f)
                addVert(list, x1, 1f, z1, 0f, 1f, 0f, 1f, 0f)
                addVert(list, x0, 1f, z0, 0f, 1f, 0f, 0f, 0f)
            }
            return Mesh3D(list.toFloatArray())
        }

        /** Smooth cone from Y=0 (radius 0.5) to apex Y=1 */
        fun createCone(segments: Int = 14): Mesh3D {
            val list = ArrayList<Float>(segments * 6 * 8)
            val step = (2.0 * PI / segments).toFloat()
            for (i in 0 until segments) {
                val a0 = i * step
                val a1 = (i + 1) * step
                val x0 = cos(a0) * 0.5f
                val z0 = sin(a0) * 0.5f
                val x1 = cos(a1) * 0.5f
                val z1 = sin(a1) * 0.5f
                val am = (a0 + a1) * 0.5f
                addVert(list, x0, 0f, z0, cos(a0), 0.45f, sin(a0), 0f, 1f)
                addVert(list, x1, 0f, z1, cos(a1), 0.45f, sin(a1), 1f, 1f)
                addVert(list, 0f, 1f, 0f, cos(am), 0.6f, sin(am), 0.5f, 0f)
            }
            return Mesh3D(list.toFloatArray())
        }

        /** Smooth sphere centered at (0, 0.5, 0) with diameter 1 */
        fun createSphere(stacks: Int = 8, slices: Int = 12): Mesh3D {
            val list = ArrayList<Float>(stacks * slices * 6 * 8)
            for (st in 0 until stacks) {
                val p0 = (PI * st / stacks).toFloat()
                val p1 = (PI * (st + 1) / stacks).toFloat()
                for (sl in 0 until slices) {
                    val t0 = (2.0 * PI * sl / slices).toFloat()
                    val t1 = (2.0 * PI * (sl + 1) / slices).toFloat()
                    addSphereTri(list, p0, t0, p1, t0, p1, t1)
                    addSphereTri(list, p0, t0, p1, t1, p0, t1)
                }
            }
            return Mesh3D(list.toFloatArray())
        }

        private fun addSphereTri(list: ArrayList<Float>, pA: Float, tA: Float, pB: Float, tB: Float, pC: Float, tC: Float) {
            addSphereVert(list, pA, tA)
            addSphereVert(list, pB, tB)
            addSphereVert(list, pC, tC)
        }

        private fun addSphereVert(list: ArrayList<Float>, phi: Float, theta: Float) {
            val nx = sin(phi) * cos(theta)
            val ny = cos(phi)
            val nz = sin(phi) * sin(theta)
            addVert(list, nx * 0.5f, ny * 0.5f + 0.5f, nz * 0.5f, nx, ny, nz, 0.5f, 0.5f)
        }

        private fun addVert(list: ArrayList<Float>, x: Float, y: Float, z: Float, nx: Float, ny: Float, nz: Float, u: Float, v: Float) {
            list.add(x); list.add(y); list.add(z)
            list.add(nx); list.add(ny); list.add(nz)
            list.add(u); list.add(v)
        }
    }
}
