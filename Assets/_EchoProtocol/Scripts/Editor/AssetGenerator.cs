#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace EchoProtocol.Editor
{
    /// <summary>
    /// Generates all Echo Protocol URP Lit materials into Assets/_EchoProtocol/Art/Materials/.
    /// </summary>
    public static class AssetGenerator
    {
        public const string MaterialsFolder = "Assets/_EchoProtocol/Art/Materials";
        private const string UrpLitShaderName = "Universal Render Pipeline/Lit";

        private static readonly int PropBaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int PropColor = Shader.PropertyToID("_Color");
        private static readonly int PropMetallic = Shader.PropertyToID("_Metallic");
        private static readonly int PropSmoothness = Shader.PropertyToID("_Smoothness");
        private static readonly int PropEmissionColor = Shader.PropertyToID("_EmissionColor");
        private static readonly int PropSurface = Shader.PropertyToID("_Surface");
        private static readonly int PropBlend = Shader.PropertyToID("_Blend");
        private static readonly int PropAlphaClip = Shader.PropertyToID("_AlphaClip");
        private static readonly int PropSrcBlend = Shader.PropertyToID("_SrcBlend");
        private static readonly int PropDstBlend = Shader.PropertyToID("_DstBlend");
        private static readonly int PropSrcBlendAlpha = Shader.PropertyToID("_SrcBlendAlpha");
        private static readonly int PropDstBlendAlpha = Shader.PropertyToID("_DstBlendAlpha");
        private static readonly int PropZWrite = Shader.PropertyToID("_ZWrite");

        [MenuItem("Tools/Echo Protocol/Generate Assets", priority = 100)]
        public static void GenerateAssetsMenu()
        {
            GenerateAllAssets(forceOverwrite: false);
        }

        [MenuItem("Tools/Echo Protocol/Regenerate Assets (Overwrite)", priority = 101)]
        public static void RegenerateAssetsMenu()
        {
            GenerateAllAssets(forceOverwrite: true);
        }

        /// <summary>
        /// Creates all required materials. Existing assets are preserved unless forceOverwrite is true.
        /// </summary>
        public static void GenerateAllAssets(bool forceOverwrite = false)
        {
            Shader urpLit = Shader.Find(UrpLitShaderName);
            if (urpLit == null)
            {
                Debug.LogError($"[AssetGenerator] Could not find shader '{UrpLitShaderName}'. Ensure URP is installed and active.");
                return;
            }

            EnsureFolderExists("Assets/_EchoProtocol/Art");
            EnsureFolderExists("Assets/_EchoProtocol/Art/Characters");
            EnsureFolderExists("Assets/_EchoProtocol/Art/Environment");
            EnsureFolderExists(MaterialsFolder);
            EnsureFolderExists("Assets/_EchoProtocol/Art/Shaders");
            EnsureFolderExists("Assets/_EchoProtocol/Art/Textures");
            EnsureFolderExists("Assets/_EchoProtocol/Art/VFX");

            int createdCount = 0;
            int skippedCount = 0;

            try
            {
                AssetDatabase.StartAssetEditing();

                // Environment & architecture materials
                Track(CreateLitMaterial(urpLit, "Mat_Floor_Lab", ParseHex("#E8EDF2"), 0.1f, 0.7f, false, Color.black, 0f, forceOverwrite), ref createdCount, ref skippedCount);
                Track(CreateLitMaterial(urpLit, "Mat_Wall_Lab", Color.white, 0.05f, 0.5f, false, Color.black, 0f, forceOverwrite, "HeadworksDado"), ref createdCount, ref skippedCount);
                Track(CreateLitMaterial(urpLit, "Mat_Metal_Panel", ParseHex("#364E48"), 0.6f, 0.8f, false, Color.black, 0f, forceOverwrite), ref createdCount, ref skippedCount);
                Track(CreateLitMaterial(urpLit, "Mat_Door", ParseHex("#467166"), 0.4f, 0.6f, false, Color.black, 0f, forceOverwrite), ref createdCount, ref skippedCount);
                Track(CreateLitMaterial(urpLit, "HeadworksEnamel", Color.white, 0.35f, 0.42f, false, Color.black, 0f, forceOverwrite, "HeadworksEnamel"), ref createdCount, ref skippedCount);

                // Puzzle object materials
                Color cyan = ParseHex("#48D9FF");
                Color green = ParseHex("#4CE0A0");
                Color grey = ParseHex("#6B7785");
                Color red = ParseHex("#FF5364");

                Track(CreateLitMaterial(urpLit, "Mat_PressurePlate_Active", cyan, 0.1f, 0.6f, true, cyan, 1.5f, forceOverwrite), ref createdCount, ref skippedCount);
                Track(CreateLitMaterial(urpLit, "Mat_PressurePlate_Inactive", grey, 0.1f, 0.5f, false, Color.black, 0f, forceOverwrite), ref createdCount, ref skippedCount);
                Track(CreateLitMaterial(urpLit, "Mat_Switch_Active", green, 0.1f, 0.6f, true, green, 1.5f, forceOverwrite), ref createdCount, ref skippedCount);
                Track(CreateLitMaterial(urpLit, "Mat_Switch_Inactive", grey, 0.1f, 0.5f, false, Color.black, 0f, forceOverwrite), ref createdCount, ref skippedCount);
                Track(CreateLitMaterial(urpLit, "Mat_Laser", red, 0.0f, 0.5f, true, red, 3.0f, forceOverwrite), ref createdCount, ref skippedCount);
                Track(CreateLitMaterial(urpLit, "Mat_ExitPortal_Active", green, 0.1f, 0.7f, true, green, 2.0f, forceOverwrite), ref createdCount, ref skippedCount);
                Track(CreateLitMaterial(urpLit, "Mat_ExitPortal_Inactive", ParseHex("#2A3444"), 0.2f, 0.5f, false, Color.black, 0f, forceOverwrite), ref createdCount, ref skippedCount);

                // Player materials
                Track(CreateLitMaterial(urpLit, "Mat_Player_Body", ParseHex("#E8EDF2"), 0.2f, 0.6f, false, Color.black, 0f, forceOverwrite), ref createdCount, ref skippedCount);
                Track(CreateLitMaterial(urpLit, "Mat_Player_Visor", cyan, 0.1f, 0.8f, true, cyan, 1.5f, forceOverwrite), ref createdCount, ref skippedCount);
                Track(CreateLitMaterial(urpLit, "Mat_Player_Armor", ParseHex("#26313D"), 0.4f, 0.6f, false, Color.black, 0f, forceOverwrite), ref createdCount, ref skippedCount);

                // Echo transparent hologram material
                Color echoViolet = ParseHex("#A879FF");
                Track(CreateTransparentLitMaterial(urpLit, "Mat_Echo_Hologram", echoViolet, 0.4f, 0.0f, 0.6f, true, echoViolet, 1.5f, forceOverwrite), ref createdCount, ref skippedCount);
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            Debug.Log($"[AssetGenerator] Completed. Created/Updated: {createdCount}, Skipped existing: {skippedCount}.");
        }

        private static void Track(bool created, ref int createdCount, ref int skippedCount)
        {
            if (created)
                createdCount++;
            else
                skippedCount++;
        }

        private static bool CreateLitMaterial(
            Shader shader,
            string materialName,
            Color baseColor,
            float metallic,
            float smoothness,
            bool enableEmission,
            Color emissionColor,
            float emissionIntensity,
            bool forceOverwrite,
            string textureName = null)
        {
            string assetPath = $"{MaterialsFolder}/{materialName}.mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (existing != null && !forceOverwrite)
                return false;

            Material mat = existing != null ? existing : new Material(shader);
            mat.shader = shader;
            mat.name = materialName;

            ConfigureOpaqueSurface(mat);
            mat.SetColor(PropBaseColor, baseColor);
            mat.SetColor(PropColor, baseColor);
            mat.SetFloat(PropMetallic, metallic);
            mat.SetFloat(PropSmoothness, smoothness);
            if (textureName != null) SetStationTexture(mat, textureName);

            ConfigureEmission(mat, enableEmission, emissionColor, emissionIntensity);

            if (existing == null)
            {
                AssetDatabase.CreateAsset(mat, assetPath);
            }
            else
            {
                EditorUtility.SetDirty(mat);
            }

            return true;
        }

        internal static void SetStationTexture(Material material, string textureName)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/_EchoProtocol/Art/Textures/{textureName}.png");
            material.SetTexture("_BaseMap", texture);
            material.SetTexture("_MainTex", texture);
        }

        private static bool CreateTransparentLitMaterial(
            Shader shader,
            string materialName,
            Color baseColor,
            float alpha,
            float metallic,
            float smoothness,
            bool enableEmission,
            Color emissionColor,
            float emissionIntensity,
            bool forceOverwrite)
        {
            string assetPath = $"{MaterialsFolder}/{materialName}.mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (existing != null && !forceOverwrite)
                return false;

            Material mat = existing != null ? existing : new Material(shader);
            mat.shader = shader;
            mat.name = materialName;

            baseColor.a = alpha;
            ConfigureTransparentAlphaSurface(mat);
            mat.SetColor(PropBaseColor, baseColor);
            mat.SetColor(PropColor, baseColor);
            mat.SetFloat(PropMetallic, metallic);
            mat.SetFloat(PropSmoothness, smoothness);

            ConfigureEmission(mat, enableEmission, emissionColor, emissionIntensity);

            if (existing == null)
            {
                AssetDatabase.CreateAsset(mat, assetPath);
            }
            else
            {
                EditorUtility.SetDirty(mat);
            }

            return true;
        }

        private static void ConfigureOpaqueSurface(Material mat)
        {
            mat.SetFloat(PropSurface, 0f);
            mat.SetFloat(PropBlend, 0f);
            mat.SetFloat(PropAlphaClip, 0f);
            mat.SetInt(PropSrcBlend, (int)BlendMode.One);
            mat.SetInt(PropDstBlend, (int)BlendMode.Zero);
            mat.SetInt(PropSrcBlendAlpha, (int)BlendMode.One);
            mat.SetInt(PropDstBlendAlpha, (int)BlendMode.Zero);
            mat.SetInt(PropZWrite, 1);
            mat.SetOverrideTag("RenderType", "Opaque");
            mat.SetShaderPassEnabled("DepthOnly", true);
            mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.DisableKeyword("_ALPHAMODULATE_ON");
            mat.renderQueue = (int)RenderQueue.Geometry;
        }

        private static void ConfigureTransparentAlphaSurface(Material mat)
        {
            mat.SetFloat(PropSurface, 1f);
            mat.SetFloat(PropBlend, 0f);
            mat.SetFloat(PropAlphaClip, 0f);
            mat.SetInt(PropSrcBlend, (int)BlendMode.SrcAlpha);
            mat.SetInt(PropDstBlend, (int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt(PropSrcBlendAlpha, (int)BlendMode.One);
            mat.SetInt(PropDstBlendAlpha, (int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt(PropZWrite, 0);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.SetShaderPassEnabled("DepthOnly", false);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.DisableKeyword("_ALPHAMODULATE_ON");
            mat.renderQueue = (int)RenderQueue.Transparent;
        }

        private static void ConfigureEmission(Material mat, bool enabled, Color color, float intensity)
        {
            if (enabled)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor(PropEmissionColor, color * intensity);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            else
            {
                mat.DisableKeyword("_EMISSION");
                mat.SetColor(PropEmissionColor, Color.black);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
            }
        }

        private static Color ParseHex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color color))
                return color;

            throw new ArgumentException($"Invalid hex color '{hex}'.", nameof(hex));
        }

        /// <summary>
        /// Ensures an AssetDatabase folder path exists, creating missing segments recursively.
        /// </summary>
        public static void EnsureFolderExists(string folderPath)
        {
            if (string.IsNullOrEmpty(folderPath) || AssetDatabase.IsValidFolder(folderPath))
                return;

            string normalized = folderPath.Replace('\\', '/').TrimEnd('/');
            string[] parts = normalized.Split('/');
            string current = parts[0];

            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }
    }
}
#endif
