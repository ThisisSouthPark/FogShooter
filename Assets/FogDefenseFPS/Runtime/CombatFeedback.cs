using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FogDefense
{
    public sealed class CombatFeedback : MonoBehaviour
    {
        [SerializeField] private Volume damageVolume;

        [Header("Hit Particles")]
        [SerializeField] private Mesh sparkMesh = null;
        [SerializeField] private Material sparkMaterial = null;
        [SerializeField, Min(0)] private int sparkCount = 12;
        [SerializeField, Min(0)] private int blastSparkCount = 30;
        [SerializeField, Min(0)] private float sparkSpeed = 6;
        [SerializeField, Min(0)] private float sparkSizeScale = 1;
        private VolumeProfile damageProfile;
        private ParticleSystem sparks;

        [Header("Tracers")]
        [Tooltip("Unlit, alpha-blended or additive material for tracers. Falls back to the spark material.")]
        [SerializeField] private Material tracerMaterial = null;
        private const float TracerFadeSeconds = 0.08f;
        private readonly Stack<Tracer> tracerPool = new();
        private readonly List<Tracer> fadingTracers = new();
        private Transform tracerRoot;
        private Material tracerFallback;

        public sealed class Tracer
        {
            internal LineRenderer Line;
            internal Color Color;
            internal float Fade;
        }

        public void Initialize(Mesh fallbackMesh, Material fallbackMaterial)
        {
            tracerFallback = sparkMaterial ? sparkMaterial : fallbackMaterial;
            tracerRoot = new GameObject("Tracers").transform;
            tracerRoot.SetParent(transform, false);
            if (!damageVolume) damageVolume = gameObject.AddComponent<Volume>();
            if (!damageVolume.sharedProfile)
            {
                damageProfile = ScriptableObject.CreateInstance<VolumeProfile>();
                var tint = damageProfile.Add<ColorAdjustments>();
                tint.colorFilter.Override(new Color(1f, 0.62f, 0.62f));
                var vignette = damageProfile.Add<Vignette>();
                vignette.color.Override(new Color(0.85f, 0.015f, 0.025f));
                vignette.intensity.Override(0.68f);
                vignette.smoothness.Override(0.55f);
                damageVolume.sharedProfile = damageProfile;
            }
            damageVolume.isGlobal = true;
            damageVolume.priority = Mathf.Max(10, damageVolume.priority);
            damageVolume.weight = 0;
            sparks = gameObject.AddComponent<ParticleSystem>();
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = sparks.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0.7f;
            var emission = sparks.emission;
            emission.enabled = false;
            var shape = sparks.shape;
            shape.enabled = false;
            var renderer = sparks.GetComponent<ParticleSystemRenderer>();
            Mesh mesh = sparkMesh ? sparkMesh : fallbackMesh;
            Material material = sparkMaterial ? sparkMaterial : fallbackMaterial;
            if (mesh && material)
            {
                renderer.renderMode = ParticleSystemRenderMode.Mesh;
                renderer.mesh = mesh;
                renderer.sharedMaterial = material;
            }
            var size = sparks.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0));
        }

        public void Hit(Vector3 position, Vector3 outward, bool blast)
        {
            if (!sparks.isPlaying) sparks.Play();
            int count = blast ? blastSparkCount : sparkCount;
            for (int i = 0; i < count; i++)
            {
                var particle = new ParticleSystem.EmitParams
                {
                    position = position,
                    velocity = (Random.insideUnitSphere + outward * 0.65f) * sparkSpeed * (blast ? 11f / 6f : 1),
                    startSize = Random.Range(0.07f, 0.19f) * sparkSizeScale * (blast ? 1.7f : 1),
                    startLifetime = Random.Range(0.18f, 0.42f)
                };
                sparks.Emit(particle, 1);
            }
        }

        // Returns null when no material is available; callers must handle that.
        public Tracer BeginTracer(Color color, float width)
        {
            Material material = tracerMaterial ? tracerMaterial : tracerFallback;
            if (!material || !tracerRoot) return null;
            Tracer tracer = tracerPool.Count > 0 ? tracerPool.Pop() : CreateTracer(material);
            tracer.Color = color;
            tracer.Fade = 0;
            LineRenderer line = tracer.Line;
            line.widthMultiplier = width;
            line.startColor = new Color(color.r, color.g, color.b, 0);
            line.endColor = color;
            line.gameObject.SetActive(true);
            return tracer;
        }

        public void SetTracer(Tracer tracer, Vector3 tail, Vector3 head)
        {
            tracer.Line.SetPosition(0, tail);
            tracer.Line.SetPosition(1, head);
        }

        public void EndTracer(Tracer tracer)
        {
            tracer.Fade = TracerFadeSeconds;
            fadingTracers.Add(tracer);
        }

        private Tracer CreateTracer(Material material)
        {
            var tracerObject = new GameObject("Tracer", typeof(LineRenderer));
            tracerObject.transform.SetParent(tracerRoot, false);
            var line = tracerObject.GetComponent<LineRenderer>();
            line.positionCount = 2;
            line.useWorldSpace = true;
            line.alignment = LineAlignment.View;
            line.numCapVertices = 2;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.sharedMaterial = material;
            return new Tracer { Line = line };
        }

        public float DamageWeight => damageVolume.weight;
        public void Damage() => damageVolume.weight = 1;

        private void Update()
        {
            if (damageVolume) damageVolume.weight = Mathf.MoveTowards(damageVolume.weight, 0, Time.unscaledDeltaTime * 2.7f);
            for (int i = fadingTracers.Count - 1; i >= 0; i--)
            {
                Tracer tracer = fadingTracers[i];
                tracer.Fade -= Time.deltaTime;
                if (tracer.Fade <= 0)
                {
                    tracer.Line.gameObject.SetActive(false);
                    tracerPool.Push(tracer);
                    fadingTracers.RemoveAt(i);
                    continue;
                }

                Color color = tracer.Color;
                tracer.Line.endColor = new Color(color.r, color.g, color.b, color.a * tracer.Fade / TracerFadeSeconds);
            }
        }

        private void OnDestroy()
        {
            if (!damageProfile) return;
            foreach (VolumeComponent component in damageProfile.components) Destroy(component);
            Destroy(damageProfile);
        }
    }
}