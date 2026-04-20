using System;
using System.Collections.Generic;
using UnityEngine;

namespace SafeRouteAR
{
    [DisallowMultipleComponent]
    public class GridManager : MonoBehaviour
    {
        [Header("Grid")]
        [SerializeField] private int gridWidth = 10;
        [SerializeField] private int gridHeight = 10;
        [SerializeField] private float cellSize = 0.12f;
        [SerializeField] private float tileThickness = 0.015f;
        [SerializeField] private int maxPeople = 5;

        [Header("References")]
        [SerializeField] private SafeRouteUI safeRouteUI;
        [SerializeField] private FireSimulator fireSimulator;
        [SerializeField] private PathVisualizer pathVisualizer;

        public event Action OnGridChanged;

        public GridCell[,] Cells => cells;
        public Transform GridRoot => gridRoot;
        public bool HasGrid => gridRoot != null && cells != null;
        public int GridWidth => gridWidth;
        public int GridHeight => gridHeight;
        public float CellSize => cellSize;
        public int MaxPeople => maxPeople;
        public CellType SelectedTool { get; private set; } = CellType.Wall;
        public bool HeatMapEnabled { get; private set; }

        public Material EmptyMaterial { get; private set; }
        public Material WallMaterial { get; private set; }
        public Material PersonMaterial { get; private set; }
        public Material ExitMaterial { get; private set; }
        public Material FireMaterial { get; private set; }
        public Material SmokeMaterial { get; private set; }
        public Material PathMaterial { get; private set; }
        public Material DangerMaterial { get; private set; }
        public Material HeatRiskMaterial { get; private set; }

        private GridCell[,] cells;
        private Transform gridRoot;

        private void OnValidate()
        {
            gridWidth = Mathf.Max(1, gridWidth);
            gridHeight = Mathf.Max(1, gridHeight);
            cellSize = Mathf.Max(0.03f, cellSize);
            tileThickness = Mathf.Max(0.003f, tileThickness);
            maxPeople = Mathf.Max(1, maxPeople);
        }

        private void Awake()
        {
            ResolveReferences();
            CreateMaterials();
        }

        public void ResolveReferences()
        {
            if (safeRouteUI == null)
            {
                safeRouteUI = FindObjectOfType<SafeRouteUI>();
            }

            if (fireSimulator == null)
            {
                fireSimulator = FindObjectOfType<FireSimulator>();
            }

            if (pathVisualizer == null)
            {
                pathVisualizer = FindObjectOfType<PathVisualizer>();
            }
        }

        public void SelectTool(CellType tool)
        {
            SelectedTool = tool;
        }

        public void CreateGrid(Vector3 worldPosition, Quaternion worldRotation)
        {
            ClearGrid();
            CreateMaterials();

            GameObject rootObject = new GameObject("SafeRoute 10x10 Grid");
            rootObject.transform.SetPositionAndRotation(worldPosition, worldRotation);
            gridRoot = rootObject.transform;

            cells = new GridCell[gridWidth, gridHeight];
            Vector2 centerOffset = new Vector2((gridWidth - 1) * 0.5f, (gridHeight - 1) * 0.5f);

            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    GameObject cellObject = new GameObject($"Cell_{x}_{y}");
                    cellObject.transform.SetParent(gridRoot, false);
                    cellObject.transform.localPosition = new Vector3(
                        (x - centerOffset.x) * cellSize,
                        0f,
                        (y - centerOffset.y) * cellSize);

                    GridCell cell = cellObject.AddComponent<GridCell>();
                    cell.Initialize(this, x, y, cellSize, tileThickness);
                    cells[x, y] = cell;
                }
            }

