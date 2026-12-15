package gtasix.openworld.game.filament

import android.content.Context
import android.graphics.BitmapFactory
import android.opengl.GLES30
import com.google.android.filament.Box
import com.google.android.filament.Engine
import com.google.android.filament.IndexBuffer
import com.google.android.filament.MaterialInstance
import com.google.android.filament.RenderableManager
import com.google.android.filament.Texture
import com.google.android.filament.TextureSampler
import com.google.android.filament.VertexBuffer
import com.google.android.filament.android.TextureHelper
import com.google.android.filament.gltfio.MaterialProvider
import com.google.android.filament.gltfio.UbershaderProvider
import java.io.BufferedReader
import java.io.InputStreamReader
import java.nio.ByteBuffer
import java.nio.ByteOrder
import kotlin.math.PI
import kotlin.math.cos
import kotlin.math.sin
import kotlin.math.sqrt

data class FilamentMesh(
    val vertexBuffer: VertexBuffer,
    val indexBuffer: IndexBuffer,
    val indexCount: Int,
    val bounds: Box
)

class FilamentAssets(private val engine: Engine, private val context: Context) {

    val matProvider = UbershaderProvider(engine)
    private val uvMap = IntArray(8) { 0 }
    private val sampler = TextureSampler(
        TextureSampler.MinFilter.LINEAR_MIPMAP_LINEAR,
        TextureSampler.MagFilter.LINEAR,
        TextureSampler.WrapMode.REPEAT
    )

    // Reusable 3D meshes
    val boxMesh: FilamentMesh
    val cylinderMesh: FilamentMesh
    val sphereMesh: FilamentMesh
    val coneMesh: FilamentMesh
    val supercarBodyMesh: FilamentMesh
    val supercarCabinMesh: FilamentMesh
    val groundQuadMesh: FilamentMesh
    val unitQuadMesh: FilamentMesh

    // PBR Textures
    val skyscraperTex: Texture
    val apartmentTex: Texture
    val roadTex: Texture
    val waterTex: Texture
    val sandTex: Texture
    val grassTex: Texture

    // Core PBR Materials
    val roadMat: MaterialInstance
    val skyscraperMat: MaterialInstance
    val apartmentMat: MaterialInstance
    val grassMat: MaterialInstance
    val sandMat: MaterialInstance
    val waterMat: MaterialInstance
    val neonCyanMat: MaterialInstance
    val neonPinkMat: MaterialInstance
    val neonGoldMat: MaterialInstance
    val sirenRedMat: MaterialInstance
    val sirenBlueMat: MaterialInstance
    val fireMat: MaterialInstance
    val darkGlassMat: MaterialInstance
    val tireMat: MaterialInstance
    val rimMat: MaterialInstance
    val whiteStuccoMat: MaterialInstance
    val mintRoofMat: MaterialInstance
    val redRoofMat: MaterialInstance
    val darkMetalMat: MaterialInstance
    val bridgeDeckMat: MaterialInstance
    val palmTrunkMat: MaterialInstance
    val palmLeafMat: MaterialInstance
    val barrelRedMat: MaterialInstance
    val shadowMat: MaterialInstance

