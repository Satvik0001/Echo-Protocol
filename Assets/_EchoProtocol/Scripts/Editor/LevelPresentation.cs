#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace EchoProtocol.Editor
{
    /// <summary>Finishes generated gameplay rooms using their existing floor and wall geometry.</summary>
    internal static class LevelPresentation
    {
        private const string PropFolder = "Assets/_EchoProtocol/Art/Environment";
        private const float CutawayHeight = 0.95f;

        private static readonly Color[] SectorColors =
        {
            new Color32(137, 170, 200, 255),
            new Color32(177, 179, 195, 255),
            new Color32(219, 173, 108, 255),
            new Color32(213, 141, 113, 255),
            new Color32(216, 158, 171, 255),
            new Color32(201, 186, 133, 255),
            new Color32(148, 167, 190, 255),
            new Color32(196, 157, 128, 255),
            new Color32(185, 166, 189, 255),
            new Color32(231, 197, 157, 255)
        };

        internal static void Apply(int levelIndex, Camera camera)
        {
            GameObject floor = GameObject.Find("Floor");
            GameObject walls = GameObject.Find("Walls");
            if (camera == null || floor == null || walls == null)
                return;

            var deck = CollectBounds(floor);
            if (deck.Count == 0)
                return;

            int sector = Mathf.Clamp(levelIndex - 1, 0, SectorColors.Length - 1);
            Color accent = SectorColors[sector];
            var root = new GameObject("Lab Architecture").transform;

            Material chassis = GetMaterial("Lab_Chassis", new Color32(35, 61, 57, 255), 0.25f, 0f);
            Material trim = GetMaterial("Lab_Trim", new Color32(106, 118, 107, 255), 0.35f, 0f);
            Material diffuser = GetMaterial("Lab_Diffuser", new Color32(206, 218, 228, 255), 0.05f, 0.2f);
            Material accentLight = GetMaterial($"Lab_Sector_{sector + 1:00}", accent, 0.1f, 0.65f);
            Material plateMarking = GetMaterial("Lab_Plate_Marking", new Color32(247, 212, 138, 255), 0f, 1.05f);
            Material portalBeacon = GetMaterial("Lab_Portal_Beacon", new Color32(224, 241, 255, 255), 0f, 1.25f);

            List<Bounds> partitions = BuildCutawayPartitions(root, walls);
            FinishDeckSurfaces(floor);
            AddDeckEdges(root, deck, chassis, trim);
            AddWallFixtures(root, partitions, chassis, trim, diffuser, accentLight, sector);
            AddSpawnPad(root, deck, chassis, trim, diffuser, accentLight);
            AddPuzzleMarkings(chassis, trim, plateMarking, portalBeacon);
            ConfigureLighting(camera, accent);
            FrameCamera(camera, deck, partitions);
        }

        private static List<Bounds> CollectBounds(GameObject root)
        {
            var bounds = new List<Bounds>();
            foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>())
                bounds.Add(renderer.bounds);
            return bounds;
        }

        private static List<Bounds> BuildCutawayPartitions(Transform root, GameObject walls)
        {
            MeshRenderer[] renderers = walls.GetComponentsInChildren<MeshRenderer>();
            var visible = new List<Bounds>(renderers.Length);
            if (renderers.Length == 0)
                return visible;

            Bounds room = renderers[0].bounds;
            foreach (MeshRenderer renderer in renderers)
                room.Encapsulate(renderer.bounds);

            foreach (MeshRenderer renderer in renderers)
            {
                Bounds wall = renderer.bounds;
                bool alongX = wall.size.x >= wall.size.z;
                const float edgeTolerance = 0.04f;
                bool perimeter = alongX
                    ? wall.min.z <= room.min.z + edgeTolerance || wall.max.z >= room.max.z - edgeTolerance
                    : wall.min.x <= room.min.x + edgeTolerance || wall.max.x >= room.max.x - edgeTolerance;

                if (!perimeter && wall.size.y > CutawayHeight)
                {
                    // Keep the original full-height collider and replace only its opaque mesh.
                    renderer.enabled = false;
                    Vector3 size = new Vector3(wall.size.x, CutawayHeight, wall.size.z);
                    Vector3 center = new Vector3(wall.center.x, wall.min.y + CutawayHeight * 0.5f, wall.center.z);
                    AddPart(root, "Cutaway Partition", PrimitiveType.Cube, center, Quaternion.identity, size,
                        renderer.sharedMaterial).shadowCastingMode = ShadowCastingMode.On;
                    wall = new Bounds(center, size);
                }

                visible.Add(wall);
            }

            return visible;
        }

        private static void AddPuzzleMarkings(Material chassis, Material trim, Material plateMarking,
            Material portalBeacon)
        {
            foreach (PressurePlate plate in Object.FindObjectsByType<PressurePlate>(FindObjectsSortMode.None))
            {
                Transform pad = plate.transform;
                Vector3 center = pad.position;
                AddPart(pad, "Plate Recess", PrimitiveType.Cylinder, center, Quaternion.identity,
                    new Vector3(1.65f, 0.017f, 1.65f), chassis);
                for (int i = 0; i < 4; i++)
                {
                    Quaternion rotation = Quaternion.Euler(0f, i * 90f, 0f);
                    AddPart(pad, "Plate Corner", PrimitiveType.Cube,
                        center + rotation * new Vector3(0.68f, 0.014f, 0.84f), rotation,
                        new Vector3(0.43f, 0.025f, 0.115f), plateMarking);
                    AddPart(pad, "Plate Corner", PrimitiveType.Cube,
                        center + rotation * new Vector3(0.84f, 0.014f, 0.68f), rotation,
                        new Vector3(0.115f, 0.025f, 0.43f), plateMarking);
                }
            }

            foreach (ExitPortal portal in Object.FindObjectsByType<ExitPortal>(FindObjectsSortMode.None))
            {
                Transform pad = portal.transform;
                Vector3 center = pad.position + Vector3.up * 1.25f;
                Quaternion facing = Quaternion.Euler(0f, 45f, 0f);
                for (int i = 0; i < 4; i++)
                {
                    Quaternion segment = facing * Quaternion.Euler(0f, 0f, 45f + i * 90f);
                    AddPart(pad, "Exit Beacon", PrimitiveType.Cube,
                        center + segment * Vector3.up * 0.275f, segment,
                        new Vector3(0.55f, 0.09f, 0.075f), portalBeacon);
                }
                AddPart(pad, "Exit Beacon Core", PrimitiveType.Cube, center, Quaternion.Euler(0f, 45f, 45f),
                    new Vector3(0.19f, 0.19f, 0.105f), portalBeacon);
            }

            foreach (DoorController door in Object.FindObjectsByType<DoorController>(FindObjectsSortMode.None))
            {
                Transform panel = door.transform.Find("DoorPanel");
                if (panel == null || !panel.TryGetComponent(out MeshRenderer renderer))
                    continue;

                renderer.enabled = false;
                Quaternion rotation = panel.rotation;
                Vector3 size = panel.lossyScale;
                Vector3 center = panel.position - rotation * Vector3.up * ((size.y - CutawayHeight) * 0.5f);
                Vector3 visualSize = new Vector3(size.x, CutawayHeight, size.z);
                Vector3 top = center + Vector3.up * (CutawayHeight * 0.5f);
                // These pieces follow the moving panel without replacing its collider or animation.
                AddDoorPart(panel, "Cutaway Door Panel", center, rotation, visualSize, renderer.sharedMaterial);
                AddDoorPart(panel, "Door Rail", top, rotation,
                    new Vector3(size.x, 0.05f, size.z + 0.025f), trim);
                AddDoorPart(panel, "Door Center Mark", top + Vector3.up * 0.034f, rotation,
                    new Vector3(size.x * 0.34f, 0.024f, size.z * 0.55f), plateMarking);
            }
        }

        private static void AddDoorPart(Transform panel, string name, Vector3 position, Quaternion rotation,
            Vector3 size, Material material)
        {
            Vector3 scale = panel.lossyScale;
            Vector3 localScale = new Vector3(size.x / scale.x, size.y / scale.y, size.z / scale.z);
            AddPart(panel, name, PrimitiveType.Cube, position, rotation, localScale, material);
        }

        private static void FinishDeckSurfaces(GameObject floor)
        {
            Material panel = GetMaterial("Lab_Deck_Panel", Color.white, 0.12f, 0f, "HeadworksDeck");
            Material servicePanel = GetMaterial("Lab_Deck_Service", Color.white, 0.18f, 0f, "HeadworksDrain");
            foreach (MeshRenderer renderer in floor.GetComponentsInChildren<MeshRenderer>())
            {
                if (renderer.name != "FloorTile")
                    continue;

                Vector3 center = renderer.bounds.center;
                int column = Mathf.FloorToInt(center.x * 0.5f);
                int row = Mathf.FloorToInt(center.z * 0.5f);
                renderer.sharedMaterial = (column + 2 * row) % 5 == 0 ? servicePanel : panel;
            }
        }

        private static void AddDeckEdges(Transform root, List<Bounds> deck, Material chassis, Material trim)
        {
            foreach (Bounds tile in deck)
            {
                AddDeckEdge(root, deck, tile, Vector3.left, chassis, trim);
                AddDeckEdge(root, deck, tile, Vector3.right, chassis, trim);
                AddDeckEdge(root, deck, tile, Vector3.back, chassis, trim);
                AddDeckEdge(root, deck, tile, Vector3.forward, chassis, trim);
            }
        }

        private static void AddDeckEdge(Transform root, List<Bounds> deck, Bounds tile, Vector3 outward,
            Material chassis, Material trim)
        {
            bool xEdge = outward.x != 0f;
            float halfDepth = xEdge ? tile.extents.x : tile.extents.z;
            Vector3 rim = tile.center + outward * halfDepth;
            Vector3 probe = rim + outward * 0.08f;
            if (deck.Exists(other => other.Contains(probe)))
                return;

            float length = xEdge ? tile.size.z : tile.size.x;
            Vector3 inward = -outward * 0.08f;
            Quaternion rotation = Quaternion.LookRotation(outward);
            AddPart(root, "Deck Fascia", PrimitiveType.Cube, rim + inward + Vector3.down * 0.22f, rotation,
                new Vector3(length, 0.44f, 0.15f), chassis);
            AddPart(root, "Deck Edge Finish", PrimitiveType.Cube, rim + Vector3.down * 0.09f, rotation,
                new Vector3(length - 0.04f, 0.06f, 0.025f), trim);
        }

        private static void AddWallFixtures(Transform root, List<Bounds> walls, Material chassis, Material trim,
            Material diffuser, Material accent, int sector)
        {
            GameObject fixture = GetWallFixturePrefab(chassis, trim, diffuser);
            GameObject gauge = AssetDatabase.LoadAssetAtPath<GameObject>(PropFolder + "/HeadworksGauge.prefab");
            GameObject riser = AssetDatabase.LoadAssetAtPath<GameObject>(PropFolder + "/BypassRiser.prefab");
            foreach (Bounds wall in walls)
            {
                bool alongX = wall.size.x >= wall.size.z;
                Vector3 normal = alongX ? Vector3.back : Vector3.left;
                Quaternion rotation = Quaternion.LookRotation(normal);
                float length = alongX ? wall.size.x : wall.size.z;
                Vector3 cap = new Vector3(wall.center.x, wall.max.y + 0.018f, wall.center.z);
                float thickness = alongX ? wall.size.z : wall.size.x;
                AddPart(root, "Partition Cap", PrimitiveType.Cube, cap, rotation,
                    new Vector3(length, 0.05f, thickness + 0.03f), chassis);

                if (wall.size.y < 1.5f || length < 1.1f)
                    continue;

                Vector3 along = rotation * Vector3.right;
                Vector3 face = wall.center + normal * (thickness * 0.5f);
                face.y = wall.max.y - 0.55f;
                int count = Mathf.Max(1, Mathf.FloorToInt(length / (sector % 2 == 0 ? 2.7f : 3.4f)));
                for (int i = 0; i < count; i++)
                {
                    float offset = length * ((i + 0.5f) / count - 0.5f);
                    Vector3 position = face + along * offset;
                    GameObject model = fixture;
                    if (length >= 2.7f && i == count / 2)
                        model = alongX == (sector % 2 == 0) ? gauge : riser;
                    var panel = (GameObject)PrefabUtility.InstantiatePrefab(model, root);
                    panel.transform.SetPositionAndRotation(position, rotation);
                    AddPart(panel.transform, "Sector Inlay", PrimitiveType.Cube,
                        position + rotation * new Vector3(-0.26f, 0.07f, 0.071f), rotation,
                        new Vector3(0.09f, 0.19f, 0.018f), accent);
                }
            }
        }

        private static GameObject GetWallFixturePrefab(Material chassis, Material trim, Material diffuser)
        {
            const string path = PropFolder + "/Lab_ServicePanel.prefab";
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset != null)
                return asset;

            AssetGenerator.EnsureFolderExists(PropFolder);
            var fixture = new GameObject("Lab_ServicePanel");
            AddPart(fixture.transform, "Housing", PrimitiveType.Cube, new Vector3(0f, 0f, 0.025f),
                Quaternion.identity, new Vector3(0.76f, 0.38f, 0.07f), chassis);
            AddPart(fixture.transform, "Vent Bed", PrimitiveType.Cube, new Vector3(0.08f, -0.07f, 0.066f),
                Quaternion.identity, new Vector3(0.44f, 0.13f, 0.025f), trim);
            AddPart(fixture.transform, "Diffuser", PrimitiveType.Cube, new Vector3(0.08f, 0.1f, 0.073f),
                Quaternion.identity, new Vector3(0.44f, 0.045f, 0.025f), diffuser);
            for (int i = 0; i < 4; i++)
            {
                AddPart(fixture.transform, "Vent Louver", PrimitiveType.Cube,
                    new Vector3(-0.07f + i * 0.1f, -0.07f, 0.084f), Quaternion.identity,
                    new Vector3(0.045f, 0.09f, 0.018f), chassis);
            }

            asset = PrefabUtility.SaveAsPrefabAsset(fixture, path);
            Object.DestroyImmediate(fixture);
            return asset;
        }

        private static void AddSpawnPad(Transform root, List<Bounds> deck, Material chassis, Material trim,
            Material diffuser, Material accent)
        {
            GameObject spawn = GameObject.Find("PlayerSpawn");
            if (spawn == null)
                return;

            Vector3 center = spawn.transform.position;
            const float tileSeamTolerance = 0.025f;
            int tileIndex = deck.FindIndex(tile =>
                center.x >= tile.min.x - tileSeamTolerance && center.x <= tile.max.x + tileSeamTolerance &&
                center.z >= tile.min.z - tileSeamTolerance && center.z <= tile.max.z + tileSeamTolerance);
            if (tileIndex < 0)
                return;

            center.y = deck[tileIndex].max.y;
            var pad = new GameObject("Loop Return Pad").transform;
            pad.SetParent(root, false);
            pad.position = center;
            AddPart(pad, "Recessed Rim", PrimitiveType.Cylinder, center, Quaternion.identity,
                new Vector3(1.38f, 0.012f, 1.38f), chassis);
            AddPart(pad, "Indicator Ring", PrimitiveType.Cylinder, center + Vector3.up * 0.012f,
                Quaternion.identity, new Vector3(1.22f, 0.008f, 1.22f), accent);
            AddPart(pad, "Deck Disc", PrimitiveType.Cylinder, center + Vector3.up * 0.02f,
                Quaternion.identity, new Vector3(1.01f, 0.008f, 1.01f), trim);

            for (int i = 0; i < 4; i++)
            {
                Quaternion rotation = Quaternion.Euler(0f, i * 90f, 0f);
                AddPart(pad, "Alignment Mark", PrimitiveType.Cube,
                    center + rotation * new Vector3(0f, 0.029f, 0.35f), rotation,
                    new Vector3(0.075f, 0.012f, 0.19f), diffuser);
            }
        }

        private static void ConfigureLighting(Camera camera, Color accent)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color32(150, 170, 196, 255);
            RenderSettings.ambientEquatorColor = new Color32(101, 116, 139, 255);
            RenderSettings.ambientGroundColor = new Color32(57, 70, 92, 255);
            camera.backgroundColor = new Color32(16, 23, 34, 255);

            Light key = GameObject.Find("Directional Light")?.GetComponent<Light>();
            if (key != null)
            {
                key.transform.rotation = Quaternion.Euler(58f, 22f, 0f);
                key.color = new Color32(251, 240, 228, 255);
                key.intensity = 1.15f;
                key.shadowStrength = 0.6f;
                RenderSettings.sun = key;
            }

            Light fill = GameObject.Find("Fill Light")?.GetComponent<Light>();
            if (fill != null)
            {
                fill.transform.rotation = Quaternion.Euler(29f, 209f, 0f);
                fill.color = Color.Lerp(new Color32(153, 187, 233, 255), accent, 0.45f);
                fill.intensity = 0.35f;
            }
        }

        private static void FrameCamera(Camera camera, List<Bounds> deck, List<Bounds> walls)
        {
            Quaternion rotation = Quaternion.Euler(49f, 45f, 0f);
            Quaternion inverse = Quaternion.Inverse(rotation);
            Bounds projected = new Bounds(inverse * deck[0].center, Vector3.zero);
            foreach (Bounds tile in deck)
                EncapsulateProjected(ref projected, tile, inverse);
            foreach (Bounds wall in walls)
                EncapsulateProjected(ref projected, wall, inverse);

            camera.transform.SetPositionAndRotation(rotation * projected.center - rotation * Vector3.forward * 30f, rotation);
            LevelCameraFraming framing = camera.gameObject.AddComponent<LevelCameraFraming>();
            framing.Configure(projected.extents.x + 0.65f, (projected.extents.y + 0.35f) / 0.83f);
        }

        private static void EncapsulateProjected(ref Bounds projected, Bounds world, Quaternion inverse)
        {
            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 offset = new Vector3(
                    (corner & 1) == 0 ? -world.extents.x : world.extents.x,
                    (corner & 2) == 0 ? -world.extents.y : world.extents.y,
                    (corner & 4) == 0 ? -world.extents.z : world.extents.z);
                projected.Encapsulate(inverse * (world.center + offset));
            }
        }

        private static Material GetMaterial(string name, Color color, float metallic, float emission, string textureName = null)
        {
            string path = $"{AssetGenerator.MaterialsFolder}/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
                return material;

            AssetGenerator.EnsureFolderExists(AssetGenerator.MaterialsFolder);
            material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", 0.42f);
            if (textureName != null) AssetGenerator.SetStationTexture(material, textureName);
            if (emission > 0f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * emission);
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static MeshRenderer AddPart(Transform parent, string name, PrimitiveType shape, Vector3 position,
            Quaternion rotation, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(shape);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.SetPositionAndRotation(position, rotation);
            part.transform.localScale = scale;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            var renderer = part.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return renderer;
        }
    }
}
#endif
