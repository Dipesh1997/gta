# UnityViceOpenWorld — Setup & Android Export Guide

This Unity 3D URP project (`gtasix.openworld.game`) is pre-configured with your package ID, textures, 3D models, and C# gameplay scripts.

## 1. Open in Unity Hub
1. Install **Unity Hub** and **Unity 2022.3 LTS** (or **Unity 6**) with the **Android Build Support** (SDK & NDK + OpenJDK) module checked.
2. Click **Add -> Add project from disk** and select:
   `c:\Users\dipes\AndroidStudioProjects\GTA 6\UnityViceOpenWorld`
3. Unity will import the `Assets/Models/` (`Jackson.glb`, `supercar_body.obj`, `supercar_cabin.obj`), `Assets/Textures/` (`1024x1024` PBR PNGs), and `Assets/Scripts/`.

## 2. Enable URP Post-Processing Bloom & Shadows
1. In **Assets/Settings**, create a **Universal Render Pipeline Asset** and assign it in **Edit -> Project Settings -> Graphics**.
2. Add a **Global Volume** with **Bloom** (`Intensity = 0.6`, `Threshold = 0.9`) and **ACES Tonemapping** for glowing neon signs, headlights, and explosions.

## 3. Build Signed Play Store `.aab`
1. **File -> Build Settings -> Android -> Switch Platform**.
2. Check **Build App Bundle (Google Play)**.
3. In **Player Settings -> Publishing Settings**, select your existing keystore:
   `c:\Users\dipes\AndroidStudioProjects\GTA 6\app\release-keystore.jks` (`alias: vice_release`).
4. Click **Build** to export the Unity-powered `.aab`!