    init {
        boxMesh = buildBoxMesh(1f)
        cylinderMesh = buildCylinderMesh(14)
        sphereMesh = buildSphereMesh(8, 12)
        coneMesh = buildConeMesh(14)
        supercarBodyMesh = loadObjMesh("models/supercar_body.obj")
        supercarCabinMesh = loadObjMesh("models/supercar_cabin.obj")
        groundQuadMesh = buildGroundQuadMesh(48f, 48f)
        unitQuadMesh = buildGroundQuadMesh(1f, 1f)

        skyscraperTex = loadTexture("textures/skyscraper_glass.png")
        apartmentTex = loadTexture("textures/brick_apartment.png")
        roadTex = loadTexture("textures/asphalt_road.png")
        waterTex = loadTexture("textures/ocean_water.png")
        sandTex = loadTexture("textures/beach_sand.png")
        grassTex = loadTexture("textures/city_grass.png")

        roadMat = createTexturedPbr(roadTex, metallic = 0.15f, roughness = 0.18f)
        skyscraperMat = createTexturedPbr(skyscraperTex, metallic = 0.45f, roughness = 0.20f)
        apartmentMat = createTexturedPbr(apartmentTex, metallic = 0.05f, roughness = 0.65f)
        grassMat = createTexturedPbr(grassTex, metallic = 0.0f, roughness = 0.88f)
        sandMat = createTexturedPbr(sandTex, metallic = 0.0f, roughness = 0.85f)
        waterMat = createTexturedPbr(waterTex, metallic = 0.25f, roughness = 0.10f)

        neonCyanMat = createColorPbr(0.13f, 0.85f, 0.95f, 0.0f, 0.2f, 2.4f, 4.2f, 5.0f)
        neonPinkMat = createColorPbr(1.0f, 0.23f, 0.60f, 0.0f, 0.2f, 4.5f, 1.0f, 3.2f)
        neonGoldMat = createColorPbr(1.0f, 0.84f, 0.25f, 0.0f, 0.2f, 4.0f, 3.2f, 0.8f)
        sirenRedMat = createColorPbr(1.0f, 0.1f, 0.12f, 0.0f, 0.1f, 6.0f, 0.4f, 0.4f)
        sirenBlueMat = createColorPbr(0.12f, 0.45f, 1.0f, 0.0f, 0.1f, 0.4f, 1.8f, 6.5f)
        fireMat = createColorPbr(1.0f, 0.48f, 0.10f, 0.0f, 0.3f, 6.0f, 2.5f, 0.5f)

        darkGlassMat = createColorPbr(0.08f, 0.12f, 0.18f, 0.90f, 0.08f)
        tireMat = createColorPbr(0.07f, 0.08f, 0.09f, 0.05f, 0.78f)
        rimMat = createColorPbr(0.75f, 0.78f, 0.84f, 0.95f, 0.18f)
        whiteStuccoMat = createColorPbr(0.88f, 0.89f, 0.91f, 0.0f, 0.72f)
        mintRoofMat = createColorPbr(0.27f, 0.72f, 0.52f, 0.05f, 0.55f)
        redRoofMat = createColorPbr(0.79f, 0.23f, 0.23f, 0.05f, 0.55f)
        darkMetalMat = createColorPbr(0.18f, 0.20f, 0.24f, 0.75f, 0.35f)
        bridgeDeckMat = createColorPbr(0.46f, 0.49f, 0.54f, 0.1f, 0.7f)
        palmTrunkMat = createColorPbr(0.45f, 0.31f, 0.18f, 0.0f, 0.88f)
        palmLeafMat = createColorPbr(0.16f, 0.62f, 0.28f, 0.05f, 0.62f)
        barrelRedMat = createColorPbr(0.85f, 0.14f, 0.14f, 0.45f, 0.42f)
        shadowMat = createColorPbr(0.02f, 0.02f, 0.03f, 0.0f, 1.0f)
    }

    fun createColorPbr(
        r: Float, g: Float, b: Float,
        metallic: Float, roughness: Float,
        er: Float = 0f, eg: Float = 0f, eb: Float = 0f
    ): MaterialInstance {
        val isEmissive = (er > 0f || eg > 0f || eb > 0f)
        val key = MaterialProvider.MaterialKey().apply {
            doubleSided = true
            unlit = isEmissive
        }
        val mi = matProvider.createMaterialInstance(key, uvMap, "colorPbr", null)!!
        if (isEmissive) {
            mi.setParameter("baseColorFactor", er.coerceAtLeast(r), eg.coerceAtLeast(g), eb.coerceAtLeast(b), 1f)
        } else {
            mi.setParameter("baseColorFactor", r, g, b, 1f)
            mi.setParameter("metallicFactor", metallic)
            mi.setParameter("roughnessFactor", roughness)
        }
        return mi
    }

    fun createTexturedPbr(tex: Texture, metallic: Float, roughness: Float): MaterialInstance {
        val key = MaterialProvider.MaterialKey().apply {
            hasBaseColorTexture = true
            baseColorUV = 0
            doubleSided = true
        }
        val mi = matProvider.createMaterialInstance(key, uvMap, "texPbr", null)!!
        mi.setParameter("baseColorMap", tex, sampler)
        mi.setParameter("baseColorFactor", 1f, 1f, 1f, 1f)
        mi.setParameter("metallicFactor", metallic)
        mi.setParameter("roughnessFactor", roughness)
        return mi
    }

