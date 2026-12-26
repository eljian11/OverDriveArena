/*
 * Bootstrapper
 * ------------
 * Purpose: Persistent entry point that initializes plugged-in core systems in order
 *          before transitioning from BootScene into the first gameplay scene.
 * Usage:   Assign any BootSystemBase components in the Inspector (or let it
 *          auto-discover children implementing IBootSystem).
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.Scripts._Systems.Initializer
{
    [DefaultExecutionOrder(-100)]
    public sealed class Bootstrapper : MonoBehaviour
    {
        private static Bootstrapper _instance;

        [Header("Scene Flow")]
        [SerializeField] private string _bootSceneName = "BootScene";
        [SerializeField] private string _firstGameplayScene = "MainLevel";

        [Header("Plugged-In Systems")]
        [SerializeField] private List<BootSystemBase> _bootSystems = new();
        [SerializeField] private bool _autoDiscoverChildSystems = true;

        private CancellationTokenSource _bootCts;
        private bool _isInitialized;

        public bool IsInitialized => this._isInitialized;
        public event Action OnBootCompleted;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(this.gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(this.gameObject);
            this._bootCts = new CancellationTokenSource();
        }

        private async void Start()
        {
            await InitializeCoreSystemsAsync(this._bootCts.Token);
            LoadInitialScene();
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                this._bootCts?.Cancel();
                this._bootCts?.Dispose();
                _instance = null;
            }
        }

        public void RegisterSystem(IBootSystem system)
        {
            if (system == null)
            {
                return;
            }

            if (system is BootSystemBase bootBase && !this._bootSystems.Contains(bootBase))
            {
                this._bootSystems.Add(bootBase);
            }
        }

        private async Task InitializeCoreSystemsAsync(CancellationToken cancellationToken)
        {
            List<IBootSystem> orderedSystems = GatherOrderedSystems();

            Debug.Log($"[Bootstrapper] Initializing {orderedSystems.Count} system(s)...");

            for (int i = 0; i < orderedSystems.Count; i++)
            {
                IBootSystem system = orderedSystems[i];
                if (cancellationToken.IsCancellationRequested)
                {
                    return;
                }

                try
                {
                    Debug.Log($"[Bootstrapper] -> {system.SystemName} (Order: {system.InitializationOrder})");
                    await system.InitializeAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[Bootstrapper] Failed to initialize '{system.SystemName}': {ex.Message}");
                }
            }

            this._isInitialized = true;
            this.OnBootCompleted?.Invoke();
            Debug.Log("[Bootstrapper] All core systems initialized.");
        }

        private List<IBootSystem> GatherOrderedSystems()
        {
            HashSet<IBootSystem> uniqueSystems = new();

            for (int i = 0; i < this._bootSystems.Count; i++)
            {
                if (this._bootSystems[i] != null)
                {
                    uniqueSystems.Add(this._bootSystems[i]);
                }
            }

            if (this._autoDiscoverChildSystems)
            {
                IBootSystem[] childSystems = GetComponentsInChildren<IBootSystem>(true);
                for (int i = 0; i < childSystems.Length; i++)
                {
                    if (childSystems[i] != null)
                    {
                        uniqueSystems.Add(childSystems[i]);
                    }
                }
            }

            return uniqueSystems
                .OrderBy(system => system.InitializationOrder)
                .ToList();
        }

        private void LoadInitialScene()
        {
            if (SceneManager.GetActiveScene().name == this._bootSceneName)
            {
                SceneManager.LoadScene(this._firstGameplayScene);
            }
        }
    }
}