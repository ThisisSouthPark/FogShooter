using UnityEngine;

namespace FogDefense
{
    [CreateAssetMenu(menuName = "Fog Defense/Weapon")]
    public sealed class WeaponData : ScriptableObject
    {
        public string label;
        public GameObject viewModel;
        public int magazine;
        public float damage, shotInterval, reloadSeconds, equipSeconds, spread, blastRadius;
        public bool automatic;

        [Header("Aim Down Sights")]
        [Tooltip("Extra view-model shift (camera space) while aiming. Without a 'Sight' child on the view model this is the whole shift.")]
        public Vector3 adsOffset;
        [Min(1)] public float adsZoom = 1.25f;
        [Min(0.01f)] public float adsSeconds = 0.15f;
        [Range(0, 1)] public float adsSpreadMultiplier = 0.5f;

        [Header("Ballistics")]
        [Tooltip("m/s. Very large values (e.g. 10000) behave almost like hitscan.")]
        [Min(1)] public float muzzleVelocity = 350;
        [Min(0)] public float gravityScale = 1;
        [Tooltip("Quadratic drag coefficient (1/m). 0 = no drag.")]
        [Min(0)] public float drag = 0.001f;
        [Tooltip("Distance (m) where the bullet crosses the crosshair. 0 = no zeroing.")]
        [Min(0)] public float zeroDistance = 40;

        [Header("Tracer")]
        [Tooltip("Every Nth shot draws a tracer (the first shot of a magazine always does). 0 = no tracers.")]
        [Min(0)] public int tracerEvery = 1;
        [ColorUsage(true, true)] public Color tracerColor = new(1f, 0.82f, 0.45f);
        [Min(0)] public float tracerLength = 8;
        [Min(0)] public float tracerWidth = 0.05f;
        [Tooltip("Muzzle position in camera space. Used when the view model has no 'Muzzle' child.")]
        public Vector3 muzzleOffset = new(0.12f, -0.1f, 0.6f);
    }
}