    fun attachMesh(entity: Int, mesh: FilamentMesh, material: MaterialInstance, castShadow: Boolean = true) {
        RenderableManager.Builder(1)
            .boundingBox(mesh.bounds)
            .geometry(0, RenderableManager.PrimitiveType.TRIANGLES, mesh.vertexBuffer, mesh.indexBuffer, 0, mesh.indexCount)
            .material(0, material)
            .castShadows(castShadow)
            .receiveShadows(true)
            .build(engine, entity)
    }

    private fun loadTexture(assetPath: String): Texture {
        val opts = BitmapFactory.Options().apply { inPremultiplied = false }
        val bmp = context.assets.open(assetPath).use { BitmapFactory.decodeStream(it, null, opts)!! }
        val tex = Texture.Builder()
            .width(bmp.width)
            .height(bmp.height)
            .sampler(Texture.Sampler.SAMPLER_2D)
            .format(Texture.InternalFormat.SRGB8_A8)
            .levels(0xff)
            .build(engine)
        TextureHelper.setBitmap(engine, tex, 0, bmp)
        tex.generateMipmaps(engine)
        bmp.recycle()
        return tex
    }

    private fun createFilamentMesh(rawVerts: FloatArray): FilamentMesh {
        // rawVerts: 8 floats per vertex (x, y, z, nx, ny, nz, u, v)
        val vertCount = rawVerts.size / 8
        // Interleave: pos(3f=12) + tangentQuat(4f=16) + uv0/uv1(2f=8) + color(4ub=4) = 40 bytes
        val buf = ByteBuffer.allocateDirect(vertCount * 40).order(ByteOrder.nativeOrder())
        val idxBuf = ByteBuffer.allocateDirect(vertCount * 4).order(ByteOrder.nativeOrder())

        var minX = Float.MAX_VALUE; var minY = Float.MAX_VALUE; var minZ = Float.MAX_VALUE
        var maxX = -Float.MAX_VALUE; var maxY = -Float.MAX_VALUE; var maxZ = -Float.MAX_VALUE

        for (i in 0 until vertCount) {
            val base = i * 8
            val x = rawVerts[base]; val y = rawVerts[base + 1]; val z = rawVerts[base + 2]
            val nx = rawVerts[base + 3]; val ny = rawVerts[base + 4]; val nz = rawVerts[base + 5]
            val u = rawVerts[base + 6]; val v = rawVerts[base + 7]

            if (x < minX) minX = x; if (y < minY) minY = y; if (z < minZ) minZ = z
            if (x > maxX) maxX = x; if (y > maxY) maxY = y; if (z > maxZ) maxZ = z

            val q = normalToQuat(nx, ny, nz)
            buf.putFloat(x); buf.putFloat(y); buf.putFloat(z)
            buf.putFloat(q[0]); buf.putFloat(q[1]); buf.putFloat(q[2]); buf.putFloat(q[3])
            buf.putFloat(u); buf.putFloat(v)
            buf.put(0xFF.toByte()); buf.put(0xFF.toByte()); buf.put(0xFF.toByte()); buf.put(0xFF.toByte())
            idxBuf.putInt(i)
        }
        buf.flip()
        idxBuf.flip()

        val vb = VertexBuffer.Builder()
            .vertexCount(vertCount)
            .bufferCount(1)
            .attribute(VertexBuffer.VertexAttribute.POSITION, 0, VertexBuffer.AttributeType.FLOAT3, 0, 40)
            .attribute(VertexBuffer.VertexAttribute.TANGENTS, 0, VertexBuffer.AttributeType.FLOAT4, 12, 40)
            .attribute(VertexBuffer.VertexAttribute.UV0, 0, VertexBuffer.AttributeType.FLOAT2, 28, 40)
            .attribute(VertexBuffer.VertexAttribute.UV1, 0, VertexBuffer.AttributeType.FLOAT2, 28, 40)
            .attribute(VertexBuffer.VertexAttribute.COLOR, 0, VertexBuffer.AttributeType.UBYTE4, 36, 40)
            .normalized(VertexBuffer.VertexAttribute.COLOR)
            .build(engine)
        vb.setBufferAt(engine, 0, buf)

        val ib = IndexBuffer.Builder()
            .indexCount(vertCount)
            .bufferType(IndexBuffer.Builder.IndexType.UINT)
            .build(engine)
        ib.setBuffer(engine, idxBuf)

        val cx = (minX + maxX) * 0.5f; val cy = (minY + maxY) * 0.5f; val cz = (minZ + maxZ) * 0.5f
        val hx = ((maxX - minX) * 0.5f).coerceAtLeast(0.1f)
        val hy = ((maxY - minY) * 0.5f).coerceAtLeast(0.1f)
        val hz = ((maxZ - minZ) * 0.5f).coerceAtLeast(0.1f)
        return FilamentMesh(vb, ib, vertCount, Box(cx, cy, cz, hx, hy, hz))
    }

