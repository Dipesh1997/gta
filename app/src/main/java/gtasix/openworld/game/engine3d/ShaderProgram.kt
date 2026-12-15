package gtasix.openworld.game.engine3d

import android.opengl.GLES20

class ShaderProgram {
    val programId: Int

    val uMvpMatrixLoc: Int
    val uModelMatrixLoc: Int
    val uLightDirLoc: Int
    val uColorTintLoc: Int
    val uTextureLoc: Int
    val uUseTextureLoc: Int
    val uFogColorLoc: Int
    val uFogDensityLoc: Int
    val uEmissiveLoc: Int
    val uCameraPosLoc: Int
    val uPointLightPosLoc: Int
    val uPointLightColLoc: Int
    val uPointLightCountLoc: Int
    val uNightFactorLoc: Int

    val aPositionLoc: Int
    val aNormalLoc: Int
    val aTexCoordLoc: Int

    init {
        val vertexShader = compileShader(GLES20.GL_VERTEX_SHADER, VERTEX_SHADER)
        val fragmentShader = compileShader(GLES20.GL_FRAGMENT_SHADER, FRAGMENT_SHADER)
        programId = GLES20.glCreateProgram()
        GLES20.glAttachShader(programId, vertexShader)
        GLES20.glAttachShader(programId, fragmentShader)
        GLES20.glLinkProgram(programId)

        uMvpMatrixLoc = GLES20.glGetUniformLocation(programId, "uMvpMatrix")
        uModelMatrixLoc = GLES20.glGetUniformLocation(programId, "uModelMatrix")
        uLightDirLoc = GLES20.glGetUniformLocation(programId, "uLightDir")
        uColorTintLoc = GLES20.glGetUniformLocation(programId, "uColorTint")
        uTextureLoc = GLES20.glGetUniformLocation(programId, "uTexture")
        uUseTextureLoc = GLES20.glGetUniformLocation(programId, "uUseTexture")
        uFogColorLoc = GLES20.glGetUniformLocation(programId, "uFogColor")
        uFogDensityLoc = GLES20.glGetUniformLocation(programId, "uFogDensity")
        uEmissiveLoc = GLES20.glGetUniformLocation(programId, "uEmissive")
        uCameraPosLoc = GLES20.glGetUniformLocation(programId, "uCameraPos")
        uPointLightPosLoc = GLES20.glGetUniformLocation(programId, "uPointLightPos")
        uPointLightColLoc = GLES20.glGetUniformLocation(programId, "uPointLightCol")
        uPointLightCountLoc = GLES20.glGetUniformLocation(programId, "uPointLightCount")
        uNightFactorLoc = GLES20.glGetUniformLocation(programId, "uNightFactor")

        aPositionLoc = GLES20.glGetAttribLocation(programId, "aPosition")
        aNormalLoc = GLES20.glGetAttribLocation(programId, "aNormal")
        aTexCoordLoc = GLES20.glGetAttribLocation(programId, "aTexCoord")
    }

    fun use() {
        GLES20.glUseProgram(programId)
    }

    private fun compileShader(type: Int, code: String): Int {
        val shader = GLES20.glCreateShader(type)
        GLES20.glShaderSource(shader, code)
        GLES20.glCompileShader(shader)
        return shader
    }

    companion object {
        private const val VERTEX_SHADER = """
            uniform mat4 uMvpMatrix;
            uniform mat4 uModelMatrix;
            attribute vec3 aPosition;
            attribute vec3 aNormal;
            attribute vec2 aTexCoord;
            varying vec3 vNormal;
            varying vec2 vTexCoord;
            varying float vDist;
            varying vec3 vWorldPos;
            void main() {
                vec4 worldPos = uModelMatrix * vec4(aPosition, 1.0);
                vec4 clipPos = uMvpMatrix * vec4(aPosition, 1.0);
                gl_Position = clipPos;
                vNormal = normalize(mat3(uModelMatrix) * aNormal);
                vTexCoord = aTexCoord;
                vDist = clipPos.w;
                vWorldPos = worldPos.xyz;
            }
        """

        private const val FRAGMENT_SHADER = """
            precision mediump float;
            uniform vec3 uLightDir;
            uniform vec4 uColorTint;
            uniform sampler2D uTexture;
            uniform float uUseTexture;
            uniform vec3 uFogColor;
            uniform float uFogDensity;
            uniform float uEmissive;
            uniform vec3 uCameraPos;
            uniform vec3 uPointLightPos[8];
            uniform vec3 uPointLightCol[8];
            uniform int uPointLightCount;
            uniform float uNightFactor;
            varying vec3 vNormal;
            varying vec2 vTexCoord;
            varying float vDist;
            varying vec3 vWorldPos;
            void main() {
                vec4 baseColor = uColorTint;
                if (uUseTexture > 0.5) {
                    baseColor = texture2D(uTexture, vTexCoord) * uColorTint;
                }
                vec3 n = normalize(vNormal);
                vec3 l = normalize(uLightDir);
                vec3 viewDir = normalize(uCameraPos - vWorldPos);
                float diff = max(dot(n, l), 0.0);
                vec3 halfVec = normalize(l + viewDir);
                float spec = pow(max(dot(n, halfVec), 0.0), 36.0) * mix(0.18, 0.28, uNightFactor);

                // Smooth Day (bright sunlight) <-> Night (moody twilight) directional lighting
                float amb = mix(0.58, 0.34, uNightFactor);
                float dirStr = mix(0.56, 0.48, uNightFactor);
                vec3 litColor = baseColor.rgb * (amb + diff * dirStr) + vec3(0.55, 0.72, 0.90) * spec;

                // Dynamic point lights (sirens, neon signs, explosions, streetlamps)
                for (int i = 0; i < 8; i++) {
                    if (i >= uPointLightCount) break;
                    vec3 toLight = uPointLightPos[i] - vWorldPos;
                    float d = length(toLight);
                    float atten = 1.0 / (1.0 + 0.00022 * d * d);
                    vec3 ld = toLight / max(d, 0.001);
                    float pDiff = max(dot(n, ld), 0.0);
                    vec3 pHalf = normalize(ld + viewDir);
                    float pSpec = pow(max(dot(n, pHalf), 0.0), 28.0) * 0.38;
                    litColor += baseColor.rgb * uPointLightCol[i] * pDiff * atten * 0.65;
                    litColor += uPointLightCol[i] * pSpec * atten * 0.55;
                }

                litColor = clamp(litColor, 0.0, 1.0);
                litColor = mix(litColor, baseColor.rgb * 1.25, clamp(uEmissive, 0.0, 1.0));
                float fogFactor = clamp(exp(-uFogDensity * vDist), 0.0, 1.0);
                vec3 finalRgb = mix(uFogColor, litColor, fogFactor);
                gl_FragColor = vec4(finalRgb, baseColor.a);
            }
        """
    }
}