            safeRouteUI?.SetStatus("Choose a tool and tap cells");
            safeRouteUI?.ClearWarning();
            OnGridChanged?.Invoke();
        }

        public void ClearGrid()
        {
            pathVisualizer?.ClearPaths();

            if (gridRoot != null)
            {
                DestroyObject(gridRoot.gameObject);
            }

            gridRoot = null;
            cells = null;
            OnGridChanged?.Invoke();
        }

        public void ResetGrid()
        {
            if (!HasGrid)
            {
                safeRouteUI?.ShowWarning("Place or spawn the grid first.");
                return;
            }

            pathVisualizer?.ClearPaths();
            foreach (GridCell cell in cells)
            {
                cell.SetType(CellType.Empty);
            }

            safeRouteUI?.SetStatus("Grid reset");
            safeRouteUI?.ClearWarning();
            RefreshAllCells();
            OnGridChanged?.Invoke();
        }

        public bool TrySetCellType(GridCell cell, CellType type, bool recalculateRoutes = true)
        {
            if (cell == null || !HasGrid)
            {
                return false;
            }

            if (type == CellType.Person && cell.Type != CellType.Person && CountCells(CellType.Person) >= maxPeople)
            {
                safeRouteUI?.ShowWarning($"Maximum {maxPeople} people allowed.");
                return false;
            }

            cell.SetType(type);
            safeRouteUI?.ClearWarning();
            RefreshAllCells();
            OnGridChanged?.Invoke();

            if (recalculateRoutes && fireSimulator != null && fireSimulator.HasSimulationStarted)
            {
                fireSimulator.RecalculateRoutes();
            }

            return true;
        }

        public void SetCellTypeFromSimulation(GridCell cell, CellType type)
        {
            if (cell == null)
            {
                return;
            }

            cell.SetType(type);
        }

        public void IgnitePersonFromSimulation(GridCell cell)
        {
            if (cell == null)
            {
                return;
            }

            cell.IgnitePerson();
        }

        public void SetHeatMapEnabled(bool enabled)
        {
            HeatMapEnabled = enabled;
            RefreshAllCells();
        }

        public void RefreshAllCells()
        {
            if (cells == null)
            {
                return;
            }

            foreach (GridCell cell in cells)
            {
                if (cell != null)
                {
                    cell.RefreshVisuals();
                }
            }
        }

        public Material GetTileMaterial(GridCell cell)
        {
            if (cell == null)
            {
                return EmptyMaterial;
            }

            switch (cell.Type)
            {
                case CellType.Wall:
                    return WallMaterial;
                case CellType.Exit:
                    return ExitMaterial;
                case CellType.Fire:
                    return FireMaterial;
                case CellType.Smoke:
                    return HeatMapEnabled ? HeatRiskMaterial : SmokeMaterial;
                case CellType.Person:
                case CellType.Empty:
                default:
                    if (HeatMapEnabled && IsAdjacentToFire(cell))
                    {
                        return DangerMaterial;
                    }

                    return EmptyMaterial;
            }
        }

        public int CountCells(CellType type)
        {
            int count = 0;
            if (cells == null)
            {
                return count;
            }

            foreach (GridCell cell in cells)
            {
                if (cell != null && cell.Type == type)
                {
                    count++;
                }
            }

            return count;
        }

        public List<GridCell> GetCellsOfType(CellType type)
        {
            List<GridCell> result = new List<GridCell>();
            if (cells == null)
            {
                return result;
            }

            foreach (GridCell cell in cells)
            {
                if (cell != null && cell.Type == type)
                {
                    result.Add(cell);
                }
            }

            return result;
        }

        public List<GridCell> GetNeighbors(GridCell cell)
        {
            List<GridCell> neighbors = new List<GridCell>();
            if (cell == null || cells == null)
            {
                return neighbors;
            }

            AddNeighbor(neighbors, cell.X + 1, cell.Y);
            AddNeighbor(neighbors, cell.X - 1, cell.Y);
            AddNeighbor(neighbors, cell.X, cell.Y + 1);
            AddNeighbor(neighbors, cell.X, cell.Y - 1);
            return neighbors;
        }

        public bool IsAdjacentToFire(GridCell cell)
        {
            if (cell == null)
            {
                return false;
            }

            foreach (GridCell neighbor in GetNeighbors(cell))
            {
                if (neighbor.Type == CellType.Fire)
                {
                    return true;
                }
            }

            return false;
        }

        public void CreateMaterials()
        {
            EmptyMaterial = EmptyMaterial != null ? EmptyMaterial : CreateMaterial("EmptyMaterial", new Color(0.86f, 0.9f, 0.88f));
            WallMaterial = WallMaterial != null ? WallMaterial : CreateMaterial("WallMaterial", new Color(0.12f, 0.13f, 0.15f));
            PersonMaterial = PersonMaterial != null ? PersonMaterial : CreateMaterial("PersonMaterial", new Color(0.1f, 0.45f, 0.9f));
            ExitMaterial = ExitMaterial != null ? ExitMaterial : CreateMaterial("ExitMaterial", new Color(0.05f, 0.55f, 0.18f));
            FireMaterial = FireMaterial != null ? FireMaterial : CreateMaterial("FireMaterial", new Color(1f, 0.22f, 0.04f));
            SmokeMaterial = SmokeMaterial != null ? SmokeMaterial : CreateMaterial("SmokeMaterial", new Color(0.38f, 0.38f, 0.38f, 0.55f), true);
            PathMaterial = PathMaterial != null ? PathMaterial : CreateMaterial("PathMaterial", new Color(0.05f, 0.9f, 0.92f));
            DangerMaterial = DangerMaterial != null ? DangerMaterial : CreateMaterial("DangerMaterial", new Color(0.95f, 0.08f, 0.06f));
            HeatRiskMaterial = HeatRiskMaterial != null ? HeatRiskMaterial : CreateMaterial("HeatRiskMaterial", new Color(0.9f, 0.64f, 0.12f));
        }

        private void AddNeighbor(List<GridCell> neighbors, int x, int y)
        {
            if (x >= 0 && y >= 0 && x < gridWidth && y < gridHeight && cells[x, y] != null)
            {
                neighbors.Add(cells[x, y]);
            }
        }

        private static Material CreateMaterial(string materialName, Color color, bool transparent = false)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Lit");
            }
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }

            Material material = new Material(shader)
            {
                name = materialName,
                color = color
            };

            if (transparent)
            {
                material.SetFloat("_Mode", 3f);
                material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.DisableKeyword("_ALPHATEST_ON");
                material.EnableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.renderQueue = 3000;
            }

            return material;
        }

        private static void DestroyObject(UnityEngine.Object target)
        {
            if (target == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(target);
            }
            else
            {
                DestroyImmediate(target);
            }
        }
    }
}
