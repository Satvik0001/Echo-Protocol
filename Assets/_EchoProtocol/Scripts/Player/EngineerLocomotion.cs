using System.Collections.Generic;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Rigs the rigid station uniform at runtime and poses it, leaving the movement root free.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class EngineerLocomotion : MonoBehaviour
    {
        // Order of the bones and bind poses in the generated skin.
        private enum Joint
        {
            Pelvis, Coat, Head, LeftHip, LeftKnee, LeftAnkle, RightHip, RightKnee, RightAnkle,
            LeftShoulder, LeftElbow, RightShoulder, RightElbow
        }

        // Pivot of each joint in model space, matching the Station Engineer mesh.
        private static readonly Vector3[] Pivots =
        {
            new(0f, 0.46f, 0f), new(0f, 0.48f, 0f), new(0f, 0.88f, 0f),
            new(-0.125f, 0.46f, 0f), new(-0.125f, 0.286f, 0f), new(-0.125f, 0.17f, 0f),
            new(0.125f, 0.46f, 0f), new(0.125f, 0.286f, 0f), new(0.125f, 0.17f, 0f),
            new(-0.18f, 0.82f, 0f), new(-0.284f, 0.652f, 0.026f),
            new(0.18f, 0.82f, 0f), new(0.284f, 0.652f, 0.026f)
        };

        private static readonly Joint[] Parents =
        {
            Joint.Pelvis, Joint.Pelvis, Joint.Coat,
            Joint.Pelvis, Joint.LeftHip, Joint.LeftKnee,
            Joint.Pelvis, Joint.RightHip, Joint.RightKnee,
            Joint.Coat, Joint.LeftShoulder,
            Joint.Coat, Joint.RightShoulder
        };

        // Every Player and Echo shares one weighted copy of the source mesh.
        private static readonly Dictionary<Mesh, Mesh> Skins = new();

        private Transform[] _joints;
        private Transform _actor;
        private PlayerController _player;
        private EchoReplayController _echo;
        private LoopClock _clock;
        private Vector3 _restPelvis;
        private Vector3 _lastPosition;
        private float _lastTime;
        private float _phase;
        private float _effort;

        private void Awake()
        {
            _player = GetComponentInParent<PlayerController>();
            _echo = GetComponentInParent<EchoReplayController>();
            _actor = _player != null ? _player.transform : _echo != null ? _echo.transform : null;
            _clock = FindAnyObjectByType<LoopClock>();
            Mesh source = GetComponent<MeshFilter>().sharedMesh;
            if (_actor == null || _clock == null || source == null || !source.isReadable)
            {
                enabled = false;
                return;
            }
            BuildRig(source);
            _restPelvis = _joints[(int)Joint.Pelvis].localPosition;
            _lastPosition = _actor.position;
            _lastTime = _clock.ElapsedTime;
        }

        private void BuildRig(Mesh source)
        {
            var skinObject = new GameObject("Skin") { layer = gameObject.layer };
            skinObject.transform.SetParent(transform, false);

            _joints = new Transform[Pivots.Length];
            var bindPoses = new Matrix4x4[Pivots.Length];
            for (int i = 0; i < Pivots.Length; i++)
            {
                var joint = new GameObject(((Joint)i).ToString()).transform;
                int parent = (int)Parents[i];
                joint.SetParent(i == 0 ? skinObject.transform : _joints[parent], false);
                joint.localPosition = i == 0 ? Pivots[i] : Pivots[i] - Pivots[parent];
                _joints[i] = joint;
                bindPoses[i] = Matrix4x4.Translate(-Pivots[i]);
            }

            if (!Skins.TryGetValue(source, out Mesh mesh) || mesh == null)
            {
                mesh = Instantiate(source);
                mesh.name = source.name + " (rigged)";
                mesh.boneWeights = WeighParts(source);
                mesh.bindposes = bindPoses;
                Skins[source] = mesh;
            }

            var rigid = GetComponent<MeshRenderer>();
            var skin = skinObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh = mesh;
            skin.bones = _joints;
            skin.sharedMaterials = rigid.sharedMaterials;
            skin.shadowCastingMode = rigid.shadowCastingMode;
            skin.receiveShadows = rigid.receiveShadows;
            Bounds bounds = source.bounds;
            bounds.Expand(0.6f);
            skin.localBounds = bounds;
            rigid.enabled = false;
        }

        /// <summary>
        /// The uniform is modelled as separate closed parts (boots, sleeves, helmet and so on),
        /// so each part is bound by where it sits. Only legs and arms blend across two joints.
        /// </summary>
        private static BoneWeight[] WeighParts(Mesh mesh)
        {
            Vector3[] vertices = mesh.vertices;
            int[] root = new int[vertices.Length];
            for (int i = 0; i < root.Length; i++) root[i] = i;

            int Find(int i)
            {
                while (root[i] != i) i = root[i] = root[root[i]];
                return i;
            }

            // Hard edges duplicate vertices, so weld by position before walking the triangles.
            var welded = new Dictionary<Vector3Int, int>();
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3Int key = Vector3Int.RoundToInt(vertices[i] * 10000f);
                if (welded.TryGetValue(key, out int other)) root[Find(i)] = Find(other);
                else welded.Add(key, i);
            }
            int[] triangles = mesh.triangles;
            for (int i = 0; i < triangles.Length; i += 3)
            {
                root[Find(triangles[i + 1])] = Find(triangles[i]);
                root[Find(triangles[i + 2])] = Find(triangles[i]);
            }

            var parts = new Dictionary<int, Bounds>();
            for (int i = 0; i < vertices.Length; i++)
            {
                int part = Find(i);
                if (!parts.TryGetValue(part, out Bounds bounds)) bounds = new Bounds(vertices[i], Vector3.zero);
                bounds.Encapsulate(vertices[i]);
                parts[part] = bounds;
            }

            var weights = new BoneWeight[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
                weights[i] = Weigh(vertices[i], parts[Find(i)]);
            return weights;
        }

        private static BoneWeight Weigh(Vector3 vertex, Bounds part)
        {
            bool left = part.center.x < 0f;
            float side = Mathf.Abs(part.center.x);

            if (part.min.y >= 0.86f) return Bind(Joint.Head);
            if (part.max.y <= 0.2f) return Bind(left ? Joint.LeftAnkle : Joint.RightAnkle);

            // Trouser legs and knee bands.
            if (part.max.y <= 0.5f && side > 0.05f && part.size.x < 0.25f)
            {
                float toKnee = Mathf.InverseLerp(0.34f, 0.23f, vertex.y);
                return Blend(left ? Joint.LeftHip : Joint.RightHip, left ? Joint.LeftKnee : Joint.RightKnee, toKnee);
            }

            // Sleeves, elbow bands and gloves sit outboard of the coat.
            if (side > 0.2f)
            {
                Joint shoulder = left ? Joint.LeftShoulder : Joint.RightShoulder;
                Joint elbow = left ? Joint.LeftElbow : Joint.RightElbow;
                Vector3 upperArm = (Pivots[(int)elbow] - Pivots[(int)shoulder]).normalized;
                float toElbow = Mathf.Clamp01(0.5f + Vector3.Dot(vertex - Pivots[(int)elbow], upperArm) / 0.07f);
                return Blend(shoulder, elbow, toElbow);
            }

            return Bind(Joint.Coat);
        }

        private static BoneWeight Bind(Joint joint) => new() { boneIndex0 = (int)joint, weight0 = 1f };

        private static BoneWeight Blend(Joint upper, Joint lower, float amount) => new()
        {
            boneIndex0 = (int)upper, weight0 = 1f - amount,
            boneIndex1 = (int)lower, weight1 = amount
        };

        private void LateUpdate()
        {
            float time = _clock.ElapsedTime;
            float delta = time - _lastTime;
            Vector3 travel = _actor.position - _lastPosition;
            _lastPosition = _actor.position;
            _lastTime = time;
            if (delta < 0f)
            {
                _phase = 0f;
                _effort = 0f;
                ApplyPose(time);
                return;
            }
            if (delta == 0f) return;

            // A rider travels with the ferry even when both boots are planted.
            bool moving = _player != null ? _player.IsMoving : _echo.IsWalking;
            travel.y = 0f;
            float distance = moving ? Mathf.Min(travel.magnitude, 6f * delta) : 0f;
            float speed = distance / delta;
            _effort = Mathf.MoveTowards(_effort, Mathf.Clamp01(speed / 3.1f), 8f * delta);
            _phase = Mathf.Repeat(_phase + distance * 2f * Mathf.PI / 1.95f, 2f * Mathf.PI);
            ApplyPose(time);
        }

        private void ApplyPose(float time)
        {
            float swing = Mathf.Sin(_phase) * _effort;
            float breath = Mathf.Sin(time * 2.2f) * (1f - _effort);
            float lift = Mathf.Cos(_phase);
            _joints[(int)Joint.Pelvis].localPosition =
                _restPelvis + new Vector3(0.012f * swing, 0.018f * lift * lift * _effort, 0f);
            _joints[(int)Joint.Coat].localRotation = Quaternion.Euler(
                6f * _effort + 0.8f * breath, 6f * swing, 2.3f * swing);
            _joints[(int)Joint.Head].localRotation = Quaternion.Euler(
                -4.5f * _effort - 0.55f * breath, -4.5f * swing, -1.9f * swing);
            PoseSide(Joint.LeftHip, Joint.LeftKnee, Joint.LeftAnkle, Joint.LeftShoulder, Joint.LeftElbow, swing, lift);
            PoseSide(Joint.RightHip, Joint.RightKnee, Joint.RightAnkle, Joint.RightShoulder, Joint.RightElbow, -swing, -lift);
        }

        private void PoseSide(Joint hip, Joint knee, Joint ankle, Joint shoulder, Joint elbow, float swing, float recovery)
        {
            // Bend the returning knee and flatten the boot as it comes forward to plant.
            float thigh = -36f * swing;
            float shin = (5f + 36f * Mathf.Max(0f, recovery)) * _effort;
            _joints[(int)hip].localRotation = Quaternion.Euler(thigh, 0f, 0f);
            _joints[(int)knee].localRotation = Quaternion.Euler(shin, 0f, 0f);
            _joints[(int)ankle].localRotation = Quaternion.Euler(-0.78f * (thigh + shin), 0f, 0f);
            _joints[(int)shoulder].localRotation = Quaternion.Euler(30f * swing, 0f, 0f);
            _joints[(int)elbow].localRotation = Quaternion.Euler(-12f * _effort + 9f * swing, 0f, 0f);
        }
    }
}
