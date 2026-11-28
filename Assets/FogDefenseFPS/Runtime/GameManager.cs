using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FogDefense
{
    public enum TutorialStage
    {
        Complete, Fog, Track, Fps, DamageVolume, ScriptableObjects
    }

    [DefaultExecutionOrder(-1000)]
    public sealed class GameManager : MonoBehaviour
    {
        public const string ArenaName = "FogDefenseArena";
        public string arenaSceneName = ArenaName;
        public TutorialStage stage;
        public SessionData practiceData;
        public bool ArenaReady { get; private set; }

        private bool loading;

        private IEnumerator Start()
        {
            Scene arena = SceneManager.GetSceneByName(arenaSceneName);
            if (arena.isLoaded) ConfigureArena(arena);
            else yield return PreloadArena();
        }
        public void RestartArena()
        {
            if (!loading) StartCoroutine(ReloadArena());
        }

        private IEnumerator ReloadArena()
        {
            loading = true;
            ArenaReady = false;
            SceneManager.SetActiveScene(gameObject.scene);
            yield return SceneManager.UnloadSceneAsync(arenaSceneName);
            yield return PreloadArena();
        }

        private IEnumerator PreloadArena()
        {
            loading = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
            AsyncOperation operation = SceneManager.LoadSceneAsync(arenaSceneName, LoadSceneMode.Additive);
            if (operation != null)
            {
                operation.allowSceneActivation = false;
                while (operation.progress < 0.9f) yield return null;
                operation.allowSceneActivation = true;
                yield return operation;
            }
            SceneManager.sceneLoaded -= OnSceneLoaded;
            loading = false;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == arenaSceneName) ConfigureArena(scene);
        }

        private void ConfigureArena(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (!root.TryGetComponent(out FogDefenseGame game)) continue;
                SceneManager.SetActiveScene(scene);
                game.Configure(this, stage, practiceData);
                ArenaReady = true;
                return;
            }

            Debug.LogError("The preloaded arena does not contain FogDefenseGame.", this);
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}


