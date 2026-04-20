using System.Collections.Generic;
using UnityEngine;

namespace SafeRouteAR
{
    [DisallowMultipleComponent]
    public class PathVisualizer : MonoBehaviour
    {
        [SerializeField] private GridManager gridManager;
        [SerializeField] private SafeRouteUI safeRouteUI;
        [SerializeField] private float pathHeight = 0.045f;
        [SerializeField] private float pathWidth = 0.012f;
        [SerializeField] private float routeLineSpacing = 0.009f;

        private readonly List<GameObject> routeObjects = new List<GameObject>();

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

            if (safeRouteUI == null)
            {
                safeRouteUI = FindObjectOfType<SafeRouteUI>();
            }
        }

        public List<PathResult> RecalculateRoutes()
        {
            ClearPaths();

            if (gridManager == null || !gridManager.HasGrid)
            {
                safeRouteUI?.ShowWarning("Place or spawn the grid first.");
                return new List<PathResult>();
            }

            List<PathResult> routes = Pathfinding.CalculateRoutes(gridManager.Cells);
            DrawRoutes(routes);

            int peopleCount = gridManager.CountCells(CellType.Person);
            int exitCount = gridManager.CountCells(CellType.Exit);
            int failedRoutes = CountFailedRoutes(routes);

            if (peopleCount == 0)
            {
                safeRouteUI?.SetStatus("Add at least one person to simulate");
                safeRouteUI?.ClearWarning();
            }
            else if (exitCount == 0)
            {
                safeRouteUI?.SetStatus("No route found");
                safeRouteUI?.ShowWarning("No exits placed.");
            }
            else if (failedRoutes > 0)
            {
                safeRouteUI?.SetStatus("No route found");
                safeRouteUI?.ShowWarning($"No route found for {failedRoutes} person(s).");
            }
            else
            {
                safeRouteUI?.SetStatus("Safest routes calculated");
                safeRouteUI?.ClearWarning();
            }

            return routes;
        }

        public void ClearPaths()
        {
            for (int i = routeObjects.Count - 1; i >= 0; i--)
            {
                if (routeObjects[i] != null)
                {
                    Destroy(routeObjects[i]);
                }
            }

            routeObjects.Clear();
        }

        private void DrawRoutes(List<PathResult> routes)
        {
            if (routes == null || gridManager == null || gridManager.GridRoot == null)
            {
                return;
            }

            int routeIndex = 0;
            int visibleRouteCount = CountSuccessfulRoutes(routes);
            foreach (PathResult result in routes)
            {
                if (result == null || !result.Success)
                {
                    continue;
                }

                GameObject routeObject = new GameObject($"Route_{routeIndex + 1}");
                routeObject.transform.SetParent(gridManager.GridRoot, true);
                LineRenderer lineRenderer = routeObject.AddComponent<LineRenderer>();
                lineRenderer.sharedMaterial = gridManager.PathMaterial;
                lineRenderer.positionCount = result.Cells.Count;
                lineRenderer.startWidth = pathWidth;
                lineRenderer.endWidth = pathWidth;
                lineRenderer.useWorldSpace = true;
                lineRenderer.alignment = LineAlignment.View;
                lineRenderer.textureMode = LineTextureMode.Stretch;
                lineRenderer.numCapVertices = 4;
                lineRenderer.numCornerVertices = 4;

                Vector3 routeOffset = gridManager.GridRoot.right * ((routeIndex - (visibleRouteCount - 1) * 0.5f) * routeLineSpacing);
                for (int i = 0; i < result.Cells.Count; i++)
                {
                    Vector3 point = result.Cells[i].WorldCenter + gridManager.GridRoot.up * pathHeight + routeOffset;
                    lineRenderer.SetPosition(i, point);
                }

                routeObjects.Add(routeObject);
                routeIndex++;
            }
        }

        private static int CountSuccessfulRoutes(List<PathResult> routes)
        {
            int count = 0;
            foreach (PathResult route in routes)
            {
                if (route != null && route.Success)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountFailedRoutes(List<PathResult> routes)
        {
            int count = 0;
            foreach (PathResult route in routes)
            {
                if (route == null || !route.Success)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
