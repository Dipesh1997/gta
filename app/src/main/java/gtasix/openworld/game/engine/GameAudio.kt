package gtasix.openworld.game.engine

import android.media.AudioAttributes
import android.media.AudioFormat
import android.media.AudioTrack
import kotlin.math.PI
import kotlin.math.sin
import kotlin.random.Random

class GameAudio {
    var radioEnabled = false
        private set

    private var radioThread: Thread? = null

    fun playGunshot(isRocket: Boolean) {
        val durMs = if (isRocket) 180 else 75
        val freq = if (isRocket) 140.0 else 320.0
        playToneAsync(freq, durMs, noiseMix = 0.55, volume = 0.35)
    }

    fun playExplosion() {
        playToneAsync(65.0, 340, noiseMix = 0.85, volume = 0.55)
    }

    fun playCashPickup() {
        playToneAsync(880.0, 90, noiseMix = 0.0, volume = 0.3)
    }

    fun toggleRadio(): Boolean {
        radioEnabled = !radioEnabled
        if (radioEnabled) {
            startRadioLoop()
        } else {
            stopRadioLoop()
        }
        return radioEnabled
    }

    fun stopRadioLoop() {
        radioEnabled = false
        radioThread?.interrupt()
        radioThread = null
    }

    private fun startRadioLoop() {
        if (radioThread != null) return
        radioThread = Thread {
            val sampleRate = 22050
            val notes = doubleArrayOf(110.0, 110.0, 130.81, 146.83, 164.81, 146.83, 130.81, 98.0)
            val bufSamples = sampleRate / 4 // 250ms per beat
            val pcm = ShortArray(bufSamples)
            val track = try {
                AudioTrack.Builder()
                    .setAudioAttributes(
                        AudioAttributes.Builder()
                            .setUsage(AudioAttributes.USAGE_GAME)
                            .setContentType(AudioAttributes.CONTENT_TYPE_MUSIC)
                            .build()
                    )
                    .setAudioFormat(
                        AudioFormat.Builder()
                            .setEncoding(AudioFormat.ENCODING_PCM_16BIT)
                            .setSampleRate(sampleRate)
                            .setChannelMask(AudioFormat.CHANNEL_OUT_MONO)
                            .build()
                    )
                    .setBufferSizeInBytes(pcm.size * 2)
                    .setTransferMode(AudioTrack.MODE_STREAM)
                    .build()
            } catch (_: Throwable) {
                return@Thread
            }

            try {
                track.play()
                var idx = 0
                while (radioEnabled && !Thread.currentThread().isInterrupted) {
                    val f = notes[idx % notes.size]
                    for (i in pcm.indices) {
                        val t = i.toDouble() / sampleRate
                        val env = 1.0 - (i.toDouble() / pcm.size) * 0.6
                        val wave = sin(2.0 * PI * f * t) * 0.5 + sin(2.0 * PI * (f * 2.0) * t) * 0.25
                        pcm[i] = (wave * env * 5500.0).toInt().coerceIn(-32767, 32767).toShort()
                    }
                    track.write(pcm, 0, pcm.size)
                    idx++
                }
            } catch (_: Throwable) {
            } finally {
                try {
                    track.stop()
                    track.release()
                } catch (_: Throwable) {
                }
            }
        }.apply { start() }
    }

    private fun playToneAsync(freqHz: Double, durationMs: Int, noiseMix: Double, volume: Double) {
        Thread {
            val sampleRate = 22050
            val count = (sampleRate * durationMs) / 1000
            val pcm = ShortArray(count)
            for (i in 0 until count) {
                val t = i.toDouble() / sampleRate
                val env = 1.0 - (i.toDouble() / count)
                val tone = sin(2.0 * PI * freqHz * (1.0 - 0.35 * i / count) * t)
                val noise = (Random.nextDouble() * 2.0 - 1.0)
                val sample = (tone * (1.0 - noiseMix) + noise * noiseMix) * env * volume
                pcm[i] = (sample * 32767.0).toInt().coerceIn(-32767, 32767).toShort()
            }
            try {
                val track = AudioTrack.Builder()
                    .setAudioAttributes(
                        AudioAttributes.Builder()
                            .setUsage(AudioAttributes.USAGE_GAME)
                            .setContentType(AudioAttributes.CONTENT_TYPE_SONIFICATION)
                            .build()
                    )
                    .setAudioFormat(
                        AudioFormat.Builder()
                            .setEncoding(AudioFormat.ENCODING_PCM_16BIT)
                            .setSampleRate(sampleRate)
                            .setChannelMask(AudioFormat.CHANNEL_OUT_MONO)
                            .build()
                    )
                    .setBufferSizeInBytes(pcm.size * 2)
                    .setTransferMode(AudioTrack.MODE_STATIC)
                    .build()
                track.write(pcm, 0, pcm.size)
                track.play()
                Thread.sleep(durationMs.toLong() + 30L)
                track.stop()
                track.release()
            } catch (_: Throwable) {
            }
        }.start()
    }
}