    private fun normalToQuat(nxIn: Float, nyIn: Float, nzIn: Float): FloatArray {
        val len = sqrt(nxIn * nxIn + nyIn * nyIn + nzIn * nzIn).coerceAtLeast(1e-5f)
        val nx = nxIn / len; val ny = nyIn / len; val nz = nzIn / len
        // Choose helper up vector
        val ux = if (kotlin.math.abs(ny) < 0.9f) 0f else 1f
        val uy = if (kotlin.math.abs(ny) < 0.9f) 1f else 0f
        val uz = 0f
        // tangent = normalize(cross(u, n))
        var tx = uy * nz - uz * ny
        var ty = uz * nx - ux * nz
        var tz = ux * ny - uy * nx
        val tLen = sqrt(tx * tx + ty * ty + tz * tz).coerceAtLeast(1e-5f)
        tx /= tLen; ty /= tLen; tz /= tLen
        // bitangent = cross(n, t)
        val bx = ny * tz - nz * ty
        val by = nz * tx - nx * tz
        val bz = nx * ty - ny * tx
        // Matrix [T, B, N] -> quaternion
        val m00 = tx; val m01 = bx; val m02 = nx
        val m10 = ty; val m11 = by; val m12 = ny
        val m20 = tz; val m21 = bz; val m22 = nz
        val trace = m00 + m11 + m22
        val qx: Float; val qy: Float; val qz: Float; val qw: Float
        if (trace > 0f) {
            val s = 0.5f / sqrt(trace + 1f)
            qw = 0.25f / s
            qx = (m21 - m12) * s
            qy = (m02 - m20) * s
            qz = (m10 - m01) * s
        } else if (m00 > m11 && m00 > m22) {
            val s = 2f * sqrt(1f + m00 - m11 - m22)
            qw = (m21 - m12) / s
            qx = 0.25f * s
            qy = (m01 + m10) / s
            qz = (m02 + m20) / s
        } else if (m11 > m22) {
            val s = 2f * sqrt(1f + m11 - m00 - m22)
            qw = (m02 - m20) / s
            qx = (m01 + m10) / s
            qy = 0.25f * s
            qz = (m12 + m21) / s
        } else {
            val s = 2f * sqrt(1f + m22 - m00 - m11)
            qw = (m10 - m01) / s
            qx = (m02 + m20) / s
            qy = (m12 + m21) / s
            qz = 0.25f * s
        }
        return floatArrayOf(qx, qy, qz, qw)
    }

    private fun loadObjMesh(assetPath: String): FilamentMesh {
        val positions = ArrayList<FloatArray>()
        val normals = ArrayList<FloatArray>()
        val uvs = ArrayList<FloatArray>()
        val out = ArrayList<Float>()
        BufferedReader(InputStreamReader(context.assets.open(assetPath))).use { reader ->
            var line: String?
            while (reader.readLine().also { line = it } != null) {
                val t = line!!.trim()
                if (t.isEmpty() || t.startsWith("#")) continue
                val p = t.split(Regex("\\s+"))
                when (p[0]) {
                    "v" -> positions.add(floatArrayOf(p[1].toFloat(), p[2].toFloat(), p[3].toFloat()))
                    "vn" -> normals.add(floatArrayOf(p[1].toFloat(), p[2].toFloat(), p[3].toFloat()))
                    "vt" -> uvs.add(floatArrayOf(p[1].toFloat(), p[2].toFloat()))
                    "f" -> {
                        for (i in 2 until p.size) {
                            appendObjVert(p[1], positions, normals, uvs, out)
                            appendObjVert(p[i - 1], positions, normals, uvs, out)
                            appendObjVert(p[i], positions, normals, uvs, out)
                        }
                    }
                }
            }
        }
        return createFilamentMesh(out.toFloatArray())
    }

