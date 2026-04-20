using UnityEngine;

namespace SafeRouteAR
{
    [DisallowMultipleComponent]
    public class EditorFallbackController : MonoBehaviour
    {
        [SerializeField] private GridManager gridManager;
        [SerializeField] private SafeRouteUI safeRouteUI;
        [SerializeField] private KeyCode spawnKey = KeyCode.G;
        [SerializeField] private Vector3 fallbackPosition = Vector3.zero;
        [SerializeField] private Vector3 fallbackEulerRotation = Vector3.zero;
        [SerializeField] private bool spawnOnStartInEditor;

        public bool FallbackAvailable => Application.isEditor || !Application.isMobilePlatform;

        private void Awake()
        {
            ResolveReferences();
        }

        private void Start()
        {
            if (FallbackAvailable && spawnOnStartInEditor)
            {
                SpawnFallbackGrid();
            }
        }

        private void Update()
        {
            if (!FallbackAvailable)
            {
                return;
            }

            if (Input.GetKeyDown(spawnKey))
            {
                SpawnFallbackGrid();
            }
        }

        public void ResolveReferences()
        {
            if (gridManager == null)
            {
                gridManager = FindObjectOfType<GridManager>();
            }

            if (safeRouteUI == null)
            {
                safeRouteUI = FindObjectOfType<SafeRouteUI>();
            }
        }

        public void SpawnFallbackGrid()
        {
            if (!FallbackAvailable || gridManager == null)
            {
                return;
            }

            gridManager.CreateGrid(fallbackPosition, Quaternion.Euler(fallbackEulerRotation));
            safeRouteUI?.SetStatus("Editor fallback grid spawned");
            safeRouteUI?.ClearWarning();
        }
    }
}
