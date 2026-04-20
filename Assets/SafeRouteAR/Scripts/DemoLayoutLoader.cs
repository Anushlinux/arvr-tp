using UnityEngine;

namespace SafeRouteAR
{
    [DisallowMultipleComponent]
    public class DemoLayoutLoader : MonoBehaviour
    {
        [SerializeField] private GridManager gridManager;
        [SerializeField] private FireSimulator fireSimulator;
        [SerializeField] private PathVisualizer pathVisualizer;
        [SerializeField] private SafeRouteUI safeRouteUI;

        private void Awake()
        {
            ResolveReferences();
        }

        public void ResolveReferences()
        {
            if (gridManager == null)
            {
                gridManager = FindObjectOfType<GridManager>();
            }

            if (fireSimulator == null)
            {
                fireSimulator = FindObjectOfType<FireSimulator>();
            }

            if (pathVisualizer == null)
            {
                pathVisualizer = FindObjectOfType<PathVisualizer>();
            }

            if (safeRouteUI == null)
            {
                safeRouteUI = FindObjectOfType<SafeRouteUI>();
            }
        }

        public void LoadDemoLayout()
        {
            if (gridManager == null)
            {
                return;
            }

            fireSimulator?.StopAndClearSimulationState();

            if (!gridManager.HasGrid)
            {
                if (!Application.isEditor && Application.isMobilePlatform)
                {
                    safeRouteUI?.ShowWarning("Place the AR grid before loading the demo.");
                    return;
                }

                gridManager.CreateGrid(Vector3.zero, Quaternion.identity);
            }

            gridManager.ResetGrid();

            Set(0, 4, CellType.Exit);
            Set(9, 5, CellType.Exit);

            for (int x = 1; x <= 8; x++)
            {
                if (x != 4)
                {
                    Set(x, 3, CellType.Wall);
                }

                if (x != 5)
                {
                    Set(x, 6, CellType.Wall);
                }
            }

            for (int y = 0; y <= 8; y++)
            {
                if (y != 5 && y != 8)
                {
                    Set(6, y, CellType.Wall);
                }
            }

            Set(2, 1, CellType.Wall);
            Set(2, 2, CellType.Wall);
            Set(7, 7, CellType.Wall);
            Set(8, 7, CellType.Wall);

            Set(1, 1, CellType.Person);
            Set(3, 8, CellType.Person);
            Set(8, 8, CellType.Person);

            Set(5, 4, CellType.Fire);
            Set(5, 5, CellType.Smoke);
            Set(4, 4, CellType.Smoke);
            Set(7, 5, CellType.Smoke);

            gridManager.RefreshAllCells();
            pathVisualizer?.RecalculateRoutes();
            safeRouteUI?.SetStatus("Demo layout loaded");
            safeRouteUI?.ClearWarning();
        }

        private void Set(int x, int y, CellType type)
        {
            if (gridManager == null || gridManager.Cells == null)
            {
                return;
            }

            if (x < 0 || y < 0 || x >= gridManager.GridWidth || y >= gridManager.GridHeight)
            {
                return;
            }

            gridManager.TrySetCellType(gridManager.Cells[x, y], type, false);
        }
    }
}