    private fun appendObjVert(
        tok: String, pos: List<FloatArray>, norm: List<FloatArray>, uv: List<FloatArray>, out: MutableList<Float>
    ) {
        val idx = tok.split("/")
        val p = pos[idx[0].toInt() - 1]
        val u = if (idx.size > 1 && idx[1].isNotEmpty()) uv[idx[1].toInt() - 1] else floatArrayOf(0.5f, 0.5f)
        val n = if (idx.size > 2 && idx[2].isNotEmpty()) norm[idx[2].toInt() - 1] else floatArrayOf(0f, 1f, 0f)
        out.add(p[0]); out.add(p[1]); out.add(p[2])
        out.add(n[0]); out.add(n[1]); out.add(n[2])
        out.add(u[0]); out.add(u[1])
    }

    private fun buildBoxMesh(uv: Float): FilamentMesh {
        val u = uv; val v = uv
        return createFilamentMesh(
            floatArrayOf(
                -0.5f, 0f, 0.5f, 0f, 0f, 1f, 0f, v, 0.5f, 0f, 0.5f, 0f, 0f, 1f, u, v, 0.5f, 1f, 0.5f, 0f, 0f, 1f, u, 0f,
                -0.5f, 0f, 0.5f, 0f, 0f, 1f, 0f, v, 0.5f, 1f, 0.5f, 0f, 0f, 1f, u, 0f, -0.5f, 1f, 0.5f, 0f, 0f, 1f, 0f, 0f,
                0.5f, 0f, -0.5f, 0f, 0f, -1f, 0f, v, -0.5f, 0f, -0.5f, 0f, 0f, -1f, u, v, -0.5f, 1f, -0.5f, 0f, 0f, -1f, u, 0f,
                0.5f, 0f, -0.5f, 0f, 0f, -1f, 0f, v, -0.5f, 1f, -0.5f, 0f, 0f, -1f, u, 0f, 0.5f, 1f, -0.5f, 0f, 0f, -1f, 0f, 0f,
                -0.5f, 0f, -0.5f, -1f, 0f, 0f, 0f, v, -0.5f, 0f, 0.5f, -1f, 0f, 0f, u, v, -0.5f, 1f, 0.5f, -1f, 0f, 0f, u, 0f,
                -0.5f, 0f, -0.5f, -1f, 0f, 0f, 0f, v, -0.5f, 1f, 0.5f, -1f, 0f, 0f, u, 0f, -0.5f, 1f, -0.5f, -1f, 0f, 0f, 0f, 0f,
                0.5f, 0f, 0.5f, 1f, 0f, 0f, 0f, v, 0.5f, 0f, -0.5f, 1f, 0f, 0f, u, v, 0.5f, 1f, -0.5f, 1f, 0f, 0f, u, 0f,
                0.5f, 0f, 0.5f, 1f, 0f, 0f, 0f, v, 0.5f, 1f, -0.5f, 1f, 0f, 0f, u, 0f, 0.5f, 1f, 0.5f, 1f, 0f, 0f, 0f, 0f,
                -0.5f, 1f, 0.5f, 0f, 1f, 0f, 0f, v, 0.5f, 1f, 0.5f, 0f, 1f, 0f, u, v, 0.5f, 1f, -0.5f, 0f, 1f, 0f, u, 0f,
                -0.5f, 1f, 0.5f, 0f, 1f, 0f, 0f, v, 0.5f, 1f, -0.5f, 0f, 1f, 0f, u, 0f, -0.5f, 1f, -0.5f, 0f, 1f, 0f, 0f, 0f
            )
        )
    }

