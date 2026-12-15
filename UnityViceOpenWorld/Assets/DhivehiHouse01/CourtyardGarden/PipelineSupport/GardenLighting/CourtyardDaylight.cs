using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;

namespace Certainity.IslandGarden.HDRP
{
    internal static class CourtyardDaylight
    {
        private const string DemoScene = "Assets/DhivehiHouse01/CourtyardGarden/Demo/Courtyard Garden.unity";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void OnLoad()
        {
            SceneManager.sceneLoaded -= ConfigureScene;
            SceneManager.sceneLoaded += ConfigureScene;
        }

        private static void ConfigureScene(Scene scene, LoadSceneMode mode)
        {
            if (scene.path != DemoScene || !(GraphicsSettings.currentRenderPipeline is HDRenderPipelineAsset))
                return;
            Camera camera = null;
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var light in root.GetComponentsInChildren<Light>())
                    if (light.type == LightType.Directional)
                        light.intensity *= 8000f;
                if (camera == null)
                    camera = root.GetComponentInChildren<Camera>();
            }
            if (camera == null)
                return;

            var data = camera.GetComponent<HDAdditionalCameraData>();
            if (data == null)
                data = camera.gameObject.AddComponent<HDAdditionalCameraData>();
            data.antialiasing = HDAdditionalCameraData.AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            // Put the overrides on a private layer seen only by the garden camera.
            const int lightingLayer = 30;
            data.volumeLayerMask |= 1 << lightingLayer;
            var settings = new GameObject("Courtyard daylight") { layer = lightingLayer };
            settings.transform.SetParent(camera.transform, false);
            var volume = settings.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1000f;
            var exposure = volume.profile.Add<Exposure>();
            exposure.mode.Override(ExposureMode.Fixed);
            exposure.fixedExposure.Override(14.1f);
            var blur = volume.profile.Add<MotionBlur>();
            blur.intensity.Override(0f);
        }
    }
}