using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace EchoProtocol
{
    /// <summary>Holds the last recorded pose of an expired Echo as it drifts upward and fades away.</summary>
    public sealed class EchoTapeEnd : MonoBehaviour
    {
        private const float RiseDuration = 1.2f;
        private const float QuietFadeDuration = 0.22f;
        private const float RiseHeight = 1.4f;
        private static readonly int Fade = Shader.PropertyToID("_Fade");

        private readonly List<Mesh> _bakedPoses = new();
        private Material _ink;
        private LoopClock _clock;
        private float _startTime;
        private float _duration;
        private float _rise;
        private Vector3 _startPosition;

        internal static EchoTapeEnd Capture(IReadOnlyList<EchoReplayController> echoes, Transform parent, LoopClock clock)
        {
            Shader shader = Resources.Load<Shader>("EchoTapeEnd");
            if (shader == null) return null;

            var imprint = new GameObject("Echo Tape End").AddComponent<EchoTapeEnd>();
            imprint.transform.SetParent(parent, false);
            imprint._clock = clock;
            imprint._startTime = clock.ElapsedTime;
            bool quiet = SettingsManager.ReducedVFX;
            imprint._duration = quiet ? QuietFadeDuration : RiseDuration;
            imprint._rise = quiet ? 0f : RiseHeight;
            imprint._startPosition = imprint.transform.position;
            imprint._ink = new Material(shader);
            foreach (var echo in echoes)
            {
                if (echo != null)
                    imprint.CaptureEngineer(echo.transform.Find("Station Engineer"));
            }
            return imprint;
        }

        private void CaptureEngineer(Transform model)
        {
            if (model == null) return;
            Mesh mesh;
            var skin = model.GetComponentInChildren<SkinnedMeshRenderer>();
            if (skin != null && skin.enabled && skin.sharedMesh != null)
            {
                model = skin.transform;
                mesh = new Mesh { name = "Final recorded pose" };
                skin.BakeMesh(mesh, false);
                _bakedPoses.Add(mesh);
            }
            else if (model.TryGetComponent<MeshFilter>(out var filter) && filter.sharedMesh != null)
            {
                mesh = filter.sharedMesh;
            }
            else return;

            var snapshot = new GameObject("Ink silhouette", typeof(MeshFilter), typeof(MeshRenderer));
            snapshot.layer = model.gameObject.layer;
            snapshot.transform.SetParent(model, false);
            snapshot.transform.SetParent(transform, true);
            snapshot.GetComponent<MeshFilter>().sharedMesh = mesh;
            var inkRenderer = snapshot.GetComponent<MeshRenderer>();
            inkRenderer.sharedMaterial = _ink;
            inkRenderer.shadowCastingMode = ShadowCastingMode.Off;
            inkRenderer.receiveShadows = false;
        }

        private void LateUpdate()
        {
            float age = _clock.ElapsedTime - _startTime;
            if (age < 0f || age >= _duration)
            {
                Destroy(gameObject);
                return;
            }

            float progress = age / _duration;
            // Lift away quickly, then slow while the silhouette thins out.
            float lift = 1f - (1f - progress) * (1f - progress);
            transform.position = _startPosition + Vector3.up * (_rise * lift);
            _ink.SetFloat(Fade, 1f - Mathf.SmoothStep(0f, 1f, progress));
        }

        private void OnDestroy()
        {
            foreach (Mesh mesh in _bakedPoses)
                Destroy(mesh);
            if (_ink != null) Destroy(_ink);
        }
    }
}