    private fun buildGroundQuadMesh(u: Float, v: Float): FilamentMesh {
        return createFilamentMesh(
            floatArrayOf(
                -0.5f, 0f, 0.5f, 0f, 1f, 0f, 0f, v,
                0.5f, 0f, 0.5f, 0f, 1f, 0f, u, v,
                0.5f, 0f, -0.5f, 0f, 1f, 0f, u, 0f,
                -0.5f, 0f, 0.5f, 0f, 1f, 0f, 0f, v,
                0.5f, 0f, -0.5f, 0f, 1f, 0f, u, 0f,
                -0.5f, 0f, -0.5f, 0f, 1f, 0f, 0f, 0f
            )
        )
    }

    private fun buildCylinderMesh(segments: Int): FilamentMesh {
        val list = ArrayList<Float>()
        val step = (2.0 * PI / segments).toFloat()
        for (i in 0 until segments) {
            val a0 = i * step; val a1 = (i + 1) * step
            val x0 = cos(a0) * 0.5f; val z0 = sin(a0) * 0.5f
            val x1 = cos(a1) * 0.5f; val z1 = sin(a1) * 0.5f
            val nx0 = cos(a0); val nz0 = sin(a0); val nx1 = cos(a1); val nz1 = sin(a1)
            addV(list, x0, 0f, z0, nx0, 0f, nz0); addV(list, x1, 0f, z1, nx1, 0f, nz1); addV(list, x1, 1f, z1, nx1, 0f, nz1)
            addV(list, x0, 0f, z0, nx0, 0f, nz0); addV(list, x1, 1f, z1, nx1, 0f, nz1); addV(list, x0, 1f, z0, nx0, 0f, nz0)
            addV(list, 0f, 1f, 0f, 0f, 1f, 0f); addV(list, x1, 1f, z1, 0f, 1f, 0f); addV(list, x0, 1f, z0, 0f, 1f, 0f)
        }
        return createFilamentMesh(list.toFloatArray())
    }

    private fun buildConeMesh(segments: Int): FilamentMesh {
        val list = ArrayList<Float>()
        val step = (2.0 * PI / segments).toFloat()
        for (i in 0 until segments) {
            val a0 = i * step; val a1 = (i + 1) * step
            val x0 = cos(a0) * 0.5f; val z0 = sin(a0) * 0.5f
            val x1 = cos(a1) * 0.5f; val z1 = sin(a1) * 0.5f
            val am = (a0 + a1) * 0.5f
            addV(list, x0, 0f, z0, cos(a0), 0.45f, sin(a0))
            addV(list, x1, 0f, z1, cos(a1), 0.45f, sin(a1))
            addV(list, 0f, 1f, 0f, cos(am), 0.6f, sin(am))
        }
        return createFilamentMesh(list.toFloatArray())
    }

    private fun buildSphereMesh(stacks: Int, slices: Int): FilamentMesh {
        val list = ArrayList<Float>()
        for (st in 0 until stacks) {
            val p0 = (PI * st / stacks).toFloat(); val p1 = (PI * (st + 1) / stacks).toFloat()
            for (sl in 0 until slices) {
                val t0 = (2.0 * PI * sl / slices).toFloat(); val t1 = (2.0 * PI * (sl + 1) / slices).toFloat()
                addSp(list, p0, t0); addSp(list, p1, t0); addSp(list, p1, t1)
                addSp(list, p0, t0); addSp(list, p1, t1); addSp(list, p0, t1)
            }
        }
        return createFilamentMesh(list.toFloatArray())
    }

    private fun addSp(list: ArrayList<Float>, phi: Float, theta: Float) {
        val nx = sin(phi) * cos(theta); val ny = cos(phi); val nz = sin(phi) * sin(theta)
        addV(list, nx * 0.5f, ny * 0.5f + 0.5f, nz * 0.5f, nx, ny, nz)
    }

    private fun addV(list: ArrayList<Float>, x: Float, y: Float, z: Float, nx: Float, ny: Float, nz: Float) {
        list.add(x); list.add(y); list.add(z); list.add(nx); list.add(ny); list.add(nz); list.add(0.5f); list.add(0.5f)
    }
}
