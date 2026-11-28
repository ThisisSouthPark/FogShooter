using UnityEngine;

namespace FogDefense
{
    internal sealed class OutpostTrack
    {
        private const float ChunkLength = 48;
        private readonly Transform[] chunks;
        private int oldest;
        public int RecycledChunks { get; private set; }
        public int ChunkCount => chunks.Length;

        public OutpostTrack(Transform scenery, float cameraZ, float farClip)
        {
            int count = Mathf.CeilToInt(farClip * 2 / ChunkLength) + 3;
            chunks = new Transform[count];
            float firstZ = cameraZ - Mathf.CeilToInt(farClip / ChunkLength) * ChunkLength;
            for (int i = 0; i < count; i++)
            {
                Transform chunk = Object.Instantiate(scenery, scenery.parent);
                chunk.name = $"Outpost Chunk {i + 1}";
                chunk.position = new Vector3(0, 0, firstZ + i * ChunkLength);
                Transform ground = chunk.Find("Basin");
                if (ground)
                {
                    ground.localPosition = new Vector3(0, -0.55f, ChunkLength * 0.5f);
                    ground.localScale = new Vector3(156, 1, ChunkLength);
                    ground.gameObject.layer = 29;
                }
                Transform platform = chunk.Find("Defense Platform");
                if (platform) platform.gameObject.SetActive(false);
                chunks[i] = chunk;
            }
            scenery.gameObject.SetActive(false);
        }

        public void Advance(float cameraZ, float farClip)
        {
            while (chunks[oldest].position.z + ChunkLength < cameraZ - farClip)
            {
                chunks[oldest].position += Vector3.forward * (ChunkLength * chunks.Length);
                oldest = (oldest + 1) % chunks.Length;
                RecycledChunks++;
            }
        }
    }
}

