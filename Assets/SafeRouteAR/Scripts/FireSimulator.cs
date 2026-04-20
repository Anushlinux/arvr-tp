using System.Collections.Generic;
using UnityEngine;

namespace SafeRouteAR
{
    [DisallowMultipleComponent]
    public class FireSimulator : MonoBehaviour
    {
        [SerializeField] private GridManager gridManager;
        [SerializeField] private PathVisualizer pathVisualizer;
        [SerializeField] private SafeRouteUI safeRouteUI;
        [SerializeField] private float fireSpreadInterval = 2f;

        public bool IsSimulationActive => isRunning;
        public bool HasSimulationStarted { get; private set; }

        private bool isRunning;
        private float timer;

        private void Awake()
        {
            ResolveReferences();
        }

        private void Update()
        {
            if (!isRunning || gridManager == null || !gridManager.HasGrid)
            {
                return;
            }

            timer += Time.deltaTime;
            if (timer >= fireSpreadInterval)
            {
                timer = 0f;
                StepFire();
            }
        }

        public void ResolveReferences()
        {
            if (gridManager == null)
            {
                gridManager = FindObjectOfType<GridManager>();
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

        public void RunSimulation()
        {
            if (gridManager == null || !gridManager.HasGrid)
            {
                safeRouteUI?.ShowWarning("Place or spawn the grid first.");
                return;
            }

            HasSimulationStarted = true;
            isRunning = true;
            timer = 0f;
            safeRouteUI?.SetStatus("Simulation running");
            RecalculateRoutes();
        }

        public void PauseSimulation()
        {
            isRunning = false;
            if (gridManager != null && gridManager.HasGrid)
            {
                safeRouteUI?.SetStatus("Simulation paused");
            }
        }

        public void StopAndClearSimulationState()
        {
            isRunning = false;
            HasSimulationStarted = false;
            timer = 0f;
        }

        public void StepFire()
        {
            if (gridManager == null || !gridManager.HasGrid)
            {
                safeRouteUI?.ShowWarning("Place or spawn the grid first.");
                return;
            }

            HasSimulationStarted = true;
            List<GridCell> burningCells = gridManager.GetCellsOfType(CellType.Fire);
            if (burningCells.Count == 0)
            {
                safeRouteUI?.ShowWarning("Add a fire cell before stepping fire.");
                RecalculateRoutes();
                return;
            }

            HashSet<GridCell> targets = new HashSet<GridCell>();
            foreach (GridCell fireCell in burningCells)
            {
                foreach (GridCell neighbor in gridManager.GetNeighbors(fireCell))
                {
                    if (CanFireSpreadTo(neighbor))
                    {
                        targets.Add(neighbor);
                    }
                }
            }

            foreach (GridCell target in targets)
            {
                if (target.Type == CellType.Person)
                {
                    gridManager.IgnitePersonFromSimulation(target);
                }
                else
                {
                    gridManager.SetCellTypeFromSimulation(target, CellType.Fire);
                }
            }

            gridManager.RefreshAllCells();
            RecalculateRoutes();

            if (targets.Count == 0)
            {
                safeRouteUI?.ShowWarning("Fire cannot spread further.");
            }
            else if (isRunning)
            {
                safeRouteUI?.SetStatus("Simulation running");
            }
            else
            {
                safeRouteUI?.SetStatus("Fire advanced one step");
            }
        }

        public void RecalculateRoutes()
        {
            pathVisualizer?.RecalculateRoutes();
        }

        private static bool CanFireSpreadTo(GridCell cell)
        {
            if (cell == null)
            {
                return false;
            }

            return cell.Type != CellType.Wall &&
                   cell.Type != CellType.Exit &&
                   cell.Type != CellType.Fire;
        }
    }
}
