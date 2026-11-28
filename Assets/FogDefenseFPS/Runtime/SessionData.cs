using UnityEngine;

namespace FogDefense
{
    [CreateAssetMenu(menuName = "Fog Defense/Session")]
    public sealed class SessionData : ScriptableObject
    {
        [System.Serializable]
        public struct Wave
        {
            public ThreatData[] threats;
            public int count;
            public float interval;
        }

        public WeaponData[] weapons;
        public Wave[] waves;
        public Color fogColor;
        public FogMode fogMode = FogMode.Linear;
        [Min(0)] public float fogDensity = 0.025f;
        public float initialVisibility = 55, finalVisibility = 14, fogSeconds = 100;
        [Range(0, 0.95f)] public float fogStartRatio = 0.22f;
        [Range(0.05f, 1)] public float fogEndRatio = 0.86f;
        public float spawnDistance = 66, intermission = 4;
        public int playerHealth = 100;
        [Min(0)] public float forwardSpeed = 4.5f;
        public bool repeatTrack = true;
        [Min(0)] public int repairAmount = 35;
        [Range(0, 1)] public float damageUpgrade = 0.20f;
        [Range(0, 1)] public float reloadUpgrade = 0.18f;
    }
}



