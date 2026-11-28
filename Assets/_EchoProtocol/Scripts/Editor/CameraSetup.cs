#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace EchoProtocol.Editor
{
    /// <summary>
    /// Configures the isometric URP camera and post-processing Volume profile for Echo Protocol.
    /// </summary>
    public static class CameraSetup
    {
        public const string VolumeProfilePath = "Assets/_EchoProtocol/Settings/EchoProtocolVolumeProfile.asset";

        private static readonly Vector3 DefaultCameraPosition = new Vector3(-11.9f, 14.1f, -11.9f);
        private static readonly Vector3 DefaultCameraEuler = new Vector3(40f, 45f, 0f);
        private const float DefaultOrthoSize = 8f;

        [MenuItem("Tools/Echo Protocol/Setup Isometric Camera", priority = 120)]
        public static void SetupCameraMenu()
        {
            SetupIsometricCamera(forceOverwriteProfile: false);
        }

        [MenuItem("Tools/Echo Protocol/Setup Isometric Camera (Overwrite Profile)", priority = 121)]
        public static void SetupCameraForceMenu()
        {
            SetupIsometricCamera(forceOverwriteProfile: true);
        }

        /// <summary>
        /// Creates or configures the scene's Main Camera for isometric URP rendering and attaches
        /// a Global Volume with Bloom, Color Adjustments, and Vignette.
        /// </summary>
        public static Camera SetupIsometricCamera(bool forceOverwriteProfile = false)
        {
            Camera cam = FindOrCreateMainCamera();
            ConfigureCameraTransformAndProjection(cam);
            ConfigureUrpCameraData(cam);

            VolumeProfile profile = GetOrCreateVolumeProfile(forceOverwriteProfile);
            ConfigureVolumeComponent(cam.gameObject, profile);

            EditorUtility.SetDirty(cam.gameObject);
            if (cam.gameObject.scene.IsValid())
                EditorSceneManager.MarkSceneDirty(cam.gameObject.scene);

            Selection.activeGameObject = cam.gameObject;
            Debug.Log($"[CameraSetup] Configured isometric URP camera '{cam.name}' with Volume profile '{VolumeProfilePath}'.");
            return cam;
        }

        private static Camera FindOrCreateMainCamera()
        {
            Camera cam = Camera.main;
            if (cam != null)
                return cam;

            GameObject existing = GameObject.Find("Main Camera");
            if (existing != null)
            {
                cam = existing.GetComponent<Camera>();
                if (cam == null)
                    cam = existing.AddComponent<Camera>();

                existing.tag = "MainCamera";
                return cam;
            }

            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            cam = camObj.AddComponent<Camera>();
            camObj.AddComponent<AudioListener>();
            Undo.RegisterCreatedObjectUndo(camObj, "Create Echo Protocol Main Camera");
            return cam;
        }

        private static void ConfigureCameraTransformAndProjection(Camera cam)
        {
            Undo.RecordObject(cam.transform, "Configure Isometric Camera Transform");
            Undo.RecordObject(cam, "Configure Isometric Camera Projection");

            cam.transform.position = DefaultCameraPosition;
            cam.transform.rotation = Quaternion.Euler(DefaultCameraEuler);

            cam.orthographic = true;
            cam.orthographicSize = DefaultOrthoSize;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 100f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.10f, 0.14f, 1f);
        }

        private static void ConfigureUrpCameraData(Camera cam)
        {
            UniversalAdditionalCameraData urpData = cam.GetComponent<UniversalAdditionalCameraData>();
            if (urpData == null)
                urpData = Undo.AddComponent<UniversalAdditionalCameraData>(cam.gameObject);
            else
                Undo.RecordObject(urpData, "Configure URP Camera Data");

            urpData.renderType = CameraRenderType.Base;
            urpData.renderPostProcessing = true;
            urpData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            urpData.volumeLayerMask = ~0;
        }

        private static void ConfigureVolumeComponent(GameObject target, VolumeProfile profile)
        {
            Volume volume = target.GetComponent<Volume>();
            if (volume == null)
                volume = Undo.AddComponent<Volume>(target);
            else
                Undo.RecordObject(volume, "Configure Camera Volume");

            volume.isGlobal = true;
            volume.priority = 1f;
            volume.weight = 1f;
            volume.sharedProfile = profile;
        }

        /// <summary>
        /// Loads the shared VolumeProfile at VolumeProfilePath or creates it if missing (or when forced).
        /// </summary>
        public static VolumeProfile GetOrCreateVolumeProfile(bool forceOverwrite = false)
        {
            AssetGenerator.EnsureFolderExists("Assets/_EchoProtocol/Settings");

            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfilePath);
            if (profile != null && !forceOverwrite)
                return profile;

            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                profile.name = "EchoProtocolVolumeProfile";
                AssetDatabase.CreateAsset(profile, VolumeProfilePath);
            }

            ConfigureBloom(profile);
            ConfigureColorAdjustments(profile);
            ConfigureVignette(profile);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return profile;
        }

        private static void ConfigureBloom(VolumeProfile profile)
        {
            Bloom bloom = GetOrAddVolumeComponent<Bloom>(profile);
            bloom.active = true;
            bloom.intensity.Override(0.3f);
            bloom.threshold.Override(1.2f);
            EditorUtility.SetDirty(bloom);
        }

        private static void ConfigureColorAdjustments(VolumeProfile profile)
        {
            ColorAdjustments colorAdjustments = GetOrAddVolumeComponent<ColorAdjustments>(profile);
            colorAdjustments.active = true;
            colorAdjustments.saturation.Override(10f);
            EditorUtility.SetDirty(colorAdjustments);
        }

        private static void ConfigureVignette(VolumeProfile profile)
        {
            Vignette vignette = GetOrAddVolumeComponent<Vignette>(profile);
            vignette.active = true;
            vignette.intensity.Override(0.15f);
            EditorUtility.SetDirty(vignette);
        }

        private static T GetOrAddVolumeComponent<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T existing))
                return existing;

            T component = profile.Add<T>(overrides: false);
            component.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }
    }
}
#endif
