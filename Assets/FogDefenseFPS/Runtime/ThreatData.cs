using UnityEngine;

namespace FogDefense
{
    [CreateAssetMenu(menuName = "Fog Defense/Threat")]
    public sealed class ThreatData : ScriptableObject
    {
        public GameObject prefab;
        public float health, speed, hitRadius;
        public int impactDamage;
    }
}
