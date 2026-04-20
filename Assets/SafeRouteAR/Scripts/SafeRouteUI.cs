using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SafeRouteAR
{
    [DisallowMultipleComponent]
    public class SafeRouteUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Canvas targetCanvas;
        [SerializeField] private GridManager gridManager;
        [SerializeField] private FireSimulator fireSimulator;
        [SerializeField] private PathVisualizer pathVisualizer;
        [SerializeField] private ARGridPlacement arGridPlacement;
        [SerializeField] private DemoLayoutLoader demoLayoutLoader;
        [SerializeField] private EditorFallbackController fallbackController;

        private readonly Dictionary<CellType, Image> toolButtonImages = new Dictionary<CellType, Image>();
        private Text statusText;
        private Text warningText;
        private Text heatMapButtonText;
        private Font uiFont;
        private bool uiBuilt;

        private void Awake()
        {
            ResolveReferences();
        }

        private void Start()
        {
            BuildUI();
            UpdateToolHighlights();
            SetStatus("Scan a flat surface and tap to place grid");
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

            if (arGridPlacement == null)
            {
                arGridPlacement = FindObjectOfType<ARGridPlacement>();
            }

            if (demoLayoutLoader == null)
            {
                demoLayoutLoader = FindObjectOfType<DemoLayoutLoader>();
            }

            if (fallbackController == null)
            {
                fallbackController = FindObjectOfType<EditorFallbackController>();
            }
        }

        public void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }
        }

        public void ShowWarning(string message)
        {
            if (warningText != null)
            {
                warningText.text = message;
                warningText.enabled = !string.IsNullOrWhiteSpace(message);
            }
        }

        public void ClearWarning()
        {
            ShowWarning(string.Empty);
        }

        private void BuildUI()
        {
            if (uiBuilt)
            {
                return;
            }

            uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            EnsureCanvas();
            EnsureEventSystem();
            ClearExistingGeneratedUI();

            GameObject root = new GameObject("SafeRouteUIRoot", typeof(RectTransform));
            root.transform.SetParent(targetCanvas.transform, false);
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            RectTransform topPanel = CreatePanel("TopStatusPanel", root.transform, new Color(0.04f, 0.05f, 0.06f, 0.78f));
            Anchor(topPanel, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 118f), new Vector2(0f, -8f));
            VerticalLayoutGroup topLayout = topPanel.gameObject.AddComponent<VerticalLayoutGroup>();
            topLayout.padding = new RectOffset(22, 22, 14, 12);
            topLayout.spacing = 4;
            topLayout.childAlignment = TextAnchor.MiddleCenter;
            topLayout.childControlWidth = true;
            topLayout.childControlHeight = false;

            statusText = CreateText("StatusText", topPanel, "Scan a flat surface and tap to place grid", 30, Color.white);
            warningText = CreateText("WarningText", topPanel, string.Empty, 26, new Color(1f, 0.22f, 0.18f));
            warningText.enabled = false;

            RectTransform bottomPanel = CreatePanel("BottomControlsPanel", root.transform, new Color(0.04f, 0.05f, 0.06f, 0.82f));
            Anchor(bottomPanel, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 356f), new Vector2(0f, 8f));
            VerticalLayoutGroup bottomLayout = bottomPanel.gameObject.AddComponent<VerticalLayoutGroup>();
            bottomLayout.padding = new RectOffset(18, 18, 16, 16);
            bottomLayout.spacing = 12;
            bottomLayout.childAlignment = TextAnchor.MiddleCenter;
            bottomLayout.childControlWidth = false;
            bottomLayout.childControlHeight = false;

            RectTransform toolRow = CreateGridRow("ToolRow", bottomPanel, 6, new Vector2(162f, 58f), 68f);
            AddToolButton(toolRow, "Empty", CellType.Empty);
            AddToolButton(toolRow, "Wall", CellType.Wall);
            AddToolButton(toolRow, "Person", CellType.Person);
            AddToolButton(toolRow, "Exit", CellType.Exit);
            AddToolButton(toolRow, "Fire", CellType.Fire);
            AddToolButton(toolRow, "Smoke", CellType.Smoke);

            RectTransform simRow = CreateGridRow("SimulationRow", bottomPanel, 4, new Vector2(238f, 58f), 68f);
            CreateButton("Run Simulation", simRow, () => fireSimulator?.RunSimulation());
            CreateButton("Pause Simulation", simRow, () => fireSimulator?.PauseSimulation());
            CreateButton("Step Fire", simRow, () => fireSimulator?.StepFire());
            CreateButton("Reset Grid", simRow, ResetGrid);

            RectTransform utilityRow = CreateGridRow("UtilityRow", bottomPanel, 5, new Vector2(188f, 58f), 68f);
            CreateButton("Load Demo Layout", utilityRow, () => demoLayoutLoader?.LoadDemoLayout());
            CreateButton("Clear Paths", utilityRow, ClearPaths);
            Button heatMapButton = CreateButton("Show Heat Map: Off", utilityRow, ToggleHeatMap);
            heatMapButtonText = heatMapButton.GetComponentInChildren<Text>();
            CreateButton("Reposition Grid", utilityRow, RepositionGrid);
            Button fallbackButton = CreateButton("Spawn Editor Grid", utilityRow, () => fallbackController?.SpawnFallbackGrid());
            fallbackButton.gameObject.SetActive(fallbackController != null && fallbackController.FallbackAvailable);
            uiBuilt = true;
        }

        private void AddToolButton(Transform parent, string label, CellType type)
        {
            Button button = CreateButton(label, parent, () =>
            {
                gridManager?.SelectTool(type);
                UpdateToolHighlights();
            });

            toolButtonImages[type] = button.GetComponent<Image>();
        }

        private void UpdateToolHighlights()
        {
            if (gridManager == null)
            {
                return;
            }

            foreach (KeyValuePair<CellType, Image> pair in toolButtonImages)
            {
                pair.Value.color = pair.Key == gridManager.SelectedTool
                    ? new Color(0.08f, 0.55f, 0.36f, 1f)
                    : new Color(0.17f, 0.19f, 0.22f, 1f);
            }
        }

        private void ToggleHeatMap()
        {
            if (gridManager == null)
            {
                return;
            }

            gridManager.SetHeatMapEnabled(!gridManager.HeatMapEnabled);
            if (heatMapButtonText != null)
            {
                heatMapButtonText.text = gridManager.HeatMapEnabled ? "Show Heat Map: On" : "Show Heat Map: Off";
            }
        }

        private void ResetGrid()
        {
            fireSimulator?.StopAndClearSimulationState();
            gridManager?.ResetGrid();
        }

        private void ClearPaths()
        {
            pathVisualizer?.ClearPaths();
            SetStatus("Paths cleared");
            ClearWarning();
        }

        private void RepositionGrid()
        {
            if (arGridPlacement != null)
            {
                arGridPlacement.BeginReposition();
                return;
            }

            fireSimulator?.StopAndClearSimulationState();
            gridManager?.ClearGrid();
            SetStatus("Press G or Spawn Editor Grid to place grid");
            ClearWarning();
        }

        private void EnsureCanvas()
        {
            if (targetCanvas == null)
            {
                GameObject canvasObject = GameObject.Find("SafeRouteAR Canvas");
                if (canvasObject == null)
                {
                    canvasObject = new GameObject("SafeRouteAR Canvas");
                }

                targetCanvas = canvasObject.GetComponent<Canvas>();
                if (targetCanvas == null)
                {
                    targetCanvas = canvasObject.AddComponent<Canvas>();
                }
            }

            targetCanvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = targetCanvas.GetComponent<CanvasScaler>();
            if (scaler == null)
            {
                scaler = targetCanvas.gameObject.AddComponent<CanvasScaler>();
            }

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            if (targetCanvas.GetComponent<GraphicRaycaster>() == null)
            {
                targetCanvas.gameObject.AddComponent<GraphicRaycaster>();
            }
        }

        private void ClearExistingGeneratedUI()
        {
            if (targetCanvas == null)
            {
                return;
            }

            Transform existingRoot = targetCanvas.transform.Find("SafeRouteUIRoot");
            if (existingRoot == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(existingRoot.gameObject);
            }
            else
            {
                DestroyImmediate(existingRoot.gameObject);
            }

            toolButtonImages.Clear();
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private RectTransform CreatePanel(string name, Transform parent, Color color)
        {
            GameObject panelObject = new GameObject(name, typeof(RectTransform), typeof(Image));
            panelObject.transform.SetParent(parent, false);
            Image image = panelObject.GetComponent<Image>();
            image.color = color;
            return panelObject.GetComponent<RectTransform>();
        }

        private RectTransform CreateGridRow(string name, Transform parent, int columns, Vector2 cellSize, float preferredHeight)
        {
            GameObject rowObject = new GameObject(name, typeof(RectTransform));
            rowObject.transform.SetParent(parent, false);

            LayoutElement layoutElement = rowObject.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = preferredHeight;
            layoutElement.preferredWidth = columns * cellSize.x + (columns - 1) * 8f;

            GridLayoutGroup grid = rowObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = cellSize;
            grid.spacing = new Vector2(8f, 8f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = columns;
            grid.childAlignment = TextAnchor.MiddleCenter;
            return rowObject.GetComponent<RectTransform>();
        }

        private Button CreateButton(string label, Transform parent, UnityAction onClick)
        {
            GameObject buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.17f, 0.19f, 0.22f, 1f);

            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            if (onClick != null)
            {
                button.onClick.AddListener(onClick);
            }

            Text labelText = CreateText("Label", buttonObject.transform, label, 24, Color.white);
            RectTransform textRect = labelText.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(8f, 4f);
            textRect.offsetMax = new Vector2(-8f, -4f);
            labelText.resizeTextForBestFit = true;
            labelText.resizeTextMinSize = 14;
            labelText.resizeTextMaxSize = 24;
            return button;
        }

        private Text CreateText(string name, Transform parent, string text, int size, Color color)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);

            Text uiText = textObject.GetComponent<Text>();
            uiText.text = text;
            uiText.font = uiFont;
            uiText.fontSize = size;
            uiText.color = color;
            uiText.alignment = TextAnchor.MiddleCenter;
            uiText.horizontalOverflow = HorizontalWrapMode.Wrap;
            uiText.verticalOverflow = VerticalWrapMode.Truncate;

            LayoutElement layoutElement = textObject.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = size + 12;
            return uiText;
        }

        private static void Anchor(RectTransform rect, Vector2 min, Vector2 max, Vector2 pivot, Vector2 size, Vector2 anchoredPosition)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.pivot = pivot;
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;
        }
    }
}
